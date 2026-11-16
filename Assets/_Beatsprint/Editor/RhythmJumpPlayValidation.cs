using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class RhythmJumpPlayValidation {
 const string Flag="Beatsprint.JumpValidation";
 static PrototypeRun run;
 static GameObject lowHurdle;
 static RunnerMotor motor;
 static BeatClock clock;
 static Keyboard keyboard;
 static int stage, tempo, jumps, countAtRelease, frame;
 static long lastBeat=-1;
 static double start, deadline, frozen, lastLanding, takeoffY, peakHeight;
 static bool held;
 static bool speedArmed;
 static double flightSum,flightMin=100,flightMax,landingError;
 static int landings,oldRate,oldVsync,quantizedStarts,normalStarts;static float oldFixed;
 static void OnLand(JumpTimingPlan plan,double actual) {
  if(stage==8) return;
  if(actual>.7 || actual<.18) {Finish("FAIL observed abnormal normal flight "+actual);return;}
  flightSum+=actual;flightMin=Math.Min(flightMin,actual);flightMax=Math.Max(flightMax,actual);landings++;
  if(plan.quantized) landingError=Math.Max(landingError,Math.Abs(actual-plan.Duration));
 }
 static float previousZ;
 static int withW,withoutW;
 static double lastTakeoffTime,maxHoldInterval;
 static InputSettings.UpdateMode oldUpdate;
 static InputSettings.EditorInputBehaviorInPlayMode oldEditorInput;
 static InputSettings.BackgroundBehavior previousBackground;
 static readonly float[] Tempos={90,134,180};
 static RhythmJumpPlayValidation() { EditorApplication.update+=Watch; EditorApplication.playModeStateChanged+=ModeChanged; }
 static void Watch() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || stage==99) return;
  EditorApplication.QueuePlayerLoopUpdate();
  if(run && EditorApplication.timeSinceStartup>deadline) Finish("FAIL: isolated test timeout at stage "+stage);
 }
 public static void Batch() {
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  SessionState.SetBool(Flag+"batch",true);Begin();
 }
 [MenuItem("Tools/Beatsprint/Validate Rhythm Jumps in Play Mode")]
 public static void Begin() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play mode before this isolated test.");
  SessionState.SetBool(Flag,true);
  EditorApplication.EnterPlaymode();
 }
 static void ModeChanged(PlayModeStateChange mode) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(mode==PlayModeStateChange.EnteredPlayMode) {
   try {
    // Only runtime objects are altered; Unity restores the user's scene on exit.
    for(int i=0;i<SceneManager.sceneCount;i++)
     foreach(var root in SceneManager.GetSceneAt(i).GetRootGameObjects()) root.SetActive(false);
    var rootObject=new GameObject("Rhythm Jump Validation - runtime only");
    var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);
    floor.transform.SetParent(rootObject.transform);
    floor.transform.position=new Vector3(0,-.25f,500); floor.transform.localScale=new Vector3(20,.5f,1200);
    var player=new GameObject("Test Runner"); player.transform.SetParent(rootObject.transform);
    var cc=player.AddComponent<CharacterController>(); cc.height=1.65f; cc.radius=.32f; cc.center=new Vector3(0,.85f,0);
    motor=player.AddComponent<RunnerMotor>();
    clock=new GameObject("Test Clock").AddComponent<BeatClock>(); clock.transform.SetParent(rootObject.transform);
    run=new GameObject("Test Run").AddComponent<PrototypeRun>(); run.transform.SetParent(rootObject.transform);
    var camera=new GameObject("Test Follow").AddComponent<FollowCamera>(); camera.transform.SetParent(rootObject.transform);
    camera.Configure(player.transform);
    motor.Configure(run,null,null); clock.Configure(null,Tempos[0],0);
    run.Configure(motor,clock,camera,new NovaPickup[0],10000);
    lowHurdle=GameObject.CreatePrimitive(PrimitiveType.Cube);lowHurdle.name="Actual low-hurdle traversal fixture";
    lowHurdle.transform.SetParent(rootObject.transform);lowHurdle.transform.localScale=new Vector3(1.65f,.65f,.8f);
    lowHurdle.AddComponent<Hazard>();lowHurdle.SetActive(false);
    motor.JumpStarted+=OnJump;motor.JumpLanded+=OnLand;
    oldRate=Application.targetFrameRate;oldVsync=QualitySettings.vSyncCount;oldFixed=Time.fixedDeltaTime;
    QualitySettings.vSyncCount=0;Application.targetFrameRate=30;Time.fixedDeltaTime=.01f;
    keyboard=InputSystem.AddDevice<Keyboard>("RhythmJumpTestKeyboard");
    previousBackground=InputSystem.settings.backgroundBehavior;
    oldUpdate=InputSystem.settings.updateMode;oldEditorInput=InputSystem.settings.editorInputBehaviorInPlayMode;
    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
    InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    Application.runInBackground=true;
    var driver=player.AddComponent<Beatsprint.Tests.TrackTurnPlayDriver>();driver.Tick=Tick;
    driver.BeforeUpdate=()=>{
     bool w=((int)clock.MusicTime)%2==0;
     InputSystem.QueueStateEvent(keyboard,held?(w?new KeyboardState(Key.Space,Key.W):new KeyboardState(Key.Space)):(w?new KeyboardState(Key.W):new KeyboardState()));
     InputSystem.Update();
    };
    speedArmed=false;withW=withoutW=0;
    stage=tempo=jumps=0; lastBeat=-1; held=false; deadline=EditorApplication.timeSinceStartup+25;
    File.WriteAllText("Temp/RhythmJumpPlay.progress","Started isolated CharacterController/InputSystem test.");
   } catch(Exception e) { Finish("FAIL: "+e); }
  } else if(mode==PlayModeStateChange.ExitingPlayMode) {
   if(motor) {motor.JumpStarted-=OnJump;motor.JumpLanded-=OnLand;}
   Application.targetFrameRate=oldRate;QualitySettings.vSyncCount=oldVsync;Time.fixedDeltaTime=oldFixed;
   if(keyboard!=null) { InputSystem.RemoveDevice(keyboard); keyboard=null; InputSystem.settings.backgroundBehavior=previousBackground;InputSystem.settings.updateMode=oldUpdate;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditorInput; }
  } else if(mode==PlayModeStateChange.EnteredEditMode) {
   SessionState.SetBool(Flag,false);
   if(SessionState.GetBool(Flag+"batch",false)) {
    SessionState.SetBool(Flag+"batch",false);string result=File.ReadAllText("Temp/RhythmJumpPlay.result");
    File.WriteAllText("TestResults/FlowJumpPlay.txt",result);EditorApplication.Exit(result.StartsWith("FAIL")?1:0);
   }
  }
 }
 static void Check(bool value,string message) { if(!value) throw new Exception(message); }
 static void OnJump(long beat) {
  try {
   Check(motor.GetComponent<CharacterController>().isGrounded,"Midair jump impulse");
   if(stage==1 && jumps>0) Check(peakHeight>=1.17,"Observed jump apex below protected height (3cm sampling allowance)");
   takeoffY=motor.transform.position.y; peakHeight=0;
   if(stage==1 && jumps>0) {
    double interval=clock.MusicTime-lastTakeoffTime;
    Check(interval<=clock.BeatDuration*1.75+.08,"Auto hold waited longer than one available subdivision");
    if(jumps>1) {
     Check(motor.LastJumpSubdivision-lastBeat==motor.AutoJumpSubdivisions,"Held cadence skipped a full beat");
     Check(interval<=clock.BeatDuration+Time.deltaTime+.03,"Held interval exceeded one beat");
    }
    Check(motor.LastJumpSubdivision%motor.AutoJumpSubdivisions==0,"Held jump was not on a whole beat");
    maxHoldInterval=Math.Max(maxHoldInterval,interval);
   }
   lastTakeoffTime=clock.MusicTime;
   double launchGrid=clock.Offset+motor.LastJumpSubdivision*clock.BeatDuration/motor.AutoJumpSubdivisions;
   Check(clock.MusicTime-launchGrid>=-.00001 && clock.MusicTime-launchGrid<=Time.deltaTime+.025,"Launch missed musical boundary frame");
   Check(motor.LastJumpSubdivision>lastBeat,"Duplicate subdivision");
   double duration=motor.LandingMusicTime-clock.MusicTime;
   if(stage==8) {lastTakeoffTime=clock.MusicTime;jumps++;return;}
   normalStarts++;if(motor.LastJumpPlan.quantized) quantizedStarts++;
   Check(motor.LastJumpPlan.beatCadence,"Beat-adaptive flight disabled");
   if(stage==1 && jumps>0) Check(motor.LastJumpPlan.oneBeatFeasible,"Supported BPM flight cannot fit one beat");
   Check(duration>=.22-.00002 && duration<=.56+.00002,"Normal flight outside stable bounds");
   Check(Math.Abs(motor.LastJumpPlan.Correction)<=.03002,"Extreme landing correction");
   double grid=(motor.LandingMusicTime-clock.Offset)/clock.BeatDuration*motor.LandingSubdivisions;
   if(motor.LastJumpPlan.quantized) Check(Math.Abs(grid-Math.Round(grid))<.0001,"Claimed musical landing outside grid");
   if(stage==1 && tempo==2) {
    lowHurdle.transform.position=new Vector3(0,.325f,motor.transform.position.z+motor.RunningSpeed*(float)(duration/2));
    lowHurdle.SetActive(true);Physics.SyncTransforms();
   }
   lastBeat=motor.LastJumpSubdivision; lastLanding=motor.LandingMusicTime; jumps++;
  } catch(Exception e) { Finish("FAIL: "+e); }
 }
 static void Finish(string result) {
  File.WriteAllText("Temp/RhythmJumpPlay.result",result); Debug.Log(result);
  stage=99; EditorApplication.ExitPlaymode();
 }
 static void Tick() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || !run || stage==99) return;
  try {
   Check(EditorApplication.timeSinceStartup<deadline,"Play Mode timeout at stage "+stage);
   if(Time.frameCount==frame) return; frame=Time.frameCount;
   if(jumps>0) peakHeight=Math.Max(peakHeight,motor.transform.position.y-takeoffY);
   if(stage==1) Check(run.Deaths==0,"Actual short-flight hurdle collision");
   if(stage==1 && run.IsRunning) {
    if(motor.IsJumping) Check(clock.MusicTime-lastTakeoffTime<=.66,"Observed flight remained airborne beyond a beat");
    if(speedArmed && Time.deltaTime>0 && Time.deltaTime<.1f) Check(Math.Abs((motor.transform.position.z-previousZ)/Time.deltaTime-motor.RunningSpeed)<.05,"W changed speed or runner slowed");
    previousZ=motor.transform.position.z;speedArmed=true;
    if(keyboard.wKey.isPressed) withW++;else withoutW++;
    float expected=16*(1+.06f*Mathf.Clamp((Tempos[tempo]-134)/44,-1,1));
    Check(Mathf.Abs(motor.RunningSpeed-expected)<.001,"BPM speed influence incorrect");
   } else speedArmed=false;
   if(stage==0) {
    Check(jumps==0,"Jump during countdown");
    if(!run.IsRunning || clock.MusicTime<.15) return;
    Check(run.CountdownDuration==3,"Default countdown is not three seconds");
    held=true;start=clock.MusicTime;stage=10;
   } else if(stage==10) {
    held=false; // A genuine one-frame tap must survive release while waiting for its beat.
    if(jumps==0) return;start=clock.MusicTime;stage=11;
   } else if(stage==11) {
    Check(jumps==1,"Single tap repeated after release");
    if(clock.MusicTime-start<.8) return;
    held=true;jumps=0;lastBeat=-1;maxHoldInterval=0;start=clock.MusicTime;deadline=EditorApplication.timeSinceStartup+18;stage=1;
   } else if(stage==1) {
    Check(motor.transform.position.y<2.1f && motor.transform.position.y>-.2f,"Height/floor bound failed");
    if(clock.MusicTime-start<10) return;
    held=false;lowHurdle.SetActive(false); countAtRelease=jumps; start=clock.MusicTime; stage=2;
   } else if(stage==2) {
    Check(jumps==countAtRelease,"Release allowed another jump");
    if(clock.MusicTime-start<1.7) return;
    Check(Math.Abs(jumps-10/clock.BeatDuration)<=2,"Hold did not repeat once per musical beat");
    Check(withW>10 && withoutW>10,"W/no-W speed coverage missing");
    Check(!motor.IsJumping,"Extended jump failed to land");
    Check(peakHeight>=1.17,"Last jump did not reach protected minimum height");
    File.AppendAllText("Temp/RhythmJumpPlay.progress","\nPASS "+Tempos[tempo]+" BPM: "+jumps+" jumps / 10s; max observed hold interval="+maxHoldInterval.ToString("F4")+"s; grounded starts, unique subdivisions, bounded landing corrections, bounded height, release.");
    tempo++;
    if(tempo<Tempos.Length) {
     Application.targetFrameRate=tempo==1?60:144;Time.fixedDeltaTime=tempo==1?.02f:.033333f;
     run.Win(); clock.Configure(null,Tempos[tempo],0); jumps=0; lastBeat=-1; run.Restart();
     stage=0; deadline=EditorApplication.timeSinceStartup+25;
    } else {
     held=true; run.SetPaused(true); frozen=clock.MusicTime; start=EditorApplication.timeSinceStartup; stage=3;
    }
   } else if(stage==3) {
    Check(clock.MusicTime==frozen,"Paused musical time advanced");
    if(EditorApplication.timeSinceStartup-start<.5) return;
    run.SetPaused(false); start=frozen; stage=4; deadline=EditorApplication.timeSinceStartup+10;
   } else if(stage==4) {
    Check(jumps==countAtRelease,"Held key survived pause cancellation");
    if(!run.IsRunning || clock.MusicTime-start<1) return;
    run.Die(); lastBeat=-1; stage=5; deadline=EditorApplication.timeSinceStartup+12;
   } else if(stage==5) {
    Check(jumps==countAtRelease,"Held key survived death/countdown");
    if(!run.IsRunning || clock.MusicTime<1) return;
    held=false; start=clock.MusicTime; stage=6;
   } else if(stage==6) {
    if(clock.MusicTime-start<.15) return;
    held=true; start=clock.MusicTime; stage=7;
   } else if(stage==7) {
    if(jumps<=countAtRelease) return;
    held=false;frozen=clock.MusicTime;run.SetPaused(true);start=EditorApplication.timeSinceStartup;stage=13;
   } else if(stage==13) {
    Check(clock.MusicTime==frozen,"Airborne pause advanced music");
    if(EditorApplication.timeSinceStartup-start<.3) return;
    run.SetPaused(false);start=frozen;stage=12;
   } else if(stage==12) {
    if(motor.IsJumping || clock.MusicTime-start<.8) return;
    motor.SetExtendedJumpSection(true);held=true;start=clock.MusicTime;stage=8;
   } else if(stage==8) {
    if(clock.MusicTime-start<1.5) return;
    held=false;motor.SetExtendedJumpSection(false);
    Check(motor.LastEffectiveFlight>=1.1 && motor.LastEffectiveFlight<=1.3,"Special held flight duration");
    run.Win();
    Finish(File.ReadAllText("Temp/RhythmJumpPlay.progress")+
     $"\nPASS actual normal contacts={landings}, mean={flightSum/landings:F6}s min={flightMin:F6}s max={flightMax:F6}s, max quantized contact error={landingError:F6}s; legacy eighth-grid plans {quantizedStarts}/{normalStarts}; whole-beat cadence checked at each held launch; actual 0.65m hurdles cleared at 180 BPM. Actual target FPS 30/60/144 and Fixed Timestep .01/.02/.033333 respectively at 90/134/180 BPM; special held section verified. Grid-buffered taps, hold ten seconds, release, minimum height, unchanged W speed, pause/death/countdown/rearm. Original scene restored.");
   }
  } catch(Exception e) { Finish("FAIL: "+e); }
 }
}}
