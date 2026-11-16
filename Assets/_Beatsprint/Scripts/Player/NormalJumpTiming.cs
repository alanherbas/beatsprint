using System;
using UnityEngine;
namespace Beatsprint {
[Serializable]
public sealed class NormalJumpTiming {
 [Tooltip("Adapt flight to song BPM and leave a short contact margin before the next beat.")]
 public bool matchBeatCadence;
 [Range(.01f,.08f)] public float beatLandingLeadSeconds=.035f;
 [Range(.15f,.4f)] public float minimumBeatFlightSeconds=.22f;
 [Range(.4f,.8f)] public float maximumBeatFlightSeconds=.56f;
 [Range(.2f,1)] public float targetFlightSeconds=.52f;
 [Range(.2f,1)] public float minimumFlightSeconds=.49f, maximumFlightSeconds=.56f;
 [Tooltip("Maximum change from natural flight. If no musical slot fits, keep natural physics.")]
 [Range(0,.08f)] public float maximumLandingAdjustment=.03f;
 [Tooltip("Numerical boundary tolerance, not an input or frame grace period.")]
 [Range(.000001f,.001f)] public float quantizationTolerance=.00001f;
 public NormalJumpTiming Copy() => (NormalJumpTiming)MemberwiseClone();
 public void Validate() {
  beatLandingLeadSeconds=Mathf.Clamp(beatLandingLeadSeconds,.01f,.08f);
  minimumBeatFlightSeconds=Mathf.Clamp(minimumBeatFlightSeconds,.15f,.4f);
  maximumBeatFlightSeconds=Mathf.Clamp(maximumBeatFlightSeconds,minimumBeatFlightSeconds,.8f);
  minimumFlightSeconds=Mathf.Clamp(minimumFlightSeconds,.2f,1);
  maximumFlightSeconds=Mathf.Clamp(maximumFlightSeconds,minimumFlightSeconds,1);
  targetFlightSeconds=Mathf.Clamp(targetFlightSeconds,minimumFlightSeconds,maximumFlightSeconds);
  maximumLandingAdjustment=Mathf.Clamp(maximumLandingAdjustment,0,.08f);
  quantizationTolerance=Mathf.Clamp(quantizationTolerance,.000001f,.001f);
 }
 public JumpTimingPlan Plan(double now,double beat,double offset,int subdivisions,double height,double maxGravity,double maxFall,double minimumAirTime,double protectedHeight=1.2) {
  if(matchBeatCadence) {
   double minimum=Math.Max(minimumAirTime,Math.Max(minimumBeatFlightSeconds,JumpFlight.MinimumFlightTime(protectedHeight,maxGravity,maxFall)));
   double maximum=Math.Max(minimum,maximumBeatFlightSeconds);
   double nextBeat=offset+(Math.Floor((now-offset)/beat+1e-9)+1)*beat;
   double available=nextBeat-beatLandingLeadSeconds-now;
   // A manual fractional-phase jump may not fit before the very next beat.
   // Keep safe natural physics; held repeats then lock to whole beats on ground.
   bool fits=available>=minimum;
   double flight=fits?Math.Min(maximum,available):Math.Max(minimum,Math.Min(maximum,beat-beatLandingLeadSeconds));
   double apex=Math.Max(protectedHeight,JumpFlight.BeatHopHeight(height,flight,maxGravity,maxFall));
   return new JumpTimingPlan {takeoff=now,naturalLanding=now+flight,landing=now+flight,height=apex,
    chosenSubdivision=(long)Math.Round((nextBeat-offset)/beat)*Math.Max(1,subdivisions),
    beatCadence=true,nextBeat=nextBeat,oneBeatFeasible=fits};
  }
  double physical=JumpFlight.MinimumFlightTime(height,maxGravity,maxFall);
  double low=Math.Max(physical,Math.Max(minimumAirTime,minimumFlightSeconds));
  double high=Math.Max(low,maximumFlightSeconds);
  double natural=Math.Max(low,Math.Min(high,targetFlightSeconds));
  double step=beat/Math.Max(1,subdivisions);
  double slot=Math.Round((now+natural-offset)/step,MidpointRounding.AwayFromZero);
  double candidate=offset+slot*step, duration=candidate-now;
  bool valid=duration>=low-quantizationTolerance && duration<=high+quantizationTolerance &&
   Math.Abs(duration-natural)<=maximumLandingAdjustment+quantizationTolerance;
  // Never ceil repeatedly to a later beat. Incompatible tuning preserves physical limits.
  return new JumpTimingPlan { takeoff=now,naturalLanding=now+natural,chosenSubdivision=(long)slot,
   landing=valid?candidate:now+natural,quantized=valid,height=height };
 }
}
[Serializable]
public struct JumpTimingPlan {
 public double takeoff,naturalLanding,landing,height;
 public long chosenSubdivision;
 public bool quantized;
 public bool beatCadence,oneBeatFeasible;
 public double nextBeat;
 public double Duration => landing-takeoff;
 public double Correction => landing-naturalLanding;
}
}
