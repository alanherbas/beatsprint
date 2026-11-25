using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourMotionState { Grounded,Running,Jumping,Falling,Crouching,Sliding,LedgeHanging,Climbing,Dead,Respawning }
[RequireComponent(typeof(CharacterController))]
public sealed class ParkourMotor : MonoBehaviour {
 public ParkourSettings settings;public ParkourInput input;public ParkourSession session;public ParkourOrbitCamera view;public ParkourLedgeTraversal ledges;
 CharacterController body;
 Vector3 velocity,groundNormal=Vector3.up,lastPosition,slideDirection;
 float vertical,slideRemaining;double simulationTime,lastGround=-100,jumpUntil=-100;
 bool jumpConsumed;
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
 void Awake() {body=GetComponent<CharacterController>();lastPosition=transform.position;}
 void Start() {if(!settings||!input||!session||!view||!ledges){Debug.LogError("ParkourMotor missing configuration/references.",this);enabled=false;return;}body.radius=settings.radius;body.slopeLimit=settings.slopeLimit;body.stepOffset=settings.stepOffset;}
 public void SetState(ParkourMotionState state) {if(State==state) return;State=state;StateChanged?.Invoke(state);}
 public void ClearRequests() {jumpUntil=-100;lastGround=-100;}
 public void Lock(ParkourMotionState state) {ClearRequests();velocity=Vector3.zero;vertical=0;Velocity=Vector3.zero;slideRemaining=0;if(ledges) ledges.Cancel();SetState(state);}
 public void ResetTo(Vector3 feet,Quaternion rotation) {
  if(!body) body=GetComponent<CharacterController>();body.enabled=false;body.height=settings.standingHeight;body.center=Vector3.up*(body.height/2);transform.SetPositionAndRotation(feet,rotation);body.enabled=true;
  ClearRequests();velocity=Vector3.zero;vertical=0;Velocity=Vector3.zero;simulationTime=0;slideRemaining=0;jumpConsumed=false;Grounded=false;lastPosition=feet;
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
  bool hit=Physics.SphereCast(transform.position+Vector3.up*(settings.radius+.1f),settings.radius*.9f,Vector3.down,out var ground,.22f,settings.environmentMask,QueryTriggerInteraction.Ignore);
  if(hit && ground.normal.y>=Mathf.Cos(settings.slopeLimit*Mathf.Deg2Rad)) {groundNormal=ground.normal;return true;}
  groundNormal=Vector3.up;return body.isGrounded;
 }
 void Update() {
  if(!settings||!input||!session) return;
  if(!session.ControlsAllowed) {ClearRequests();Velocity=Vector3.zero;lastPosition=transform.position;return;}
  float dt=Mathf.Min(Time.deltaTime,.1f);if(dt<=0) return;
  Vector3 start=transform.position;
  Vector3 forward=view?view.HorizontalForward:Vector3.forward,right=Vector3.Cross(Vector3.up,forward);
  WishDirection=Vector3.ClampMagnitude(forward*input.Move.y+right*input.Move.x,1);
  if(State==ParkourMotionState.LedgeHanging || State==ParkourMotionState.Climbing) {ledges.Tick(dt);Velocity=(transform.position-start)/dt;lastPosition=transform.position;return;}
  if(input.JumpPressed) jumpUntil=simulationTime+settings.jumpBuffer;
  if(input.JumpReleased && vertical>0) vertical*=settings.jumpReleaseMultiplier;
  RefreshGround();
  if(input.CrouchPressed && Grounded && Speed>=settings.minimumSlideSpeed && slideRemaining<=0) {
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
  if(Grounded) {lastGround=simulationTime;jumpConsumed=false;if(vertical<0) vertical=-2;}
  if(jumpUntil>=simulationTime && !jumpConsumed && simulationTime-lastGround<=settings.coyoteTime && CanOccupy(transform.position,settings.standingHeight)) {
   SetHeight(settings.standingHeight);vertical=Mathf.Sqrt(2*settings.gravity*settings.jumpHeight);if(!input.JumpHeld) vertical*=settings.jumpReleaseMultiplier;
   jumpConsumed=true;jumpUntil=-100;Grounded=false;lastGround=-100;slideRemaining=0;Jumped?.Invoke();
  }
  if(slideRemaining>0) {slideRemaining-=dt;velocity=Vector3.MoveTowards(velocity,slideDirection*settings.crouchSpeed,settings.slideDrag*dt);}
  else {
   float speed=crouch?settings.crouchSpeed:input.Sprint?settings.sprintSpeed:settings.runSpeed;
   Vector3 desired=Grounded?Vector3.ProjectOnPlane(WishDirection,groundNormal).normalized*WishDirection.magnitude*speed:WishDirection*speed;
   float acceleration=WishDirection.sqrMagnitude>.001f?settings.acceleration:settings.deceleration;
   velocity=Vector3.MoveTowards(velocity,desired,acceleration*(Grounded?1:settings.airControl)*dt);
  }
  velocity=Vector3.ClampMagnitude(velocity,Mathf.Max(settings.slideSpeed,settings.sprintSpeed)+1);
  float impact=vertical;vertical=Mathf.Max(-settings.maximumFallSpeed,vertical-settings.gravity*dt);
  var flags=body.Move((velocity+Vector3.up*vertical)*dt);
  if((flags&CollisionFlags.Above)!=0 && vertical>0) vertical=0;
  if((flags&CollisionFlags.Below)!=0 && vertical<=0) {
   if(!Grounded && impact< -2) Landed?.Invoke(-impact);
   vertical=-2;Grounded=true;
  }
 }
 public void BeginHang() {velocity=Vector3.zero;vertical=0;slideRemaining=0;jumpConsumed=true;ClearRequests();SetHeight(settings.standingHeight);SetState(ParkourMotionState.LedgeHanging);}
 void RefreshGround() {bool contact=GroundProbe();if(contact && !Grounded && vertical< -2) Landed?.Invoke(-vertical);Grounded=contact;}
 public void DropLedge() {vertical=-1;SetState(ParkourMotionState.Falling);}
 public bool MoveClimb(Vector3 desired) {
  Vector3 delta=desired-transform.position;int slices=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.08f));
  for(int i=0;i<slices;i++) body.Move(delta/slices);
  return Vector3.Distance(transform.position,desired)<.09f;
 }
 public void CompleteClimb() {vertical=-2;Grounded=true;SetState(ParkourMotionState.Grounded);}
}
}
