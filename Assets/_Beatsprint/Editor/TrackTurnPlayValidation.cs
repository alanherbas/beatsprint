using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class TrackTurnPlayValidation {
 const string Flag="Beatsprint.TrackTurnPlay";
 static RunnerMotor motor;
 static PrototypeRun run;
 static BeatClock clock;
 static FollowCamera camera;
 static Keyboard keyboard;
 static KeyboardState requestedKeys;
 static Key requestedExtra;
 static Collider testHazard;
 static NovaPickup watchedNova;
 static InputSettings.BackgroundBehavior oldBackground;
 static InputSettings.UpdateMode oldUpdate;
 static InputSettings.EditorInputBehaviorInPlayMode oldEditorInput;
 static int stage,frame,action,rightJumps,leftJumps;
 static bool pausedOnce,rightSeen,leftSeen,rightCamera,leftCamera,countdownArmed;
 static double deadline,enteredAt,pauseAt,frozenMusic,lastMusic,lastTime,lastS;
 static Vector3 lastPosition,pausePosition;
 static float lastLateral;
 static Quaternion lastCameraRotation;
 static readonly float[] ActionDistances={112,125,132,143,250,263,270,286};
 static readonly Key[] ActionKeys={Key.A,Key.D,Key.D,Key.A,Key.A,Key.D,Key.D,Key.A};
 static readonly int[] ExpectedLanes={-1,0,1,0,-1,0,1,0};
 static float actionCheckDistance=-1;
 static int expectedLane;
 static string result;
 static TrackTurnPlayValidation() {
  EditorApplication.update+=Tick;
  EditorApplication.playModeStateChanged+=Changed;
 }
 [MenuItem("Tools/Beatsprint/Phase 03.1/Run Track Play Test")]
 public static void Begin() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play mode first.");
  for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty)
   throw new InvalidOperationException("Save scene edits before the test.");
  SessionState.SetString(Flag+"previous",SceneManager.GetActiveScene().path);
  EditorSceneManager.OpenScene(TrackTurnSetup.ScenePath);
  Directory.CreateDirectory("TestResults");
  File.WriteAllText("TestResults/TrackTurnsPlay.progress.txt","");
  File.WriteAllText("TestResults/TrackTurnsPlay.txt","RUNNING");
  SessionState.SetBool(Flag,true);
  EditorApplication.EnterPlaymode();
 }
 public static void BeginBatch() { SessionState.SetBool(Flag+"batch",true); Begin(); }
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   try {
    motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();
    run=UnityEngine.Object.FindAnyObjectByType<PrototypeRun>();
    clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();
    camera=UnityEngine.Object.FindAnyObjectByType<FollowCamera>();
    Check(motor && run && clock && camera && motor.HasRoute,"Missing demo references");
    var hazards=UnityEngine.Object.FindObjectsByType<Hazard>();
    testHazard=hazards.Select(h=>h.GetComponent<Collider>()).First(c=>c.bounds.size.y>1.5f);
    foreach(var h in hazards) h.GetComponent<Collider>().enabled=false;
    testHazard.transform.position=motor.Route.Evaluate(4).At(0,1.35f); testHazard.enabled=true;
    watchedNova=UnityEngine.Object.FindObjectsByType<NovaPickup>().First();
    watchedNova.transform.position=motor.Route.Evaluate(155).At(0,1.05f);
    Physics.SyncTransforms();
    keyboard=InputSystem.AddDevice<Keyboard>("TrackTurnTestKeyboard");
    oldBackground=InputSystem.settings.backgroundBehavior;
    oldEditorInput=InputSystem.settings.editorInputBehaviorInPlayMode;
    InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    Application.runInBackground=true;
    motor.JumpStarted+=OnJump;
    oldUpdate=InputSystem.settings.updateMode;
    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
    stage=frame=action=rightJumps=leftJumps=0;
    var driver=motor.gameObject.AddComponent<Beatsprint.Tests.TrackTurnPlayDriver>(); driver.Tick=TickRuntime; driver.BeforeUpdate=InjectKeys;
    pausedOnce=rightSeen=leftSeen=rightCamera=leftCamera=false;
    countdownArmed=false;
    actionCheckDistance=-1;
    enteredAt=EditorApplication.timeSinceStartup; deadline=enteredAt+25;
    Log("Started real Play Mode test. Existing hazards are disabled at runtime after one controlled collision; assets are not saved.");
   } catch(Exception e) { Finish("FAIL: "+e); }
  } else if(state==PlayModeStateChange.ExitingPlayMode) {
   InputSystem.settings.updateMode=oldUpdate;
   InputSystem.settings.editorInputBehaviorInPlayMode=oldEditorInput;
   if(motor) motor.JumpStarted-=OnJump;
   if(keyboard!=null) { InputSystem.RemoveDevice(keyboard); keyboard=null; InputSystem.settings.backgroundBehavior=oldBackground; }
  } else if(state==PlayModeStateChange.EnteredEditMode) {
   SessionState.SetBool(Flag,false);
   if(SessionState.GetBool(Flag+"batch",false)) {
    SessionState.SetBool(Flag+"batch",false);
    EditorApplication.Exit(result!=null && result.StartsWith("PASS")?0:1);
   } else {
    string previous=SessionState.GetString(Flag+"previous","");
    if(!string.IsNullOrEmpty(previous) && previous!=TrackTurnSetup.ScenePath) EditorSceneManager.OpenScene(previous);
   }
  }
 }
 static void Check(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
 static void Log(string message) { File.AppendAllText("TestResults/TrackTurnsPlay.progress.txt",message+Environment.NewLine); }
 static void OnJump(long beat) {
  if(stage!=3) return;
  int segment=motor.Route.Curve.SegmentAt(motor.RouteDistance);
  if(segment==1) rightJumps++;
  if(segment==3) leftJumps++;
  double slot=(motor.LandingMusicTime-clock.Offset)/clock.BeatDuration*motor.LandingSubdivisions;
  if(motor.LastJumpPlan.quantized && Math.Abs(slot-Math.Round(slot))>.001) Finish("FAIL: jump landing lost musical subdivision during route traversal.");
 }
 static void Finish(string message) {
  if(stage==99) return;
  stage=99; result=message;
  File.WriteAllText("TestResults/TrackTurnsPlay.txt",message);
  Debug.Log(message); EditorApplication.ExitPlaymode();
 }
 static void Keys(bool sprint,bool jump,Key extra=Key.None) {
  var keys=new System.Collections.Generic.List<Key>();
  if(sprint) keys.Add(Key.W); if(jump) keys.Add(Key.Space); if(extra!=Key.None) keys.Add(extra);
  requestedKeys=new KeyboardState(keys.ToArray()); requestedExtra=extra;
  keyboard.MakeCurrent();
 }
 static void InjectKeys() {
  if(keyboard==null) return;
  InputSystem.QueueStateEvent(keyboard,requestedKeys); keyboard.MakeCurrent(); InputSystem.Update();
  if(requestedExtra!=Key.None) Log("Applied "+requestedExtra+" held="+keyboard[requestedExtra].isPressed+" edge="+keyboard[requestedExtra].wasPressedThisFrame+" type="+InputState.currentUpdateType+" frame="+Time.frameCount);
 }
 static void Baseline() {
  lastPosition=motor.transform.position; lastLateral=motor.LateralOffset;
  lastTime=Time.timeAsDouble; lastMusic=clock.MusicTime; lastS=motor.RouteDistance;
  lastCameraRotation=camera.transform.rotation;
 }
 static void Tick() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || stage==99) return;
  EditorApplication.QueuePlayerLoopUpdate();
  if(motor && EditorApplication.timeSinceStartup>=deadline) Finish("FAIL: Play test timeout at stage "+stage);
 }
 public static void TickRuntime() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || stage==99) return;
  EditorApplication.QueuePlayerLoopUpdate();
  try {
   Check(EditorApplication.timeSinceStartup<deadline,"Play test timed out at stage "+stage);
   if(!motor || Time.frameCount==frame) return;
   frame=Time.frameCount;
   if(stage==0) {
    // Start the measured attempt after Editor loading, not from a delayed Play callback.
    if(!countdownArmed) {
     Check(Math.Abs(run.CountdownDuration-3)<.001,"Configured countdown must be three seconds");
     clock.RestartFrom(0,run.CountdownDuration);motor.ResetRunner();enteredAt=EditorApplication.timeSinceStartup;
     countdownArmed=true;return;
    }
    Keys(false,false);
    if(!run.IsRunning) { Check(motor.RouteDistance==0,"Moved during countdown"); return; }
    Check(EditorApplication.timeSinceStartup-enteredAt>=2.8,"Countdown shorter than three seconds");
    Check(clock.GetComponent<AudioSource>().isPlaying,"Music AudioSource did not start");
    stage=1; deadline=EditorApplication.timeSinceStartup+8;
   } else if(stage==1) {
    Keys(false,false);
    if(run.State!=PrototypeRun.RunState.Dying) return;
    Check(run.Deaths==1 && clock.State==BeatClock.MusicState.Restarting,"Hazard did not stop music/run");
    testHazard.enabled=false;
    stage=2; deadline=EditorApplication.timeSinceStartup+12;
    Log("PASS: actual hazard collision caused death and stopped music.");
   } else if(stage==2) {
    Keys(false,false);
    if(run.Attempt<2) return;
    if(!run.IsRunning) {
     Check(motor.RouteDistance==0 && motor.LaneIndex==0,"Respawn did not reset route/lane");
     Check(Vector3.Distance(motor.transform.position,motor.Route.Evaluate(0).Center+Vector3.up*.05f)<.02f,"Respawn position wrong");
     Check(Quaternion.Angle(motor.transform.rotation,motor.Route.Evaluate(0).Rotation)<.1f,"Respawn orientation wrong");
     return;
    }
    Check(run.Attempt==2,"Unexpected repeated death");
    stage=3; deadline=EditorApplication.timeSinceStartup+75; Baseline();
    Log("PASS: retry countdown, route distance, centre lane and initial orientation restored.");
   } else if(stage==3) {
    double s=motor.RouteDistance,dt=Time.timeAsDouble-lastTime;
    if(keyboard.aKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) Log("Observed input edge; current="+(Keyboard.current==keyboard)+" lane="+motor.LaneIndex);
    var delta=motor.transform.position-lastPosition; delta.y=0;
    Check(delta.magnitude<=(motor.RunningSpeed+.1)*dt+Mathf.Abs(motor.LateralOffset-lastLateral)+.12,"Position discontinuity/teleport");
    Check(s+1e-6>=lastS,"Progress went backward at turn");
    Check(Math.Abs(run.Progress-(float)(s/motor.Route.Length))<.0001,"HUD progress not route-relative");
    Check(Mathf.Abs(Vector3.Dot(motor.transform.position-motor.PathFrame.Center,motor.PathFrame.Right))<4.1f,"Runner left valid lane strip");
    Check(motor.transform.position.y>motor.PathFrame.Center.y-.15f,"Runner fell through course");
    Check(Quaternion.Angle(lastCameraRotation,camera.transform.rotation)<=150*dt+1,"Camera rotation snapped");
    int segment=motor.Route.Curve.SegmentAt(s);
    if(segment==1) rightSeen=true;
    if(segment==3) leftSeen=true;
    if(s>165 && s<230) rightCamera|=Quaternion.Angle(camera.transform.rotation,motor.PathFrame.Rotation*Quaternion.Euler(24,0,0))<5;
    if(s>300) leftCamera|=Quaternion.Angle(camera.transform.rotation,motor.PathFrame.Rotation*Quaternion.Euler(24,0,0))<5;
    if(run.State==PrototypeRun.RunState.Won) {
     Check(rightSeen && leftSeen && rightCamera && leftCamera,"Missing turn/camera coverage");
     Check(rightJumps>0 && leftJumps>0,"No rhythmic jumps observed during both turns");
     Check(action==ActionDistances.Length,"Not all lane changes ran");
     Check(!watchedNova.gameObject.activeSelf && run.Novas>0,"Post-turn NOVA was not collected");
     Check(Math.Abs(s-motor.Route.Length)<.01 && run.Progress>=.9999f,"Premature finish");
     run.Restart();
     Check(run.State==PrototypeRun.RunState.Countdown && motor.RouteDistance==0 && motor.LaneIndex==0,"Result restart failed");
     Finish("PASS: actual Unity Play Mode frames; three-second countdown, real hazard death/retry, route/lane/orientation reset, pause/resume, automatic right and left turns, eight A/D changes around corners, continuous position/progress, lane bounds, jumps during both turns ("+rightJumps+"/"+leftJumps+"), bounded musical landing adjustment, uninterrupted music during turns, smooth camera rotation/orientation, post-turn NOVA, true endpoint victory and results restart. Controlled traversal disabled other hazard colliders only at runtime. No visual/audio perception claim.");
     return;
    }
    Check(clock.MusicTime>=lastMusic && clock.State==BeatClock.MusicState.Playing,"Music reset/stopped on a turn");
    Check(clock.GetComponent<AudioSource>().isPlaying,"Audio stopped during traversal");
    if(s>163) Check(!watchedNova.gameObject.activeSelf,"Missed NOVA after right turn");
    if(actionCheckDistance>=0 && s>=actionCheckDistance) {
     Check(motor.LaneIndex==expectedLane,"A/D local lane change failed at s="+s+" action="+action+" expected="+expectedLane+" actual="+motor.LaneIndex); actionCheckDistance=-1;
    }
    if(!pausedOnce && clock.MusicTime>3) {
     run.SetPaused(true); pausedOnce=true; frozenMusic=clock.MusicTime; pausePosition=motor.transform.position;
     pauseAt=EditorApplication.timeSinceStartup; stage=4; Keys(true,false); return;
    }
    Key extra=Key.None;
    if(action<ActionDistances.Length && s>=ActionDistances[action]) {
     Log("Inject "+ActionKeys[action]+" at s="+s+" lane="+motor.LaneIndex);
     extra=ActionKeys[action]; expectedLane=ExpectedLanes[action]; actionCheckDistance=(float)s+3; action++;
    }
    Keys(true,!(s>135 && s<160),extra);
    Baseline();
   } else if(stage==4) {
    Keys(true,false);
    Check(clock.MusicTime==frozenMusic && (motor.transform.position-pausePosition).sqrMagnitude<.000001f,"Pause did not freeze player/music");
    if(EditorApplication.timeSinceStartup-pauseAt<.35) return;
    run.SetPaused(false); stage=5;
   } else if(stage==5) {
    Keys(true,false);
    if(!run.IsRunning || clock.MusicTime<frozenMusic+.15) return;
    stage=3; Baseline(); Log("PASS: pause/resume preserves music and route state.");
   }
  } catch(Exception e) { Finish("FAIL: "+e); }
 }
}}

