using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
public static class Phase091Batch {
 public static void Run(){
  Phase091Checks.Batch();var source=Phase091Setup.Install();var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);var report=new StringBuilder("seed,difficulty,target,modules,vertical,jumps,climbs,slides,ascent,descent,meanWidth,expected,musicMargin,novas,attempts,ms,result\n");int pass=0,failed=0,repaired=0;
  foreach(float d in new[]{.15f,.45f,.7f,.95f})foreach(int seed in new[]{91,134,2026,910134})foreach(float duration in new[]{60f,125f}){
   var c=UnityEngine.Object.Instantiate(source);c.difficulty=d;c.targetDurationSeconds=duration;var watch=System.Diagnostics.Stopwatch.StartNew();
   try {var r=ParkourGraphPlanner.Generate(c,settings,seed);var repeat=ParkourGraphPlanner.Generate(c,settings,seed);if(r.fingerprint!=repeat.fingerprint)throw new Exception("Nondeterministic");if(!r.validation.Success)throw new Exception(r.validation.diagnostic);if(r.attempt>1)repaired++;pass++;var vertical=r.segments.Count(m=>ParkourVerticalTuning.IsVertical(m.definition.kind));
    report.AppendLine($"{seed},{d},{duration},{r.segments.Count},{vertical},{r.segments.Sum(m=>m.jumps)},{r.segments.Sum(m=>m.climbs)},{r.segments.Sum(m=>m.slides)},{r.edges.Sum(e=>Mathf.Max(0,e.points[1].y-e.points[0].y)):F2},{r.edges.Sum(e=>Mathf.Max(0,e.points[0].y-e.points[1].y)):F2},{r.edges.Average(e=>e.width):F2},{r.expectedDuration:F2},{r.advanced.budget.estimatedTimeMargin:F2},{r.novas.Count},{r.attempt},{watch.Elapsed.TotalMilliseconds:F1},PASS");
   }catch(Exception e){failed++;report.AppendLine($"{seed},{d},{duration},FAIL,{e.Message.Replace(',', ';')}");}finally{UnityEngine.Object.DestroyImmediate(c);}
   File.WriteAllText("TestResults/Phase091/Seeds.csv",report.ToString());
  }
  File.WriteAllText("TestResults/Phase091/Summary.txt",$"valid={pass}; repaired full attempts={repaired}; rejected/failed={failed}; 32 cases, each successful case generated twice. Analytic witnesses, not a PhysX guarantee.\n");if(failed>0)throw new Exception("Some Phase091 seeds failed: "+failed);
  Historical();Debug.Log("PASS Phase091 batch "+pass);
 }
 static void Historical(){int valid=0,preexisting=0;var report=new StringBuilder();foreach(string guid in AssetDatabase.FindAssets("t:ParkourGraphRecipeAsset",new[]{ParkourGraphBootstrap.Root})){string path=AssetDatabase.GUIDToAssetPath(guid);var a=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(path);if(a.recipe.algorithmVersion>=4)continue;string before="Backups/Phase091_Before/ParkourProcedural/"+path.Substring((ParkourGraphBootstrap.Root+"/").Length);if(!File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(before)))throw new Exception("Historical asset bytes changed: "+a.name);if(a.recipe.ContentHash()==a.recipe.fingerprint)valid++;else{preexisting++;report.AppendLine("PREEXISTING hash discrepancy, original asset bytes preserved: "+a.name);}}report.Insert(0,$"Historical original bytes preserved; valid canonical hashes={valid}; pre-existing discrepancies={preexisting}. No recipes rewritten.\n");File.WriteAllText("TestResults/Phase091/Historical.txt",report.ToString());}
}
}