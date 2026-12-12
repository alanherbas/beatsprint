using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Beatsprint.Game;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class Phase092cBaseline {
 const string Flag="Phase092c.Baseline";
 static Phase092cBaseline(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool(Flag,false))return;if(s==PlayModeStateChange.EnteredPlayMode)new GameObject("Latency baseline").AddComponent<Phase092cBaselineProbe>();if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(0);}};}
 public static void Batch(){Environment.SetEnvironmentVariable("BEATSPRINT_TEST_SAVE",Path.GetFullPath("TestResults/Phase092c/baseline/profile"));EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Beatsprint_Main.unity");AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
}
public sealed class Phase092cBaselineProbe:MonoBehaviour {
 IEnumerator Start(){AudioListener.volume=0;Application.runInBackground=true;var report=new System.Text.StringBuilder("format,pass,stage,milliseconds\n");var sources=System.Text.RegularExpressions.Regex.Matches(File.ReadAllText("TestResults/Phase092c/PrivateSources.json"),"\"(\\.[a-z0-9]+)\"\\s*:\\s*\"([^\"]+)\"");
 foreach(System.Text.RegularExpressions.Match source in sources){string ext=source.Groups[1].Value,path=System.Text.RegularExpressions.Regex.Unescape(source.Groups[2].Value);if(!AudioFileLoader.Supported(path)){report.AppendLine(ext+",0,unsupported,0");continue;}for(int pass=0;pass<2;pass++){var watch=Stopwatch.StartNew();double last=0;string stage="read/hash";var audio=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Path.GetFullPath("TestResults/Phase092c/baseline/profile"),audio,status=>{string next=status.StartsWith("Preparando reprodu")?"clip":status.StartsWith("Preparando audio")?"PCM export":status.StartsWith("Decodificando")||status.StartsWith("Cargando")?"decode":"read/hash";if(next==stage)return;double now=watch.Elapsed.TotalMilliseconds;report.AppendLine($"{ext},{pass},{stage},{now-last:F3}");last=now;stage=next;});report.AppendLine($"{ext},{pass},{stage},{watch.Elapsed.TotalMilliseconds-last:F3}");if(audio.clip){var player=gameObject.AddComponent<AudioSource>();player.clip=audio.clip;player.Play();yield return null;report.AppendLine($"{ext},{pass},play-ready,{watch.Elapsed.TotalMilliseconds:F3}");player.Stop();Destroy(player);Destroy(audio.clip);}else report.AppendLine(ext+","+pass+",failed,0");File.WriteAllText("TestResults/Phase092c/LatencyBefore.csv",report.ToString());yield return null;}}
 EditorApplication.ExitPlaymode();}
}
}
