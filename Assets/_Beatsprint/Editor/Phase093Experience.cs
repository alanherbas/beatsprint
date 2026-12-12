using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase093Experience {
 const string Flag="Phase093.Editor";static double deadline;
 static Phase093Experience(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode)deadline=EditorApplication.timeSinceStartup+360;if(state==PlayModeStateChange.EnteredEditMode){bool success=SessionState.GetBool("Phase093.Success",false);SessionState.SetBool(Flag,false);EditorApplication.Exit(success?0:1);}};EditorApplication.update+=()=>{if(!SessionState.GetBool(Flag,false))return;EditorApplication.QueuePlayerLoopUpdate();if(deadline>0&&EditorApplication.timeSinceStartup>deadline)EditorApplication.Exit(1);};}
 public static void Batch(){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_OUTPUT",Path.GetFullPath("TestResults/Phase093/EditorAccepted"));Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("TestResults/Phase093/EditorAccepted/profile"));Environment.SetEnvironmentVariable("BEATSPRINT_PREVIEW_SOURCES","");EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Beatsprint_Main.unity");AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);SessionState.SetBool("Phase093.Success",false);EditorApplication.EnterPlaymode();}
}
}
