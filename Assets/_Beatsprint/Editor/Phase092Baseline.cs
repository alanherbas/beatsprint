using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Beatsprint.Game;
namespace Beatsprint.Editor {
public static class Phase092Baseline {
 public static void Batch(){Directory.CreateDirectory("TestResults/Phase092");var report=new StringBuilder("source,reference,estimated,error,confidence,milliseconds,candidates\n");foreach(float bpm in new[]{90f,110f,120f,134f,137f,145f,180f}){var t=OfflineTempoEstimator.Analyze(new Phase082Checks.PulseSource(bpm));Row(report,"synthetic",bpm,t);}var wav=AssetDatabase.FindAssets("freak_it t:AudioClip").Select(AssetDatabase.GUIDToAssetPath).First(p=>p.EndsWith(".wav",StringComparison.OrdinalIgnoreCase));using(var pcm=new WavePcmSource(wav))Row(report,"freak_it",134,OfflineTempoEstimator.Analyze(pcm));var root=Path.Combine(Application.persistentDataPath,"BeatsprintGameV1");var save=new SaveService(root);var song=save.Data.library.FirstOrDefault(s=>s.manualBpm&&Math.Abs(s.bpm-137)<.01&&s.tempo!=null&&Math.Abs(s.tempo.bpm-165)<.01);if(song!=null&&File.Exists(song.path)){string pcmPath=Path.GetExtension(song.path).Equals(".wav",StringComparison.OrdinalIgnoreCase)?song.path:Path.Combine(root,"audio-cache",song.contentHash+".wav");if(File.Exists(pcmPath))using(var pcm=new WavePcmSource(pcmPath))Row(report,"user-reference-137",137,OfflineTempoEstimator.Analyze(pcm));else report.AppendLine("user-reference-137,PCM cache unavailable; read-only source preserved");}File.WriteAllText("TestResults/Phase092/TempoBefore.csv",report.ToString());Debug.Log("PASS baseline measurement saved");}
 static void Row(StringBuilder s,string name,float reference,TempoEstimate t){s.AppendLine($"{name},{reference},{t.bpm},{Math.Abs(t.bpm-reference):F3},{t.confidence:F3},{t.milliseconds:F1},{string.Join("/",t.candidates.Select(x=>x.ToString("F2")))}");File.WriteAllText("TestResults/Phase092/TempoBefore.csv",s.ToString());}
}
}