using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class ProceduralPlayCheck {
 const string Flag="Beatsprint.ProceduralCheck";
 static ProceduralLevelMode mode;
 static PrototypeRun run;
 static RunnerMotor motor;
 static BeatClock clock;
 static Keyboard keyboard;
 static InputSettings.UpdateMode oldUpdate;
 static InputSettings.EditorInputBehaviorInPlayMode oldEditor;
 static InputSettings.BackgroundBehavior oldBackground;
 static double nextRecipeAudit;
 static double deadline,pauseAt=-1,frozen,previousTime,previousDistance,lastFrame;
 static int stage,action,errors,beats,jumps;
 static bool jumpPressed,release;
 static int? pendingLane;
 static bool laneKeyDown;
 static string layout,recipeHash,result;
 static Transform hazard;
 static Vector3 hazardPosition;
 static Quaternion hazardRotation;
 static readonly List<double> frameTimes=new List<double>();
 static readonly HashSet<int> turns=new HashSet<int>();
 static readonly List<string> jumpTrace=new List<string>();
 static ProceduralPlayCheck() {EditorApplication.update+=Watch;EditorApplication.playModeStateChanged+=Changed;if(SessionState.GetBool(Flag,false)) Application.logMessageReceived+=Log;}
 public static void Batch() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Output);
  errors=0;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
  SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();
 }
 static void Watch() {
  if(!SessionState.GetBool(Flag,false)) return;EditorApplication.QueuePlayerLoopUpdate();
  if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline) Finish("FAIL timeout stage "+stage);
 }
 static string Layout() {
  return string.Join("|",mode.GeneratedRoot.GetComponentsInChildren<Transform>(true).Select(t=>t.name+":"+t.position.ToString("F4")+":"+t.rotation.ToString("F4")));
 }
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   try {
    mode=UnityEngine.Object.FindFirstObjectByType<ProceduralLevelMode>();run=UnityEngine.Object.FindFirstObjectByType<PrototypeRun>();
    motor=UnityEngine.Object.FindFirstObjectByType<RunnerMotor>();clock=run.MusicClock;
    if(!mode || mode.mode!=ProceduralLevelMode.LevelMode.ProceduralPrototype) throw new Exception("Wrong scene mode.");
    recipeHash=ProceduralLevelBaker.Hash(mode.recipeAsset.recipe);nextRecipeAudit=0;
    hazard=mode.GeneratedRoot.GetComponentsInChildren<Hazard>().FirstOrDefault()?.transform;
    if(!hazard) {var temporary=GameObject.CreatePrimitive(PrimitiveType.Cube);temporary.name="Temporary death verification";temporary.AddComponent<Hazard>();hazard=temporary.transform;}
    hazardPosition=hazard.position;hazardRotation=hazard.rotation;
    hazard.SetPositionAndRotation(motor.Route.Evaluate(3).At(0,hazard.localScale.y/2),motor.Route.Evaluate(3).Rotation);Physics.SyncTransforms();
    keyboard=InputSystem.AddDevice<Keyboard>("ProceduralWitness");oldUpdate=InputSystem.settings.updateMode;
    oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
    InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    Application.runInBackground=true;
    var driver=motor.gameObject.AddComponent<Beatsprint.Tests.TrackTurnPlayDriver>();driver.BeforeUpdate=Input;driver.Tick=Tick;
    clock.Beat+=OnBeat;motor.JumpStarted+=OnJump;
    deadline=EditorApplication.timeSinceStartup+mode.recipeAsset.recipe.duration+55;
    stage=action=beats=jumps=0;frameTimes.Clear();turns.Clear();pauseAt=-1;previousTime=previousDistance=0;
   } catch(Exception e) {Finish("FAIL "+e);}
  } else if(state==PlayModeStateChange.ExitingPlayMode) {
   if(clock) clock.Beat-=OnBeat;if(motor) motor.JumpStarted-=OnJump;Application.logMessageReceived-=Log;
   if(keyboard!=null) InputSystem.RemoveDevice(keyboard);
   InputSystem.settings.updateMode=oldUpdate;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  } else if(state==PlayModeStateChange.EnteredEditMode) {
   SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null && result.StartsWith("PASS")?0:1);
  }
 }
 static void Log(string message,string stack,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void OnBeat(long index) {beats++;}
 static void OnJump(long beat) {
  jumpTrace.Add($"jump at {clock.MusicTime:F6}, landing={motor.LandingMusicTime:F6}, lane={motor.LaneIndex}");
  jumps++;double grid=(motor.LandingMusicTime-clock.Offset)/clock.BeatDuration*motor.LandingSubdivisions;
  if(motor.LastJumpPlan.quantized && Math.Abs(grid-Math.Round(grid))>.0001) Finish("FAIL musical jump landing grid");
 }
 static void Input() {
  var keys=new List<Key>();
  if(stage==1 && run.IsRunning && !run.Paused) {
   double now=clock.MusicTime;
   if(release) release=false;
   else {
    var witness=mode.recipeAsset.recipe.witness;
    // Use the real input buffer: a DSP/grid launch is an intended beat, not
    // permission to wait until after that beat before pressing Space.
    while(action<witness.Count && witness[action].songTime-(witness[action].jump?.035:0)<=now) {
     var a=witness[action++];if(a.lane!=motor.LaneIndex) pendingLane=a.lane;
     if(a.jump) keys.Add(Key.Space);release=true;break;
    }
    if(!jumpPressed && now>.7) {keys.Add(Key.Space);jumpPressed=true;release=true;}
   }
   // A control can reject an early lane press until its current transition
   // finishes. Retry using genuine released key presses, never set the lane
   // directly or disable hazards. The swept certificate still limits timing.
   if(pendingLane.HasValue && pendingLane.Value!=motor.LaneIndex) {
    if(!laneKeyDown) {keys.Add(pendingLane.Value<motor.LaneIndex?Key.A:Key.D);laneKeyDown=true;}
    else laneKeyDown=false;
   } else {pendingLane=null;laneKeyDown=false;}
  }
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.Update();
 }
 static void Check(bool condition,string message) {if(!condition) throw new Exception(message);}
 static void Tick() {
  try {
   if(stage==0) {
    if(run.Deaths==0) return;
    hazard.SetPositionAndRotation(hazardPosition,hazardRotation);if(hazard.name=="Temporary death verification") hazard.gameObject.SetActive(false);Physics.SyncTransforms();
    // NOVAs rotate while running; compare gameplay transforms, not decorative orientation.
    layout=GameplayLayout();stage=1;return;
   }
   if(EditorApplication.timeSinceStartup>=nextRecipeAudit || run.State==PrototypeRun.RunState.Won) {
    Check(ProceduralLevelBaker.Hash(mode.recipeAsset.recipe)==recipeHash,"Recipe changed after retry");
    nextRecipeAudit=EditorApplication.timeSinceStartup+5;
   }
   Check(run.Deaths==1,$"Witness collided with generated hazard; previous songTime={previousTime:F6}, distance={previousDistance:F3}, lane={motor.LaneIndex}; last jumps: {string.Join(" | ",jumpTrace.TakeLast(5))}");
   if(stage==2) {
    Check(run.State==PrototypeRun.RunState.Countdown && run.Novas==0,"Results restart/countdown failed");
    Check(mode.GeneratedRoot.GetComponentsInChildren<NovaPickup>().Length==run.TotalNovas,"NOVAs not restored on restart");
    Check(layout==GameplayLayout(),"Retry changed gameplay geometry");
    frameTimes.Sort();var p95=frameTimes[(int)((frameTimes.Count-1)*.95)];
    Finish($"PASS real Play Mode: actual hazard death/retry; witness A/D; {turns.Count} turns; rhythmic jump; pause/resume; all {run.TotalNovas} NOVAS; endpoint victory/100%; results restart restores pickups; recipe/geometry unchanged; no runtime errors. Duration observed {previousTime:F3}s, target {mode.recipeAsset.recipe.duration:F3}s; beat events {beats}; Editor frame median {frameTimes[frameTimes.Count/2]:F2}ms, p95 {p95:F2}ms (not standalone 1080p benchmark).");return;
   }
   if(run.State==PrototypeRun.RunState.Won) {
    Check(run.Progress>.999 && run.Novas==run.TotalNovas,"Victory/all-NOVA route mismatch "+run.Novas+"/"+run.TotalNovas);
    Check(errors==0 && jumps>0 && beats>0,"Missing jump/beats or runtime errors");
    Check(Math.Abs(previousTime-mode.recipeAsset.recipe.duration)<.25,"Duration mismatch");
    VisualPlayValidation.Preview();
    File.Copy("TestResults/Visual/00-preview.png","TestResults/Visual/Procedural-finish.png",true);
    stage=2;run.Restart();return;
   }
   if(run.Paused) {
    Check(Math.Abs(clock.MusicTime-frozen)<1e-6,"Paused clock advanced");
    if(EditorApplication.timeSinceStartup-pauseAt>.3) {run.SetPaused(false);pauseAt=-2;}return;
   }
   if(!run.IsRunning) {if(run.State==PrototypeRun.RunState.Countdown) Check(motor.RouteDistance<.01,"Movement during countdown");return;}
   double t=clock.MusicTime;
   if(t>2 && pauseAt==-1) {frozen=t;pauseAt=EditorApplication.timeSinceStartup;run.SetPaused(true);return;}
   if(lastFrame>0) frameTimes.Add((EditorApplication.timeSinceStartup-lastFrame)*1000);lastFrame=EditorApplication.timeSinceStartup;
   Check(motor.RouteDistance+1e-4>=previousDistance,"Progress reversed");
   Check(Math.Abs(motor.LateralOffset)<=motor.Route.Width/3+.01,"Lane bounds");
   int seg=motor.Route.Curve.SegmentAt(motor.RouteDistance);if(motor.Route.Curve.Piece(seg).Kind!=TrackPieceKind.Straight) turns.Add(seg);
   previousTime=t;previousDistance=motor.RouteDistance;
  } catch(Exception e) {Finish("FAIL "+e);}
 }
 static string GameplayLayout() {return string.Join("|",mode.GeneratedRoot.GetComponentsInChildren<Hazard>(true).Select(h=>h.transform.position.ToString("F4")+h.transform.localScale.ToString("F4")))+"/"+motor.Route.Length;}
 static void Finish(string message) {
  if(result!=null) return;result=message;Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/ProceduralPlay.txt",message);Debug.Log(message);EditorApplication.ExitPlaymode();
 }
}
}
