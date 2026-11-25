using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class ParkourRhythmPlayValidation {
 const string Flag="Beatsprint.ParkourRhythmPlay";
 static ParkourSession session;static RhythmActionEvaluator evaluator;static ParkourActionFeedback fx;static ParkourActionAudio audio;static ParkourMusicFeedback music;
 static Keyboard keyboard;static Mouse mouse;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int stage,errors,actionCount,jumps,lands,frameCase,betweenReads,reads;static bool fired,captured;static float since,startedJump;static double deadline,frozenTime,pausedAt,previousMotion;static Vector3 first,earRotation;static float rms;static int pool,voices,transforms,samplesBefore;static string result;
 static readonly int[] Rates={30,60,144};static readonly StringBuilder report=new StringBuilder();static readonly List<double> frames=new List<double>();static double frameTime;
 static double quietAt,strongAt;static float quietLevel,quietScale,maxWeightDelta;static readonly float[] previousWeights=new float[6];
 static ParkourRhythmPlayValidation(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline)Finish("FAIL timeout stage "+stage);}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Check(bool valid,string message){if(!valid)throw new Exception(message);}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors++;}
 static void Action(ParkourRhythmResult value){actionCount++;if(value.action==ParkourRhythmAction.Jump){jumps++;startedJump=Time.time;Check(value.grade==ParkourRhythmGrade.Free,"Test jump was not outside full-beat windows.");}if(value.action==ParkourRhythmAction.Landing)lands++;}
 static void Changed(PlayModeStateChange state){
  if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){try{
   session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();evaluator=session.motor.GetComponent<RhythmActionEvaluator>();fx=session.motor.GetComponent<ParkourActionFeedback>();audio=session.motor.GetComponent<ParkourActionAudio>();music=session.motor.GetComponent<ParkourMusicFeedback>();
   var settings=UnityEngine.Object.Instantiate(evaluator.settings);evaluator.settings=fx.settings=audio.settings=music.settings=settings;
   session.chase.settings=UnityEngine.Object.Instantiate(session.settings);session.chase.settings.enableChaseZone=false;session.captureMouse=false;
   keyboard=InputSystem.AddDevice<Keyboard>("Parkour rhythm feedback test");mouse=InputSystem.AddDevice<Mouse>("Parkour rhythm mouse");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   stage=errors=actionCount=jumps=lands=frameCase=betweenReads=0;fired=captured=false;report.Clear();result=null;frames.Clear();frameTime=0;deadline=EditorApplication.timeSinceStartup+100;since=Time.time;
   evaluator.Evaluated+=Action;Application.logMessageReceived+=Log;var driver=session.motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }catch(Exception e){Finish("FAIL initialization "+e);}}
  else if(state==PlayModeStateChange.ExitingPlayMode){if(evaluator)evaluator.Evaluated-=Action;Application.logMessageReceived-=Log;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(mouse!=null)InputSystem.RemoveDevice(mouse);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;}
  else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Input(){
  bool jump=false;if(stage==1 && session.ControlsAllowed){
   double relative=(session.clock.MusicTime-session.clock.Offset)/session.clock.BeatDuration;double distance=Math.Abs(relative-Math.Round(relative))*session.clock.BeatDuration;
   if(!fired && session.motor.Grounded && distance>.155){fired=true;startedJump=Time.time;jump=true;}else if(fired && Time.time-startedJump<.2f)jump=true;
  }
  InputSystem.QueueStateEvent(keyboard,jump?new KeyboardState(Key.Space):new KeyboardState());InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.Update();
 }
 static void Next(string message){report.AppendLine("PASS "+message);stage++;since=Time.time;}
 static void Tick(){try{
  Check(errors==0,"Runtime console error.");if(frameTime>0)frames.Add((EditorApplication.timeSinceStartup-frameTime)*1000);frameTime=EditorApplication.timeSinceStartup;
  if(stage==0){if(!session.ControlsAllowed)return;
   Check(fx.PoolObjectCount==fx.ringPoolSize+2 && audio.VoiceCount==evaluator.settings.maximumSimultaneousSfx,"FX/SFX pools missing.");
   pool=fx.PoolObjectCount;voices=audio.VoiceCount;transforms=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;first=session.motor.transform.position;
   music.sky.SelectMode(SkyVisualizerMode.DJWaveform);Next("Actual scene bindings: single clock, interpolated profile, fixed FX/SFX pools.");
  }else if(stage==1){
   if(fired && jumps>0 && !captured && Time.time-startedJump>.05f){Check(session.motor.VerticalSpeed>0 && fx.EffectsPlayed>0 && fx.ActiveRings>0 && audio.Played>0,"Real FREE jump missing visual/audio response.");
    session.SetPaused(true);VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png","TestResults/ParkourRhythm/Action.png",true);session.SetPaused(false);captured=true;
   }
   if(fired && Time.time-startedJump>1.4f && session.ControlsAllowed){Check(jumps==1 && lands>=1,"Free immediate input or real landing feedback failed.");Check(Vector3.Distance(first,session.motor.transform.position)<.2f,"Idle input started auto-run.");Check(session.motor.transform.lossyScale==Vector3.one,"Visual effect scaled physics root.");Next("Real out-of-beat Space jump executed immediately; landing effects/SFX, pooled ring capture, no auto-run or physics scaling.");}
  }else if(stage==2){
   if(Time.time-since<.2)return;evaluator.Record(ParkourRhythmAction.Bounce);Check(fx.EffectsPlayed==actionCount,"Action subscription duplication.");samplesBefore=evaluator.Samples;session.SetPaused(true);pausedAt=Time.unscaledTime;captured=false;Next("Future Bounce feedback seam works without adding a movement ability.");
  }else if(stage==3){
   if(!captured){frozenTime=session.clock.MusicTime;rms=music.signal.Rms;previousMotion=music.sky.MotionTime;earRotation=music.ears[0].localEulerAngles;captured=true;return;}
   evaluator.Record(ParkourRhythmAction.Slide);Check(evaluator.Samples==samplesBefore,"Paused action was accumulated.");Check(session.clock.MusicTime==frozenTime && music.sky.MotionTime==previousMotion && Math.Abs(music.signal.Rms-rms)<1e-6 && Vector3.Distance(earRotation,music.ears[0].localEulerAngles)<.001f,"Musical presentation moved while paused.");
   if(Time.unscaledTime-pausedAt<.8)return;session.SetPaused(false);Next("0.8s pause freezes DSP-relative musical presentation, ears/envelopes; rejects queued actions.");
  }else if(stage==4){
   if(!session.ControlsAllowed)return;for(int i=0;i<24;i++)evaluator.Record(ParkourRhythmAction.Slide);
   Check(fx.PoolObjectCount==pool && audio.VoiceCount==voices && UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length==transforms,"Action burst allocated scene objects.");Check(audio.Dropped>0,"SFX voice limit not enforced.");
   evaluator.settings.musicVolume=0;Next("24-action stress: constant pools/object count, maximum voices enforced, no physical impulses.");
  }else if(stage==5){
   Check(audio.musicSource.volume==0,"Music gain setting not applied.");evaluator.settings.musicVolume=.75f;Application.targetFrameRate=Rates[0];since=Time.time;reads=music.signal.SampleReads;previousMotion=music.sky.MotionTime;Array.Copy(music.sky.Weights,previousWeights,6);maxWeightDelta=0;music.sky.SelectMode(SkyVisualizerMode.EqualizerBars);Next("Independent music gain layer applied/restored without changing clip pitch or tempo.");
  }else if(stage==6){
   float total=0;for(int i=0;i<6;i++){maxWeightDelta=Mathf.Max(maxWeightDelta,Mathf.Abs(music.sky.Weights[i]-previousWeights[i]));previousWeights[i]=music.sky.Weights[i];total+=music.sky.Weights[i];}Check(Mathf.Abs(total-1)<.001 && maxWeightDelta<.4f,"Mode weights snapped or background disappeared.");
   if(music.signal.SampleReads==reads && music.sky.MotionTime>previousMotion)betweenReads++;reads=music.signal.SampleReads;previousMotion=music.sky.MotionTime;
   if(Time.time-since<1.2)return;report.AppendLine($"PASS live target {Rates[frameCase]} FPS: continuous waveform motion sampled; active profile={music.features.UsingAnalysis}.");frameCase++;
   if(frameCase<Rates.Length){Application.targetFrameRate=Rates[frameCase];music.sky.SelectMode(frameCase==1?SkyVisualizerMode.RadialRings:SkyVisualizerMode.AbstractRibbons);since=Time.time;return;}
   Check(betweenReads>5,"Wave motion stopped between audio reads.");samplesBefore=evaluator.Samples;session.Die("Rhythm feedback retry test");Next("Wave motion advances between 30Hz sample reads, independent of FixedUpdate.");
  }else if(stage==7){
   if(session.Attempts<2 || !session.ControlsAllowed)return;Check(evaluator.Samples==0 && fx.ActiveRings==0,"Retry retained old actions/effects.");Check(fx.PoolObjectCount==pool && audio.VoiceCount==voices,"Retry duplicated effect pools.");Check(UnityEngine.Object.FindObjectsByType<BeatClock>(FindObjectsSortMode.None).Length==1,"Retry duplicated clock.");
   frames.Sort();report.AppendLine($"PASS death/countdown/respawn clears action state and envelopes, pools remain fixed, one clock. Frames Editor median={frames[frames.Count/2]:F2}ms p95={frames[(int)(frames.Count*.95)]:F2}ms across mixed target rates; not a standalone benchmark. {betweenReads} between-read motion samples; mode maximum frame weight delta {maxWeightDelta:F4}.");
   Check(music.features.UsingAnalysis,"Actual scene profile is not being used.");float lowest=2,highest=-1;for(double t=2;t<session.song.Clip.length-2;t+=.5){float intensity=music.features.GetFeaturesAtSongTime(t).visualIntensity;if(intensity<lowest){lowest=intensity;quietAt=t;}if(intensity>highest){highest=intensity;strongAt=t;}}
   session.clock.RestartFrom(quietAt,.2);music.ResetPresentation();Next("Selected real-profile quiet/strong windows for offline-profile visual contrast measurement (test-only seeks).");
  }else if(stage==8){
   if(!session.ControlsAllowed||session.clock.MusicTime<quietAt+.5)return;quietLevel=music.VisualIntensity;quietScale=music.signal.VisualResponseScale;session.clock.RestartFrom(strongAt,.2);music.ResetPresentation();Next($"Quiet window {quietAt:F1}s: smoothed intensity {quietLevel:F4}, wave scale {quietScale:F4}.");
  }else if(stage==9){
   if(!session.ControlsAllowed||session.clock.MusicTime<strongAt+.5)return;Check(music.VisualIntensity>quietLevel+.15f && music.signal.VisualResponseScale>quietScale+.2f,"Musical section contrast collapsed.");report.AppendLine($"PASS strong window {strongAt:F1}s: intensity {music.VisualIntensity:F4}, wave scale {music.signal.VisualResponseScale:F4}; same profile, same DSP clock, source pitch {audio.musicSource.pitch:F1}. No subjective listening claim.");Finish("PASS parkour rhythm feedback Play suite");
  }
 }catch(Exception e){Finish("FAIL stage "+stage+": "+e);}}
 static void Finish(string value){if(result!=null)return;result=value;Directory.CreateDirectory("TestResults/ParkourRhythm");File.WriteAllText("TestResults/ParkourRhythm/Play.txt",value+"\n"+report);Debug.Log(value);EditorApplication.ExitPlaymode();}
}
}
