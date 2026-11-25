using System;
using UnityEngine;
namespace Beatsprint {
[Serializable] public sealed class ExpressiveAnalysisParameters {
 [Range(0,40)] public float lowerPercentile=10;
 [Range(60,100)] public float upperPercentile=90;
 [Min(.05f)] public float shortSeconds=.35f,mediumSeconds=4,longSeconds=16;
 [Range(0,1)] public float globalEnergyWeight=.45f,localContrastWeight=.15f,spectralFluxWeight=.25f,onsetWeight=.15f;
 [Range(.005f,.2f)] public float noiseFloorRelative=.035f;
 public AnimationCurve response= new AnimationCurve(new Keyframe(0,.03f),new Keyframe(.3f,.12f),new Keyframe(.6f,.7f),new Keyframe(1,1));
 public void Validate() {
  foreach(float v in new[]{lowerPercentile,upperPercentile,shortSeconds,mediumSeconds,longSeconds,globalEnergyWeight,localContrastWeight,spectralFluxWeight,onsetWeight,noiseFloorRelative})
   if(float.IsNaN(v)||float.IsInfinity(v)||v<0) throw new ArgumentException("Invalid expressive analysis parameter.");
  if(lowerPercentile>=upperPercentile || upperPercentile>100 || shortSeconds<.05 || mediumSeconds<shortSeconds || longSeconds<mediumSeconds || longSeconds>60 || noiseFloorRelative<=0 || response==null || response.length<2 || globalEnergyWeight+localContrastWeight+spectralFluxWeight+onsetWeight<=0) throw new ArgumentException("Invalid expressive scales, curve or weights.");
 }
}
[Serializable] public sealed class ChallengeParameters {
 [Tooltip("Targets per eight beats: Low, Normal, Rising, High, Impact. Safety may reduce them.")]
 public float[] targetChallengesPer8Beats={1,3,5,7,8};
 [Min(.25f)] public float maxChallengeGapNormal=4,maxChallengeGapHighEnergy=2;
 [Range(2,8)] public int challengePatternLength=4;
 [Range(0,4)] public float challengeRestInterval=.5f;
 [Range(0,1)] public float highEnergyPressure=.85f;
 public void Validate() {
  if(targetChallengesPer8Beats==null || targetChallengesPer8Beats.Length!=5) throw new ArgumentException("Five section targets required.");
  foreach(float v in targetChallengesPer8Beats) if(float.IsNaN(v)||float.IsInfinity(v)||v<0||v>8) throw new ArgumentException("Challenges per eight beats must be in [0,8].");
  if(!ProceduralValidator.Finite(maxChallengeGapNormal)||!ProceduralValidator.Finite(maxChallengeGapHighEnergy)||maxChallengeGapNormal<.25||maxChallengeGapHighEnergy<.25||challengePatternLength<2||challengePatternLength>8||!ProceduralValidator.Finite(challengeRestInterval)||challengeRestInterval<0||!ProceduralValidator.Finite(highEnergyPressure)||highEnergyPressure<0||highEnergyPressure>1) throw new ArgumentException("Invalid challenge schedule.");
 }
}
[CreateAssetMenu(menuName="Beatsprint/Music Aware Expressive Profile")]
public sealed class MusicAwareExpressiveProfile : ScriptableObject {
 public ExpressiveAnalysisParameters analysis=new ExpressiveAnalysisParameters();
 public ChallengeParameters challenges=new ChallengeParameters();
 [Range(0,2)] public float visualIntensity=1;
 [Range(.1f,4)] public float waveAmplitude=2.4f,barSensitivity=2.2f,transientResponse=1.4f;
 [Range(.05f,1)] public float visualSmoothingSeconds=.18f;
}
}
