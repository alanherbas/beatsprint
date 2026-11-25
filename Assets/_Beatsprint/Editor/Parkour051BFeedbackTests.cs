using System;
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
[InitializeOnLoad] public static class Parkour051BFeedbackTests {
 const string Flag="Beatsprint.051B.Feedback";static ParkourSession session;static ParkourMotor motor;static RhythmActionEvaluator evaluator;static ParkourRhythmHud hud;static ParkourActionAudio audio;static ParkourBouncyVisual visual;static AudioSource[] voices;
 static Keyboard keyboard;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int stage,errors,soundIndex,basePlayed,baseCapacity,baseSuppressed,beforeSamples;static bool fired;static float since,landedAt,minScale,maxRecovery,pausedAlpha,maxKick;static double pausedAt,deadline;static string result;static readonly StringBuilder report=new StringBuilder();static System.Reflection.FieldInfo kick;
 static Parkour051BFeedbackTests(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying&&deadline>0&&EditorApplication.timeSinceStartup>deadline)Finish("FAIL timeout stage "+stage);}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Require(bool valid,string message){if(!valid)throw new Exception(message);}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){try{
   session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;evaluator=motor.GetComponent<RhythmActionEvaluator>();audio=motor.GetComponent<ParkourActionAudio>();visual=motor.GetComponent<ParkourBouncyVisual>();hud=UnityEngine.Object.FindAnyObjectByType<ParkourRhythmHud>();session.captureMouse=false;session.chase.settings=UnityEngine.Object.Instantiate(session.settings);session.chase.settings.enableChaseZone=false;
   keyboard=InputSystem.AddDevice<Keyboard>("051B feedback test");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   stage=errors=soundIndex=0;fired=false;result=null;report.Clear();since=Time.time;landedAt=-100;minScale=maxRecovery=1;maxKick=0;deadline=EditorApplication.timeSinceStartup+100;kick=typeof(ParkourOrbitCamera).GetField("landingKick",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
   motor.Landed+=Land;Application.logMessageReceived+=Log;var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }catch(Exception e){Finish("FAIL initialization "+e);}}
  else if(state==PlayModeStateChange.ExitingPlayMode){if(motor)motor.Landed-=Land;Application.logMessageReceived-=Log;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;}
  else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
 static void Land(float speed){landedAt=Time.time;}
 static void Input(){bool jump=stage==1&&Time.time-since>=.15f&&Time.time-since<.22f;InputSystem.QueueStateEvent(keyboard,jump?new KeyboardState(Key.Space):new KeyboardState());InputSystem.Update();}
 static void Next(string label){report.AppendLine("PASS "+label);stage++;since=Time.time;fired=false;}
 static double Error(){double b=(session.clock.MusicTime-session.clock.Offset)/session.clock.BeatDuration;return Math.Abs(b-Math.Round(b))*session.clock.BeatDuration;}
 static void Snapshot(string name){
  var canvas=hud.GetComponent<Canvas>();var mode=canvas.renderMode;var camera=canvas.worldCamera;float plane=canvas.planeDistance;session.SetPaused(true);
  try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=session.view.lens;canvas.planeDistance=.5f;Canvas.ForceUpdateCanvases();VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png","TestResults/Phase051B/"+name+".png",true);}
  finally{canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=plane;Canvas.ForceUpdateCanvases();session.SetPaused(false);}
 }
 static void Tick(){try{
  Require(errors==0,"Runtime error.");maxKick=Mathf.Max(maxKick,(float)kick.GetValue(session.view));
  if(stage==0){if(!session.ControlsAllowed)return;voices=motor.GetComponentsInChildren<AudioSource>();Require(voices.Length==6&&AudioListener.volume==0,"Source pool or automated silent listener missing.");Require(audio.musicSource.clip==session.song.Clip&&audio.musicSource.pitch==1,"Music clip/tempo altered.");Next("Scene has real assigned clips, 6 pooled voices, normal music source, silent test listener only.");}
  else if(stage==1){
   if(Time.time-landedAt<.4f){minScale=Mathf.Min(minScale,visual.visualRoot.localScale.y);maxRecovery=Mathf.Max(maxRecovery,visual.visualRoot.localScale.y);}
   if(Time.time-since<1.2f)return;Require(minScale<.9f&&maxRecovery>1.003f,"No visible landing squash/elastic overshoot: "+minScale+"/"+maxRecovery);Require(motor.transform.lossyScale==Vector3.one&&motor.Body.height==session.settings.standingHeight,"Visual response changed physics.");
   evaluator.ResetEvaluation();hud.Clear();Next($"Real short jump landing: squash min={minScale:F4}, damped overshoot max={maxRecovery:F4}, physics root/capsule unchanged.");}
  else if(stage==2){
   if(!session.ControlsAllowed)return;if(!fired&&Error()<.025){evaluator.Record(ParkourRhythmAction.ClimbComplete);fired=true;since=Time.time;return;}
   if(!fired||Time.time-since<.08)return;Require(evaluator.StyleScore==100&&hud.LastJudgement=="PERFECT"&&hud.judgement.text.Contains("+100")&&hud.total.text.Contains("100")&&hud.VisibleAlpha>.5f,"Visible PERFECT/100 not connected.");Snapshot("PerfectHUD");Next("PERFECT evaluated from current clock, visible +100 and accumulated STYLE100, captured uGUI with camera.");}
  else if(stage==3){
   if(!session.ControlsAllowed)return;if(!fired&&Error()>.075&&Error()<.105){evaluator.Record(ParkourRhythmAction.ClimbComplete);fired=true;since=Time.time;return;}
   if(!fired||Time.time-since<.08)return;Require(evaluator.StyleScore==150&&hud.LastJudgement=="GOOD"&&hud.judgement.text.Contains("+50"),"GOOD score/label incorrect.");Snapshot("GoodHUD");Next("GOOD visible +50, total150; one persistent animated judgement.");}
  else if(stage==4){
   if(!session.ControlsAllowed||Error()<.155)return;evaluator.Record(ParkourRhythmAction.ClimbComplete);Require(evaluator.Last.grade==ParkourRhythmGrade.Free&&evaluator.StyleScore==150&&hud.LastJudgement=="GOOD","FREE awarded/removed points or spammed label.");
   pausedAlpha=hud.VisibleAlpha;beforeSamples=evaluator.Samples;session.SetPaused(true);pausedAt=Time.unscaledTimeAsDouble;Next("FREE remains valid with zero points, no penalty and no judgement spam.");}
  else if(stage==5){evaluator.Record(ParkourRhythmAction.Slide);Require(evaluator.Samples==beforeSamples&&Mathf.Abs(hud.VisibleAlpha-pausedAlpha)<.001f,"Pause queued an action or animated judgement.");if(Time.unscaledTimeAsDouble-pausedAt<.5)return;session.SetPaused(false);Next("0.5s pause freezes judgement and rejects pending actions.");}
  else if(stage==6){if(!session.ControlsAllowed)return;evaluator.enabled=false;evaluator.enabled=true;int score=evaluator.StyleScore,samples=evaluator.Samples;evaluator.Record(ParkourRhythmAction.LedgeGrab);Require(evaluator.Samples==samples+1&&evaluator.StyleScore==score+RhythmActionEvaluator.PointsFor(evaluator.Last.grade),"Evaluator duplicated after enable.");Next("Enable cycle retains exactly one evaluation/award per action.");}
  else if(stage==7){
   if(Time.time-since<.3f)return;var cue=(ParkourSound)soundIndex;int before=audio.Played;Require(audio.PlayCue(cue),"Assigned sound did not play: "+cue);var source=voices.FirstOrDefault(v=>v.isPlaying&&v.clip&&v.clip.name=="Phase051B_"+cue);Require(source&&source.volume>=.15f&&!source.mute&&source.spatialBlend==0&&source.pitch==1,"Sound not routed/audible gain: "+cue);
   report.AppendLine($"PASS source {cue}: clip={source.clip.name}, volume={source.volume:F3}, samples={source.clip.samples}, isPlaying=true (listener muted for test).");Require(audio.Played==before+1,"Sound duplicated.");soundIndex++;since=Time.time;if(soundIndex>=12)Next("All12 persisted original sound assets individually dispatched with nonzero source gain; no outside-speaker playback.");}
  else if(stage==8){
   if(Time.time-since<.3f)return;baseCapacity=audio.CapacityRejected;baseSuppressed=audio.Suppressed;for(int i=0;i<12;i++)audio.PlayCue((ParkourSound)i);audio.PlayCue(ParkourSound.Jump);audio.PlayCue(ParkourSound.Jump);
   Require(audio.ActiveVoiceCount<=6&&audio.CapacityRejected>baseCapacity&&audio.Suppressed>=baseSuppressed+2,"Voice cap/dedup not enforced.");Next("Distinct sound burst respects6 voices; identical sounds suppressed in the same frame and per-type cooldown.");}
  else if(stage==9){
   if(Time.time-since<.35f)return;var cp=UnityEngine.Object.FindObjectsByType<ParkourCheckpoint>(FindObjectsSortMode.None).OrderBy(c=>c.index).First();basePlayed=audio.Played;Require(session.Activate(cp),"Checkpoint activation failed.");Require(audio.LastCue==ParkourSound.Checkpoint&&audio.Played==basePlayed+1,"Checkpoint cue missing.");Require(!session.Activate(cp)&&audio.Played==basePlayed+1,"Checkpoint repeated cue/farmed.");
   motor.ResetTo(session.spawn.position+Vector3.up*4,session.spawn.rotation);session.view.Snap(0);landedAt=-100;Next("Accepted checkpoint plays once; repeated activation supplies no extra cue. Begin actual hard fall.");}
  else if(stage==10){
   if(landedAt<since)return;Require(motor.LastLandingVerticalSpeed>evaluator.settings.hardLandingSfxSpeed&&audio.LastCue==ParkourSound.LandHard || voices.Any(v=>v.isPlaying&&v.clip==evaluator.settings.landHardSfx),"Hard drop did not play hard landing.");Require(maxKick>0&&maxKick<=.22f,"Camera landing impulse not moderate.");basePlayed=audio.Played;session.Die("051B death cue test");Require(audio.LastCue==ParkourSound.Death&&audio.Played==basePlayed+1,"Death sound missing.");Next($"Actual hard fall impact={motor.LastLandingVerticalSpeed:F2}m/s selects LandHard; camera impulse max={maxKick:F3}m; death emits one cue.");}
  else if(stage==11){
   if(session.Attempts<2||!session.ControlsAllowed)return;Require(evaluator.StyleScore==0&&hud.LastJudgement==""&&hud.VisibleAlpha==0,"Respawn retained score/judgement.");Require(audio.VoiceCount==6&&motor.GetComponentsInChildren<AudioSource>().Length==6,"Retry duplicated audio voices.");Next("Death/checkpoint/countdown/respawn resets visible style and voices correctly.");Finish("PASS rhythm HUD elastic landing and assigned gameplay audio suite");}
 }catch(Exception e){Finish("FAIL stage "+stage+": "+e);}}
 static void Finish(string value){if(result!=null)return;result=value;Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/Feedback.txt",value+"\n"+report);Debug.Log(value);EditorApplication.ExitPlaymode();}
}
}
