using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint {
[RequireComponent(typeof(CharacterController))]
public sealed class RunnerMotor : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 [SerializeField] Transform visual;
 [SerializeField] GameObject feedback;
 [SerializeField, Min(.1f)] float trotSpeed=6, sprintSpeed=10;
 [SerializeField, Min(1)] float laneWidth=3;
 [SerializeField, Range(.12f,.2f)] float laneChangeSeconds=.16f;
 [SerializeField, Min(.1f)] float jumpHeight=1.8f;
 [Tooltip("Protected apex above takeoff ground. Choose a later landing rather than shrink below this height.")]
 [SerializeField, Range(.1f,4)] float minimumJumpHeight=1.2f;
 [SerializeField] float gravity=-25;
 public enum LandingGrid { HalfBeat=2, QuarterBeat=4, EighthBeat=8 }
 [Header("Rhythm Jump")]
 [SerializeField] LandingGrid landingSubdivision = LandingGrid.QuarterBeat;
 [Tooltip("Additional minimum flight time. The protected height can require a longer flight; takeoff is immediate.")]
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
 void Awake() { controller=GetComponent<CharacterController>(); }
 void OnValidate() {
  gravity=-Mathf.Max(1,Mathf.Abs(gravity)); sprintSpeed=Mathf.Max(trotSpeed,sprintSpeed);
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
  controller.enabled=false; transform.position=new Vector3(0,.05f,0); controller.enabled=true;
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
   if(next!=lane) { laneStart=transform.position.x; lane=next; laneTime=0; }
  }
  laneTime=Mathf.Min(1,laneTime+dt/laneChangeSeconds);
  float x=Mathf.Lerp(laneStart,lane*laneWidth,Mathf.SmoothStep(0,1,laneTime));
  double now=run.MusicClock.MusicTime;
  bool held=k!=null && k.spaceKey.isPressed;
  float verticalMove=AdvanceJump(now,dt,held);
  float speed=k!=null && k.wKey.isPressed?sprintSpeed:trotSpeed;
  var collisions=controller.Move(new Vector3(x-transform.position.x,verticalMove,speed*dt));
  if((collisions & CollisionFlags.Above)!=0) { flight.HitCeiling(); verticalSpeed=Mathf.Min(0,verticalSpeed); }
  if((collisions & CollisionFlags.Below)!=0 && verticalSpeed<=0) { flight.Land(); verticalSpeed=-2; }
  // Contact is resolved BEFORE deciding whether this frame's beat can launch a jump.
  // A beat landing can therefore rebound in this very frame, without a grounded cooldown.
  if(run.IsRunning) TryStartJump(now,k,held);
  if(k!=null && k.sKey.wasPressedThisFrame && run.IsRunning) { feedbackTime=.12f; if(feedback) { feedback.SetActive(true); feedback.transform.localScale=Vector3.one*.8f; } }
  if(visual) visual.localRotation=Quaternion.Euler(Mathf.Sin(Time.time*speed*2)*3,0,0);
  if(transform.position.y<-4) run.Die();
 }
 float AdvanceJump(double now,float dt,bool held) {
  double musicalDelta=double.IsNaN(lastMusicTime)?0:System.Math.Max(0,System.Math.Min(.1,now-lastMusicTime));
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
  if(!jumpGate.Tick(now,clock.BeatDuration,clock.Offset,grounded,pressed,held,
                    enableAutoJumpOnHold,rhythmJumpBuffer,beatFrameTolerance,(int)landingSubdivision)) return;
  double duration, height=System.Math.Max(jumpHeight,minimumJumpHeight);
  flightUsesExtension=extendedJumpSection && enableExtendedJumpOnHold;
  if(!extendedJumpSection) {
   // Guarantee a useful apex BEFORE choosing a musical landing.
   double requiredAirTime=System.Math.Max(minimumAirTime,
    JumpFlight.MinimumFlightTime(minimumJumpHeight,maximumJumpGravity,maximumFallSpeed));
   // Fresh input is immediate; only the landing is quantized.
   // Auto repeats keep one-beat spacing from the first aligned landing.
   double landing=jumpGate.IsAutoRepeat
    ? JumpFlight.RepeatLanding(now,clock.BeatDuration,jumpGate.PlannedLanding,requiredAirTime)
    : JumpFlight.QuantizedLanding(now,clock.BeatDuration,clock.Offset,(int)landingSubdivision,requiredAirTime);
   duration=System.Math.Min(System.Math.Max(1.5,requiredAirTime),System.Math.Max(requiredAirTime,landing-now));
   height=System.Math.Max(minimumJumpHeight,JumpFlight.BeatHopHeight(height,duration,maximumJumpGravity,maximumFallSpeed));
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
