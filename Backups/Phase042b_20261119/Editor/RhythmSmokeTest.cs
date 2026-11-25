using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class RhythmSmokeTest {
 const string Flag = "Beatsprint.RhythmSmoke";
 const string Path = "Assets/_Beatsprint/Scenes/Prototype_01.unity";
 static PrototypeRun run;
 static BeatClock clock;
 static RunnerMotor motor;
 static int step, initialFrame;
 static double deadline, frozen, startDsp, startSong;
 static long last = -1;
 static int events;
 static Vector3 position;
 static RhythmSmokeTest() {
  EditorApplication.update += Tick;
  EditorApplication.playModeStateChanged += Changed;
 }
 [MenuItem("Tools/Beatsprint/Phase 02/Run Play Mode Smoke Test")]
 public static void Begin() {
  if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode first.");
  if (SceneManager.GetSceneByPath(Path).isDirty) throw new InvalidOperationException("Save scene changes first.");
  RhythmSetup.ConfigureScene(); // Also checks repeated setup does not add duplicates.
  SessionState.SetString(Flag+"previous",SceneManager.GetActiveScene().path);
  var scene = SceneManager.GetSceneByPath(Path);
  bool opened = !scene.isLoaded;
  SessionState.SetBool(Flag+"opened",opened);
  if(opened) scene = EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  SessionState.SetBool(Flag,true);
  EditorApplication.EnterPlaymode();
 }
 static void Changed(PlayModeStateChange state) {
  if (!SessionState.GetBool(Flag,false)) return;
  if (state == PlayModeStateChange.EnteredPlayMode) {
   step=0; deadline=EditorApplication.timeSinceStartup+20;
   Application.runInBackground=true;
  }
  if (state == PlayModeStateChange.EnteredEditMode) {
   var previous=SceneManager.GetSceneByPath(SessionState.GetString(Flag+"previous",""));
   if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   var scene=SceneManager.GetSceneByPath(Path);
   if(SessionState.GetBool(Flag+"opened",false) && scene.isLoaded) EditorSceneManager.CloseScene(scene,true);
   SessionState.SetBool(Flag,false);
  }
 }
 static void Require(bool value,string message) { if(!value) throw new Exception(message); }
 static void OnBeat(long index) {
  if(index<=last) { Finish("FAIL: duplicate beat "+index); return; }
  last=index; events++;
 }
 static void Finish(string result) {
  if(clock) clock.Beat-=OnBeat;
  File.WriteAllText("Temp/BeatsprintRhythmSmoke.result",result);
  Debug.Log(result);
  EditorApplication.ExitPlaymode();
 }
 static void Tick() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || EditorApplication.isPaused || EditorApplication.isCompiling) return;
  try {
   if(EditorApplication.timeSinceStartup>deadline && deadline>0) throw new Exception("Play test timed out at stage "+step);
   if(step==0) {
    run=UnityEngine.Object.FindAnyObjectByType<PrototypeRun>();
    clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();
    motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();
    if(!run || !clock || !motor || Time.frameCount<2) return;
    Require(clock.Bpm==134,"Expected configured 134 BPM");
    initialFrame=Time.frameCount; position=motor.transform.position;
    clock.Beat+=OnBeat; step=1;
   } else if(step==1) {
    if(!run.IsRunning) { Require(Vector3.Distance(position,motor.transform.position)<.001f,"Movement during countdown"); return; }
    Require(clock.GetComponent<AudioSource>().isPlaying,"Audio did not start");
    step=2;
   } else if(step==2) {
    if(clock.MusicTime<.4) return;
    Require(Time.frameCount>initialFrame+5,"Frames did not advance");
    Require(Vector3.Distance(position,motor.transform.position)>.1f,"Runner did not advance");
    motor.enabled=false; run.SetPaused(true); frozen=clock.MusicTime; position=motor.transform.position;
    deadline=EditorApplication.timeSinceStartup+5; startDsp=EditorApplication.timeSinceStartup; step=3;
   } else if(step==3) {
    Require(clock.MusicTime==frozen,"Paused clock advanced");
    Require(!clock.GetComponent<AudioSource>().isPlaying,"Paused audio playing");
    if(EditorApplication.timeSinceStartup-startDsp<.5) return;
    run.SetPaused(false); step=4;
   } else if(step==4) {
    if(!clock.IsPlaying) { Require(!run.IsRunning,"Movement gate opened before scheduled resume"); return; }
    Require(Math.Abs(clock.MusicTime-frozen)<.15,"Resume jumped");
    startDsp=AudioSettings.dspTime; startSong=clock.MusicTime;
    deadline=EditorApplication.timeSinceStartup+75; step=5;
   } else if(step==5) {
    Require(Math.Abs((clock.MusicTime-startSong)-(AudioSettings.dspTime-startDsp))<.005,"DSP clock drift");
    if(clock.MusicTime-startSong<60) return;
    Require(events>=134,"Insufficient beat events over 60 seconds");
    run.Die(); Require(clock.State==BeatClock.MusicState.Restarting,"Death did not cancel music");
    last=-1; deadline=EditorApplication.timeSinceStartup+12; step=6;
   } else if(step==6) {
    if(!run.IsRunning) return;
    Require(run.Attempt>=2 && clock.MusicTime<.2,"Restart did not reset musical time");
    run.Win(); Require(clock.State==BeatClock.MusicState.Finished,"Win did not stop music");
    run.Restart(); Require(run.State==PrototypeRun.RunState.Countdown,"Result restart failed");
    Finish("PASS: real Play Mode frames, stationary countdown, AudioSource start, runner advances, pause freezes audio/clock, resume, 60 seconds DSP drift <5ms, monotonic beat events, death/retry, win/result restart. Manual input/visual/audio perception not tested.");
    step=7;
   }
  } catch(Exception e) { Debug.LogException(e); Finish("FAIL: "+e); step=7; }
 }
}}
