using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase061Checks {
 public static void SetupAndBatch(){ParkourNovaVisualAuthor.Apply();ParkourNovaVisualAuthor.Apply();Batch();}
 static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
 public static void Batch(){
  var scene=EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();var recipe=session.progress.route.graph.Data;var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Beatsprint/Prefabs/NovaStar.asset");var report=new StringBuilder();
  Check(recipe.ContentHash()==recipe.fingerprint,"Recipe altered by visual/slide setup");var coins=UnityEngine.Object.FindObjectsByType<ParkourNovaPickup>(FindObjectsInactive.Include);Check(coins.Length==recipe.novas.Count,"Wrong NOVA count");
  foreach(var pickup in coins){var d=recipe.novas[pickup.id];Check(Vector3.Distance(pickup.transform.position,d.position)<.0001f,"NOVA gameplay position moved");Check(pickup.transform.localScale==Vector3.one&&Mathf.Abs(pickup.GetComponent<SphereCollider>().radius-.55f)<.0001f,"Collection collider scaled");var visual=pickup.GetComponent<ParkourNovaVisual>();Check(visual&&visual.model.GetComponent<MeshFilter>().sharedMesh==mesh&&visual.model.localScale.y<.9f,"Original mesh or modest visual scale missing");Check(pickup.transform.Cast<Transform>().All(c=>c.name!="Star arm"),"Cross placeholder survived");}
  Check(session.settings.enableSlopeSliding,"Slope slide not enabled");var original=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);Check(!original.enableSlopeSliding,"Legacy settings changed");
  foreach(var line in File.ReadAllLines("Backups/Phase061_20261125/SHA256.txt")){int split=line.LastIndexOf(' ');string path=line.Substring(0,split);if(!(path.EndsWith(".unity")&&!path.EndsWith("Parkour_Procedural.unity")||path.EndsWith("NovaStar.asset")||path.EndsWith("Nova_Yellow.mat")||path.EndsWith("NOVA.prefab")))continue;using(var sha=System.Security.Cryptography.SHA256.Create())Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","")==line.Substring(split+1),"Protected scene/original NOVA changed: "+path);}
  report.AppendLine($"PASS {coins.Length} original NovaStar meshes, visual-only scale, fixed .55m triggers and exact recipe positions; immutable recipe {recipe.fingerprint}; original scenes/prefab/mesh/material unchanged.");
  var config=UnityEngine.Object.Instantiate(ParkourGraphBootstrap.Config());var track=ScriptableObject.CreateInstance<MusicTrackData>();config.track=track;config.targetDurationSeconds=185.173f;config.musicMode=ParkourMusicGeneration.MusicAware;
  var byType=new System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<float>>();
  foreach(string type in new[]{"Low","Rising","High","Alternating"}){
   var profile=new MusicAnalysisProfile{sourceIdentifier="synthetic-section-"+type,sampleRate=8000,channels=1,sampleFrames=1600000,duration=200,bpm=134,analysisIntervalSeconds=.5f,status=MusicAnalysisStatus.Complete,frames=Enumerable.Range(0,400).Select(i=>{float t=i*.5f;float energy=type=="Low"?.15f:type=="High"?.85f:type=="Rising"?Mathf.Lerp(.2f,.85f,t/200):(t%40<20?.15f:.85f);return new MusicFeatureFrame{time=t,rms=energy*.5f,energy=energy,bass=energy*.8f,mid=energy*.7f,treble=energy*.5f};}).ToArray()};
   profile.sections=Enumerable.Range(0,10).Select(i=>new MusicSection{start=i*20,end=(i+1)*20,confidence=1,kind=type=="Low"?MusicSectionKind.LowEnergy:type=="High"?MusicSectionKind.HighEnergy:type=="Rising"?MusicSectionKind.RisingEnergy:i%2==0?MusicSectionKind.LowEnergy:MusicSectionKind.HighEnergy}).ToArray();profile.fingerprint=profile.ContentHash();var asset=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();asset.profile=profile;config.analysisProfile=asset;byType[type]=new System.Collections.Generic.List<float>();
   foreach(int seed in new[]{101,251106,2026}){var timer=System.Diagnostics.Stopwatch.StartNew();var r=ParkourGraphPlanner.Generate(config,original,seed);Check(r.usedAnalysis&&r.validation.Success,"Synthetic section failed validation: "+type);int actions=r.segments.Sum(s=>s.jumps+s.climbs+s.slides);float frequency=actions/r.expectedDuration*60;byType[type].Add(frequency);report.AppendLine($"{type} seed={seed} durationTarget={config.targetDurationSeconds:F3}s modules={r.segments.Count}, gaps={r.segments.Count(s=>s.definition.kind==ParkourModuleKind.PlatformGap)}, climbs={r.segments.Sum(s=>s.climbs)}, slides={r.segments.Sum(s=>s.slides)}, ascending={r.segments.Count(s=>s.definition.kind==ParkourModuleKind.AscendingRamp)}, stepped={r.segments.Count(s=>s.definition.kind==ParkourModuleKind.SteppingPlatforms)}, elevationTravel={r.edges.Sum(e=>Mathf.Abs(e.points[1].y-e.points[0].y)):F2}m, meanDifficulty={r.segments.Average(s=>s.difficulty):F3}, estimated={r.expectedDuration:F2}s, actions/min={frequency:F3}, attempts={r.attempt}, time={timer.Elapsed.TotalMilliseconds:F1}ms; "+string.Join(",",r.segments.GroupBy(s=>s.definition.kind).Select(g=>g.Key+"="+g.Count())));
    if(type=="Alternating")foreach(var group in r.segments.GroupBy(s=>r.musicalSections[s.musicalSection].section))report.AppendLine($"  Alternating {group.Key}: modules={group.Count()}, actions={group.Sum(s=>s.jumps+s.climbs+s.slides)}, intensity={group.Average(s=>s.intensity):F3}");
   }UnityEngine.Object.DestroyImmediate(asset);
  }
  float low=byType["Low"].Average(),high=byType["High"].Average();report.AppendLine($"MEASURED high/low actions per estimated minute: {high:F3}/{low:F3} = {high/Mathf.Max(.01f,low):F3}x. Same 3 seeds, target duration, capabilities, difficulty and full-catalog variety rule. Difficulty scalar itself remains progression-based; musical contrast enters selection weights, not arbitrary physical hazards. These are synthetic feature profiles, not claims of recognizing real drops.");
  Directory.CreateDirectory("TestResults/Phase061");File.WriteAllText("TestResults/Phase061/EditorAndMusic.txt",report.ToString());Check(high>low*1.5f,"Insufficient high/low contrast; inspect mapper before changing generation");
  UnityEngine.Object.DestroyImmediate(track);UnityEngine.Object.DestroyImmediate(config);Debug.Log("PASS Phase061 scene integrity and synthetic musical contrast.");
 }
}
}
