using System;using System.Collections;using System.Linq;using UnityEngine;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator FinalLegacyCases(){
  report.WriteLine("15 actual local tracks: decode/analysis/generation and terminal landing fixture; not human full-course runs. Audio listener muted.");
  flow.Saves.Data.Record("FirstFlow").completed=true;flow.Saves.Save();float previous=0;bool bake=Environment.GetCommandLineArgs().Contains("--bs-legacy-bake");var native=new System.Collections.Generic.List<NativeLegacyDuration>();
  for(int i=0;i<15;i++){
   var level=flow.content.catalog.legacy[i];var entry=DemoPackage.Entry(i+1);
   Need(entry!=null&&DemoBuildProfile.CanOffer(level),"packaged catalog entry "+(i+1));Need(level.difficulty>previous,"difficulty grows "+(i+1));previous=level.difficulty;
   Need(flow.Progression.Unlocked(level),"sequential unlock "+(i+1));var watch=System.Diagnostics.Stopwatch.StartNew();Need(flow.Launch(level,true),"launch "+(i+1));yield return Ready();var s=Session;
   Need(Math.Abs(s.clock.Bpm-entry.bpm)<.001&&Math.Abs(s.clock.Offset-entry.offset)<.001,"author BPM and measured phase "+(i+1));
   Need(flow.Current.recipe.validation.Success&&flow.Current.recipe.novas.Count>0,"valid route with NOVAS "+(i+1));float decodedDuration=s.clock.GetComponent<AudioSource>().clip.length;report.WriteLine($"DURATION {i+1:00} manifest={entry.duration:F6} native={decodedDuration:F6} difference={decodedDuration-entry.duration:F6}");if(bake){entry.duration=decodedDuration;native.Add(new NativeLegacyDuration{number=i+1,duration=decodedDuration,hash=LocalMusicLibrary.FileHash(DemoPackage.Resolve(entry.path))});string temp=DemoPackage.ManifestPath+".tmp";System.IO.File.WriteAllText(temp,JsonUtility.ToJson(DemoPackage.Manifest,true));System.IO.File.Copy(temp,DemoPackage.ManifestPath,true);System.IO.File.Delete(temp);System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(StandaloneVerification.Output),"LegacyNativeDurations.json"),JsonUtility.ToJson(new NativeLegacyDurationReport{entries=native.ToArray()},true));Need(decodedDuration>=20&&float.IsFinite(decodedDuration),"duration calibrated from actual Windows decoder "+(i+1));}else Need(Math.Abs(decodedDuration-entry.duration)<.2,"decoded duration "+(i+1));
   s.SetPaused(true);double at=s.clock.MusicTime;yield return new WaitForSecondsRealtime(.1f);Need(Math.Abs(at-s.clock.MusicTime)<.001,"pause freezes track "+(i+1));s.SetPaused(false);while(!s.ControlsAllowed)yield return null;
   var volume=s.finishDetector.Volume;var feet=volume.WorldCenter;feet.y=volume.origin.y+.03f;
   s.motor.ResetTo(feet,volume.rotation);s.progress.ResetAt(s.progress.route.Length-.5f,feet);s.finishDetector.CheckCurrent();
   yield return Until101(()=>s.State==ParkourRunState.Finished,3,"terminal landing fixture "+(i+1));
   Need(flow.LastResult!=null&&flow.LastResult.victory&&!flow.LastResult.provisional,"canonical victory "+(i+1));Need(flow.Saves.Data.Record(level.id).completed,"completion saved "+(i+1));
   yield return Until101(()=>!flow.VictoryPresentationActive,6,"celebration completed "+(i+1));bool expectedCover=!string.IsNullOrEmpty(entry.coverPath);Need(UnityEngine.Object.FindObjectsByType<AlbumCoverImage>().Any()==expectedCover,"results real cover policy "+(i+1));
   int balance=flow.Saves.Data.earned;flow.Progression.Complete(flow.LastResult);Need(flow.Saves.Data.earned==balance,"rewards cannot duplicate "+(i+1));
   var timing=Beatsprint.Parkour.Generation.ParkourCalibratedTiming.Read(flow.Current.recipe);report.WriteLine($"TIMING estimatedFast={timing?.fastSeconds:F2} typical={timing?.typicalSeconds:F2} mastered={timing?.masteredSeconds:F2}; types={string.Join(",",flow.Current.recipe.segments.Select(m=>m.definition.kind).Distinct())}");report.WriteLine($"LEGACY {i+1:00} bpm={entry.bpm} offsetMs={entry.offset*1000:F1} duration={entry.duration:F3} difficulty={level.difficulty:F2} modules={flow.Current.recipe.segments.Count} prepareAndFixtureSeconds={watch.Elapsed.TotalSeconds:F2} cover={expectedCover}");
   if(i==0||i==9||i==11||i==14)yield return Capture095("Legacy_"+(i+1).ToString("00")+"_Results");yield return Home();
  }
  Need(new SaveService(flow.Saves.DirectoryPath).Data.Record("Legacy_15").completed,"all progression survives save reload");Need(errors==0,"catalog regression no runtime errors");
 }
 [Serializable]sealed class NativeLegacyDurationReport{public NativeLegacyDuration[] entries;}
 [Serializable]sealed class NativeLegacyDuration{public int number;public string hash;public float duration;}
}
}
