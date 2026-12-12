using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourMotionState { Grounded,Running,Jumping,Falling,Crouching,Sliding,LedgeHanging,Climbing,Dead,Respawning,WallRunning,Ziplining }
[RequireComponent(typeof(CharacterController))]
public sealed class ParkourMotor : MonoBehaviour {
 public ParkourSettings settings;public ParkourInput input;public ParkourSession session;public ParkourOrbitCamera view;public ParkourLedgeTraversal ledges;
 public ParkourAdvancedTraversal advanced;float externalMomentum;
 CharacterController body;
 Vector3 velocity,groundNormal=Vector3.up,lastPosition,slideDirection;
 float vertical,slideRemaining;double simulationTime,lastGround=-100,jumpUntil=-100;
 float slideBoost,slideElapsed,slideExitRemaining,groundFriction=1;double nextSlideAllowed;Collider lastGroundCollider;
 public Vector3 GroundNormal=>groundNormal;
 public float SlideDownhill {get;private set;}public float SlideAcceleration {get;private set;}
 public float SlideSurfaceSpeed=>slideRemaining>0?velocity.magnitude:0;
 public float SlideFeedback=>settings&&settings.enableSlopeSliding&&slideRemaining>0?Mathf.Clamp01(Speed/settings.slideMaxSpeed*.65f+Mathf.Max(0,SlideAcceleration)*.035f):0;
 bool jumpConsumed;
 bool shortJump,jumpCutApplied;double jumpStarted,jumpRequestedAt;float jumpOriginY;
 public bool IsShortJump=>shortJump;
 public double JumpBufferRemaining=>System.Math.Max(0,jumpUntil-simulationTime);
 public double LastInputToTakeoffSeconds {get;private set;}
 public double LastFlightSeconds {get;private set;}
 public float LastLandingVerticalSpeed {get;private set;}
 readonly Collider[] clearanceHits=new Collider[12];
 public ParkourMotionState State {get;private set;}=ParkourMotionState.Respawning;
 public bool Grounded {get;private set;}
 public float VerticalSpeed=>vertical;
 public Vector3 Velocity {get;private set;}
 public Vector3 WishDirection {get;private set;}
 public float Speed=>Vector3.ProjectOnPlane(Velocity,Vector3.up).magnitude;
 public float CurrentHeight=>body?body.height:settings.standingHeight;
 public CharacterController Body=>body;
 public event Action Jumped,SlideStarted;
 public event Action<float> Landed;
 public event Action<ParkourMotionState> StateChanged;
 public event Action<Vector3,Vector3> Traversed;
 public CollisionFlags MoveBody(Vector3 displacement){var before=transform.position;var flags=body.Move(displacement);if((transform.position-before).sqrMagnitude>.0000000001f)Traversed?.Invoke(before,transform.position);return flags;}
 void Awake() {body=GetComponent<CharacterController>();lastPosition=transform.position;}
 void Start() {if(!settings||!input||!session||!view||!ledges){Debug.LogError("ParkourMotor missing configuration/references.",this);enabled=false;return;}body.radius=settings.radius;body.slopeLimit=settings.slopeLimit;body.stepOffset=settings.stepOffset;}
 public void SetState(ParkourMotionState state) {if(State==state) return;State=state;StateChanged?.Invoke(state);}
 public void ClearRequests() {jumpUntil=-100;lastGround=-100;}
 public void Lock(ParkourMotionState state) {ClearRequests();velocity=Vector3.zero;vertical=0;Velocity=Vector3.zero;slideRemaining=slideBoost=slideExitRemaining=externalMomentum=0;SlideDownhill=SlideAcceleration=0;if(ledges) ledges.Cancel();if(advanced)advanced.Cancel();SetState(state);}
 public void ResetTo(Vector3 feet,Quaternion rotation) {
  if(!body) body=GetComponent<CharacterController>();body.enabled=false;body.height=settings.standingHeight;body.center=Vector3.up*(body.height/2);transform.SetPositionAndRotation(feet,rotation);body.enabled=true;
  ClearRequests();velocity=Vector3.zero;vertical=0;Velocity=Vector3.zero;simulationTime=0;slideRemaining=0;jumpConsumed=false;shortJump=jumpCutApplied=false;Grounded=false;lastPosition=feet;
  nextSlideAllowed=0;slideElapsed=slideBoost=slideExitRemaining=0;SlideDownhill=SlideAcceleration=0;groundNormal=Vector3.up;lastGroundCollider=null;groundFriction=1;
  externalMomentum=0;if(advanced)advanced.ResetTraversal();
  if(ledges) ledges.Cancel();SetState(ParkourMotionState.Respawning);
 }
 public bool CanOccupy(Vector3 feet,float height) {
  float radius=Mathf.Max(.05f,settings.radius-.025f);
  int count=Physics.OverlapCapsuleNonAlloc(feet+Vector3.up*(settings.radius+.04f),feet+Vector3.up*(height-settings.radius+.04f),radius,clearanceHits,settings.environmentMask,QueryTriggerInteraction.Ignore);
  for(int i=0;i<count;i++) if(clearanceHits[i] && !clearanceHits[i].transform.IsChildOf(transform)) return false;
  return count<clearanceHits.Length;
 }
 void SetHeight(float height) {body.height=Mathf.Max(settings.radius*2+.02f,height);body.center=Vector3.up*body.height/2;body.stepOffset=Mathf.Min(settings.stepOffset,body.height-.1f);}
 bool GroundProbe() {
  if(vertical>0) return false;
  float castDistance=settings.radius+.1f-settings.radius*.9f+body.skinWidth+.005f;
  bool hit=Physics.SphereCast(transform.position+Vector3.up*(settings.radius+.1f),settings.radius*.9f,Vector3.down,out var ground,castDistance,settings.environmentMask,QueryTriggerInteraction.Ignore);
  if(hit && ground.normal.y>=Mathf.Cos(settings.slopeLimit*Mathf.Deg2Rad)) {groundNormal=ground.normal;if(ground.collider!=lastGroundCollider){lastGroundCollider=ground.collider;var material=ground.collider.sharedMaterial;groundFriction=material?Mathf.Clamp(material.dynamicFriction/.6f,.25f,2):1;}return true;}
  groundNormal=Vector3.up;return body.isGrounded;
 }
 void Update() {
  if(!settings||!input||!session) return;
  if(!session.ControlsAllowed) {ClearRequests();Velocity=Vector3.zero;lastPosition=transform.position;return;}
  float dt=Mathf.Min(Time.deltaTime,.1f);if(dt<=0) return;
  Vector3 start=transform.position;
  Vector3 forward=view?view.HorizontalForward:Vector3.forward,right=Vector3.Cross(Vector3.up,forward);
  WishDirection=Vector3.ClampMagnitude(forward*input.Move.y+right*input.Move.x,1);
  if(advanced&&advanced.isActiveAndEnabled&&advanced.Tick(dt,WishDirection)){Velocity=(transform.position-start)/dt;lastPosition=transform.position;return;}
  if(State==ParkourMotionState.LedgeHanging || State==ParkourMotionState.Climbing) {ledges.Tick(dt);Velocity=(transform.position-start)/dt;lastPosition=transform.position;return;}
  if(input.JumpPressed){jumpUntil=simulationTime+settings.jumpBuffer;jumpRequestedAt=simulationTime;}
  if(input.JumpReleased && vertical>0 && !jumpCutApplied) ReleaseJump();
  RefreshGround();
  if(settings.enableSlopeSliding){
   if(input.CrouchPressed&&Grounded&&Speed>=settings.minimumSlideSpeed&&slideRemaining<=0&&simulationTime>=nextSlideAllowed){
    velocity=Vector3.ProjectOnPlane(velocity,groundNormal);slideDirection=velocity.sqrMagnitude>.1f?velocity.normalized:transform.forward;slideRemaining=settings.slideDuration;slideElapsed=0;slideBoost=settings.slideEntryBoost;slideExitRemaining=0;nextSlideAllowed=simulationTime+settings.slideCooldown;SlideStarted?.Invoke();
   }
  }else if(input.CrouchPressed && Grounded && Speed>=settings.minimumSlideSpeed && slideRemaining<=0) {
   slideDirection=velocity.sqrMagnitude>.1f?Vector3.ProjectOnPlane(velocity,Vector3.up).normalized:transform.forward;
   velocity=slideDirection*Mathf.Max(Speed,settings.slideSpeed);slideRemaining=settings.slideDuration;SlideStarted?.Invoke();
  }
  bool crouch=input.CrouchHeld || slideRemaining>0 || !CanOccupy(transform.position,settings.standingHeight);
  SetHeight(Mathf.MoveTowards(body.height,crouch?settings.crouchingHeight:settings.standingHeight,dt*8));
  int slices=Mathf.Max(1,Mathf.CeilToInt(dt/(1f/120)));float step=dt/slices;
  for(int i=0;i<slices;i++) Step(step,crouch);
  if(WishDirection.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(WishDirection),1-Mathf.Exp(-settings.turnResponsiveness*dt));
  Velocity=(transform.position-start)/dt;lastPosition=transform.position;
  if(!Grounded && ledges && ledges.TryGrab(WishDirection)) return;
  if(!Grounded) SetState(vertical>0?ParkourMotionState.Jumping:ParkourMotionState.Falling);
  else SetState(slideRemaining>0?ParkourMotionState.Sliding:body.height<settings.standingHeight-.05f?ParkourMotionState.Crouching:Speed>.15f?ParkourMotionState.Running:ParkourMotionState.Grounded);
 }
 void Step(float dt,bool crouch) {
  simulationTime+=dt;RefreshGround();
  if(Grounded) {lastGround=simulationTime;jumpConsumed=false;shortJump=false;if(vertical<0) vertical=-2;}
  if(jumpUntil>=simulationTime && !jumpConsumed && simulationTime-lastGround<=settings.coyoteTime && CanOccupy(transform.position,settings.standingHeight)) {
   SetHeight(settings.standingHeight);jumpStarted=simulationTime;jumpOriginY=transform.position.y;shortJump=!input.JumpHeld;jumpCutApplied=shortJump;
   vertical=shortJump?settings.shortJumpGravity*settings.shortJumpFlightSeconds*.5f:Mathf.Sqrt(2*settings.gravity*settings.jumpHeight);
   LastInputToTakeoffSeconds=simulationTime-jumpRequestedAt;
   jumpConsumed=true;jumpUntil=-100;Grounded=false;lastGround=-100;if(settings.enableSlopeSliding&&slideRemaining>0){EndSlopeSlide();velocity.y=0;}slideRemaining=0;Jumped?.Invoke();
  }
  if(slideRemaining>0&&settings.enableSlopeSliding){
   if(!Grounded){EndSlopeSlide();velocity.y=0;}
   else{
    velocity=ParkourSlideDynamics.Step(velocity,groundNormal,WishDirection,settings,groundFriction,dt,ref slideBoost,out float downhill,out float alongAcceleration);SlideDownhill=downhill;SlideAcceleration=alongAcceleration;slideDirection=velocity.sqrMagnitude>.001f?velocity.normalized:slideDirection;
    slideElapsed+=dt;slideRemaining-=dt;if(input.CrouchHeld&&downhill>.03f&&slideElapsed<settings.slideDownhillMaximumDuration)slideRemaining=Mathf.Max(slideRemaining,dt*2);
    if(slideRemaining<=0||velocity.magnitude<settings.slideMinimumSpeed)EndSlopeSlide();
   }
  }
  else if(slideRemaining>0) {slideRemaining-=dt;velocity=Vector3.MoveTowards(velocity,slideDirection*settings.crouchSpeed,settings.slideDrag*dt);}
  else {
   float speed=crouch?settings.crouchSpeed:input.Sprint?settings.sprintSpeed:settings.runSpeed;
   Vector3 desired=Grounded?Vector3.ProjectOnPlane(WishDirection,groundNormal).normalized*WishDirection.magnitude*speed:WishDirection*speed;
   float acceleration=WishDirection.sqrMagnitude>.001f?settings.acceleration:settings.deceleration;
   float change=acceleration*(Grounded?1:settings.airControl)*dt;
   if(settings.enableSlopeSliding&&slideExitRemaining>0){if(velocity.magnitude>desired.magnitude)change=Mathf.Min(change,Mathf.Max(1,velocity.magnitude-desired.magnitude)*dt/Mathf.Max(dt,slideExitRemaining));slideExitRemaining=Mathf.Max(0,slideExitRemaining-dt);}
   if(externalMomentum>0&&!Grounded){externalMomentum=Mathf.Max(0,externalMomentum-dt);if(WishDirection.sqrMagnitude>.1f)velocity=Vector3.RotateTowards(velocity,WishDirection.normalized*velocity.magnitude,settings.airControl*.6f*dt,0);}else{externalMomentum=0;velocity=Vector3.MoveTowards(velocity,desired,change);}
  }
  velocity=Vector3.ClampMagnitude(velocity,settings.enableSlopeSliding?Mathf.Max(settings.slideMaxSpeed,settings.sprintSpeed):Mathf.Max(settings.slideSpeed,settings.sprintSpeed)+1);
  float impact=vertical;float gravity=shortJump?settings.shortJumpGravity:settings.gravity;
  vertical=Mathf.Max(-settings.maximumFallSpeed,vertical-gravity*dt);
  Vector3 beforeMove=transform.position;var flags=MoveBody((velocity+Vector3.up*vertical)*dt);
  if(settings.enableSlopeSliding&&slideRemaining>0&&(flags&CollisionFlags.Sides)!=0){float actual=Vector3.ProjectOnPlane(transform.position-beforeMove,groundNormal).magnitude/dt;if(actual<settings.slideMinimumSpeed){velocity=Vector3.zero;EndSlopeSlide();}}
  if((flags&CollisionFlags.Above)!=0 && vertical>0) vertical=0;
  if((flags&CollisionFlags.Below)!=0 && vertical<=0) {
   if(!Grounded && impact< -2) ReportLanding(-impact);
   vertical=-2;Grounded=true;
  }
 }
 void EndSlopeSlide(){slideRemaining=slideBoost=0;slideExitRemaining=settings.slideExitBlendTime;SlideDownhill=SlideAcceleration=0;}
 public void LaunchExternal(Vector3 horizontal,float up,float momentumSeconds,bool emitJump){ClearRequests();velocity=Vector3.ProjectOnPlane(horizontal,Vector3.up);vertical=up;externalMomentum=momentumSeconds;shortJump=false;jumpCutApplied=jumpConsumed=true;Grounded=false;slideRemaining=slideBoost=0;jumpStarted=simulationTime;jumpOriginY=transform.position.y;SetHeight(settings.standingHeight);SetState(up>0?ParkourMotionState.Jumping:ParkourMotionState.Falling);if(emitJump)Jumped?.Invoke();}
 public void BeginExternalState(ParkourMotionState state){ClearRequests();jumpConsumed=true;shortJump=false;jumpCutApplied=true;slideRemaining=0;Grounded=false;SetHeight(settings.standingHeight);SetState(state);}
 public void ReleaseExternalState(){ClearRequests();SetState(ParkourMotionState.Falling);}
 public void MoveExternal(Vector3 planar,float up,float dt){velocity=planar;vertical=up;int slices=Mathf.Max(1,Mathf.CeilToInt(dt*120));for(int i=0;i<slices;i++){var flags=MoveBody((planar+Vector3.up*up)*(dt/slices));if((flags&CollisionFlags.Below)!=0&&up<=0){if(!Grounded)ReportLanding(-up);Grounded=true;vertical=-2;}}}
 public void BeginHang() {velocity=Vector3.zero;vertical=0;slideRemaining=0;jumpConsumed=true;ClearRequests();SetHeight(settings.standingHeight);SetState(ParkourMotionState.LedgeHanging);}
 void ReleaseJump(){
  jumpCutApplied=true;double elapsed=simulationTime-jumpStarted;
  if(elapsed<=settings.shortTapMaximumHold){
   float remaining=Mathf.Max(.04f,settings.shortJumpFlightSeconds-(float)elapsed);
   float height=Mathf.Max(0,transform.position.y-jumpOriginY);
   float requested=(.5f*settings.shortJumpGravity*remaining*remaining-height)/remaining;
   // One input-driven upward cut, then constant short gravity through landing.
   // Never add lift, force downward velocity, or adjust physics at a musical boundary.
   if(requested>=0){vertical=Mathf.Min(vertical,requested);shortJump=true;return;}
  }
  vertical*=settings.jumpReleaseMultiplier;
 }
 void ReportLanding(float speed){LastFlightSeconds=System.Math.Max(0,simulationTime-jumpStarted);LastLandingVerticalSpeed=speed;Landed?.Invoke(speed);}
 void RefreshGround() {bool contact=GroundProbe();if(contact && !Grounded && vertical< -2) ReportLanding(-vertical);Grounded=contact;}
 public void DropLedge() {shortJump=false;vertical=-1;SetState(ParkourMotionState.Falling);}
 public bool MoveClimb(Vector3 desired) {
  Vector3 delta=desired-transform.position;int slices=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.08f));
  for(int i=0;i<slices;i++) MoveBody(delta/slices);
  return Vector3.Distance(transform.position,desired)<.09f;
 }
 public void CompleteClimb() {vertical=-2;Grounded=true;SetState(ParkourMotionState.Grounded);}
}
}
