using System;using System.IO;using System.Linq;using System.Collections;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator DeliveryAudioCases(){
  var manifest=DemoPackage.Manifest;Need(manifest.calibrationRevision==1&&manifest.songs.Length==23,"approved revision and complete 23-song factory catalogue");
  var fixture=JsonUtility.FromJson<RhythmCalibrationData>(File.ReadAllText(Environment.GetEnvironmentVariable("BEATSPRINT_CALIBRATION_FIXTURE")));
  foreach(var v in fixture.songs){float bpm,offset;if(v.id.StartsWith("legacy:")){var e=DemoPackage.Entry(int.Parse(v.id.Split(':')[1]));bpm=e.bpm;offset=e.offset;}else{string hash=v.id.Split(':').Last();var e=manifest.songs.Single(s=>string.Equals(s.contentHash,hash,StringComparison.OrdinalIgnoreCase));bpm=e.bpm;offset=e.offset;}Need(Math.Abs(bpm-v.bpm)<.0001&&Math.Abs(offset*1000-v.offsetMs)<.001,"author calibration exact "+v.id);}
  foreach(var song in manifest.songs){Need(File.Exists(DemoPackage.Resolve(song.path))&&song.duration>0,"portable factory bytes and duration "+song.title);var result=new PreviewAudio();yield return PreviewAudioLoader.Load(DemoPackage.Resolve(song.path),flow.Saves.DirectoryPath,Mathf.Min(30,song.duration*.4f),result,System.Threading.CancellationToken.None);Need(result.clip&&result.error==null,"actual preview decoder "+song.title);Destroy(result.clip);}
  var store=new SaveService(Path.Combine(flow.Saves.DirectoryPath,"migration"));DemoPackage.Seed(store);Need(store.Data.library.Count==23,"clean factory seed complete without developer files");var a=store.Data.library.Single(s=>s.title=="anthems");var c=store.Data.library.Single(s=>s.title=="CSIRAC");a.path="Z:/old-developer/anthems.mp3";c.path="Z:/old-developer/CSIRAC.flac";a.shippedCalibration=0;a.offset=0;DemoPackage.Seed(store);Need(File.Exists(a.path)&&File.Exists(c.path)&&Math.Abs(a.offset-.225)<.0001,"historical entries rebind and apply approved offset");a.bpm=151;DemoPackage.Seed(store);Need(a.bpm==151&&store.Data.library.Count==23,"subsequent user edit preserved and migration idempotent");
  Need(RhythmCalibrationStore.Allowed==Debug.isDebugBuild,"release calibration gate matches build type");if(!Debug.isDebugBuild){Need(!flow.GetComponent<MusicCalibrationScreen>(),"release has no exposed F8 screen component");}
  flow.Free(flow.Saves.Data.library.First(s=>s.title=="4x4"));yield return Until101(()=>flow.EditPreviewPlaying,30,"destination preview audible during real level preparation");Need(flow.PreparingLevel,"preview starts before level entry");yield return Ready();Need(!flow.EditPreviewPlaying,"loading preview releases before gameplay");yield return Home();Need(errors==0,"delivery audio and calibration no runtime errors");
 }
}
}
