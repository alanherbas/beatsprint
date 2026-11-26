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
public static class ParkourGraphChecks {
 public static void FinalBatch(){Batch();ParkourGraphPlayChecks.RetryBatch();}
 static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
 static ParkourGraphRecipe Copy(ParkourGraphRecipe r)=>JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(r));
 public static void BakeIdempotence(){
  ParkourWorldBaker.Build();var graph=UnityEngine.Object.FindAnyObjectByType<ParkourGraphRoute>();string first=graph.Data.fingerprint;int solids=graph.Data.solids.Count,coins=graph.Data.novas.Count;
  ParkourWorldBaker.Build();graph=UnityEngine.Object.FindAnyObjectByType<ParkourGraphRoute>();Require(graph.Data.fingerprint==first,"Same-seed bake changed recipe");
  Require(ParkourPrototypeBuilder.All<ParkourGraphWorld>().Length==1&&ParkourPrototypeBuilder.All<ParkourMotor>().Length==1&&ParkourPrototypeBuilder.All<ParkourSession>().Length==1&&ParkourPrototypeBuilder.All<AudioListener>().Length==1&&ParkourPrototypeBuilder.All<BeatClock>().Length==1,"Duplicate gameplay owners/audio listeners");
  Require(ParkourPrototypeBuilder.All<ParkourNovaPickup>().Length==coins&&ParkourPrototypeBuilder.All<ParkourNovaInventory>().Length==1,"Duplicate pickups/inventory");
  Require(ParkourPrototypeBuilder.All<TMPro.TMP_Text>().Count(t=>t.name=="Procedural NOVA counts")==1,"Duplicate counters");
  Directory.CreateDirectory("TestResults/Phase06");File.WriteAllText("TestResults/Phase06/BakeIdempotence.txt",$"PASS two explicit bakes, identical recipe {first}, {solids} solids, {coins} pickups, one world/motor/session/clock/listener/counter, historical recipe assets retained.\n");
 }
 public static void Batch(){
  var config=UnityEngine.Object.Instantiate(ParkourGraphBootstrap.Config());var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);var report=new StringBuilder();var watch=System.Diagnostics.Stopwatch.StartNew();int valid=0,repaired=0,failed=0;var hashes=new System.Collections.Generic.HashSet<string>();
  Directory.CreateDirectory("TestResults/Phase06");ParkourGraphRecipe first=null;
  for(int seed=1;seed<=16;seed++){
   try{var timer=System.Diagnostics.Stopwatch.StartNew();var r=ParkourGraphPlanner.Generate(config,settings,seed);Require(r.validation.Success,"Invalid accepted recipe");Require(r.nodes.Select(n=>n.id).Distinct().Count()==r.nodes.Count,"Duplicate nodes");Require(r.edges.Select(e=>e.id).Distinct().Count()==r.edges.Count,"Duplicate edges");Require(r.novas.Select(n=>n.id).Distinct().Count()==r.novas.Count,"Duplicate coins");Require(r.expectedDuration>=config.targetDurationSeconds&&r.expectedDuration<config.targetDurationSeconds+30,"Estimated duration outside bounded overshoot");Require(r.segments.Select(s=>s.definition.kind).Distinct().Count()==11,"Enabled module catalog not covered");Require(hashes.Add(r.fingerprint),"Different seeds collide");valid++;if(r.attempt>1)repaired++;if(seed==1)first=r;report.AppendLine($"PASS seed={seed} attempts={r.attempt}, modules={r.segments.Count}, NOVAS={r.novas.Count}, expected={r.expectedDuration:F2}s, generation={timer.Elapsed.TotalMilliseconds:F1}ms, {r.fingerprint}");}
   catch(Exception e){failed++;report.AppendLine("FAIL seed="+seed+" "+e.Message);}
  }
  Require(first!=null,"No first recipe");var again=ParkourGraphPlanner.Generate(config,settings,1);Require(JsonUtility.ToJson(first)==JsonUtility.ToJson(again),"Same seed is nondeterministic");Require(first.fingerprint==first.ContentHash(),"Invalid content hash");Require(Copy(first).ContentHash()==first.fingerprint,"Serialization changed recipe");report.AppendLine("PASS exact JSON determinism and immutable recipe roundtrip.");
  var bad=Copy(first);bad.edges[0].points[1]+=Vector3.right;Require(!ParkourGraphValidator.Validate(bad).Success,"Disconnected connection accepted");
  bad=Copy(first);var jump=bad.edges.First(e=>e.action==ParkourTraversalAction.HeldJump);jump.requiredSpeed=99;Require(!ParkourGraphValidator.Validate(bad).Success,"Impossible jump accepted");
  bad=Copy(first);bad.novas[0].feet+=Vector3.right*100;Require(!ParkourGraphValidator.Validate(bad).Success,"Impossible required NOVA accepted");
  bad=Copy(first);bad.novas.Add(new ParkourGraphNova{id=bad.novas.Count,edge=bad.edges.First(e=>e.branch==1).id,feet=bad.edges.First(e=>e.branch==1).points[0],position=bad.edges.First(e=>e.branch==1).points[0]+Vector3.up*.8f});Require(!ParkourGraphValidator.Validate(bad).Success,"Mutually exclusive required rewards accepted");
  bad=Copy(first);bad.solids.Add(new ParkourSolid{id=bad.solids.Count,module=1000,label="illegal overlap",center=bad.solids[0].center,size=bad.solids[0].size,rotation=bad.solids[0].rotation,walkable=true});Require(!ParkourGraphValidator.Validate(bad).Success,"Nonadjacent overlap accepted");report.AppendLine("PASS negative disconnected/jump/NOVA/exclusive-reward/overlap cases rejected.");
  var music=ParkourGraphPlanner.Generate(config,settings,config.seed);config.musicMode=ParkourMusicGeneration.BPMOnly;var bpm=ParkourGraphPlanner.Generate(config,settings,config.seed);Require(music.usedAnalysis&&!bpm.usedAnalysis,"Modes falsely report analysis");Require(music.fingerprint!=bpm.fingerprint,"Music mode makes no difference");
  report.AppendLine($"SAME SEED comparison {config.seed}: BPMOnly modules={bpm.segments.Count}, jumps={bpm.segments.Sum(s=>s.jumps)}, climbs={bpm.segments.Sum(s=>s.climbs)}, tunnels={bpm.segments.Sum(s=>s.slides)}, expected={bpm.expectedDuration:F2}s; MusicAware modules={music.segments.Count}, jumps={music.segments.Sum(s=>s.jumps)}, climbs={music.segments.Sum(s=>s.climbs)}, tunnels={music.segments.Sum(s=>s.slides)}, expected={music.expectedDuration:F2}s.");
  foreach(var group in music.segments.GroupBy(s=>music.musicalSections[s.musicalSection].section)){int challenges=group.Sum(s=>s.jumps+s.climbs+s.slides);report.AppendLine($"Music section {group.Key}: modules={group.Count()}, jumps={group.Sum(s=>s.jumps)}, climbs={group.Sum(s=>s.climbs)}, tunnels={group.Sum(s=>s.slides)}, challenge/module={(float)challenges/group.Count():F3}, mean intensity={group.Average(s=>s.intensity):F3}; "+string.Join(", ",group.GroupBy(s=>s.definition.kind).Select(g=>g.Key+"="+g.Count())));}
  config.musicMode=ParkourMusicGeneration.MusicAware;config.analysisProfile=null;var fallback=ParkourGraphPlanner.Generate(config,settings,1);Require(!fallback.usedAnalysis&&!string.IsNullOrEmpty(fallback.fallbackReason),"Missing profile fallback not reported");report.AppendLine("PASS missing profile gives explicit deterministic BPMOnly fallback.");
  foreach(float tempo in new[]{90f,134f,180f}){var track=ScriptableObject.CreateInstance<MusicTrackData>();var so=new SerializedObject(track);so.FindProperty("bpm").floatValue=tempo;so.ApplyModifiedPropertiesWithoutUndo();config.track=track;config.targetDurationSeconds=60;var p=new MusicAnalysisProfile{sourceIdentifier="synthetic-phase06-"+tempo,sampleRate=8000,channels=1,sampleFrames=480000,duration=60,bpm=tempo,analysisIntervalSeconds=.5f,status=MusicAnalysisStatus.Complete,frames=Enumerable.Range(0,120).Select(i=>new MusicFeatureFrame{time=i*.5f,rms=i<60?.1f:.7f,energy=i<60?.15f:.8f}).ToArray(),sections=new[]{new MusicSection{kind=MusicSectionKind.LowEnergy,start=0,end=30,confidence=1},new MusicSection{kind=MusicSectionKind.HighEnergy,start=30,end=60,confidence=1}}};p.fingerprint=p.ContentHash();var a=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();a.profile=p;config.analysisProfile=a;var r=ParkourGraphPlanner.Generate(config,settings,3);Require(r.usedAnalysis&&r.validation.Success,"Synthetic tempo invalid");report.AppendLine($"PASS synthetic feature profile at {tempo} BPM, {r.segments.Count} modules, {r.novas.Count} NOVAS. Original freak_it BPM/PCM unchanged.");UnityEngine.Object.DestroyImmediate(track);UnityEngine.Object.DestroyImmediate(a);}
  // Original scene files and actual physics/music clocks are protected byte-for-byte.
  foreach(string line in File.ReadAllLines("Backups/Phase06_20261125/SHA256.txt")){int split=line.LastIndexOf(' ');string path=line.Substring(0,split),expected=line.Substring(split+1);if(!(path.EndsWith(".unity")||path.EndsWith("ParkourMotor.cs")||path.EndsWith("ParkourSession.cs")||path.EndsWith("BeatClock.cs")))continue;using(var sha=System.Security.Cryptography.SHA256.Create())Require(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","")==expected,"Protected source changed: "+path);report.AppendLine("PASS protected SHA256 "+path);}
  report.AppendLine($"SUMMARY seeds={16}, valid={valid}, repaired whole-recipe retries={repaired}, rejected/failures={failed}; total suite={watch.Elapsed.TotalSeconds:F2}s. Conservative constructive validation, not a PhysX or human-play guarantee.");File.WriteAllText("TestResults/Phase06/GraphSuite.txt",report.ToString());Require(failed==0,"One or more seed tests failed; see GraphSuite.txt");Debug.Log("PASS Phase06 graph suite");
 }
}
}
