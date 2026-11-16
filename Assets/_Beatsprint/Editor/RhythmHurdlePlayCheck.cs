using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class RhythmHurdlePlayCheck {
 const string Flag="Beatsprint.HeldHurdleCheck";
 static ProceduralLevelMode mode;static RunnerMotor motor;static PrototypeRun run;static Keyboard keys;
 static InputSettings.UpdateMode oldUpdate;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;
 static InputSettings.BackgroundBehavior oldBackground;
 static int pass,lowCount,starts,errors;static long previousBeat;
 static double deadline,maxRouteTimingError;static string result;
 static readonly int[] Lanes={-1,0,1};
 static RhythmHurdlePlayCheck() {EditorApplication.update+=Watch;EditorApplication.playModeStateChanged+=Changed;}
 public static void GridAndBatch() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var runner=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();var profile=ProceduralLevelBaker.Motion(runner);
  var config=UnityEngine.Object.Instantiate(ProceduralLevelBaker.Config());int cases=0,hurdles=0;
  try {
   foreach(int bpm in new[]{90,134,180}) foreach(int grid in new[]{2,4,8}) foreach(int seed in new[]{1234,4321}) {
    config.bpm=bpm;config.hurdleBeatSubdivision=grid;config.beatOffsetSeconds=seed==1234?0:.137f;profile.speed=runner.SpeedForBpm(bpm);
    var r=ProceduralPlanner.Generate(config,profile,seed);
    if(!r.hurdleAlignment.success) throw new Exception("Grid variant failed");
    hurdles+=r.hurdleAlignment.checkedHurdles;cases++;
   }
   File.WriteAllText("TestResults/RhythmHurdleGrid.txt",$"PASS {cases} variants: 90/134/180 BPM, half/quarter/eighth hurdle grids, seeds 1234/4321 and offsets 0/.137; {hurdles} low hurdles with full collider clearance and complete collection certificates.");
  } finally {UnityEngine.Object.DestroyImmediate(config);}
  Batch();
 }
 public static void Batch() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Output);
  SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();
 }
 static void Watch() {
  if(!SessionState.GetBool(Flag,false)) return;EditorApplication.QueuePlayerLoopUpdate();
  if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline) Finish("FAIL timeout");
 }
 static void Log(string message,string stack,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   try {
    mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();run=UnityEngine.Object.FindAnyObjectByType<PrototypeRun>();
    if(!mode || mode.recipeAsset.recipe.version<7) throw new Exception("Generate rhythm-aligned recipe first");
    oldUpdate=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
    InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    keys=InputSystem.AddDevice<Keyboard>("Held hurdle traversal");Application.runInBackground=true;
    pass=errors=starts=0;previousBeat=-1;maxRouteTimingError=0;
    deadline=EditorApplication.timeSinceStartup+3*(mode.recipeAsset.recipe.duration+8)+25;
    var driver=motor.gameObject.AddComponent<Beatsprint.Tests.TrackTurnPlayDriver>();driver.BeforeUpdate=Input;driver.Tick=Tick;
    motor.JumpStarted+=Jump;Application.logMessageReceived+=Log;Place();
   } catch(Exception e) {Finish("FAIL "+e);}
  } else if(state==PlayModeStateChange.ExitingPlayMode) {
   if(motor) motor.JumpStarted-=Jump;Application.logMessageReceived-=Log;
   if(keys!=null) InputSystem.RemoveDevice(keys);
   InputSystem.settings.updateMode=oldUpdate;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  } else if(state==PlayModeStateChange.EnteredEditMode) {SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null && result.StartsWith("PASS")?0:1);}
 }
 static void Place() {
  lowCount=0;var r=mode.recipeAsset.recipe;
  for(int i=0;i<r.hazards.Length;i++) {
   var h=r.hazards[i];var t=mode.GeneratedRoot.transform.Find("Hazard "+i);
   bool low=RhythmHurdlePlacement.IsLow(h);t.gameObject.SetActive(low);if(!low) continue;
   var frame=motor.Route.Evaluate(h.distance);t.SetPositionAndRotation(frame.At(Lanes[pass]*motor.Route.LaneSpacing,h.height/2),frame.Rotation);lowCount++;
  }
  if(lowCount==0) throw new Exception("No low hurdles to test");Physics.SyncTransforms();
 }
 static void Input() {
  bool playing=run.IsRunning && !run.Paused;bool jump=playing && run.MusicClock.MusicTime>.1;
  Key direction=playing && motor.LaneIndex!=Lanes[pass]?(motor.LaneIndex<Lanes[pass]?Key.D:Key.A):Key.None;
  KeyboardState state=jump?(direction==Key.None?new KeyboardState(Key.Space):new KeyboardState(Key.Space,direction)):(direction==Key.None?new KeyboardState():new KeyboardState(direction));
  InputSystem.QueueStateEvent(keys,state);InputSystem.Update();
 }
 static void Jump(long beat) {
  if(starts>1 && beat!=previousBeat+1) {Finish("FAIL held jump skipped beat in lane "+Lanes[pass]);return;}
  previousBeat=beat;starts++;
 }
 static void Tick() {
  try {
   if(result!=null) return;
   if(run.Deaths!=0) throw new Exception("Held jump hit low hurdle, lane "+Lanes[pass]+", distance "+motor.RouteDistance);
   if(run.IsRunning && run.MusicClock.MusicTime>.3) {
    maxRouteTimingError=Math.Max(maxRouteTimingError,Math.Abs(motor.RouteDistance/motor.RunningSpeed-run.MusicClock.MusicTime));
    if(maxRouteTimingError>.05) throw new Exception("Lane/turn changed route timing");
   }
   if(run.State!=PrototypeRun.RunState.Won) return;
   if(run.Progress<.999 || starts<3 || errors!=0) throw new Exception("Incomplete traversal");
   pass++;
   if(pass==Lanes.Length) {
    Finish($"PASS real continuous hold through all {lowCount} generated low hurdles, each relocated at its original route distance into lanes -1/0/+1 for three full traversals; zero deaths, whole-beat cadence, endpoint victory; max route/music timing error {maxRouteTimingError:F6}s. High blockers disabled only for this dedicated low-hurdle fixture. Runtime changes discarded; separate procedural witness test keeps all original hazards active.");return;
   }
   starts=0;previousBeat=-1;Place();run.Restart();
  } catch(Exception e) {Finish("FAIL "+e);}
 }
 static void Finish(string text) {
  if(result!=null) return;result=text;Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/RhythmHurdlePlay.txt",text);Debug.Log(text);EditorApplication.ExitPlaymode();
 }
}
}
