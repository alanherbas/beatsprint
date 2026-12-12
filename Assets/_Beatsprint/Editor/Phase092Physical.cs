using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase092Physical {
 const string Flag="Phase092.Physical";static double timeout;
 static Phase092Physical(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(!SessionState.GetBool(Flag,false))return;EditorApplication.QueuePlayerLoopUpdate();if(timeout>0&&EditorApplication.timeSinceStartup>timeout){System.IO.File.AppendAllText("TestResults/Phase092/Physical.txt","FAIL suite timeout");EditorApplication.Exit(1);}};}
 public static void Batch(){EditorSceneManager.OpenScene(Phase091BSetup.Scene);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);SessionState.SetBool(Flag+".Success",false);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){timeout=EditorApplication.timeSinceStartup+150;var probe=new GameObject("Integrity physical fixtures").AddComponent<Beatsprint.Tests.ParkourRefinementProbe>();probe.RenderingCheck=Phase092Occlusion.Verify;}if(state==PlayModeStateChange.EnteredEditMode){bool success=SessionState.GetBool(Flag+".Success",false);SessionState.SetBool(Flag,false);EditorApplication.Exit(success?0:1);}}
}
}
