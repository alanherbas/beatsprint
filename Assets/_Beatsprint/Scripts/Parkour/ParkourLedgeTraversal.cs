using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourLedgeTraversal : MonoBehaviour {
 public ParkourMotor motor;
 Vector3 hang,target,start,raised;float timer,cooldown;
 public void Cancel() {timer=0;cooldown=.3f;}
 public bool TryGrab(Vector3 wish) {
  cooldown=Mathf.Max(0,cooldown-Time.deltaTime);
  if(cooldown>0 || wish.sqrMagnitude<.1f || motor.VerticalSpeed>1.5f || motor.CurrentHeight<motor.settings.standingHeight-.05f) return false;
  Vector3 feet=motor.transform.position;var settings=motor.settings;
  if(!Physics.Raycast(feet+Vector3.up*(settings.standingHeight*.6f),wish.normalized,out var face,settings.ledgeReach,settings.environmentMask,QueryTriggerInteraction.Ignore)) return false;
  var marker=face.collider.GetComponentInParent<ParkourClimbable>();if(!marker || !marker.allowClimb || Mathf.Abs(face.normal.y)>.25f) return false;
  Vector3 from=face.point-face.normal*.2f+Vector3.up*settings.maximumLedgeHeight;
  if(!Physics.Raycast(from,Vector3.down,out var top,settings.maximumLedgeHeight+.2f,settings.environmentMask,QueryTriggerInteraction.Ignore) || top.normal.y<.75f || top.collider.GetComponentInParent<ParkourClimbable>()!=marker) return false;
  float height=top.point.y-feet.y;if(height<.35f || height>settings.maximumLedgeHeight) return false;
  hang=face.point+face.normal*(settings.radius+.09f);hang.y=top.point.y-settings.hangHandHeight;
  target=top.point-face.normal*(settings.radius+.3f)+Vector3.up*.05f;
  if(Mathf.Abs(hang.y-feet.y)>.6f || !motor.CanOccupy(hang,settings.standingHeight) || !motor.CanOccupy(target,settings.standingHeight)) return false;
  start=feet;timer=0;motor.BeginHang();return true;
 }
 public void Tick(float dt) {
  timer+=dt;
  if(motor.input.CrouchPressed || motor.input.Move.y<-.5f) {motor.DropLedge();cooldown=.4f;return;}
  if(motor.State==ParkourMotionState.LedgeHanging) {
   var desired=Vector3.MoveTowards(motor.transform.position,hang,dt*7);
   if(!motor.MoveClimb(desired)) {motor.DropLedge();cooldown=.4f;return;}
   if(timer>.12f && Vector3.Distance(motor.transform.position,hang)<.06f && (motor.input.JumpPressed || motor.input.Move.y>.2f)) {
    if(!motor.CanOccupy(target,motor.settings.standingHeight)) {motor.DropLedge();cooldown=.4f;return;}
    start=motor.transform.position;raised=new Vector3(start.x,target.y,start.z);timer=0;motor.SetState(ParkourMotionState.Climbing);
   }
   return;
  }
  float t=Mathf.Clamp01(timer/motor.settings.climbDuration);
  Vector3 next=t<.65f?Vector3.Lerp(start,raised,Mathf.SmoothStep(0,1,t/.65f)):Vector3.Lerp(raised,target,Mathf.SmoothStep(0,1,(t-.65f)/.35f));
  if(!motor.CanOccupy(next,motor.settings.standingHeight) || !motor.MoveClimb(next)) {motor.DropLedge();cooldown=.4f;return;}
  if(t>=1) {motor.CompleteClimb();cooldown=.35f;}
 }
}
}
