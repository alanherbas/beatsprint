using System;
using System.IO;
using Beatsprint.Game;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase081FirstFlowPlay {
 const string Flag="Phase081.FirstFlow";static int stage;static double expires;
 static Phase081FirstFlowPlay(){EditorApplication.playModeStateChanged+=Change;EditorApplication.update+=Tick;}
 public static void Batch(){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("Temp/FirstFlowPhysical-"+DateTime.UtcNow.Ticks));SessionState.SetBool(Flag,true);SessionState.SetBool("Phase08.Sprint",true);SessionState.SetBool("Phase08.Walk",false);EditorSceneManager.OpenScene(Phase08Setup.Main);AutomatedAudioSilence.EnableForBatch();EditorApplication.EnterPlaymode();}
 static void Change(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){stage=0;expires=EditorApplication.timeSinceStartup+580;}if(state==PlayModeStateChange.ExitingPlayMode){SessionState.SetBool(Flag,false);Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",null);Directory.CreateDirectory("TestResults/Phase081");if(File.Exists("TestResults/Phase06/FullCoursePlay.txt"))File.Copy("TestResults/Phase06/FullCoursePlay.txt","TestResults/Phase081/FirstFlowPhysical.txt",true);if(File.Exists("TestResults/Phase06/PlayTrace.txt"))File.Copy("TestResults/Phase06/PlayTrace.txt","TestResults/Phase081/FirstFlowTrace.txt",true);}}
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying)return;EditorApplication.QueuePlayerLoopUpdate();if(stage==0&&GameFlowController.Instance){GameFlowController.Instance.FirstFlow(false);stage=1;}if(stage==1){var s=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(s&&s.ControlsAllowed){s.captureMouse=false;ParkourGraphPlayChecks.AttachCurrentGame();stage=2;}}if(EditorApplication.timeSinceStartup>expires){Debug.LogError("First Flow physical timeout");EditorApplication.Exit(1);}}
}
}
