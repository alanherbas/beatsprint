using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase091BPhysical {
 const string Flag="Phase091B.Physical";static double timeout;
 static Phase091BPhysical(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(!SessionState.GetBool(Flag,false))return;EditorApplication.QueuePlayerLoopUpdate();if(timeout>0&&EditorApplication.timeSinceStartup>timeout){System.IO.File.AppendAllText("TestResults/Phase091B/Physical.txt","FAIL suite timeout");EditorApplication.Exit(1);}};}
 public static void Batch(){EditorSceneManager.OpenScene(Phase091BSetup.Scene);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);SessionState.SetBool(Flag+".Success",false);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){timeout=EditorApplication.timeSinceStartup+150;new GameObject("Integrity physical fixtures").AddComponent<Beatsprint.Tests.ParkourIntegrityProbe>();}if(state==PlayModeStateChange.EnteredEditMode){bool success=SessionState.GetBool(Flag+".Success",false);SessionState.SetBool(Flag,false);EditorApplication.Exit(success?0:1);}}
}
}
