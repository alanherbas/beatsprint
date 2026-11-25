using System;
using System.Linq;
using UnityEngine;
namespace Beatsprint {
[Serializable] public struct MusicDynamicsFrame {
 public float normalizedEnergy,shortEnergy,mediumEnergy,longEnergy,localContrast,onsetDensity,novelty,gameplayIntensity,visualIntensity;
}
[Serializable] public sealed class MusicDynamicsData {
 public int version=1;
 public string parametersJson;
 public float rmsP10,rmsP90;
 public MusicDynamicsFrame[] frames=Array.Empty<MusicDynamicsFrame>();
 public MusicalIntensityAnnotation[] manual=Array.Empty<MusicalIntensityAnnotation>();
}
[Serializable] public struct MusicalIntensityAnnotation {public float start,end,intensity;}
// Enriches the existing offline FFT/RMS series; never reads audio or advances a clock.
public static class MusicDynamicsAnalysis {
 public static float Percentile(float[] values,float percentile) {
  if(values.Length==0) return 0;var sorted=(float[])values.Clone();Array.Sort(sorted);
  float index=Mathf.Clamp01(percentile/100)*(sorted.Length-1);int lo=(int)index;
  return Mathf.Lerp(sorted[lo],sorted[Math.Min(lo+1,sorted.Length-1)],index-lo);
 }
 static float Unit(float x,float lo,float hi)=>hi-lo>1e-6f?Mathf.Clamp01((x-lo)/(hi-lo)):0;
 public static MusicAnalysisProfile Enrich(MusicAnalysisProfile source,ExpressiveAnalysisParameters p) {
  p.Validate();if(source.status!=MusicAnalysisStatus.Complete) throw new ArgumentException("Expressive analysis requires a usable PCM profile.");
  var result=JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(source));result.algorithmVersion=2;
  int n=result.frames.Length;var raw=result.frames.Select(f=>f.rms).ToArray();
  var data=new MusicDynamicsData {parametersJson=JsonUtility.ToJson(p),rmsP10=Percentile(raw,p.lowerPercentile),rmsP90=Percentile(raw,p.upperPercentile),frames=new MusicDynamicsFrame[n]};
  float[] flux=result.frames.Select(f=>f.flux).ToArray(),density=new float[n],bass=new float[n],treble=new float[n];
  float fluxLo=Percentile(flux,p.lowerPercentile),fluxHi=Percentile(flux,p.upperPercentile);
  for(int i=0;i<n;i++) {bass[i]=raw[i]*(float)Math.Sqrt(result.frames[i].bass);treble[i]=raw[i]*(float)Math.Sqrt(result.frames[i].mid+result.frames[i].treble);}
  float bassLo=Percentile(bass,p.lowerPercentile),bassHi=Percentile(bass,p.upperPercentile),trebleLo=Percentile(treble,p.lowerPercentile),trebleHi=Percentile(treble,p.upperPercentile);
  int first=0,last=0;
  for(int i=0;i<n;i++) {float t=result.frames[i].time;while(first<source.onsets.Length && source.onsets[first].time<t-1) first++;last=Math.Max(first,last);while(last<source.onsets.Length && source.onsets[last].time<=t+1) last++;density[i]=(last-first)*.5f;}
  float densityHi=Percentile(density,90),shortEnergy=0,medium=0,context=0,game=0,visual=0;
  float dt=result.analysisIntervalSeconds,sa=1-Mathf.Exp(-dt/p.shortSeconds),ma=1-Mathf.Exp(-dt/p.mediumSeconds),la=1-Mathf.Exp(-dt/p.longSeconds);
  float weight=p.globalEnergyWeight+p.localContrastWeight+p.spectralFluxWeight+p.onsetWeight;
  for(int i=0;i<n;i++) {
   float norm=Unit(raw[i],data.rmsP10,data.rmsP90);
   shortEnergy+=sa*(norm-shortEnergy);medium+=ma*(norm-medium);context+=la*(norm-context);
   float gate=Mathf.SmoothStep(0,1,raw[i]/Math.Max(1e-6f,data.rmsP90*p.noiseFloorRelative));
   float local=Mathf.Clamp01(.5f+(shortEnergy-context)*1.5f);
   float spectral=.5f*Unit(flux[i],fluxLo,fluxHi)+.25f*Unit(bass[i],bassLo,bassHi)+.25f*Unit(treble[i],trebleLo,trebleHi);
   float onset=Mathf.Clamp01(density[i]/Math.Max(1,densityHi));
   float combined=(shortEnergy*p.globalEnergyWeight+local*p.localContrastWeight+spectral*p.spectralFluxWeight+onset*p.onsetWeight)/weight*gate;
   float desired=Mathf.Clamp01(p.response.Evaluate(combined));game+=sa*(desired-game);visual+=sa*(Mathf.Clamp01(desired*.8f+spectral*.2f)*gate-visual);
   data.frames[i]=new MusicDynamicsFrame {normalizedEnergy=norm,shortEnergy=shortEnergy,mediumEnergy=medium,longEnergy=context,localContrast=local,onsetDensity=density[i],novelty=Unit(flux[i],fluxLo,fluxHi)*gate,gameplayIntensity=Mathf.Clamp01(game),visualIntensity=Mathf.Clamp01(visual)};
  }
  result.dynamics=data;
  var oldFrames=result.frames;var classification=(MusicFeatureFrame[])oldFrames.Clone();
  for(int i=0;i<n;i++) {classification[i].energy=data.frames[i].gameplayIntensity;classification[i].contextEnergy=data.frames[i].longEnergy;int previous=Math.Max(0,i-(int)(2/dt));classification[i].trend=(classification[i].energy-data.frames[previous].gameplayIntensity)/2;}
  var manual=source.sections.Where(s=>s.origin==MusicSectionOrigin.Manual).ToArray();
  result.frames=classification;MusicSectionDetection.Classify(result,new MusicAnalysisParameters {lowEnergyThreshold=.28f,highEnergyThreshold=.67f,energyHysteresis=.045f,sectionMinimumDuration=3,sectionConfirmationSeconds=.35f,risingTrendThreshold=.045f});
  result.sections=result.sections.Concat(manual).ToArray();result.frames=oldFrames;
  result.diagnostic="Offline multiscale expressive RMS, local/global contrast, channel-power bands, spectral novelty and onset activity. Labels remain heuristic.";
  result.fingerprint=result.ContentHash();return result;
 }
}
}
