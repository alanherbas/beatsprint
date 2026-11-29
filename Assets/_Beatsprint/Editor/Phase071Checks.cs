using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase071Checks {
 public static void BuildAndPlay(){Phase071Setup.Build();Batch();ParkourGraphPlayChecks.StableApproachBatch();}
 static void Need(bool value,string why){if(!value)throw new Exception(why);}
 public static void Batch(){var report=new StringBuilder();Directory.CreateDirectory("TestResults/Phase071");var config=UnityEngine.Object.Instantiate(ParkourGraphBootstrap.Config());var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);int valid=0,repaired=0;
  foreach(var id in AssetDatabase.FindAssets("t:ParkourGraphRecipeAsset",new[]{ParkourGraphBootstrap.Root+"/Recipes"})){var a=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(AssetDatabase.GUIDToAssetPath(id));if(a.recipe.algorithmVersion>ParkourGraphRecipe.CurrentVersion||a.name.Contains("6CE33"))continue;Need(a.recipe.ContentHash()==a.recipe.fingerprint,"Historical hash changed: "+a.name);Need(ParkourGraphValidator.Validate(a.recipe).Success,"Historical recipe rejected "+a.name);report.AppendLine("PASS historical hash/certificate "+a.name);}
  foreach(int seed in new[]{1,2,251106})foreach(float duration in new[]{90f,185.173f}){config.targetDurationSeconds=duration;var r=ParkourGraphPlanner.Generate(config,settings,seed);var again=ParkourGraphPlanner.Generate(config,settings,seed);Need(r.fingerprint==again.fingerprint&&r.validation.Success,"Determinism or route failed");valid++;if(r.attempt>1)repaired++;report.AppendLine($"PASS seed={seed}, target={duration:F1}, modules={r.segments.Count}, chain={r.segments.Count(m=>m.definition.kind==ParkourModuleKind.WallJumpChain)}, bidirectional={r.segments.Count(m=>m.definition.kind==ParkourModuleKind.ZiplineBidirectional)}, NOVAS={r.novas.Count}, margin={r.advanced.budget.estimatedTimeMargin:F2}, attempt={r.attempt}");}
  var p=config.chasePressureSettings.parameters;foreach(float rate in new[]{0f,-2f,3f}){float lead=22,speed=3.5f,t=0,sum=0;while(lead>0&&t<60){speed=ChasePressureModel.Step(p,speed,lead,rate,3.8f,2.8f,1.25f,false,.02f);lead+=(rate-speed)*.02f;sum+=speed*.02f;t+=.02f;}report.AppendLine($"PRESSURE playerRate={rate:F1}m/s catch={t:F2}s meanSpeed={sum/t:F2}m/s initialLead=22m expectedRate=3.8m/s");Need(rate>0||t<15,"Still/backtracking pressure too weak");}
  report.AppendLine($"SUMMARY valid={valid}, repairedRecipes={repaired}, failures=0; mathematical/constructive checks, not a guarantee of human/PhysX traversal.");File.WriteAllText("TestResults/Phase071/Generation.txt",report.ToString());Debug.Log("PASS Phase071 planning/pressure checks");
 }
}
}
