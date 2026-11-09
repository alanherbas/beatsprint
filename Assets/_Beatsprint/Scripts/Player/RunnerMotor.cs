using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint {
[RequireComponent(typeof(CharacterController))]
public sealed class RunnerMotor : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 [SerializeField] TrackRoute route;
 [SerializeField, Min(.01f)] float facingDamping=.08f;
 double routeDistance;
 float lateralOffset;
 Vector3 initialPosition;
 Quaternion initialRotation;
 bool spawnCaptured;
 public TrackRoute Route => route;
 public bool HasRoute => route;
 public double RouteDistance => routeDistance;
 public float RouteLength => route?route.Length:float.PositiveInfinity;
 public bool ReachedRouteEnd => route && routeDistance>=route.Length-.001;
 public int LaneIndex => lane;
 public float LateralOffset => lateralOffset;
 public bool MotionPaused => run && run.Paused;
 public TrackFrame PathFrame => EvaluatePath(routeDistance);
 public void SetRoute(TrackRoute value) { route=value; }
 public bool ValidateTrack() {
  if(!route) return true;
  if(route.TryRebuild(out string error)) return true;
  Debug.LogError(error,this); return false;
 }
 void CaptureSpawn() {
  if(spawnCaptured) return;
  initialPosition=transform.position;
  initialRotation=Quaternion.Euler(0,transform.eulerAngles.y,0);
  spawnCaptured=true;
 }
 TrackFrame EvaluatePath(double distance) {
  if(route) return route.Evaluate(distance);
  CaptureSpawn();
  return new TrackFrame { Center=initialPosition+initialRotation*Vector3.forward*(float)distance,
   Forward=initialRotation*Vector3.forward, Right=initialRotation*Vector3.right, Rotation=initialRotation };
 }
 [SerializeField] Transform visual;
 [SerializeField] GameObject feedback;
 [UnityEngine.Serialization.FormerlySerializedAs("sprintSpeed")]
 [SerializeField, Min(.1f)] float baseRunSpeed=10;
 [SerializeField, Range(0,.15f)] float bpmSpeedInfluence=.06f;
 public float RunningSpeed => baseRunSpeed*(1+bpmSpeedInfluence*Mathf.Clamp(((float)(run && run.MusicClock?run.MusicClock.Bpm:134)-134)/44,-1,1));
 [SerializeField, Min(1)] float laneWidth=3;
 [SerializeField, Range(.12f,.2f)] float laneChangeSeconds=.16f;
 [SerializeField, Min(.1f)] float jumpHeight=1.8f;
 [Tooltip("Protected apex above takeoff ground. Choose a later landing rather than shrink below this height.")]
 [SerializeField, Range(.1f,4)] float minimumJumpHeight=1.2f;
 [SerializeField] float gravity=-25;
 public enum LandingGrid { HalfBeat=2, QuarterBeat=4, EighthBeat=8 }
 [Header("Rhythm Jump")]
 [Tooltip("Queue taps to the selected musical grid; held jumps preserve a one-beat flight and their rhythmic phase.")]
 [SerializeField] bool strictBeatJumps=true;
 public enum RhythmGrid { WholeBeat=1, HalfBeat=2, QuarterBeat=4 }
 [SerializeField] RhythmGrid rhythmSubdivision=RhythmGrid.QuarterBeat;
 [Tooltip("Used only with Strict Beat Jumps disabled.")]
 [SerializeField] LandingGrid landingSubdivision = LandingGrid.EighthBeat;
 public int LandingSubdivisions => strictBeatJumps?(int)rhythmSubdivision:(int)landingSubdivision;
 [Header("Free takeoff tuning - inactive in Strict Beat mode")]
 [SerializeField, Range(.2f,.8f)] float normalJumpDuration=.44f;
 [SerializeField, Range(.2f,.8f)] float minimumNormalFlight=.36f, maximumNormalFlight=.5f;
 [SerializeField, Range(0,1)] float normalBpmInfluence=.35f;
 [Header("Shared jump controls")]
 [Tooltip("Physical minimum. Strict mode uses a later whole beat if necessary to protect height.")]
 [SerializeField, Range(.12f,.5f)] float minimumAirTime = .15f;
 [SerializeField] bool enableAutoJumpOnHold = true;
 [SerializeField] bool enableExtendedJumpOnHold = true;
 [SerializeField, Range(0,.25f)] float rhythmJumpBuffer = .125f;
 [Tooltip("Contact/input tolerance around the current beat; old beats are never replayed.")]
 [SerializeField, Range(.015f,.1f)] float beatFrameTolerance = .06f;
 [Header("Special section jumps")]
 [SerializeField, Range(.35f,1.5f)] float jumpDuration = .75f;
 [SerializeField, Range(.35f,1.5f)] float extendedJumpDuration = 1.2f;
 [SerializeField, Range(1,4)] int beatsPerJump = 2;
 [SerializeField, Range(0,1)] float bpmSynchronization = 1;
 [SerializeField, Range(.35f,1.5f)] float minimumJumpDuration = .55f, maximumJumpDuration = 1.1f;
 [SerializeField, Range(0,.1f)] float landingLeadSeconds = .04f;
 [Header("Shared physical limits")]
 [SerializeField, Range(20,120)] float maximumJumpGravity = 120;
 [SerializeField, Min(1)] float maximumFallSpeed = 30;
 readonly RhythmJumpGate jumpGate = new RhythmJumpGate();
 readonly JumpFlight flight = new JumpFlight();
 double lastMusicTime = double.NaN;
 bool extendedJumpSection, flightUsesExtension;
 // Level sections opt in explicitly. Holding Space alone never slows normal beat hops.
 public void SetExtendedJumpSection(bool active) { extendedJumpSection=active; }
 public bool ExtendedJumpSection => extendedJumpSection;
 public bool IsJumping => flight.Active;
 public float VerticalSpeed => verticalSpeed;
 public long LastJumpBeat => jumpGate.LastJumpBeat;
 public long LastJumpSubdivision => jumpGate.LastJumpSubdivision;
 public double LandingMusicTime => jumpGate.PlannedLanding;
 public event System.Action<long> JumpStarted;
 CharacterController controller;
 int lane;
 float laneTime=1, laneStart, verticalSpeed, feedbackTime;
 public void Configure(PrototypeRun owner,Transform model,GameObject flash) { run=owner; visual=model; feedback=flash; }
 void Awake() { controller=GetComponent<CharacterController>(); CaptureSpawn(); }
 void OnValidate() {
  gravity=-Mathf.Max(1,Mathf.Abs(gravity)); baseRunSpeed=Mathf.Max(.1f,baseRunSpeed);
  bpmSpeedInfluence=Mathf.Clamp(bpmSpeedInfluence,0,.15f);
  maximumNormalFlight=Mathf.Max(minimumNormalFlight,maximumNormalFlight);
  normalJumpDuration=Mathf.Clamp(normalJumpDuration,minimumNormalFlight,maximumNormalFlight);
  minimumJumpHeight=Mathf.Clamp(minimumJumpHeight,.1f,4);
  jumpHeight=Mathf.Clamp(jumpHeight,minimumJumpHeight,4);
  minimumJumpDuration=Mathf.Clamp(minimumJumpDuration,.35f,1.5f);
  maximumJumpDuration=Mathf.Clamp(maximumJumpDuration,minimumJumpDuration,1.5f);
  jumpDuration=Mathf.Clamp(jumpDuration,minimumJumpDuration,maximumJumpDuration);
  extendedJumpDuration=Mathf.Clamp(extendedJumpDuration,jumpDuration,1.5f);
  maximumFallSpeed=Mathf.Clamp(maximumFallSpeed,1,60);
  maximumJumpGravity=Mathf.Clamp(maximumJumpGravity,20,120);
  minimumAirTime=Mathf.Clamp(minimumAirTime,.12f,.5f);
 }
 public void CancelJumpRequests() {
  jumpGate.Cancel(); lastMusicTime=double.NaN;
 }
 void OnDisable() { CancelJumpRequests(); }
 public void ResetRunner() {
  if(!controller) controller=GetComponent<CharacterController>();
  CaptureSpawn();
  routeDistance=0; lateralOffset=0;
  var start=EvaluatePath(0);
  controller.enabled=false;
  transform.SetPositionAndRotation(start.Center+(route?Vector3.up*.05f:Vector3.zero),start.Rotation);
  controller.enabled=true;
  jumpGate.Reset(); flight.Land(); lastMusicTime=double.NaN; extendedJumpSection=false; flightUsesExtension=false;
  lane=0; laneTime=1; laneStart=0; verticalSpeed=0; feedbackTime=0;
  if(visual) { visual.gameObject.SetActive(true); visual.localRotation=Quaternion.identity; }
  if(feedback) feedback.SetActive(false);
 }
 public void ShowDeath() {
  CancelJumpRequests();
  if(visual) visual.gameObject.SetActive(false);
  feedbackTime=.65f;
  if(feedback) { feedback.SetActive(true); feedback.transform.localScale=Vector3.one*1.8f; }
 }
 void Update() {
  if(!run || run.Paused) { CancelJumpRequests(); return; }
  if(feedbackTime>0) { feedbackTime-=Time.deltaTime; if(feedback) { feedback.transform.localScale+=Vector3.one*(Time.deltaTime*4); if(feedbackTime<=0) feedback.SetActive(false); } }
  if(!run.IsRunning) { CancelJumpRequests(); return; }
  var k=Keyboard.current; float dt=Time.deltaTime;
  if(k!=null && laneTime>=1) {
   int direction=(k.dKey.wasPressedThisFrame?1:0)-(k.aKey.wasPressedThisFrame?1:0);
   int next=Mathf.Clamp(lane+direction,-1,1);
   if(next!=lane) { laneStart=lateralOffset; lane=next; laneTime=0; }
  }
  laneTime=Mathf.Min(1,laneTime+dt/laneChangeSeconds);
  float nextLateral=Mathf.Lerp(laneStart,lane*(route?route.LaneSpacing:laneWidth),Mathf.SmoothStep(0,1,laneTime));
  double now=run.MusicClock.MusicTime;
  bool held=k!=null && k.spaceKey.isPressed;
  float verticalMove=AdvanceJump(now,dt,held);
  float speed=RunningSpeed;
  var collisions=MoveAlongPath(speed,dt,verticalMove,nextLateral);
  var pathFrame=EvaluatePath(routeDistance);
  transform.rotation=Quaternion.Slerp(transform.rotation,pathFrame.Rotation,1-Mathf.Exp(-dt/facingDamping));
  if((collisions & CollisionFlags.Above)!=0) { flight.HitCeiling(); verticalSpeed=Mathf.Min(0,verticalSpeed); }
  if((collisions & CollisionFlags.Below)!=0 && verticalSpeed<=0) { flight.Land(); verticalSpeed=-2; }
  // Contact is resolved BEFORE deciding whether this frame's beat can launch a jump.
  // A beat landing can therefore rebound in this very frame, without a grounded cooldown.
  if(run.IsRunning) TryStartJump(now,k,held);
  if(k!=null && k.sKey.wasPressedThisFrame && run.IsRunning) { feedbackTime=.12f; if(feedback) { feedback.SetActive(true); feedback.transform.localScale=Vector3.one*.8f; } }
  if(visual) visual.localRotation=Quaternion.Euler(Mathf.Sin(Time.time*speed*2)*3,0,0);
  if(transform.position.y<EvaluatePath(routeDistance).Center.y-4) run.Die();
 }
 CollisionFlags MoveAlongPath(float speed,float dt,float verticalMove,float nextLateral) {
  // Short chords keep the capsule on the curved surface even after a slow frame.
  int steps=Mathf.Clamp(Mathf.CeilToInt((speed*dt+Mathf.Abs(nextLateral-lateralOffset))/.25f),1,256);
  float startLateral=lateralOffset;
  CollisionFlags flags=CollisionFlags.None;
  for(int i=1;i<=steps;i++) {
   float targetLateral=Mathf.Lerp(startLateral,nextLateral,(float)i/steps);
   double oldDistance=routeDistance;
   double proposed=route?route.Advance(routeDistance,speed*dt/steps,(lateralOffset+targetLateral)*.5f):routeDistance+speed*dt/steps;
   var frame=EvaluatePath(proposed);
   var target=frame.At(targetLateral);
   var horizontal=target-transform.position; horizontal.y=0;
   var before=transform.position;
   var hit=controller.Move(horizontal+Vector3.up*(verticalMove/steps));
   flags|=hit;
   routeDistance=proposed; lateralOffset=targetLateral;
   // Do not accumulate progress against a non-lethal wall.
   if((hit & CollisionFlags.Sides)!=0 && horizontal.sqrMagnitude>.000001f) {
    var actual=transform.position-before; actual.y=0;
    float fraction=Mathf.Clamp01(Vector3.Dot(actual,horizontal)/horizontal.sqrMagnitude);
    routeDistance=oldDistance+(proposed-oldDistance)*fraction;
    var actualFrame=EvaluatePath(routeDistance);
    lateralOffset=Vector3.Dot(transform.position-actualFrame.Center,actualFrame.Right);
   }
   if(!run.IsRunning) break;
  }
  return flags;
 }
 float AdvanceJump(double now,float dt,bool held) {
  // Consume absolute musical elapsed time; dropping time on slow frames prolongs flight.
  double musicalDelta=double.IsNaN(lastMusicTime)?0:System.Math.Max(0,now-lastMusicTime);
  lastMusicTime=now;
  if(controller.isGrounded && verticalSpeed<=0) { flight.Land(); verticalSpeed=-2; }
  if(flight.Active) {
   float displacement=(float)flight.Step(musicalDelta,held && flightUsesExtension);
   flight.LimitFallSpeed(maximumFallSpeed);
   verticalSpeed=(float)flight.Velocity;
   return displacement;
  }
  verticalSpeed=Mathf.Max(-maximumFallSpeed,verticalSpeed+gravity*dt);
  return verticalSpeed*dt;
 }
 void TryStartJump(double now,Keyboard keyboard,bool held) {
  var clock=run.MusicClock;
  bool pressed=keyboard!=null && keyboard.spaceKey.wasPressedThisFrame;
  bool grounded=controller.isGrounded && !flight.Active;
  bool launch=strictBeatJumps
   ? jumpGate.TickStrict(now,clock.BeatDuration,clock.Offset,grounded,pressed,held,enableAutoJumpOnHold,rhythmJumpBuffer,beatFrameTolerance,(int)rhythmSubdivision)
   : jumpGate.Tick(now,clock.BeatDuration,clock.Offset,grounded,pressed,held,enableAutoJumpOnHold,rhythmJumpBuffer,beatFrameTolerance,(int)landingSubdivision);
  if(!launch) return;
  double duration, height=System.Math.Max(jumpHeight,minimumJumpHeight);
  flightUsesExtension=extendedJumpSection && enableExtendedJumpOnHold;
  if(strictBeatJumps) {
   double minimum=System.Math.Max(minimumAirTime,JumpFlight.MinimumFlightTime(minimumJumpHeight,maximumJumpGravity,maximumFallSpeed));
   // Special sections choose their longer beat-aligned flight at takeoff. No extra
   // impulse or midair gravity change can pull a strict landing off the beat grid.
   if(extendedJumpSection) minimum=System.Math.Max(minimum,held && enableExtendedJumpOnHold?extendedJumpDuration:jumpDuration);
   // A quarter-beat input changes launch phase, not flight length: 1.25 -> 2.25.
   double landing=clock.Offset+(jumpGate.LastJumpSubdivision+(int)rhythmSubdivision)*clock.BeatDuration/(int)rhythmSubdivision;
   while(landing-now+1e-9<minimum) landing+=clock.BeatDuration;
   duration=landing-now;
   height=System.Math.Max(minimumJumpHeight,JumpFlight.BeatHopHeight(height,duration,maximumJumpGravity,maximumFallSpeed));
   flightUsesExtension=false;
  } else if(!extendedJumpSection) {
   double requiredAirTime=System.Math.Max(System.Math.Max(minimumAirTime,minimumNormalFlight),
    JumpFlight.MinimumFlightTime(height,maximumJumpGravity,maximumFallSpeed));
   double preferred=normalJumpDuration+(System.Math.Max(minimumNormalFlight,System.Math.Min(maximumNormalFlight,clock.BeatDuration))-normalJumpDuration)*normalBpmInfluence;
   // Same bounded nearest-grid rule for taps and holds. Never add a whole beat merely
   // because the previous frame missed a deadline; preserve the desired apex instead.
   double landing=JumpFlight.StableLanding(now,clock.BeatDuration,clock.Offset,(int)landingSubdivision,
    preferred,requiredAirTime,maximumNormalFlight);
   duration=landing-now;
  } else {
   duration=JumpFlight.Duration(clock.BeatDuration,jumpDuration,beatsPerJump,
                               bpmSynchronization,minimumJumpDuration,maximumJumpDuration,landingLeadSeconds);
   duration=System.Math.Max(duration,System.Math.Sqrt(8*height/maximumJumpGravity));
  }
  double extended=flightUsesExtension?System.Math.Min(1.5,System.Math.Max(duration,extendedJumpDuration)):duration;
  jumpGate.PlanLanding(now+(flightUsesExtension && held?extended:duration));
  flight.Start(height,duration,extended);
  verticalSpeed=(float)flight.Velocity;
  JumpStarted?.Invoke(jumpGate.LastJumpBeat);
  // Do not integrate the new launch using the time that elapsed BEFORE its beat.
 }
 void OnControllerColliderHit(ControllerColliderHit hit) { if(run && hit.collider.GetComponent<Hazard>()) run.Die(); }
}}
