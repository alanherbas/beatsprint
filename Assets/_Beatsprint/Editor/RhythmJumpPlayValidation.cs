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
 static RunnerMotor motor;
 static BeatClock clock;
 static Keyboard keyboard;
 static int stage, tempo, jumps, countAtRelease, frame;
 static long lastBeat=-1;
 static double start, deadline, frozen, lastLanding, takeoffY, peakHeight;
 static bool held;
 static InputSettings.BackgroundBehavior previousBackground;
 static readonly float[] Tempos={90,134,180};
 static RhythmJumpPlayValidation() { EditorApplication.update+=Tick; EditorApplication.playModeStateChanged+=ModeChanged; }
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
    motor.JumpStarted+=OnJump;
    keyboard=InputSystem.AddDevice<Keyboard>("RhythmJumpTestKeyboard");
    previousBackground=InputSystem.settings.backgroundBehavior;
    InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    Application.runInBackground=true;
    stage=tempo=jumps=0; lastBeat=-1; held=false; deadline=EditorApplication.timeSinceStartup+25;
    File.WriteAllText("Temp/RhythmJumpPlay.progress","Started isolated CharacterController/InputSystem test.");
   } catch(Exception e) { Finish("FAIL: "+e); }
  } else if(mode==PlayModeStateChange.ExitingPlayMode) {
   if(motor) motor.JumpStarted-=OnJump;
   if(keyboard!=null) { InputSystem.RemoveDevice(keyboard); keyboard=null; InputSystem.settings.backgroundBehavior=previousBackground; }
  } else if(mode==PlayModeStateChange.EnteredEditMode) SessionState.SetBool(Flag,false);
 }
 static void Check(bool value,string message) { if(!value) throw new Exception(message); }
 static void OnJump(long beat) {
  try {
   Check(motor.GetComponent<CharacterController>().isGrounded,"Midair jump impulse");
   if(stage==1 && jumps>0) Check(peakHeight>=1.17,"Observed jump apex below protected height (3cm sampling allowance)");
   takeoffY=motor.transform.position.y; peakHeight=0;
   Check(motor.LastJumpSubdivision>lastBeat,"Duplicate subdivision");
   if(stage==1 && lastBeat>=0) Check(Math.Abs(motor.LandingMusicTime-lastLanding-clock.BeatDuration)<.0001,"Hold cadence drifted");
   double grid=(motor.LandingMusicTime-clock.Offset)/clock.BeatDuration*4;
   Check(Math.Abs(grid-Math.Round(grid))<.0001,"Landing outside quarter-beat grid");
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
   InputSystem.QueueStateEvent(keyboard,held?new KeyboardState(Key.Space):new KeyboardState());
   if(stage==0) {
    Check(jumps==0,"Jump during countdown");
    if(!run.IsRunning || clock.MusicTime<.15) return;
    held=true; start=clock.MusicTime; deadline=EditorApplication.timeSinceStartup+18; stage=1;
   } else if(stage==1) {
    Check(motor.transform.position.y<2.1f && motor.transform.position.y>-.2f,"Height/floor bound failed");
    if(clock.MusicTime-start<10) return;
    held=false; countAtRelease=jumps; start=clock.MusicTime; stage=2;
   } else if(stage==2) {
    Check(jumps==countAtRelease,"Release allowed another jump");
    if(clock.MusicTime-start<1.7) return;
    Check(jumps>=(int)Math.Floor(10*Tempos[tempo]/60)-1,"Hold missed the required per-beat cadence");
    Check(!motor.IsJumping,"Extended jump failed to land");
    Check(peakHeight>=1.17,"Last jump did not reach protected minimum height");
    File.AppendAllText("Temp/RhythmJumpPlay.progress","\nPASS "+Tempos[tempo]+" BPM: "+jumps+" jumps / 10s; grounded starts, unique subdivisions, aligned landings, bounded height, release.");
    tempo++;
    if(tempo<Tempos.Length) {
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
    run.Win();
    Finish(File.ReadAllText("Temp/RhythmJumpPlay.progress")+"\nPASS: pause, death, countdown cancellation and release/rearm; finished. Original scene restored on leaving Play. Manual lane/sprint/HUD/audio regression still pending.");
   }
  } catch(Exception e) { Finish("FAIL: "+e); }
 }
}}
