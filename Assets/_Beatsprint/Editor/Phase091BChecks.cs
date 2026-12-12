using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
public static class Phase091BChecks {
 public static void Batch(){
  Directory.CreateDirectory("TestResults/Phase091B");var report=new StringBuilder();int passed=0;
  var c=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(Phase091Setup.Root+"/VerticalDemoConfig.asset"));var movement=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);
  foreach(var kind in new[]{ParkourModuleKind.SlideTunnel,ParkourModuleKind.AdvancedParkourCombination})foreach(float width in new[]{4f,8f,12f})foreach(float yaw in new[]{0f,90f,180f,270f})foreach(float y in new[]{0f,12f}){
   var r=Phase091Checks.Empty(c,movement);var wide=c.catalog.First(d=>d.kind==ParkourModuleKind.WideStraight).Snapshot();var entry=ParkourModuleGeometry.Build(r,wide,new Vector3(0,y,0),Quaternion.Euler(0,yaw,0),-1);var spec=c.catalog.First(d=>d.kind==kind).Snapshot();spec.width=width;var mid=ParkourModuleGeometry.Build(r,spec,entry.exitPosition,entry.exitRotation,entry.exit);ParkourModuleGeometry.Build(r,wide,mid.exitPosition,mid.exitRotation,mid.exit);
   foreach(var m in r.segments){m.expectedDuration=ParkourGraphWitness.EstimateModule(r,m)+.8f;r.expectedDuration+=m.expectedDuration;}ParkourGraphWitness.Populate(r,3.5f);r.advanced.budget=ParkourTimePlanning.Evaluate(r,c);r.advanced.budget.enabled=false;var result=ParkourGraphValidator.Validate(r);if(!result.Success)throw new Exception(kind+" width="+width+" yaw="+yaw+" y="+y+": "+result.diagnostic);passed++;report.AppendLine($"PASS {kind}, width={width}, yaw={yaw}, elevation={y}");
   var post=r.solids.First(s=>s.label.Contains("side support"));var original=post.center;post.center+=Vector3.up*.4f;if(ParkourGraphValidator.Validate(r).Success)throw new Exception("Invalid support accepted");post.center=original;passed++;
  }
  File.WriteAllText("TestResults/Phase091B/Geometry.txt",report+"\nAssertions="+passed+" (48 valid posed modules + 48 rejected support mutations)");
  report.Clear();int seeds=0;foreach(float difficulty in new[]{.15f,.45f,.7f,.95f})foreach(int seed in new[]{91,134,2026,910134})foreach(float duration in new[]{60f,125f}){
   c.difficulty=difficulty;c.targetDurationSeconds=duration;var watch=System.Diagnostics.Stopwatch.StartNew();var a=ParkourGraphPlanner.Generate(c,movement,seed);var b=ParkourGraphPlanner.Generate(c,movement,seed);if(a.fingerprint!=b.fingerprint||!a.validation.Success||!ParkourFinishVolume.TryCreate(a,out _,out _))throw new Exception("Seed failed "+seed);seeds++;report.AppendLine($"PASS seed={seed} difficulty={difficulty} duration={duration} attempt={a.attempt} modules={a.segments.Count} novas={a.novas.Count} hash={a.fingerprint} pairedMs={watch.Elapsed.TotalMilliseconds:F1}");File.WriteAllText("TestResults/Phase091B/Seeds.txt",report.ToString());
  }
  report.AppendLine("PASS deterministic pairs="+seeds);File.WriteAllText("TestResults/Phase091B/Seeds.txt",report.ToString());
  report.Clear();foreach(string guid in AssetDatabase.FindAssets("t:ParkourGraphRecipeAsset")){var asset=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(AssetDatabase.GUIDToAssetPath(guid));var r=asset.recipe;if(r.algorithmVersion>=5)continue;string hash=r.ContentHash();var posts=ParkourLegacySlideSupports.Derive(r);if(hash!=r.ContentHash())throw new Exception("Archived recipe changed");report.AppendLine($"{asset.name}: originalHashUnchanged=True supports={posts.Count} canonicalMatch={hash==r.fingerprint}");}
  File.WriteAllText("TestResults/Phase091B/ArchivedRecipes.txt",report.ToString());UnityEngine.Object.DestroyImmediate(c);Debug.Log("PASS Phase091B analytic module assertions="+passed+" seeds="+seeds);
 }
}
}