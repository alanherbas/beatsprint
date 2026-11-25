using System;
using UnityEngine;
namespace Beatsprint {
public enum ProceduralMusicMode { BPMOnly,MusicAware,MusicAwareExpressive }
[Serializable] public sealed class MusicGameplayParameters {
 [Range(0,1)] public float musicalDifficultyInfluence=.7f;
 [Range(0,1)] public float minimumObstacleDensity=.1f,maximumObstacleDensity=.75f;
 [Range(0,1)] public float buildUpInfluence=.35f,impactInfluence=.2f;
 [Range(.1f,2)] public float planningIntervalSeconds=.5f;
 public void Validate() {
  foreach(float v in new[]{musicalDifficultyInfluence,minimumObstacleDensity,maximumObstacleDensity,buildUpInfluence,impactInfluence})
   if(float.IsNaN(v)||float.IsInfinity(v)||v<0||v>1) throw new ArgumentException("Musical mapping weights/densities must be finite in [0,1].");
  if(maximumObstacleDensity<minimumObstacleDensity || float.IsNaN(planningIntervalSeconds)||float.IsInfinity(planningIntervalSeconds)||planningIntervalSeconds<.1 || planningIntervalSeconds>2) throw new ArgumentException("Invalid musical planning interval/density bounds.");
 }
}
[Serializable] public struct MusicPlanningPoint {
 public float time,end,difficulty,obstacleDensity,complexity,energy,confidence;
 public MusicSectionKind kind;public bool musicAware;
 public float musicalIntensity,targetIntensity,challengesPer8Beats;
}
[Serializable] public sealed class MusicPlanningProfile {
 public const int CurrentVersion=2;
 public int mappingVersion=CurrentVersion;
 public ProceduralMusicMode requestedMode;
 public bool usedAnalysis;
 public string fallbackReason,analysisFingerprint,analysisSnapshotJson,mappingParametersJson;
 public string expressiveSettingsJson;
 public MusicPlanningPoint[] windows=Array.Empty<MusicPlanningPoint>();
}
public static class MusicGameplayMapper {
 public static MusicPlanningProfile Build(ProceduralLevelConfig c) {
  var result=new MusicPlanningProfile {requestedMode=c.musicMode,mappingParametersJson=c.musicGameplay==null?"":JsonUtility.ToJson(c.musicGameplay)};
  if(c.musicMode==ProceduralMusicMode.BPMOnly) {result.fallbackReason="BPMOnly explicitly selected.";return result;}
  if(c.musicGameplay==null) {result.fallbackReason="No musical mapping settings.";return result;}
  try {c.musicGameplay.Validate();} catch(ArgumentException e) {result.fallbackReason="Invalid musical mapping settings: "+e.Message;return result;}
  if(!string.IsNullOrEmpty(c.analysisFailureReason)) {result.fallbackReason="Last analysis failed: "+c.analysisFailureReason;return result;}
  if(!c.enableMusicAwareGeneration) {result.fallbackReason="Music-aware generation disabled.";return result;}
  var p=c.analysisProfile?c.analysisProfile.profile:null;
  if(p==null) {result.fallbackReason="No analysis profile assigned.";return result;}
  if(!p.Validate(out string reason)) {result.fallbackReason=reason;return result;}
  if(p.status!=MusicAnalysisStatus.Complete) {result.fallbackReason="Audio analysis is "+p.status+": "+p.diagnostic;return result;}
  if(Math.Abs(p.bpm-c.bpm)>.0001 || Math.Abs(p.beatOffsetSeconds-c.beatOffsetSeconds)>.0001) {result.fallbackReason="Profile BPM/offset differs from configured song.";return result;}
  if(p.duration+.001<c.trackDurationSeconds) {result.fallbackReason="Profile does not cover the target route duration.";return result;}
  if(!string.IsNullOrEmpty(c.expectedAudioSourceIdentifier) && p.sourceIdentifier!=c.expectedAudioSourceIdentifier) {result.fallbackReason="Profile belongs to a different audio source/import.";return result;}
  if(c.analysisSettings && p.parametersJson!=JsonUtility.ToJson(c.analysisSettings.parameters)) {result.fallbackReason="Analysis settings changed; analyze explicitly again.";return result;}
  bool expressive=c.musicMode==ProceduralMusicMode.MusicAwareExpressive;
  if(expressive && (!c.expressiveSettings || p.dynamics==null || p.dynamics.parametersJson!=JsonUtility.ToJson(c.expressiveSettings.analysis))) {result.fallbackReason="Expressive profile/settings missing or changed; analyze expressive explicitly.";return result;}
  if(expressive) {try {c.expressiveSettings.analysis.Validate();c.expressiveSettings.challenges.Validate();} catch(ArgumentException e) {result.fallbackReason="Invalid expressive settings: "+e.Message;return result;}}
  if(expressive) result.expressiveSettingsJson=JsonUtility.ToJson(c.expressiveSettings);
  result.usedAnalysis=true;result.analysisFingerprint=p.fingerprint;
  result.analysisSnapshotJson=JsonUtility.ToJson(p);
  int count=(int)Math.Ceiling(c.trackDurationSeconds/c.musicGameplay.planningIntervalSeconds);
  result.windows=new MusicPlanningPoint[count];var settings=c.musicGameplay;
  for(int i=0;i<count;i++) {
   float time=i*settings.planningIntervalSeconds;var frame=p.At(time);
   var kind=p.SectionAt(time,out float confidence);float baseline=(float)ProceduralPlanner.DifficultyAt(c,time/c.trackDurationSeconds);
   float target=baseline*(.55f+.75f*frame.energy)+frame.treble*.025f;
   if(kind==MusicSectionKind.RisingEnergy) target+=settings.buildUpInfluence*Math.Min(.2f,Math.Max(0,frame.trend));
   if(kind==MusicSectionKind.Impact) target+=settings.impactInfluence*.15f;
   float difficulty=Clamp(baseline+(target-baseline)*settings.musicalDifficultyInfluence);
   float factor=kind==MusicSectionKind.LowEnergy?.3f:kind==MusicSectionKind.NormalEnergy?.75f:kind==MusicSectionKind.RisingEnergy?.9f:kind==MusicSectionKind.HighEnergy?1.15f:1.2f;
   factor*=.8f+.4f*frame.energy;
   float density=c.obstacleDensity*(1+(factor-1)*settings.musicalDifficultyInfluence);
   density=c.obstacleDensity==0?0:Math.Max(settings.minimumObstacleDensity,Math.Min(settings.maximumObstacleDensity,density));
   float musicalIntensity=frame.energy,targetIntensity=difficulty,opportunities=0;
   if(expressive) {
    var features=MusicFeatureLookup.GetFeaturesAtSongTime(p,time);musicalIntensity=features.gameplayIntensity;
    targetIntensity=Clamp(musicalIntensity*(.65f+.35f*baseline));
    difficulty=Clamp(baseline*.25f+targetIntensity*.75f);
    density=c.obstacleDensity==0?0:Mathf.Lerp(settings.minimumObstacleDensity,settings.maximumObstacleDensity,targetIntensity);
    opportunities=c.expressiveSettings.challenges.targetChallengesPer8Beats[(int)kind];
    // Section hysteresis must not keep quiet tails under a high-pressure quota.
    // Conversely, audible high activity can rise before a sustained label settles.
    var goals=c.expressiveSettings.challenges.targetChallengesPer8Beats;
    if(musicalIntensity<.3f) opportunities=Mathf.Lerp(goals[0]*.6f,goals[0],musicalIntensity/.3f);
    else if(musicalIntensity>.65f && kind!=MusicSectionKind.Impact) opportunities=Math.Max(opportunities,Mathf.Lerp(goals[3]*.8f,goals[3],(musicalIntensity-.65f)/.35f));
   }
   result.windows[i]=new MusicPlanningPoint {time=time,end=Math.Min(c.trackDurationSeconds,time+settings.planningIntervalSeconds),difficulty=difficulty,obstacleDensity=density,
    musicalIntensity=musicalIntensity,targetIntensity=targetIntensity,challengesPer8Beats=opportunities,
    complexity=Clamp(.5f*difficulty+.5f*frame.energy),energy=frame.energy,kind=kind,confidence=confidence,musicAware=true};
  }
  return result;
 }
 public static bool ValidateStored(MusicPlanningProfile p,out string reason) {
  reason="";if(p==null || !p.usedAnalysis) return true;
  if(p.mappingVersion<1 || p.mappingVersion>MusicPlanningProfile.CurrentVersion || p.windows==null || p.windows.Length==0 || string.IsNullOrEmpty(p.analysisSnapshotJson)) {reason="Incomplete musical planning snapshot.";return false;}
  MusicAnalysisProfile analysis;
  try {analysis=JsonUtility.FromJson<MusicAnalysisProfile>(p.analysisSnapshotJson);} catch(ArgumentException e) {reason=e.Message;return false;}
  if(analysis==null || !analysis.Validate(out reason) || analysis.fingerprint!=p.analysisFingerprint) {if(string.IsNullOrEmpty(reason)) reason="Analysis snapshot identity mismatch.";return false;}
  float previous=-1;
  foreach(var point in p.windows) {
   if(float.IsNaN(point.time)||float.IsInfinity(point.time)||point.time<previous||point.end<=point.time||!Unit(point.difficulty)||!Unit(point.obstacleDensity)||!Unit(point.complexity)||!Unit(point.energy)) {reason="Invalid musical planning window.";return false;}previous=point.time;
  }
  return true;
 }
 static bool Unit(float f)=>!float.IsNaN(f)&&!float.IsInfinity(f)&&f>=0&&f<=1;
 public static MusicPlanningPoint At(ProceduralRecipe r,ProceduralLevelConfig c,double time) {
  var p=r.musicPlanning;
  if(p==null || !p.usedAnalysis || p.windows==null || p.windows.Length==0)
   return new MusicPlanningPoint {time=(float)time,difficulty=(float)ProceduralPlanner.DifficultyAt(c,time/c.trackDurationSeconds),obstacleDensity=c.obstacleDensity};
  int low=0,high=p.windows.Length-1;while(low<high) {int mid=(low+high+1)/2;if(p.windows[mid].time<=time) low=mid;else high=mid-1;}return p.windows[low];
 }
 public static double PatternWeight(NovaPatternKind pattern,MusicPlanningPoint p) {
  if(!p.musicAware) return 1;
  if(p.kind==MusicSectionKind.LowEnergy) return pattern==NovaPatternKind.ShortLine || pattern==NovaPatternKind.Formation?2.5:.4;
  if(p.kind==MusicSectionKind.RisingEnergy) return pattern==NovaPatternKind.Staircase || pattern==NovaPatternKind.Arc?2:1;
  if(p.kind==MusicSectionKind.HighEnergy) return pattern==NovaPatternKind.Zigzag || pattern==NovaPatternKind.Slalom?2.5:1;
  if(p.kind==MusicSectionKind.Impact) return pattern==NovaPatternKind.Formation || pattern==NovaPatternKind.Burst?3:1;
  return 1;
 }
 static float Clamp(float f)=>Math.Max(0,Math.Min(1,f));
}
}
