using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ParkourGraphBootstrap {
 public const string Root="Assets/_Beatsprint/ParkourProcedural";
 public const string ConfigPath=Root+"/ParkourWorldConfig.asset";
 public static ParkourWorldConfig Config(){
  Directory.CreateDirectory(Root+"/Modules");AssetDatabase.Refresh();var config=AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(ConfigPath);
  if(config)return config;config=ScriptableObject.CreateInstance<ParkourWorldConfig>();AssetDatabase.CreateAsset(config,ConfigPath);
  var source=ProceduralLevelBaker.Config();
  config.track=AssetDatabase.FindAssets("t:MusicTrackData",new[]{"Assets/_Beatsprint"}).Select(id=>AssetDatabase.LoadAssetAtPath<MusicTrackData>(AssetDatabase.GUIDToAssetPath(id))).First(t=>t&&t.Clip);
  config.analysisProfile=source?source.analysisProfile:null;config.targetDurationSeconds=config.track.Clip.length;
  config.catalog=Enum.GetValues(typeof(ParkourModuleKind)).Cast<ParkourModuleKind>().Select(kind=>{
   var d=ScriptableObject.CreateInstance<ParkourModuleDefinition>();d.name=kind.ToString();d.identifier="parkour.v1."+kind;d.kind=kind;d.rise=kind==ParkourModuleKind.PlatformGap?0:kind==ParkourModuleKind.AscendingRamp||kind==ParkourModuleKind.DescendingRamp?2.4f:kind==ParkourModuleKind.ElevatedPlatform?.8f:.35f;d.gap=kind==ParkourModuleKind.PlatformGap?1.2f:1.6f;
   d.estimatedDifficulty=kind==ParkourModuleKind.WideStraight?.1f:kind==ParkourModuleKind.SteppingPlatforms?.8f:.5f;
   d.requiredCapabilities=ParkourCapabilities.Walk|(kind==ParkourModuleKind.PlatformGap||kind==ParkourModuleKind.SteppingPlatforms||kind==ParkourModuleKind.ElevatedPlatform?ParkourCapabilities.Jump:0)|(kind==ParkourModuleKind.SlideTunnel?ParkourCapabilities.Crouch:0)|(kind==ParkourModuleKind.LedgeClimb?ParkourCapabilities.Climb:0)|(kind==ParkourModuleKind.SplitAndRejoin?ParkourCapabilities.ChooseBranch:0);
   AssetDatabase.CreateAsset(d,Root+"/Modules/"+kind+".asset");return d;
  }).ToArray();EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();return config;
 }
 public static void Probe(){
  var config=Config();var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>("Assets/_Beatsprint/Parkour/ParkourSettings.asset");var watch=System.Diagnostics.Stopwatch.StartNew();var r=ParkourGraphPlanner.Generate(config,settings,config.seed);
  Directory.CreateDirectory("TestResults/Phase06");File.WriteAllText("TestResults/Phase06/FirstGraph.txt",$"PASS pure graph: modules={r.segments.Count}, edges={r.edges.Count}, solids={r.solids.Count}, NOVAS={r.novas.Count}, expected={r.expectedDuration:F3}s target={r.targetDuration:F3}s, minimumLead={r.validation.minimumLead:F3}, generation={watch.Elapsed.TotalMilliseconds:F1}ms, hash={r.fingerprint}\n"+string.Join("\n",r.segments.Select(m=>m.id+" "+m.definition.kind+" "+m.expectedStart.ToString("F1")+"s "+m.intensity.ToString("F2"))));
 }
}
}
