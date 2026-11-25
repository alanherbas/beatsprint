using System;
using UnityEngine;
namespace Beatsprint {
public struct MusicalFeatures {
 public float rms,energy,normalizedEnergy,gameplayIntensity,visualIntensity,onset,bass,mid,treble;
 public MusicSectionKind section;
}
public static class MusicFeatureLookup {
 public static MusicalFeatures GetFeaturesAtSongTime(MusicAnalysisProfile p,double songTime) {
  if(p==null || p.frames==null || p.frames.Length==0) return default;
  int lo=0,hi=p.frames.Length-1;while(lo<hi) {int mid=(lo+hi+1)/2;if(p.frames[mid].time<=songTime) lo=mid;else hi=mid-1;}
  int next=Math.Min(lo+1,p.frames.Length-1);float blend=next==lo?0:Mathf.Clamp01((float)((songTime-p.frames[lo].time)/(p.frames[next].time-p.frames[lo].time)));
  var f=p.frames[lo];float game=f.energy,visual=f.energy;
  if(p.dynamics!=null && p.dynamics.frames.Length==p.frames.Length) {game=Mathf.Lerp(p.dynamics.frames[lo].gameplayIntensity,p.dynamics.frames[next].gameplayIntensity,blend);visual=Mathf.Lerp(p.dynamics.frames[lo].visualIntensity,p.dynamics.frames[next].visualIntensity,blend);}
  if(p.dynamics!=null && p.dynamics.manual!=null) for(int i=p.dynamics.manual.Length-1;i>=0;i--) {var manual=p.dynamics.manual[i];if(songTime>=manual.start && songTime<manual.end) {game=visual=manual.intensity;break;}}
  float onset=0;int a=0,b=p.onsets.Length-1;
  while(a<=b) {int mid=(a+b)/2;if(p.onsets[mid].time<=songTime) a=mid+1;else b=mid-1;}
  if(b>=0) onset=Mathf.Clamp01(p.onsets[b].strength)*(float)Math.Exp(-Math.Max(0,songTime-p.onsets[b].time)/.12);
  float normalized=p.dynamics!=null && p.dynamics.frames.Length==p.frames.Length?Mathf.Lerp(p.dynamics.frames[lo].normalizedEnergy,p.dynamics.frames[next].normalizedEnergy,blend):f.energy;
  return new MusicalFeatures {rms=f.rms,energy=f.energy,normalizedEnergy=normalized,gameplayIntensity=game,visualIntensity=visual,onset=onset,bass=f.bass,mid=f.mid,treble=f.treble,section=p.SectionAt(songTime,out _)};
 }
}
// Read-only runtime adapter: scene recipe snapshot takes precedence over mutable assets.
[DefaultExecutionOrder(50)]
public sealed class MusicFeatureProvider : MonoBehaviour {
 public BeatClock clock;
 public MusicAnalysisProfileAsset fallbackProfile;
 public MusicAwareExpressiveProfile settings;
 MusicAnalysisProfile profile;
 double lastVisualTime=-1;
 float visualLevel;
 public MusicalFeatures Current {get;private set;}
 public bool UsingAnalysis=>enabled && profile!=null;
 public string ProfileFingerprint=>profile?.fingerprint;
 void Start() {
  var mode=FindAnyObjectByType<ProceduralLevelMode>();
  if(mode && mode.mode==ProceduralLevelMode.LevelMode.ProceduralPrototype && mode.recipeAsset && mode.recipeAsset.recipe.musicPlanning!=null && mode.recipeAsset.recipe.musicPlanning.usedAnalysis)
   profile=JsonUtility.FromJson<MusicAnalysisProfile>(mode.recipeAsset.recipe.musicPlanning.analysisSnapshotJson);
  else if(fallbackProfile) profile=fallbackProfile.profile;
  if(profile!=null && (!profile.Validate(out string reason) || !clock || Math.Abs(profile.bpm-clock.Bpm)>.001 || Math.Abs(profile.beatOffsetSeconds-clock.Offset)>.001)) {Debug.LogWarning("BEATSPRINT visual profile unavailable/incompatible; using live audio.",this);profile=null;}
 }
 public MusicalFeatures GetFeaturesAtSongTime(double time)=>MusicFeatureLookup.GetFeaturesAtSongTime(profile,time);
 void Update() {
  if(clock && clock.IsPlaying) {
   double now=clock.MusicTime;var next=GetFeaturesAtSongTime(now);
   if(lastVisualTime<0 || now<lastVisualTime) visualLevel=next.visualIntensity;
   else {double smoothing=settings?Mathf.Clamp(settings.visualSmoothingSeconds,.05f,1):.18;visualLevel+=(next.visualIntensity-visualLevel)*(float)(1-Math.Exp(-(now-lastVisualTime)/smoothing));}
   next.visualIntensity=visualLevel;Current=next;lastVisualTime=now;
  } else if(clock && clock.State!=BeatClock.MusicState.Paused && (clock.State!=BeatClock.MusicState.Countdown || clock.MusicTime<=0)) {Current=default;lastVisualTime=-1;}
 }
}
}
