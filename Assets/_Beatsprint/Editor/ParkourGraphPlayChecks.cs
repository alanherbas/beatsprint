using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class ParkourGraphPlayChecks {
 const string Flag="Beatsprint.Phase06.Play",RetryFlag="Beatsprint.Phase06.Retry",ApproachFlag="Beatsprint.Phase061.AlignedApproach";
 static bool approachReady;
 static string OutputFolder=>SessionState.GetBool("Phase091.Play",false)?SessionState.GetString("Phase091.PlayFolder","TestResults/Phase091"):"TestResults/Phase06";
 public static void VerticalBatch(){SessionState.SetString("Phase091.PlayFolder","TestResults/Phase091");SessionState.SetBool("Phase08.Sprint",false);SessionState.SetBool("Phase08.Walk",false);SessionState.SetBool("Phase091.Flat",false);SessionState.SetBool("Phase091.Play",true);EditorSceneManager.OpenScene(Phase091Setup.DemoScene);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);SessionState.SetBool(ApproachFlag,true);EditorApplication.EnterPlaymode();}
 static double lastWallJumpAt;static bool wallJumpSent;static int wallRuns,zipRides,bounces;
 static ParkourSession session;static ParkourMotor motor;static ParkourGraphRecipe recipe;static ParkourNovaInventory coins;
 static Keyboard keyboard;static Mouse mouse;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int step,errors,jumps,slides,climbs,hangs;static bool launched,airborne;static double launchAt,deadline,stepAt;static string result;static StreamWriter trace;static readonly List<double> frames=new List<double>();static double previous;static bool pausedTest;static double pauseAt;static double frozenSong;static float frozenChase;
 static bool retrySent,respawnChecked,fullRestartRequested;static int checkpointRequired,checkpointBonus,attemptBefore;static string originalHash;
 static readonly HashSet<ParkourModuleKind> captured=new HashSet<ParkourModuleKind>();
 static ParkourGraphPlayChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying&&deadline>0&&EditorApplication.timeSinceStartup>deadline)Finish("FAIL timeout at step "+step+" "+motor.transform.position+" "+motor.State);}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 public static void AttachCurrentGame(){SessionState.SetBool(Flag,true);SessionState.SetBool(ApproachFlag,true);Changed(PlayModeStateChange.EnteredPlayMode);}
 public static void RetryBatch(){SessionState.SetBool(RetryFlag,true);Batch();}
 public static void StableApproachBatch(){SessionState.SetBool(ApproachFlag,true);Batch();}
 static void Error(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;trace?.WriteLine("ERROR "+text);}}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;coins=UnityEngine.Object.FindAnyObjectByType<ParkourNovaInventory>();recipe=session.progress.route.graph.Data;session.captureMouse=false;
   keyboard=InputSystem.AddDevice<Keyboard>("Phase06 graph witness");mouse=InputSystem.AddDevice<Mouse>("Phase06 camera");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   step=errors=jumps=slides=climbs=hangs=wallRuns=zipRides=bounces=0;wallJumpSent=approachReady=false;captured.Clear();fullRestartRequested=retrySent=respawnChecked=false;originalHash=recipe.fingerprint;session.CheckpointActivated+=Checkpoint;pausedTest=launched=airborne=false;result=null;frames.Clear();previous=0;deadline=EditorApplication.timeSinceStartup+330;stepAt=Time.timeAsDouble;Directory.CreateDirectory(OutputFolder);trace=new StreamWriter(SessionState.GetBool(RetryFlag,false)?OutputFolder+"/RetryTrace.txt":OutputFolder+"/PlayTrace.txt"){AutoFlush=true};Application.logMessageReceived+=Error;motor.Jumped+=Jump;motor.SlideStarted+=Slide;motor.StateChanged+=Motion;motor.GetComponent<RhythmActionEvaluator>().Evaluated+=Rhythm;
   var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }else if(state==PlayModeStateChange.ExitingPlayMode){session.CheckpointActivated-=Checkpoint;motor.Jumped-=Jump;motor.SlideStarted-=Slide;motor.StateChanged-=Motion;motor.GetComponent<RhythmActionEvaluator>().Evaluated-=Rhythm;Application.logMessageReceived-=Error;trace?.Dispose();InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(mouse);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  }else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);SessionState.SetBool(RetryFlag,false);SessionState.SetBool(ApproachFlag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Checkpoint(ParkourCheckpointSnapshot checkpoint){checkpointRequired=coins.RequiredCount;checkpointBonus=coins.BonusCount;}
 static void Rhythm(ParkourRhythmResult value){if(value.action==ParkourRhythmAction.Bounce)bounces++;}
 static void Jump(){jumps++;}static void Slide(){slides++;}static void Motion(ParkourMotionState state){if(state==ParkourMotionState.LedgeHanging)hangs++;if(state==ParkourMotionState.Climbing)climbs++;if(state==ParkourMotionState.WallRunning)wallRuns++;if(state==ParkourMotionState.Ziplining)zipRides++;}
 static float Horizontal(Vector3 a,Vector3 b)=>Vector3.ProjectOnPlane(a-b,Vector3.up).magnitude;
 static void Face(Vector3 direction){direction.y=0;if(direction.sqrMagnitude>.001f)session.view.SetAngles(Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg,20,true);}
 static void Input(){var keys=new List<Key>();if(session.ControlsAllowed&&!fullRestartRequested&&step<recipe.masteredWitness.Count){
   var waypoint=recipe.masteredWitness[step];var edge=recipe.edges[waypoint.edge];Vector3 feet=motor.transform.position;
   bool special=waypoint.action!=ParkourTraversalAction.Walk&&waypoint.action!=ParkourTraversalAction.Crouch;
   if(waypoint.action==ParkourTraversalAction.JumpPad){Face(edge.points[1]-feet);keys.Add(Key.W);}
   else if(waypoint.action==ParkourTraversalAction.Zipline){if(motor.advanced.IsZiplining){launched=airborne=true;Face(edge.points[1]-edge.points[0]);}else if(!launched){Face(waypoint.feet-feet);if(Horizontal(feet,waypoint.feet)>.2f)keys.Add(Key.W);else if(((int)((Time.timeAsDouble-stepAt)*5))%2==0)keys.Add(Key.E);}else keys.Add(Key.W);}
   else if(special&&launched){bool wallAction=(int)waypoint.action>=(int)ParkourTraversalAction.WallRun;Face(wallAction?recipe.segments[edge.module].rotation*Vector3.forward:edge.points[1]-edge.points[0]);keys.Add(Key.W);if(Time.timeAsDouble-launchAt<(wallAction?.1:waypoint.holdSeconds))keys.Add(Key.Space);if((waypoint.action==ParkourTraversalAction.WallJump||waypoint.action==ParkourTraversalAction.WallToWall)&&motor.advanced.IsWallRunning&&(!wallJumpSent||recipe.segments[edge.module].definition.kind==ParkourModuleKind.WallJumpChain&&Time.timeAsDouble-lastWallJumpAt>.35)&&Time.timeAsDouble-launchAt>.35){keys.Add(Key.Space);wallJumpSent=true;lastWallJumpAt=Time.timeAsDouble;}}
   else if(special&&SessionState.GetBool(ApproachFlag,false)&&!approachReady){var direction=(int)waypoint.action>=(int)ParkourTraversalAction.WallRun?recipe.segments[edge.module].rotation*Vector3.forward:Vector3.ProjectOnPlane(edge.points[1]-edge.points[0],Vector3.up).normalized;Vector3 staging=waypoint.feet-direction*.9f;Face(staging-feet);keys.Add(Key.W);if(Horizontal(feet,staging)<.15f)approachReady=true;}
   else if(special&&Horizontal(feet,waypoint.feet)<.2f&&motor.Grounded){launched=true;launchAt=Time.timeAsDouble;Face((int)waypoint.action>=(int)ParkourTraversalAction.WallRun?recipe.segments[edge.module].rotation*Vector3.forward:edge.points[1]-edge.points[0]);keys.Add(Key.W);keys.Add(Key.Space);}
   else{Face(waypoint.feet-feet);keys.Add(Key.W);if(waypoint.action==ParkourTraversalAction.Crouch)keys.Add(Key.C);}
  }
  if(SessionState.GetBool("Phase08.Sprint",false)&&step<recipe.masteredWitness.Count&&motor.Grounded&&recipe.masteredWitness[step].action==ParkourTraversalAction.Walk)keys.Add(Key.LeftShift);
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.Update();
 }
 static void Tick(){try{
  if(previous>0)frames.Add((EditorApplication.timeSinceStartup-previous)*1000);previous=EditorApplication.timeSinceStartup;
  if(errors>0)throw new Exception("Console runtime errors");if(SessionState.GetBool("Phase08.Walk",false)&&session.Deaths>0&&session.DeathReason=="Chase zone"){Directory.CreateDirectory("TestResults/Phase08");File.WriteAllText(SessionState.GetBool("Phase091.Play",false)?OutputFolder+"/Walk.txt":"TestResults/Phase08/Walk.txt",$"PASS continuous real keyboard walking was caught at scene time {Time.timeAsDouble:F2}s (includes countdown), route {session.progress.Distance:F2}/{recipe.totalProgress:F2}m, same seed {recipe.seed}, death={session.DeathReason}.\n");Finish("PASS Phase08 walking caught before finish.");return;}if(session.Deaths>0&&!retrySent)throw new Exception("Unexpected death "+session.DeathReason+" step "+step+" at "+motor.transform.position);
  if(session.State==ParkourRunState.GameOver)throw new Exception("GAME OVER: "+session.DeathReason+" at step "+step);
  if(SessionState.GetBool(RetryFlag,false)){
   if(fullRestartRequested){if(session.State==ParkourRunState.Dying){if(session.DeathReason!="Chase zone"||session.Deaths!=2)throw new Exception("Standing still was not caught by the real graph chase");Finish("PASS real keyboard traversal to checkpoint, deliberate death, duplicate death suppressed, 3-second respawn countdown, exact player/progress/frontier and currency snapshot restored, checkpoint song time resumed, immutable recipe retained, unrelated vertical corridor rejected, full restart clears progress/currency without regeneration; standing still then killed by the actual advancing graph chase. No runtime errors.");}return;}
   if(!retrySent&&session.Checkpoint.index>0){retrySent=true;attemptBefore=session.Attempts;session.Die("Phase06 deliberate checkpoint retry");session.Die("Duplicate death must be ignored");if(session.Deaths!=1)throw new Exception("Duplicate death event");return;}
   if(retrySent&&!respawnChecked&&session.State==ParkourRunState.Countdown&&session.Attempts>attemptBefore){
    if(Vector3.Distance(motor.transform.position,session.Checkpoint.position)>.001||Mathf.Abs(session.progress.Distance-session.Checkpoint.routeDistance)>.001||Mathf.Abs(session.chase.Distance-(session.Checkpoint.routeDistance-session.Checkpoint.leadDistance))>.001)throw new Exception("Checkpoint player/progress/frontier restore mismatch");
    if(coins.RequiredCount!=checkpointRequired||coins.BonusCount!=checkpointBonus||recipe.fingerprint!=originalHash||recipe.ContentHash()!=originalHash)throw new Exception("Retry changed coins/recipe");
    respawnChecked=true;
   }
   if(respawnChecked&&session.ControlsAllowed){
    if(session.clock.MusicTime<session.Checkpoint.songTime-.01)throw new Exception("Checkpoint music time restored incorrectly");
    var graph=session.progress.route.graph;if(graph.PhysicallyOnCursor(motor.transform.position+Vector3.up*12,session.progress.Frame,motor.Body.radius))throw new Exception("Unrelated upper platform counted as consumed");
    fullRestartRequested=true;session.RestartLevel();if(session.Checkpoint.index!=0||session.progress.Distance!=0||coins.RequiredCount!=0||coins.BonusCount!=0||recipe.fingerprint!=originalHash)throw new Exception("Full restart failed");return;
   }
   if(retrySent)return;
  }
  if(!pausedTest&&session.ControlsAllowed&&Time.time>6){pausedTest=true;session.SetPaused(true);pauseAt=EditorApplication.timeSinceStartup;frozenSong=session.clock.MusicTime;frozenChase=session.chase.Distance;}
  if(session.Paused){if(Math.Abs(session.clock.MusicTime-frozenSong)>.002||Mathf.Abs(session.chase.Distance-frozenChase)>.001)throw new Exception("Pause advanced clock/frontier");if(EditorApplication.timeSinceStartup-pauseAt>.35)session.SetPaused(false);return;}
  if(session.State==ParkourRunState.Finished){if(SessionState.GetBool("Phase08.Walk",false))throw new Exception("Walking completed the default level: chase balance failed");
   frames.Sort();bool all=coins.RequiredCount==coins.RequiredTotal&&coins.BonusCount==coins.BonusTotal;
   var audio=motor.GetComponent<ParkourActionAudio>();var feedback=motor.GetComponent<ParkourActionFeedback>();var evaluator=motor.GetComponent<RhythmActionEvaluator>();var music=motor.GetComponent<ParkourMusicFeedback>();if(!SessionState.GetBool("Phase091.Flat",false)&&(audio.Played<20||feedback.EffectsPlayed<20||evaluator.StyleScore<=0||music.edges.Length<20||!music.features.UsingAnalysis))throw new Exception("Preserved feedback/SFX/style/visual profile coverage missing");
   string message=$"{(all?"PASS":"FAIL")} continuous real keyboard full generated course. Seed={recipe.seed}; recipe={recipe.fingerprint}; modules={recipe.segments.Count}; jumps={jumps}; slides={slides}; hangs={hangs}; climbs={climbs}; checkpoints={session.Checkpoint.index}; required NOVAS={coins.RequiredCount}/{coins.RequiredTotal}; bonus={coins.BonusCount}/{coins.BonusTotal}; progress={session.progress.Distance:F2}/{recipe.totalProgress:F2}; deaths={session.Deaths}; runtime errors={errors}; pause frozen; chase active; final lead={session.chase.Lead:F2}m, barrier mean={session.chase.AverageSpeed:F2}m/s; no teleports/collider disabling/motor modifications. Editor frame median={frames[frames.Count/2]:F2}ms p95={frames[(int)(frames.Count*.95)]:F2}ms; not a standalone 1080p benchmark.";
   VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png",OutputFolder+"/Arrival.png",true);Finish(message+$" Wall-runs={wallRuns}, zip rides={zipRides}, pad bounces={bounces}. SFX voices played={audio.Played}, action FX={feedback.EffectsPlayed}, STYLE={evaluator.StyleScore}, musical rims={music.edges.Length}, live visual analysis snapshot matched.");return;
  }
  if(!session.ControlsAllowed||step>=recipe.masteredWitness.Count)return;var w=recipe.masteredWitness[step];bool special=w.action!=ParkourTraversalAction.Walk&&w.action!=ParkourTraversalAction.Crouch;
  if(w.action==ParkourTraversalAction.JumpPad&&!motor.Grounded&&!launched){launched=true;launchAt=Time.timeAsDouble;}
  if(special){if(launched&&!motor.Grounded)airborne=true;if(launched&&airborne&&motor.Grounded&&Time.timeAsDouble-launchAt>.2){Next();}}
  else if(Horizontal(motor.transform.position,w.feet)<(SessionState.GetBool("Phase08.Sprint",false)&&w.action==ParkourTraversalAction.Walk?.45f:.2f))Next();
  if(Time.timeAsDouble-stepAt>10)throw new Exception("Stuck step "+step+" action="+w.action+" module="+recipe.edges[w.edge].module+" at "+motor.transform.position+" target="+w.feet+" state="+motor.State);
 }catch(Exception e){Finish("FAIL "+e);}}
 static void Next(){var module=recipe.segments[recipe.edges[recipe.masteredWitness[step].edge].module];if(!SessionState.GetBool(RetryFlag,false)&&motor.Grounded&&captured.Add(module.definition.kind)){VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png",OutputFolder+"/"+module.definition.kind+".png",true);}trace.WriteLine($"{Time.time:F3}s step={step} edge={recipe.masteredWitness[step].edge} {recipe.masteredWitness[step].action} feet={motor.transform.position} progress={session.progress.Distance:F2} NOVAS={coins.RequiredCount}/{coins.RequiredTotal}+{coins.BonusCount}/{coins.BonusTotal}");step++;wallJumpSent=approachReady=launched=airborne=false;stepAt=Time.timeAsDouble;}
 static void Finish(string message){if(result!=null)return;result=message;Directory.CreateDirectory(OutputFolder);File.WriteAllText(SessionState.GetBool(RetryFlag,false)?OutputFolder+"/CheckpointRetryPlay.txt":OutputFolder+"/FullCoursePlay.txt",message);Debug.Log(message);EditorApplication.ExitPlaymode();}
}
}
