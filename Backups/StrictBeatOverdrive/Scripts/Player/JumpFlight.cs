using System;
namespace Beatsprint {
// A single ballistic launch. Holding changes descent gravity only, never velocity.
public sealed class JumpFlight {
 double normalGravity, extendedGravity, extendedLimit, elapsed;
 bool extensionAllowed;
 public bool Active { get; private set; }
 public double Velocity { get; private set; }
 public static double Duration(double beatDuration, double preferred, double beats,
                               double strength, double minimum, double maximum, double lead) {
  double target = beats*beatDuration-lead;
  return Math.Max(minimum,Math.Min(maximum,preferred+(target-preferred)*strength));
 }
 // At supported tempos the deadline is exactly the next beat. Extreme tempos
 // retain a safe flight duration and may skip beats rather than produce impulses.
 public static double BeatHopDuration(double now,double beatDuration,double offset,long beat) {
  return Math.Max(.15,Math.Min(1.5,offset+(beat+1)*beatDuration-now));
 }
 // Enough time to reach the protected apex without exceeding gravity or
 // terminal-speed limits. This constraint is applied BEFORE grid selection.
 public static double MinimumFlightTime(double height,double maxGravity,double maxFallSpeed) {
  return Math.Max(Math.Sqrt(8*height/maxGravity),4*height/maxFallSpeed);
 }
 public static double QuantizedLanding(double now,double beatDuration,double offset,int subdivisions,double minimumAirTime) {
  double step=beatDuration/Math.Max(1,subdivisions);
  return offset+Math.Ceiling((now+minimumAirTime-offset)/step-1e-9)*step;
 }
 public static double StableLanding(double now,double beatDuration,double offset,int subdivisions,double preferred,double minimum,double maximum) {
  double step=beatDuration/Math.Max(1,subdivisions);
  double first=Math.Ceiling((now+minimum-offset)/step-1e-9);
  double last=Math.Floor((now+Math.Max(minimum,maximum)-offset)/step+1e-9);
  // If custom physical limits leave no valid grid slot, choose the first safe slot.
  double nearest=Math.Round((now+preferred-offset)/step,MidpointRounding.AwayFromZero);
  double slot=last<first?first:Math.Max(first,Math.Min(last,nearest));
  return offset+slot*step;
 }
 public static double RepeatLanding(double now,double beatDuration,double previousLanding,double minimumAirTime) {
  double beats=Math.Max(1,Math.Ceiling((now+minimumAirTime-previousLanding)/beatDuration-1e-9));
  return previousLanding+beats*beatDuration;
 }
 public static double BeatHopHeight(double desired,double duration,double maxGravity,double maxFallSpeed) {
  return Math.Min(desired,Math.Min(maxGravity*duration*duration/8,maxFallSpeed*duration/4));
 }
 public void Start(double height, double duration, double extendedDuration) {
  normalGravity = 8*height/(duration*duration);
  Velocity = 4*height/duration;
  extendedLimit = Math.Max(duration,extendedDuration);
  double descent = extendedLimit-duration/2;
  extendedGravity = 2*height/(descent*descent);
  elapsed = 0; extensionAllowed = true; Active = true;
 }
 public void CancelExtension() { extensionAllowed = false; }
 public void LimitFallSpeed(double speed) { Velocity = Math.Max(-speed,Velocity); }
 public void Land() { Active = false; Velocity = 0; }
 public void HitCeiling() { if (Velocity > 0) Velocity = 0; }
 public double Step(double delta, bool extend) {
  double displacement = 0;
  while (delta > 1e-9) {
   bool rising = Velocity > 1e-9;
   bool prolonged = !rising && extend && extensionAllowed && elapsed < extendedLimit;
   double gravity = prolonged ? extendedGravity : normalGravity;
   double slice = delta;
   if (rising) slice = Math.Min(slice,Velocity/gravity);
   if (prolonged) slice = Math.Min(slice,extendedLimit-elapsed);
   displacement += Velocity*slice-.5*gravity*slice*slice;
   Velocity -= gravity*slice;
   elapsed += slice; delta -= slice;
  }
  return displacement;
 }
}}
