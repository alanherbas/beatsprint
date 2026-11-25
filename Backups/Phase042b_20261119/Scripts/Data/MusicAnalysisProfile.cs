using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
namespace Beatsprint {
public enum MusicSectionKind { LowEnergy,NormalEnergy,RisingEnergy,HighEnergy,Impact }
public enum MusicSectionOrigin { Automatic,Manual }
public enum MusicAnalysisStatus { Complete,Silent,TooShort,Failed }
[Serializable] public struct MusicFeatureFrame {
 public float time,rms,energy,bass,mid,treble,flux,contextEnergy,trend;
}
[Serializable] public struct MusicOnset {public float time,strength;}
[Serializable] public struct MusicImpact {public float time,duration,confidence;}
[Serializable] public struct MusicSection {
 public MusicSectionKind kind;public float start,end,confidence;public MusicSectionOrigin origin;
}
[Serializable] public sealed class MusicAnalysisProfile {
 public const int CurrentVersion=1;
 public int algorithmVersion=CurrentVersion,sampleRate,channels,sampleFrames;
 public string sourceIdentifier,sourceName,pcmReader,parametersJson,fingerprint;
 public string timeConvention="Seconds from audio file start; beat n = offset + n * 60 / BPM. Never DSP timestamps.";
 public float duration,bpm,beatOffsetSeconds,analysisIntervalSeconds;
 public MusicAnalysisStatus status;public string diagnostic;
 public MusicFeatureFrame[] frames=Array.Empty<MusicFeatureFrame>();
 public MusicOnset[] onsets=Array.Empty<MusicOnset>();
 public MusicImpact[] impacts=Array.Empty<MusicImpact>();
 public MusicSection[] sections=Array.Empty<MusicSection>();
 public MusicSectionKind SectionAt(double time,out float confidence) {
  // Last manual correction wins, and overrides both automatic sections and impacts.
  for(int i=sections.Length-1;i>=0;i--) if(sections[i].origin==MusicSectionOrigin.Manual && time>=sections[i].start && time<sections[i].end) {confidence=sections[i].confidence;return sections[i].kind;}
  foreach(var impact in impacts) if(time>=impact.time && time<impact.time+impact.duration) {confidence=impact.confidence;return MusicSectionKind.Impact;}
  foreach(var s in sections) if(time>=s.start && time<s.end) {confidence=s.confidence;return s.kind;}
  confidence=0;return MusicSectionKind.NormalEnergy;
 }
 public MusicFeatureFrame At(double time) {
  if(frames==null || frames.Length==0) return default;
  int lo=0,hi=frames.Length-1;
  while(lo<hi) {int mid=(lo+hi+1)/2;if(frames[mid].time<=time) lo=mid;else hi=mid-1;}
  return frames[lo];
 }
 public string ContentHash() {
  string old=fingerprint;fingerprint="";string json;
  try {json=JsonUtility.ToJson(this);} finally {fingerprint=old;}
  using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(json))).Replace("-","");
 }
 public bool Validate(out string reason) {
  reason="";
  if(algorithmVersion!=CurrentVersion || string.IsNullOrEmpty(sourceIdentifier) || frames==null || frames.Length==0 || sections==null || sections.Length==0 || onsets==null || impacts==null || !Finite(duration) || duration<=0 || sampleRate<=0 || channels<1 || channels>8 || !Finite(bpm) || bpm<=0 || !Finite(beatOffsetSeconds) || !Finite(analysisIntervalSeconds) || analysisIntervalSeconds<=0) {reason="Incomplete analysis metadata/arrays.";return false;}
  float previous=-1;
  foreach(var f in frames) {
   if(!Finite(f.time) || f.time<previous || f.time>duration || !Finite(f.rms) || f.rms<0 || !Unit(f.energy)||!Unit(f.bass)||!Unit(f.mid)||!Unit(f.treble)||!Unit(f.contextEnergy)||!Finite(f.flux)||f.flux<0||!Finite(f.trend)) {reason="Invalid feature window.";return false;}previous=f.time;
  }
  foreach(var s in sections) if(!Enum.IsDefined(typeof(MusicSectionKind),s.kind)||!Enum.IsDefined(typeof(MusicSectionOrigin),s.origin)||!Finite(s.start)||!Finite(s.end)||s.start<0||s.end<=s.start||s.end>duration+.001||!Unit(s.confidence)) {reason="Invalid musical section.";return false;}
  foreach(var o in onsets) if(!Finite(o.time)||o.time<0||o.time>duration||!Finite(o.strength)||o.strength<0) {reason="Invalid onset.";return false;}
  foreach(var o in impacts) if(!Finite(o.time)||!Finite(o.duration)||o.time<0||o.duration<=0||o.time>duration||!Unit(o.confidence)) {reason="Invalid impact.";return false;}
  if(string.IsNullOrEmpty(fingerprint)||fingerprint!=ContentHash()) {reason="Profile fingerprint mismatch; save a new corrected profile.";return false;}
  return true;
 }
 static bool Finite(float f)=>!float.IsNaN(f)&&!float.IsInfinity(f);
 static bool Unit(float f)=>Finite(f)&&f>=0&&f<=1.00001f;
}
}
