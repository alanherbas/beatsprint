using System;
using UnityEngine;
namespace Beatsprint {
[Serializable] public sealed class MusicAnalysisParameters {
 [Tooltip("PCM frames per channel, before zero padding.")][Range(256,8192)] public int windowSize=2048;
 [Tooltip("PCM frames between windows. Must not exceed Window Size.")][Range(64,8192)] public int analysisHopSize=1024;
 [Tooltip("Power of two; at least Window Size.")][Range(256,16384)] public int fftSize=2048;
 [Min(.01f)] public float energySmoothing=.18f,contextSeconds=4,trendSeconds=2;
 [Range(.5f,6)] public float onsetSensitivity=2.5f;
 [Min(.02f)] public float onsetMinimumSeparation=.12f;
 [Range(.01f,1)] public float onsetMinimumStrength=.12f;
 [Min(.5f)] public float sectionMinimumDuration=4,sectionConfirmationSeconds=.6f;
 [Range(.05f,.6f)] public float lowEnergyThreshold=.3f;
 [Range(.4f,.95f)] public float highEnergyThreshold=.75f;
 [Range(.01f,.2f)] public float energyHysteresis=.08f,risingTrendThreshold=.035f;
 [Range(.05f,.8f)] public float impactContrast=.22f;
 [Min(.1f)] public float impactDuration=.8f,impactCooldown=6;
 [Min(20)] public float bassUpperHz=250,midUpperHz=2500;
 [Min(.000001f)] public float silenceRms=.00001f;
 [Min(.1f)] public float minimumClipSeconds=.5f;
 [Min(10)] public float maximumClipSeconds=3600;
 [Range(1000,300000)] public int maximumWindows=200000;
 [Range(16,1024)] public int maximumNativePcmMegabytes=256;
 public void Validate() {
  if(windowSize<256 || windowSize>8192 || analysisHopSize<64 || analysisHopSize>windowSize || fftSize<windowSize || fftSize>16384 || (fftSize&(fftSize-1))!=0)
   throw new ArgumentException("Window/Hop must fit a power-of-two FFT (256..16384).");
  foreach(float v in new[]{energySmoothing,contextSeconds,trendSeconds,onsetSensitivity,onsetMinimumSeparation,onsetMinimumStrength,sectionMinimumDuration,sectionConfirmationSeconds,lowEnergyThreshold,highEnergyThreshold,energyHysteresis,risingTrendThreshold,impactContrast,impactDuration,impactCooldown,bassUpperHz,midUpperHz,silenceRms,minimumClipSeconds,maximumClipSeconds})
   if(float.IsNaN(v)||float.IsInfinity(v)||v<=0) throw new ArgumentException("Analysis parameters must be finite and positive.");
  if(lowEnergyThreshold>=highEnergyThreshold || highEnergyThreshold>1 || midUpperHz<=bassUpperHz || maximumWindows<1 || maximumWindows>300000 || maximumNativePcmMegabytes<16 || minimumClipSeconds>=maximumClipSeconds)
   throw new ArgumentException("Invalid energy, band or bounded-work parameters.");
 }
}
[CreateAssetMenu(menuName="Beatsprint/Music Analysis Settings")]
public sealed class MusicAnalysisSettings : ScriptableObject {
 public MusicAnalysisParameters parameters=new MusicAnalysisParameters();
}
}
