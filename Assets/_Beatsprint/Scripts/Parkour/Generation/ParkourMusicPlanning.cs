using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Phrase-level association for AUTHORING. This never advances playback or the player.
public static class ParkourMusicPlanning {
 public static MusicAnalysisProfile Resolve(ParkourWorldConfig config,out string fallback){
  fallback="BPMOnly selected";if(config.musicMode==ParkourMusicGeneration.BPMOnly)return null;
  var profile=config.analysisProfile?config.analysisProfile.profile:null;
  if(profile==null){fallback="No precomputed music profile; BPM-only fallback.";return null;}
  if(!profile.Validate(out string reason)){fallback="Invalid analysis: "+reason;return null;}
  if(profile.status!=MusicAnalysisStatus.Complete || Math.Abs(profile.bpm-config.track.Bpm)>.001 || Math.Abs(profile.beatOffsetSeconds-config.track.BeatOffsetSeconds)>.001){fallback="Profile status/BPM/offset incompatible; BPM-only fallback.";return null;}
  if(config.track.Clip&&(profile.sampleFrames!=config.track.Clip.samples||profile.sampleRate!=config.track.Clip.frequency||profile.channels!=config.track.Clip.channels)){fallback="Profile PCM metadata differs from clip; BPM-only fallback.";return null;}
#if UNITY_EDITOR
  if(config.track.Clip&&!string.IsNullOrEmpty(UnityEditor.AssetDatabase.GetAssetPath(config.track.Clip))){string path=UnityEditor.AssetDatabase.GetAssetPath(config.track.Clip),guid=UnityEditor.AssetDatabase.AssetPathToGUID(path);if(!profile.sourceIdentifier.StartsWith(guid+":"+SourceHash(path)+":",StringComparison.Ordinal)){fallback="Analysis belongs to a different/changed audio file; BPM-only fallback.";return null;}}
#endif
  fallback="";return profile;
 }
#if UNITY_EDITOR
 static string cachedPath,cachedHash;static long cachedStamp,cachedLength;
 static string SourceHash(string path){var info=new System.IO.FileInfo(path);if(path==cachedPath&&info.LastWriteTimeUtc.Ticks==cachedStamp&&info.Length==cachedLength)return cachedHash;using(var stream=System.IO.File.OpenRead(path))using(var sha=System.Security.Cryptography.SHA256.Create())cachedHash=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");cachedPath=path;cachedStamp=info.LastWriteTimeUtc.Ticks;cachedLength=info.Length;return cachedHash;}
#endif
 public static MusicalSectionPlan Phrase(MusicAnalysisProfile profile,float time,ParkourWorldConfig config){
  float seconds=(float)(config.phraseBeats*60/config.track.Bpm);int phrase=Mathf.Max(0,Mathf.FloorToInt((time-(float)config.track.BeatOffsetSeconds)/seconds));float start=Mathf.Max(0,(float)config.track.BeatOffsetSeconds+phrase*seconds),end=start+seconds;
  float sum=0;for(int i=0;i<8;i++)sum+=profile!=null?MusicFeatureLookup.GetFeaturesAtSongTime(profile,start+(i+.5f)*seconds/8).gameplayIntensity:.4f;
  float intensity=sum/8;MusicSectionKind section=profile!=null?profile.SectionAt(start+seconds*.5f,out _):MusicSectionKind.NormalEnergy;
  // Relative intensity remains useful if heuristic labels are less expressive.
  if(profile!=null&&section==MusicSectionKind.NormalEnergy)section=intensity<.28f?MusicSectionKind.LowEnergy:intensity>.64f?MusicSectionKind.HighEnergy:section;
  return new MusicalSectionPlan{phrase=phrase,start=start,end=end,intensity=intensity,section=section};
 }
 public static float Weight(ParkourModuleKind kind,MusicalSectionPlan phrase,float difficulty){
  bool complex=kind==ParkourModuleKind.SteppingPlatforms||kind==ParkourModuleKind.LedgeClimb||kind==ParkourModuleKind.SlideTunnel||kind==ParkourModuleKind.ElevatedPlatform||(int)kind>=(int)ParkourModuleKind.WallRunLeft;
  if(phrase.section==MusicSectionKind.LowEnergy)return complex?.12f:kind==ParkourModuleKind.WideStraight?6:2;
  if(phrase.section==MusicSectionKind.RisingEnergy)return kind==ParkourModuleKind.AscendingRamp||kind==ParkourModuleKind.SteppingPlatforms?4:complex?1.6f:1;
  if(phrase.section==MusicSectionKind.HighEnergy||phrase.section==MusicSectionKind.Impact)return complex?Mathf.Lerp(2,4,difficulty):kind==ParkourModuleKind.WideStraight?.15f:1;
  return complex?Mathf.Lerp(.6f,1.5f,difficulty):1.4f;
 }
}
}
