using System;
using System.IO;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class DeadlineHarnessRestoreChecks {
 const string Flag="Beatsprint.DeadlineRestore";static ParkourSession session;static ParkourSettings original;static int stage;static double expires;static string result;
 static DeadlineHarnessRestoreChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false))EditorApplication.QueuePlayerLoopUpdate();};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();original=session.settings;stage=0;result=null;expires=EditorApplication.timeSinceStartup+35;session.motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>().AfterUpdate=Tick;}else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}}
 static void Tick(){try{if(EditorApplication.timeSinceStartup>expires)throw new Exception("Harness test timeout stage "+stage);
  if(stage==0&&session.ControlsAllowed){MusicDeadlineHarnessWindow.Prepare(session,.25f);if(session.settings.enableChaseZone)throw new Exception("Harness did not temporarily disable chase");stage=1;return;}
  if(stage==1&&session.State==ParkourRunState.GameOver){if(session.DeathReason!="MUSIC TIME EXPIRED")throw new Exception("Unexpected loss");session.RestartLevel();if(session.settings!=original||session.chase.settings!=original||session.settings.enableChaseZone!=original.enableChaseZone||session.Checkpoint.index!=0||session.progress.Distance!=0)throw new Exception("Restart kept temporary chase settings");stage=2;return;}
  if(stage==2&&session.ControlsAllowed){if(!session.chase.energyWall.gameObject.activeInHierarchy||!session.settings.enableChaseZone)throw new Exception("Production chase did not reappear");Finish("PASS real-song near-EOF harness -> five-second grace -> timeout -> restart API used by R -> original settings restored, progress zero and Chase Zone visible/active. Same saved recipe, no scene/audio asset changes.\n");}
 }catch(Exception e){Finish("FAIL "+e);}}
 static void Finish(string text){if(result!=null)return;result=text;Directory.CreateDirectory("TestResults/Phase071/ChaseVisibility");File.WriteAllText("TestResults/Phase071/ChaseVisibility/HarnessRestore.txt",text);Debug.Log(text);EditorApplication.ExitPlaymode();}
}
}
