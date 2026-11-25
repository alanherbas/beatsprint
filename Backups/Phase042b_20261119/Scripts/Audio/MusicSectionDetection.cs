using System;
using System.Collections.Generic;
namespace Beatsprint {
public static class MusicSectionDetection {
 public static void Classify(MusicAnalysisProfile profile,MusicAnalysisParameters p) {
  var sections=new List<MusicSection>();var frames=profile.frames;
  MusicSectionKind current=Candidate(frames[0],MusicSectionKind.NormalEnergy,p),pending=current;
  double start=0,pendingSince=0;double confidence=0;int count=0;
  for(int i=0;i<frames.Length;i++) {
   var f=frames[i];var candidate=Candidate(f,current,p);
   if(candidate!=pending) {pending=candidate;pendingSince=f.time;}
   if(candidate!=current && f.time-pendingSince>=p.sectionConfirmationSeconds && f.time-start>=p.sectionMinimumDuration) {
    sections.Add(new MusicSection {kind=current,start=(float)start,end=f.time,confidence=(float)(confidence/Math.Max(1,count)),origin=MusicSectionOrigin.Automatic});
    start=f.time;current=candidate;confidence=0;count=0;
   }
   confidence+=Math.Min(1,.5+Math.Abs(f.energy-f.contextEnergy)*.3+Math.Abs(f.trend)*.5);count++;
  }
  if(profile.duration-start<p.sectionMinimumDuration && sections.Count>0) {var last=sections[sections.Count-1];last.end=profile.duration;sections[sections.Count-1]=last;}
  else sections.Add(new MusicSection {kind=current,start=(float)start,end=profile.duration,confidence=(float)(confidence/Math.Max(1,count)),origin=MusicSectionOrigin.Automatic});
  profile.sections=sections.ToArray();
 }
 static MusicSectionKind Candidate(MusicFeatureFrame f,MusicSectionKind previous,MusicAnalysisParameters p) {
  float low=p.lowEnergyThreshold+(previous==MusicSectionKind.LowEnergy?p.energyHysteresis:0);
  float high=p.highEnergyThreshold-(previous==MusicSectionKind.HighEnergy?p.energyHysteresis:0);
  if(f.energy<low) return MusicSectionKind.LowEnergy;
  float rising=p.risingTrendThreshold*(previous==MusicSectionKind.RisingEnergy?.5f:1);
  if(f.trend>rising && f.energy<.98f) return MusicSectionKind.RisingEnergy;
  if(f.energy>high) return MusicSectionKind.HighEnergy;
  return MusicSectionKind.NormalEnergy;
 }
}
}
