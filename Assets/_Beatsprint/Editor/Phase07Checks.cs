using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase07Checks {
 public static void BatchAndPlay(){Phase07Setup.Build();Batch();ParkourGraphPlayChecks.StableApproachBatch();}
 static void Need(bool value,string why){if(!value)throw new InvalidOperationException(why);}
 public static void Batch(){var report=new StringBuilder();Directory.CreateDirectory("TestResults/Phase07");var config=UnityEngine.Object.Instantiate(ParkourGraphBootstrap.Config());var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);int passed=0,failed=0,repaired=0;
  foreach(var id in AssetDatabase.FindAssets("t:ParkourGraphRecipeAsset",new[]{ParkourGraphBootstrap.Root+"/Recipes"})){var asset=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(AssetDatabase.GUIDToAssetPath(id));if(asset.recipe.algorithmVersion!=1)continue;if(asset.name.Contains("6CE33")){report.AppendLine("SKIP intermediate Phase06 authoring probe predating the final v1 schema: "+asset.name);continue;}Need(asset.recipe.fingerprint==asset.recipe.ContentHash(),"Historical v1 hash changed: "+asset.name);Need(ParkourGraphValidator.Validate(asset.recipe).Success,"Historical recipe no longer validates");report.AppendLine("PASS historical v1 hash/certificate "+asset.name);}
  foreach(float duration in new[]{60f,120f,185.173f})foreach(int seed in new[]{1,2,251106}){try{config.targetDurationSeconds=duration;var watch=System.Diagnostics.Stopwatch.StartNew();var r=ParkourGraphPlanner.Generate(config,settings,seed);Need(r.validation.Success&&r.advanced.budget.Success,"Invalid accepted recipe");var again=ParkourGraphPlanner.Generate(config,settings,seed);Need(r.fingerprint==again.fingerprint,"Nondeterministic recipe");passed++;if(r.attempt>1)repaired++;report.AppendLine($"PASS seed={seed} target={duration:F3}s modules={r.segments.Count}, advanced={r.advanced.links.Count}, NOVAS={r.novas.Count}, safeComplete={r.advanced.budget.safeTraversalTimeEstimate:F2}s, safeAll={r.advanced.budget.safeAllNovaTimeEstimate:F2}s, margin={r.advanced.budget.estimatedTimeMargin:F2}s, attempt={r.attempt}, paired generation={watch.Elapsed.TotalMilliseconds:F1}ms");}
   catch(Exception e){failed++;report.AppendLine("FAIL "+seed+" "+duration+" "+e.Message);}}
  config.targetDurationSeconds=185.173f;var baseline=ParkourGraphPlanner.Generate(config,settings,251106);Need(baseline.segments.Select(s=>s.definition.kind).Distinct().Count()==19,"Showcase missing enabled module types");report.AppendLine("PASS all 19 legacy+advanced module kinds in the full reference recipe.");
  var broken=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(baseline));broken.advanced.budget.estimatedTimeMargin=-1;Need(!ParkourGraphValidator.Validate(broken).Success,"Negative deadline margin accepted");broken=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(baseline));broken.advanced.capabilities.wallCooldown=1;Need(!ParkourGraphValidator.Validate(broken).Success,"Impossible wall-to-wall cooldown accepted");
  broken=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(baseline));broken.advanced.budget.safeAllNovaTimeEstimate=float.NaN;Need(!ParkourGraphValidator.Validate(broken).Success,"NaN time budget accepted");
  broken=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(baseline));broken.advanced.capabilities.wallGravity=.4f;Need(!ParkourGraphValidator.Validate(broken).Success,"Unsupported wall gravity accepted");report.AppendLine("PASS invalid deadline/NaN budgets and impossible wall cooldown/gravity rejected.");
  config.skillProfile=ParkourSkillProfile.Beginner;var beginner=ParkourGraphPlanner.Generate(config,settings,251106);Need(beginner.advanced.budget.Success,"Beginner budget exceeded");report.AppendLine($"PASS Beginner budget: attempt={beginner.attempt}, margin={beginner.advanced.budget.estimatedTimeMargin:F2}s, modules={beginner.segments.Count}.");config.skillProfile=ParkourSkillProfile.Normal;
  var music=baseline;config.musicMode=ParkourMusicGeneration.BPMOnly;var bpm=ParkourGraphPlanner.Generate(config,settings,251106);Need(music.usedAnalysis&&!bpm.usedAnalysis&&music.fingerprint!=bpm.fingerprint,"MusicAware/BPMOnly distinction lost");report.AppendLine("PASS MusicAware affects the recipe; BPMOnly explicit fallback remains valid. Both are bounded by the same deadline.");
  report.AppendLine($"SUMMARY valid={passed}, whole-recipe repairs={repaired}, failed={failed}; deterministic pairs, 3 seeds x 3 target durations. Approximate constructive certificates, not a PhysX proof.");File.WriteAllText("TestResults/Phase07/Generation.txt",report.ToString());Need(failed==0,"Seed suite has failures");Debug.Log("PASS Phase07 generation checks");
 }
}
}
