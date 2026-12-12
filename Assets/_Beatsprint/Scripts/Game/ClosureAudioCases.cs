using System;using System.Linq;using System.Collections;using UnityEngine;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator ClosureAudioCases(){
  report.WriteLine("Windows audio transport fixtures; original generated PCM. Listener muted: audible transition review remains manual.");
  var profile=ShellAudioProfile.Current;var menu=AudioClip.Create("QA menu original",48000*10,1,48000,false);var clip=AudioClip.Create("QA preview original",48000*12,1,48000,false);
  profile.menu=menu;profile.menuBpm=110;profile.menuOffsetSeconds=.125f;
  yield return new WaitForSecondsRealtime(.6f);
  var shell=flow.GetComponentsInChildren<AudioSource>().Single(a=>a.gameObject.name=="Menu and results audio");
  Need(shell.isPlaying&&shell.loop,"single persistent menu source loops assigned clip");
  double expected=(shell.timeSamples/(double)menu.frequency-.125)*110/60;
  Need(Math.Abs(flow.PresentationBeat-expected)<.08,"menu visuals use actual audio cursor BPM and offset");
  var track=ScriptableObject.CreateInstance<MusicTrackData>();track.Configure(clip,"Synthetic preview","Beatsprint QA",137,.2f);
  flow.PreviewSelection(track);yield return new WaitForSecondsRealtime(1);
  var preview=flow.GetComponentsInChildren<AudioSource>().Single(a=>a.gameObject.name=="Song edit preview");
  Need(preview.isPlaying&&!shell.isPlaying,"preview owns audibility; menu cursor suspended");
  expected=(preview.timeSamples/(double)clip.frequency-.2)*137/60;
  Need(Math.Abs(flow.PresentationBeat-expected)<.08,"preview visuals follow selected 137 BPM and original clip time");
  for(int i=0;i<8;i++)flow.PreviewSelection(track);
  yield return new WaitForSecondsRealtime(.8f);
  Need(flow.GetComponentsInChildren<AudioSource>().Count(a=>a.isPlaying)==1,"rapid selection cancels stale sessions without stacking");
  flow.StopEditPreview();yield return new WaitForSecondsRealtime(.5f);
  Need(shell.isPlaying&&!preview.isPlaying,"leaving preview resumes menu without duplicate source");
  var settings=ScriptableObject.CreateInstance<ParkourRhythmFeelSettings>();
  Need(Math.Abs(settings.EffectivePerfectWindow-.056)<.00001&&settings.EffectivePerfectWindow<settings.goodWindow,"PERFECT grows twelve percent; GOOD stays wider");
  var precise=RhythmActionEvaluator.EvaluateAt(ParkourRhythmAction.Jump,.054,120,0,settings.EffectivePerfectWindow,settings.goodWindow);
  var good=RhythmActionEvaluator.EvaluateAt(ParkourRhythmAction.Jump,.08,120,0,settings.EffectivePerfectWindow,settings.goodWindow);
  Need(precise.grade==ParkourRhythmGrade.Perfect&&good.grade==ParkourRhythmGrade.Good,"new timing boundary awards correct distinct grades");
  LegacyRhythmProfile.Resolve(1,120,.125f,out float bpm,out float offset);
  Need(bpm==120&&Math.Abs(offset-.125)<.00001,"absent calibration preserves supplied track values");
  profile.menu=null;yield return null;Need(!shell.isPlaying,"missing menu asset falls back to silence without error");
  Destroy(track);Destroy(settings);Destroy(menu);Destroy(clip);Need(errors==0,"audio fixture produces no critical runtime errors");
 }
}
}
