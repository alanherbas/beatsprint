using System;
using System.IO;
using Beatsprint.Game;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase08LegacyPhysicalChecks {
 const string Flag="Beatsprint.Phase08.LegacyPhysical";static int stage;static double expires;
 static Phase08LegacyPhysicalChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Tick;}
 public static void Walk01()=>Begin(0,false);public static void Sprint15()=>Begin(14,true);
 static void Begin(int index,bool sprint){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("Temp/Phase08Physical-"+DateTime.UtcNow.Ticks));SessionState.SetInt(Flag+"Index",index);SessionState.SetBool("Phase08.Sprint",sprint);SessionState.SetBool("Phase08.Walk",!sprint);SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene(Phase08Setup.Main);AutomatedAudioSilence.EnableForBatch();EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){stage=0;expires=EditorApplication.timeSinceStartup+240;}else if(state==PlayModeStateChange.ExitingPlayMode){Directory.CreateDirectory("TestResults/Phase08");if(File.Exists("TestResults/Phase06/FullCoursePlay.txt"))File.Copy("TestResults/Phase06/FullCoursePlay.txt","TestResults/Phase08/Legacy"+(SessionState.GetInt(Flag+"Index",0)+1)+"Physical.txt",true);SessionState.SetBool(Flag,false);Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",null);}}
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying)return;EditorApplication.QueuePlayerLoopUpdate();if(stage==0&&GameFlowController.Instance){var flow=GameFlowController.Instance;for(int i=1;i<=4;i++)flow.Saves.Data.Record("Tutorial_"+i).completed=true;for(int i=1;i<=15;i++)flow.Saves.Data.Record("Legacy_"+i.ToString("00")).completed=true;flow.Launch(flow.content.catalog.legacy[SessionState.GetInt(Flag+"Index",0)],true);stage=1;}
  if(stage==1){var s=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(s&&s.ControlsAllowed){s.captureMouse=false;ParkourGraphPlayChecks.AttachCurrentGame();stage=2;}}
  if(EditorApplication.timeSinceStartup>expires){Debug.LogError("Phase08 physical test timeout");EditorApplication.Exit(1);}}
}
}
