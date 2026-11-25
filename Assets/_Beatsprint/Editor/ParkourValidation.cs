using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class ParkourValidation {
 const string Flag="Beatsprint.ParkourValidation";
 static ParkourSession session;static ParkourMotor motor;static ParkourOrbitCamera camera;static ParkourSettings original,settings;
 static Keyboard keyboard;static Mouse mouse;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static GameObject fixture;static ParkourClimbable ledgeMarker;
 static int stage,jumps,baselineJumps,baselineDeaths,baselineAttempts,errors;static float since,peak,heldPeak,forwardDistance;static Vector3 start;static bool fired,seenGround,underRoof,hanging,climbing,climbed;
 static double deadline,lastMusic,pauseTime,barrierBefore;static string result;
 static readonly List<double> frames=new List<double>();static double lastFrame;
 static readonly StringBuilder report=new StringBuilder();
 static ParkourValidation() {EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline) Finish("FAIL timeout stage "+stage);}};}
 static void Require(bool value,string message) {if(!value) throw new Exception(message);}
 public static void Audit() {
  Directory.CreateDirectory("TestResults/Parkour");EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);
  Require(ParkourPrototypeBuilder.All<RunnerMotor>().Length==0 && ParkourPrototypeBuilder.All<PrototypeRun>().Length==0 && ParkourPrototypeBuilder.All<FollowCamera>().Length==0,"Runner components leaked into parkour scene.");
  Require(ParkourPrototypeBuilder.All<ParkourSession>().Length==1 && ParkourPrototypeBuilder.All<ParkourMotor>().Length==1 && ParkourPrototypeBuilder.All<BeatClock>().Length==1,"Duplicate/missing controllers.");
  var route=ParkourPrototypeBuilder.All<ParkourRoute>().Single();route.Rebuild();Require(route.Length>100,"Test route too short.");
  var straight=route.Project(new Vector3(5,0,8),0,10,20);Require(Mathf.Abs(straight.distance-10)<.01f,"Lateral movement falsely increased straight-route progress.");
  var backwards=route.Project(new Vector3(0,0,5),0,10,10);Require(backwards.distance<10,"Player cannot backtrack along route.");
  Require(ParkourPrototypeBuilder.All<ParkourCheckpoint>().Length==2 && ParkourPrototypeBuilder.All<ParkourClimbable>().Length==1,"Checkpoint/ledge authoring missing.");
  foreach(var old in File.ReadAllLines("Backups/Phase05_20261119/SHA256.txt")) {
   int split=old.LastIndexOf(' ');string path=old.Substring(0,split),hash=old.Substring(split+1);using(var sha=System.Security.Cryptography.SHA256.Create()) Require(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","")==hash,"Old project file changed: "+path);
  }
  File.WriteAllText("TestResults/Parkour/EditMode.txt","PASS scene isolation, one session/motor/BeatClock, >100m 3D route, straight lateral projection, backtracking, checkpoints, explicit ledge; SHA256 of old scenes/RunnerMotor/camera/session/music/validator unchanged.\n");
 }
 public static void Batch() {ParkourPrototypeBuilder.Build();Audit();AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Log(string message,string stack,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   try {
    session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;camera=session.view;original=session.settings;settings=UnityEngine.Object.Instantiate(original);settings.enableChaseZone=false;session.settings=motor.settings=camera.settings=session.chase.settings=settings;session.captureMouse=false;
    keyboard=InputSystem.AddDevice<Keyboard>("Parkour verification");mouse=InputSystem.AddDevice<Mouse>("Parkour camera verification");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
    stage=0;jumps=errors=0;result=null;report.Clear();frames.Clear();lastFrame=0;deadline=EditorApplication.timeSinceStartup+160;motor.Jumped+=CountJump;Application.logMessageReceived+=Log;
    var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
    BuildFixtures();since=Time.time;start=motor.transform.position;
   } catch(Exception e) {Finish("FAIL initialization "+e);}
  } else if(state==PlayModeStateChange.ExitingPlayMode) {
   if(motor) motor.Jumped-=CountJump;Application.logMessageReceived-=Log;
   if(keyboard!=null) InputSystem.RemoveDevice(keyboard);if(mouse!=null) InputSystem.RemoveDevice(mouse);
   InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  } else if(state==PlayModeStateChange.EnteredEditMode) {SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null && result.StartsWith("PASS")?0:1);}
 }
 static void CountJump()=>jumps++;
 static GameObject Box(string name,Vector3 center,Vector3 size) {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(fixture.transform);go.transform.position=center;go.transform.localScale=size;return go;}
 static void BuildFixtures() {
  fixture=new GameObject("Runtime-only independent physics fixtures");Box("Fixture floor",new Vector3(0,-.5f,-80),new Vector3(40,1,40));
  Box("Low roof fixture",new Vector3(0,1.58f,-81),new Vector3(4,1,4));Box("Camera wall fixture",new Vector3(0,1.5f,-88),new Vector3(6,3,.5f));
  ledgeMarker=Box("Explicit ledge fixture",new Vector3(10,1.1f,-78),new Vector3(4,2.2f,4)).AddComponent<ParkourClimbable>();Physics.SyncTransforms();
 }
 static void Reset(Vector3 position,float yaw=0) {motor.ResetTo(position,Quaternion.Euler(0,yaw,0));camera.Snap(yaw);session.progress.ResetAt(0,position);Physics.SyncTransforms();start=position;baselineJumps=jumps;peak=position.y;fired=seenGround=underRoof=hanging=climbing=climbed=false;}
 static void Next(string passed) {report.AppendLine("PASS "+passed);stage++;since=Time.time;start=motor.transform.position;baselineJumps=jumps;peak=start.y;fired=false;}
 static void Input() {
  var keys=new List<Key>();float t=Time.time-since;Vector2 look=Vector2.zero;
  switch(stage) {
   case 1: keys.Add(Key.W);break;case 3:keys.Add(Key.S);break;case 4:keys.Add(Key.W);keys.Add(Key.D);break;case 5:keys.Add(Key.W);break;
   case 6:if(!fired){look=new Vector2(120,0);fired=true;}break;
   case 7:if(t>.15f&&t<1.05f) keys.Add(Key.Space);break;
   case 8:if(t>.15f&&t<.19f) keys.Add(Key.Space);break;
   case 9:if(t>.15f&&t<.3f || t>.4f&&t<.45f) keys.Add(Key.Space);break;
   case 10:if(t>.2f) keys.Add(Key.D);if(seenGround && !motor.Grounded && !fired){keys.Add(Key.Space);fired=true;}break;
   case 11:if(motor.transform.position.y<.26f && !motor.Grounded && !fired){keys.Add(Key.Space);fired=true;}break;
   case 12:keys.Add(Key.W);keys.Add(Key.LeftShift);if(t>.33f&&t<.75f) keys.Add(Key.LeftCtrl);break;
   case 14:if(!climbed) keys.Add(Key.W);if(t>.2f&&t<.6f)keys.Add(Key.Space);break;
   case 15:keys.Add(Key.W);if(t>.2f&&t<.6f)keys.Add(Key.Space);break;
   case 19:keys.Add(Key.W);break;
   case 20:if(!fired){keys.Add(Key.R);fired=true;}break;
  }
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.QueueStateEvent(mouse,new MouseState {delta=look});InputSystem.Update();
 }
 static void Tick() {
  try {
   if(lastFrame>0) frames.Add((EditorApplication.timeSinceStartup-lastFrame)*1000);lastFrame=EditorApplication.timeSinceStartup;
   float t=Time.time-since;peak=Mathf.Max(peak,motor.transform.position.y);
   hanging|=motor.State==ParkourMotionState.LedgeHanging;climbing|=motor.State==ParkourMotionState.Climbing;if(climbing && motor.Grounded && motor.transform.position.y>2) climbed=true;
   switch(stage) {
    case 0:if(!session.ControlsAllowed){Require(Vector3.Distance(motor.transform.position,start)<.01,"Movement during countdown");return;}Next("3s scheduled countdown; controls blocked");Reset(new Vector3(5,.05f,-85));break;
    case 1:if(t<.7f)return;forwardDistance=(motor.transform.position-start).magnitude;Require(forwardDistance>3 && motor.Speed>5,"W acceleration, displacement="+forwardDistance+" speed="+motor.Speed);lastMusic=session.clock.MusicTime;Next("W forward and acceleration");break;
    case 2:if(t<.5f)return;Require(motor.Speed<.15f,"Stop/deceleration");Require(session.clock.MusicTime>lastMusic+.4,"Music stopped with player");Next("Stop without auto-run; music keeps advancing");break;
    case 3:if(t<.7f)return;Require(motor.transform.position.z<start.z-3,"S backward");Next("S backward");Reset(new Vector3(5,.05f,-85));break;
    case 4:if(t<.7f)return;float diagonal=(motor.transform.position-start).magnitude;Require(diagonal<forwardDistance*1.12f && diagonal>forwardDistance*.85f,"Diagonal speed not normalized");Next("Normalized free diagonal movement, no lanes");Reset(new Vector3(5,.05f,-85),90);break;
    case 5:if(t<.7f)return;Require(motor.transform.position.x>start.x+3 && Mathf.Abs(motor.transform.position.z-start.z)<.3,"Camera-relative WASD");Next("Camera-relative 90-degree movement");break;
    case 6:if(t<.35f)return;Require(Mathf.Abs(Mathf.DeltaAngle(camera.Yaw,90))>8,"Mouse look input");camera.SetAngles(180,20,true);Require(Vector3.Dot(camera.HorizontalForward,Vector3.back)>.99,"Look behind");Next("Actual mouse delta and 180-degree look behind");Reset(new Vector3(5,.05f,-85));break;
    case 7:if(t<1.15f)return;heldPeak=peak-start.y;Require(jumps==baselineJumps+1 && heldPeak>1.5f,"Held jump height/immediate launch");Next("Free held jump: one impulse, protected normal height");Reset(new Vector3(5,.05f,-85));break;
    case 8:if(t<1.1f)return;Require(jumps==baselineJumps+1 && peak-start.y<heldPeak*.85f && peak-start.y>.3f,"Variable tap height");Next("Variable-height short tap");Reset(new Vector3(5,.05f,-85));break;
    case 9:if(t<1.15f)return;Require(jumps==baselineJumps+1,"Air double jump");Next("Second airborne press supplies no double jump");Reset(new Vector3(19.3f,.05f,-85));break;
    case 10:seenGround|=motor.Grounded;if(fired && jumps>baselineJumps){Next("Coyote jump after actually leaving floor");Reset(new Vector3(5,.42f,-85));break;}Require(t<1,"Coyote time expired/no jump");break;
    case 11:if(jumps>baselineJumps){Require(fired,"Buffer was not an aerial tap");Next("Aerial input buffer launches on landing");Reset(new Vector3(0,.05f,-87.4f));break;}Require(t<1.2,"Buffered jump missing");break;
    case 12:if(t>.8f && motor.transform.position.z< -79.3f && motor.transform.position.z> -82.8f) {Require(motor.CurrentHeight<1.08f,"Stood inside roof");underRoof=true;}if(t<3)return;Require(underRoof && motor.transform.position.z> -78.3f && motor.CurrentHeight>1.7f,"Slide/forced crouch/stand recovery");Next("Slide under actual roof; cannot stand inside; capsule recovers");Reset(new Vector3(0,.05f,-85));break;
    case 13:if(t<.25)return;Require(camera.ActualDistance<3 && !Physics.CheckSphere(camera.transform.position,.15f,settings.environmentMask,QueryTriggerInteraction.Ignore),"Camera wall collision");Next("Camera sphere obstruction excludes walls");Reset(new Vector3(10,.05f,-82));break;
    case 14:if(!climbed){Require(t<3.5,"Ledge grab/climb failed: "+motor.State+" "+motor.transform.position);return;}Require(hanging && climbing && motor.transform.position.z> -79.5f,"Ledge state sequence");Next("Real marked ledge grab, swept climb and top landing");Reset(new Vector3(10,.05f,-82));ledgeMarker.allowClimb=false;break;
    case 15:if(t<1.4)return;Require(!hanging&&!climbing && motor.transform.position.z< -80.25f,"Unmarked wall climbed or crossed");ledgeMarker.allowClimb=true;Next("Invalid/unmarked ledge refused; solid wall blocks movement");fixture.SetActive(false);var checkpoint=ParkourPrototypeBuilder.All<ParkourCheckpoint>().First(c=>c.index==1);Reset(checkpoint.safeSpawn.position,90);session.progress.ResetAt(checkpoint.routeDistance,motor.transform.position);Require(session.Activate(checkpoint),"Checkpoint capture");var saved=session.Checkpoint;Require(!session.Activate(checkpoint) && session.Checkpoint.leadDistance==saved.leadDistance,"Checkpoint farming");baselineDeaths=session.Deaths;baselineAttempts=session.Attempts;motor.ResetTo(new Vector3(41,-11,26),Quaternion.identity);break;
    case 16:if(session.Deaths==baselineDeaths){Require(t<1,"Void did not kill");return;}Require(session.Deaths==baselineDeaths+1,"Duplicate void death");if(session.State==ParkourRunState.Dying)session.Die("duplicate should be ignored");if(!session.ControlsAllowed)return;Require(session.Attempts==baselineAttempts+1 && session.Checkpoint.index==1 && Vector3.Distance(motor.transform.position,session.Checkpoint.position)<.25,"Checkpoint respawn");lastMusic=session.clock.MusicTime;barrierBefore=session.chase.Distance;session.SetPaused(true);pauseTime=EditorApplication.timeSinceStartup;Next("Void death once; checkpoint spawn/music/capsule/countdown restore");break;
    case 17:if(session.Paused){Require(Math.Abs(session.clock.MusicTime-lastMusic)<.0001 && Math.Abs(session.chase.Distance-barrierBefore)<.0001,"Paused clock/chase advanced");if(EditorApplication.timeSinceStartup-pauseTime>.3)session.SetPaused(false);return;}if(!session.ControlsAllowed)return;settings.enableChaseZone=true;settings.baseChaseSpeed=4;session.chase.ResetTo(session.progress.Distance+.1f);Require(!session.chase.PhysicallyReached(motor.transform.position+Vector3.up*20,session.progress.Distance,.32f),"Chase killed vertically adjacent platform");session.chase.ResetTo(session.progress.Distance-2);baselineDeaths=session.Deaths;Next("Pause/resume and physical-height rejection in chase");break;
    case 18: // For chase this stage deliberately stays still until caught.
     if(session.Deaths==baselineDeaths){Require(t<2.5,"Chase failed to catch stationary player");return;}if(!session.ControlsAllowed)return;settings.enableChaseZone=false;Next("Chase advances without player input and kills once");Reset(new Vector3(86.4f,4.25f,40));session.progress.ResetAt(session.progress.route.Length-3,motor.transform.position);break;
    case 19:if(session.State!=ParkourRunState.Finished){Require(t<2,"Arrival trigger did not win");return;}Next("Physical arrival victory independent of song duration");break;
    case 20:if(session.State==ParkourRunState.Countdown){Require(session.Checkpoint.index==0,"Results restart kept checkpoint");var shortSong=UnityEngine.Object.Instantiate(session.song);shortSong.SetClip(AudioClip.Create("Synthetic silent duration test",4800,1,24000,false));session.song=shortSong;var provider=UnityEngine.Object.FindAnyObjectByType<MusicFeatureProvider>();if(provider)provider.enabled=false;session.RestartLevel();Next("Results restart resets checkpoint and chase");}break;
    case 21:if(!session.ControlsAllowed || session.clock.MusicTime<.6)return;Require(!session.clock.GetComponent<AudioSource>().isPlaying && session.State==ParkourRunState.Active,"Song end stopped parkour or triggered victory");var cp=ParkourPrototypeBuilder.All<ParkourCheckpoint>().First(c=>c.index==1);Reset(cp.safeSpawn.position,90);session.progress.ResetAt(cp.routeDistance,motor.transform.position);Require(session.Activate(cp),"Post-song checkpoint capture");session.Die("Post-song retry test");session.RetryCheckpoint();Require(session.SilentTimelineFallback && !session.clock.Track && Math.Abs(session.clock.Bpm-134)<.001,"Post-song retry silent timeline fallback");Next("Audio ends naturally without ending level; post-clip checkpoint retry uses silent DSP timeline");break;
    case 22:if(!session.ControlsAllowed)return;Require(session.clock.MusicTime>=session.Checkpoint.songTime && !session.clock.Track && errors==0,"Silent fallback/resume errors");Finish("PASS parkour physics/input suite\n"+report+Performance());break;
   }
  } catch(Exception e) {Finish("FAIL stage "+stage+" "+e+"\n"+report);}
 }
 static string Performance() {frames.Sort();return $"Editor frames median={frames[frames.Count/2]:F2}ms p95={frames[(int)(frames.Count*.95)]:F2}ms; not a standalone 1080p benchmark.";}
 static void Finish(string message) {if(result!=null)return;result=message;Directory.CreateDirectory("TestResults/Parkour");File.WriteAllText("TestResults/Parkour/Play.txt",message);Debug.Log(message);EditorApplication.ExitPlaymode();}
}
}
