using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour {
// Uses the existing CharacterController. No transform teleport, additional physics driver or clock.
public sealed class ParkourAdvancedTraversal : MonoBehaviour {
 public ParkourMotor motor;public AdvancedParkourSettings settings;
 public bool IsWallRunning=>wall;public bool IsZiplining=>zip;
 public string ZiplinePrompt {get {if(zip)return zip.allowEarlyRelease?"Espacio · Soltar":"";if(!offer||!settings||ActiveTime<nextZip)return "";Vector3 entry=offerReverse?offer.EndFeet:offer.StartFeet;return Vector3.ProjectOnPlane(transform.position-entry,Vector3.up).magnitude<=Mathf.Min(settings.ziplineAttachReach,offer.attachRadius)&&Mathf.Abs(transform.position.y-entry.y)<=settings.ziplineAttachReach&&motor.CanOccupy(entry,motor.settings.standingHeight)?"E · Agarrar tirolina":"";}}
 public float CameraRoll=>wall?Mathf.Sign(Vector3.Dot(normal,Vector3.Cross(Vector3.up,direction)))*5:0;
 public string Context=>zip?"SPACE / C: soltar cable":offer?"E: agarrar tirolina":wall?"SPACE: impulso desde pared":"";
 public float ActiveTime {get;private set;}
 Collider wall,lastJumpWall;Vector3 normal,direction,lastJumpNormal;float wallTime,wallVertical,reattach,nextPad,nextZip,zipDistance,zipSpeed,contactLost,jumpBufferedUntil=-1;
 bool offerReverse,zipReverse;
 ParkourZipline offer,zip;readonly HashSet<Collider> usedWalls=new HashSet<Collider>();
 RhythmActionEvaluator rhythm;ParkourActionAudio audioFeedback;
 void Awake(){rhythm=GetComponent<RhythmActionEvaluator>();audioFeedback=GetComponent<ParkourActionAudio>();}
 void OnEnable(){if(motor&&motor.session){motor.session.Respawned+=ResetTraversal;motor.session.Died+=ResetTraversal;motor.session.GameOver+=ResetTraversal;}}
 void OnDisable(){if(motor&&motor.session){motor.session.Respawned-=ResetTraversal;motor.session.Died-=ResetTraversal;motor.session.GameOver-=ResetTraversal;}Cancel();}
 public void Cancel(){wall=null;zip=null;offer=null;wallTime=zipDistance=zipSpeed=contactLost=0;jumpBufferedUntil=-1;}
 public void ClearInputRequests(){jumpBufferedUntil=-1;}
 public void ResetTraversal(){Cancel();lastJumpWall=null;usedWalls.Clear();ActiveTime=reattach=nextPad=nextZip=0;}
 public void OfferZipline(ParkourZipline value,bool reverse=false){if(value&&value.startAnchor&&value.endAnchor&&(!reverse||value.CanReturn)){offer=value;offerReverse=reverse;}}
 public bool TryPad(JumpPad pad,Vector3 horizontal,float vertical,float cooldown){if(!settings||ActiveTime<nextPad||zip||motor.State==ParkourMotionState.Climbing||motor.State==ParkourMotionState.LedgeHanging)return false;
  nextPad=ActiveTime+Mathf.Max(settings.padCooldown,cooldown);wall=null;motor.LaunchExternal(horizontal,Mathf.Clamp(vertical,1,16),1.3f,false);if(rhythm)rhythm.Record(ParkourRhythmAction.Bounce,1.1f);return true;
 }
 public bool Tick(float dt,Vector3 wish){
  if(!motor||!settings)return false;ActiveTime+=dt;
  if(motor.input.JumpPressed&&!motor.Grounded)jumpBufferedUntil=ActiveTime+settings.wallJumpBuffer;
  if(offer&&(offerReverse&&!offer.CanReturn||Vector3.ProjectOnPlane(motor.transform.position-(offerReverse?offer.EndFeet:offer.StartFeet),Vector3.up).magnitude>offer.endPointInteractionRadius))offer=null;
  if(zip){TickZip(dt);return true;}
  if(offer&&motor.input.InteractPressed&&ActiveTime>=nextZip){Vector3 entry=offerReverse?offer.EndFeet:offer.StartFeet;Vector3 planar=Vector3.ProjectOnPlane(motor.transform.position-entry,Vector3.up);if(planar.magnitude<=Mathf.Min(settings.ziplineAttachReach,offer.attachRadius)&&Mathf.Abs(motor.transform.position.y-entry.y)<=settings.ziplineAttachReach&&motor.CanOccupy(entry,motor.settings.standingHeight)){zip=offer;zipReverse=offerReverse;zipDistance=zipSpeed=0;wall=null;motor.BeginExternalState(ParkourMotionState.Ziplining);Cue(ParkourSound.LedgeGrab);TickZip(dt);return true;}}
  if(motor.Grounded){usedWalls.Clear();lastJumpWall=null;wall=null;jumpBufferedUntil=-1;return false;}
  if(motor.State==ParkourMotionState.Climbing||motor.State==ParkourMotionState.LedgeHanging)return false;
  if(wall){
   var marker=wall.GetComponent<ParkourWallSurface>();
   if(jumpBufferedUntil>=ActiveTime&&marker&&marker.allowWallJump){Vector3 jump=direction*settings.wallJumpForwardSpeed+normal*settings.wallJumpAwayImpulse;lastJumpWall=wall;lastJumpNormal=normal;jumpBufferedUntil=-1;wall=null;reattach=ActiveTime+settings.wallReattachCooldown;motor.LaunchExternal(jump,settings.wallJumpVerticalImpulse,.3f,true);motor.MoveExternal(jump,settings.wallJumpVerticalImpulse,dt);return true;}
   bool touching=Physics.Raycast(motor.transform.position+Vector3.up*.9f,-normal,out var still,settings.wallReach+settings.wallDetectionAssistance,motor.settings.environmentMask,QueryTriggerInteraction.Ignore)&&still.collider==wall;
   contactLost=touching?0:contactLost+dt;
   if(!marker||motor.input.CrouchPressed||wallTime>=settings.wallRunDuration||contactLost>settings.wallContactGrace){ReleaseWall();return false;}
   wallTime+=dt;wallVertical=Mathf.Max(-1.5f,wallVertical-motor.settings.gravity*settings.wallGravityInfluence*dt);
   motor.MoveExternal(direction*settings.wallRunSpeed-normal*.35f,wallVertical,dt);if(motor.Grounded){wall=null;motor.SetState(ParkourMotionState.Grounded);}else motor.SetState(ParkourMotionState.WallRunning);return true;
  }
  if(ActiveTime<reattach||!settings.enableAlternatingWallChains&&usedWalls.Count>=settings.maximumWallsPerFlight||motor.Speed<settings.minimumWallSpeed)return false;
  Vector3 forward=Vector3.ProjectOnPlane(motor.Velocity,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=Vector3.ProjectOnPlane(wish,Vector3.up).normalized;
  // Detect relative to momentum and the last physical run direction, never mouse yaw alone.
  for(int axis=0;axis<2;axis++)for(int side=-1;side<=1;side+=2)if(Physics.Raycast(motor.transform.position+Vector3.up*.9f,Vector3.Cross(Vector3.up,axis==0?forward:direction)*side,out var hit,settings.wallReach+settings.wallDetectionAssistance,motor.settings.environmentMask,QueryTriggerInteraction.Ignore)){
   var marker=hit.collider.GetComponent<ParkourWallSurface>();bool locked=settings.enableAlternatingWallChains?hit.collider==lastJumpWall||lastJumpWall&&Vector3.Dot(hit.normal,lastJumpNormal)>.2f:usedWalls.Contains(hit.collider);
   if(!marker||!marker.allowWallRun||locked||Mathf.Abs(hit.normal.y)>.15f||Mathf.Abs(Vector3.Dot(forward,hit.normal))>.9f)continue;
   wall=hit.collider;normal=hit.normal;direction=Vector3.ProjectOnPlane(forward,normal).normalized;direction.y=0;direction.Normalize();wallVertical=Mathf.Clamp(motor.VerticalSpeed,-.5f,2);wallTime=contactLost=0;usedWalls.Add(wall);motor.BeginExternalState(ParkourMotionState.WallRunning);if(rhythm)rhythm.Record(ParkourRhythmAction.WallRunStart);Cue(ParkourSound.Slide);return true;
  }return false;
 }
 void ReleaseWall(){lastJumpWall=wall;lastJumpNormal=normal;wall=null;reattach=ActiveTime+settings.wallReattachCooldown;motor.ReleaseExternalState();}
 void TickZip(float dt){
  if(!zip||!zip.startAnchor||!zip.endAnchor){zip=null;motor.ReleaseExternalState();return;}
  if(zip.allowEarlyRelease&&(motor.input.JumpPressed||motor.input.CrouchPressed)){ExitZip();return;}
  Vector3 start=zipReverse?zip.EndFeet:zip.StartFeet,end=zipReverse?zip.StartFeet:zip.EndFeet;float length=Vector3.Distance(start,end);
  if(length<.5f){ExitZip();return;}
  Vector3 target;if(zipDistance==0&&Vector3.Distance(motor.transform.position,start)>.08f)target=Vector3.MoveTowards(motor.transform.position,start,dt*6);
  else{zipSpeed=Mathf.MoveTowards(zipSpeed,zipReverse?zip.reverseSpeed:Mathf.Min(zip.travelSpeed,settings.ziplineSpeed),zip.acceleration*dt);zipDistance=Mathf.Min(length,zipDistance+zipSpeed*dt);target=Vector3.Lerp(start,end,zipDistance/length);}
  if(!motor.CanOccupy(target,motor.settings.standingHeight)||!motor.MoveClimb(target)){ExitZip();return;}
  if(zipDistance>=length-.001f&&!motor.CanOccupy(target+Vector3.up*zip.dismountSafety,motor.settings.standingHeight)){ExitZip();return;}
  motor.SetState(ParkourMotionState.Ziplining);if(zipDistance>=length-.001f)ExitZip();
 }
 void ExitZip(){Vector3 forward=zip?Vector3.ProjectOnPlane((zip.EndFeet-zip.StartFeet)*(zipReverse?-1:1),Vector3.up).normalized:transform.forward;float cooldown=zip?Mathf.Max(settings.ziplineCooldown,zip.cooldown):settings.ziplineCooldown;zip=null;offer=null;nextZip=ActiveTime+cooldown;motor.LaunchExternal(forward*Mathf.Min(motor.settings.runSpeed,zipSpeed*.6f),0,.1f,false);Cue(ParkourSound.Climb);}
 void Cue(ParkourSound sound){if(audioFeedback)audioFeedback.PlayCue(sound,.7f);}
}
}
