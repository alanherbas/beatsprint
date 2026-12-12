using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Beatsprint.Game;
using Beatsprint.Parkour;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase091GamePlay {
 const string Flag="Phase091.GamePlay";static bool requested,attached;
 static Phase091GamePlay(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Tick;}
 public static void FreshBatch(){SessionState.SetString("Phase091.GameMode","PracticeHardCurrent");Batch();}
 public static void HardWalkBatch(){SessionState.SetString("Phase091.GameMode","PracticeHardWalk");Batch();}
 public static void FlatWalkBatch(){SessionState.SetString("Phase091.GameMode","FlatWalk");Batch();}
 public static void FlatSprintBatch(){SessionState.SetString("Phase091.GameMode","FlatSprint");Batch();}
 static string Mode=>SessionState.GetString("Phase091.GameMode","PracticeHard");
 public static void Batch(){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("TestResults/Phase091/"+Mode+"/profile"));SessionState.SetBool(Flag,true);SessionState.SetBool("Phase091.Play",true);SessionState.SetString("Phase091.PlayFolder","TestResults/Phase091/"+Mode);SessionState.SetBool("Phase08.Sprint",!Mode.EndsWith("Walk"));SessionState.SetBool("Phase08.Walk",Mode.EndsWith("Walk"));SessionState.SetBool("Phase091.Flat",Mode.StartsWith("Flat"));EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Beatsprint_Main.unity");AutomatedAudioSilence.EnableForBatch();EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredPlayMode){requested=attached=false;}if(state==PlayModeStateChange.ExitingPlayMode)SessionState.SetBool(Flag,false);}
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying||attached)return;var flow=GameFlowController.Instance;if(!flow)return;if(!requested){requested=true;if(Mode.StartsWith("Flat")){var content=UnityEngine.Object.Instantiate(flow.content);content.catalog=UnityEngine.Object.Instantiate(content.catalog);content.catalog.generator=UnityEngine.Object.Instantiate(content.catalog.generator);var c=content.catalog.generator;c.catalog=System.Array.FindAll(c.catalog,d=>d&&d.kind==Beatsprint.Parkour.Generation.ParkourModuleKind.WideStraight);flow.content=content;}flow.Practice(910134,Mode.StartsWith("Flat")?60:125,.7f,true);return;}var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(!session||!session.enabled||session.Attempts==0||!session.GetComponent<GameSessionBridge>()||!session.progress.route.graph||!session.progress.route.graph.Ready)return;attached=true;ParkourGraphPlayChecks.AttachCurrentGame();}
}
}
