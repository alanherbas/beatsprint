using System;using System.IO;using System.Collections;using System.Diagnostics;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using Beatsprint.Game;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase093Baseline {
 const string Flag="Phase093.Baseline";
 static Phase093Baseline(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool(Flag,false))return;if(s==PlayModeStateChange.EnteredPlayMode)new GameObject("Import baseline").AddComponent<Phase093BaselineProbe>();if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(0);}};}
 public static void Batch(){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("TestResults/Phase093/Baseline/profile"));EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Beatsprint_Main.unity");AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
}
public sealed class Phase093BaselineProbe:MonoBehaviour {
 IEnumerator Start(){AudioListener.volume=0;yield return null;yield return null;var flow=GameFlowController.Instance;var menu=UnityEngine.Object.FindAnyObjectByType<MainMenuUI>();menu.ShowFree(null);var rows=new System.Text.StringBuilder("pass,firstSongMs,totalMs,frames,busyFrames,entries\n");for(int pass=0;pass<2;pass++){var watch=Stopwatch.StartNew();double first=-1;int frames=0,busy=0;bool finished=false;flow.ImportFolder(Path.GetFullPath("Backups/Phase082Tools/Fixtures"),()=>finished=true);while(!finished){frames++;if(flow.Busy)busy++;if(first<0&&flow.Saves.Data.library.Count>0)first=watch.Elapsed.TotalMilliseconds;yield return null;}rows.AppendLine($"{pass},{first:F3},{watch.Elapsed.TotalMilliseconds:F3},{frames},{busy},{flow.Saves.Data.library.Count}");File.WriteAllText("TestResults/Phase093/Before.csv",rows.ToString());}EditorApplication.ExitPlaymode();}
}
}
