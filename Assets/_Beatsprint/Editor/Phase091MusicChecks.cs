using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
public static class Phase091MusicChecks {
 public static void Batch(){
  var source=Phase091Setup.Install();var movement=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);var csv=new StringBuilder("bpm,profile,seed,difficulty,modules,vertical,jumpsPerMinute,ascent,meanWidth,expected,attempts,ms\n");int valid=0,failed=0;float low=0,high=0;
  foreach(int bpm in new[]{90,134,180})foreach(string type in new[]{"Low","High","Rising","Alternating"})foreach(float difficulty in new[]{.15f,.7f})foreach(int seed in new[]{91,2026}){
   var c=UnityEngine.Object.Instantiate(source);var track=ScriptableObject.CreateInstance<MusicTrackData>();track.Configure(null,"Synthetic "+type,"Beatsprint test",bpm,0);c.track=track;c.targetDurationSeconds=90;c.enableMusicDeadline=false;c.difficulty=difficulty;
   var profile=new MusicAnalysisProfile{sourceIdentifier="phase091-synthetic-"+type,sampleRate=8000,channels=1,sampleFrames=1600000,duration=200,bpm=bpm,analysisIntervalSeconds=.5f,status=MusicAnalysisStatus.Complete,frames=Enumerable.Range(0,400).Select(i=>{float energy=type=="Low"?.15f:type=="High"?.85f:type=="Rising"?Mathf.Lerp(.2f,.85f,i/400f):i%80<40?.15f:.85f;return new MusicFeatureFrame{time=i*.5f,rms=energy*.5f,energy=energy,bass=energy,mid=energy*.7f,treble=energy*.5f};}).ToArray(),sections=Enumerable.Range(0,10).Select(i=>new MusicSection{start=i*20,end=(i+1)*20,confidence=1,kind=type=="Low"?MusicSectionKind.LowEnergy:type=="High"?MusicSectionKind.HighEnergy:type=="Rising"?MusicSectionKind.RisingEnergy:i%2==0?MusicSectionKind.LowEnergy:MusicSectionKind.HighEnergy}).ToArray()};profile.fingerprint=profile.ContentHash();var asset=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();asset.profile=profile;c.analysisProfile=asset;
   try{var watch=System.Diagnostics.Stopwatch.StartNew();var r=ParkourGraphPlanner.Generate(c,movement,seed);if(!r.usedAnalysis||!r.validation.Success)throw new Exception("Synthetic profile ignored/invalid");float rate=r.segments.Sum(m=>m.jumps+m.climbs+m.slides)*60/r.expectedDuration;if(type=="Low")low+=rate;if(type=="High")high+=rate;valid++;csv.AppendLine($"{bpm},{type},{seed},{difficulty},{r.segments.Count},{r.segments.Count(m=>ParkourVerticalTuning.IsVertical(m.definition.kind))},{rate:F3},{r.edges.Sum(e=>Mathf.Max(0,e.points[1].y-e.points[0].y)):F2},{r.edges.Average(e=>e.width):F2},{r.expectedDuration:F2},{r.attempt},{watch.Elapsed.TotalMilliseconds:F1}");}
   catch(Exception e){failed++;csv.AppendLine($"{bpm},{type},{seed},{difficulty},FAIL,{e.Message.Replace(',', ';')}");}
   finally{UnityEngine.Object.DestroyImmediate(c);UnityEngine.Object.DestroyImmediate(track);UnityEngine.Object.DestroyImmediate(asset);}File.WriteAllText("TestResults/Phase091/SyntheticMusic.csv",csv.ToString());
  }
  File.WriteAllText("TestResults/Phase091/SyntheticSummary.txt",$"valid={valid}; failed={failed}; high/low action-rate aggregate={high/Mathf.Max(.01f,low):F3}x. Same seeds and target duration; 90/134/180 BPM; synthetic feature profiles, not recognition of real song structure.\n");if(failed>0||high<=low*1.25f)throw new Exception("Synthetic contrast/validity failed.");
  Debug.Log("PASS Phase091 musical contrast "+valid);
 }
}
}
