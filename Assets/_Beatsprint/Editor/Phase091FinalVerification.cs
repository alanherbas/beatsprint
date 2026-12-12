using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Beatsprint.Game;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
public static class Phase091FinalVerification {
 static void Need(bool value,string message){if(!value)throw new Exception(message);}
 public static void Prepare(){
  Phase091Batch.Run();var c=Phase091Setup.Install();var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);var r=Phase091Demo.Sequence(c,Phase091Demo.Course);var report=new StringBuilder();
  var host=new GameObject("Phase091 route fixture");var graph=host.AddComponent<ParkourGraphRoute>();var asset=ScriptableObject.CreateInstance<ParkourGraphRecipeAsset>();asset.recipe=r;graph.recipeAsset=asset;graph.Prepare();
  var tower=r.segments.First(m=>m.definition.kind==ParkourModuleKind.TowerAscent);var low=r.nodes[tower.entry].position+Vector3.up*.03f;var cursor=r.edges[tower.edges.Last()];var frame=graph.Project(low,cursor.id,cursor.progressEnd,.2f);Need(frame.distance<cursor.progressStart,"Fall onto earlier floor did not lose progress");Need(!graph.PhysicallyOnCursor(low+Vector3.up*25,frame,r.motion.radius),"Unrelated upper floor consumed by chase");report.AppendLine("PASS supported fall reanchors backwards; unrelated upper floor rejected.");UnityEngine.Object.DestroyImmediate(host);UnityEngine.Object.DestroyImmediate(asset);
  foreach(string corruption in new[]{"jump","roof","nova","overlap","deadline","progress"}){var bad=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(r));
   if(corruption=="jump")bad.edges.First(e=>e.action==ParkourTraversalAction.HeldJump).flightSeconds*=1.5f;
   if(corruption=="roof"){var roof=bad.solids.First(s=>s.roof);roof.size.y=.8f;roof.center.y=bad.segments[roof.module].position.y+1.5f;}
   if(corruption=="nova")bad.novas[0].position=bad.solids[0].center;
   if(corruption=="overlap"){var a=bad.solids.First(s=>s.module==0);var b=bad.solids.Last();b.center=a.center;}
   if(corruption=="deadline")bad.advanced.budget.estimatedTimeMargin=-1;
   if(corruption=="progress")bad.edges[0].progressEnd=bad.edges[0].progressStart;
   Need(!ParkourGraphValidator.Validate(bad).Success,"Corrupt recipe accepted: "+corruption);report.AppendLine("PASS rejected "+corruption);
  }
  var comparisons=new StringBuilder("mode,seed,modules,vertical,ascent,jumps,novas,expected\n");
  foreach(string mode in new[]{"PreviousGeometry","BPMOnly","MusicAware"}){var test=UnityEngine.Object.Instantiate(c);test.enableVerticalGeometry=mode!="PreviousGeometry";test.musicMode=mode=="BPMOnly"?ParkourMusicGeneration.BPMOnly:ParkourMusicGeneration.MusicAware;var generated=ParkourGraphPlanner.Generate(test,settings,910134);comparisons.AppendLine($"{mode},910134,{generated.segments.Count},{generated.segments.Count(m=>ParkourVerticalTuning.IsVertical(m.definition.kind))},{generated.edges.Sum(e=>Mathf.Max(0,e.points[1].y-e.points[0].y)):F2},{generated.segments.Sum(m=>m.jumps)},{generated.novas.Count},{generated.expectedDuration:F2}");UnityEngine.Object.DestroyImmediate(test);}
  File.WriteAllText("TestResults/Phase091/Comparison.csv",comparisons.ToString());File.WriteAllText("TestResults/Phase091/NegativeAndRouteChecks.txt",report.ToString());
  string[] historicalReports={"Checks.txt","Legacy.csv","Tempo.csv"};Directory.CreateDirectory("Backups/Phase091_Before/Phase082Reports");foreach(string file in historicalReports){string path="TestResults/Phase082/"+file;if(File.Exists(path))File.Copy(path,"Backups/Phase091_Before/Phase082Reports/"+file,true);}
  Phase082Checks.Batch();Directory.CreateDirectory("TestResults/Phase091/Regression");foreach(string file in historicalReports){string path="TestResults/Phase082/"+file;if(File.Exists(path))File.Copy(path,"TestResults/Phase091/Regression/"+file,true);}
  ParkourWorldBaker.Bake(c,Phase091Setup.DemoScene,r);File.Copy("TestResults/Phase06/BakedScene.txt","TestResults/Phase091/BakedScene.txt",true);
  Debug.Log("PASS Phase091 final analytical, regression and showcase preparation.");
 }
}
}
