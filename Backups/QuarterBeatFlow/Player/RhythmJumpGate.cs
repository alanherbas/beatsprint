using System;
namespace Beatsprint {
// Grounded input launches immediately; music quantizes the landing, not the input.
// One airborne buffer and one consumed subdivision prevent queues/double impulses.
public sealed class RhythmJumpGate {
 long consumedSlot = long.MinValue;
 double previousTime = double.NegativeInfinity, pendingUntil = double.NegativeInfinity;
 bool requireRelease;
 long pendingBeat=long.MinValue;
 public long LastJumpBeat { get; private set; }
 public long LastJumpSubdivision { get { return consumedSlot; } }
 public bool HasPending { get { return !double.IsNegativeInfinity(pendingUntil); } }
 public bool IsAutoRepeat { get; private set; }
 double plannedLanding = double.NaN;
 public double PlannedLanding { get { return plannedLanding; } }
 public void PlanLanding(double time) { plannedLanding = time; }
 public void Cancel() {
  pendingUntil = double.NegativeInfinity; plannedLanding = double.NaN;
  pendingBeat=long.MinValue;
  requireRelease = true; IsAutoRepeat = false;
 }
 public void Reset() {
  consumedSlot = long.MinValue; LastJumpBeat = long.MinValue;
  previousTime = double.NegativeInfinity; Cancel();
 }
 public bool TickStrict(double time,double duration,double offset,bool grounded,bool pressed,bool held,bool autoHold,double buffer,double tolerance) {
  if(time<previousTime) Reset();
  long beat=(long)Math.Floor((time-offset)/duration+1e-9);
  double onset=offset+beat*duration;
  bool crossed=previousTime<onset && time>=onset;
  previousTime=time;
  if(time>pendingUntil) {pendingUntil=double.NegativeInfinity;pendingBeat=long.MinValue;}
  if(requireRelease) {
   if(held && !pressed) return false;
   requireRelease=false;
   if(!pressed) return false;
  }
  double window=Math.Min(Math.Max(.015,tolerance),duration*.2);
  if(pressed) {
   pendingBeat=crossed && time-onset<=window?Math.Max(0,beat):Math.Max(0,beat+1);
   pendingUntil=offset+pendingBeat*duration+window;
   if(!grounded) pendingUntil=Math.Min(pendingUntil,time+buffer);
  }
  bool manual=pendingBeat==beat && time<=pendingUntil;
  bool automatic=autoHold && held;
  if(pendingBeat>beat) return false;
  if(!grounded || beat<0 || beat==consumedSlot || time-onset>window || (!manual && !automatic)) return false;
  // Automatic hold may recover ground contact within the same beat frame window;
  // a fresh off-beat press still waits for its explicitly scheduled beat.
  if(pressed && pendingBeat!=beat) return false;
  IsAutoRepeat=!manual && automatic;
  consumedSlot=LastJumpBeat=beat;
  pendingUntil=double.NegativeInfinity;pendingBeat=long.MinValue;
  return true;
 }
 public bool Tick(double time, double duration, double offset, bool grounded,
                  bool pressed, bool held, bool autoHold, double buffer, double tolerance,
                  int subdivisions = 4) {
  if(time < previousTime) Reset();
  previousTime = time;
  if(time > pendingUntil) pendingUntil = double.NegativeInfinity;
  if(requireRelease) {
   pendingUntil = double.NegativeInfinity;
   if(held && !pressed) return false;
   requireRelease = false;
   if(!pressed) return false;
  }
  long slot = (long)Math.Floor((time-offset)/duration*Math.Max(1,subdivisions)+1e-9);
  if(pressed && !grounded) pendingUntil = time+buffer;
  bool manual = pressed || HasPending;
  bool automatic = autoHold && held &&
      (double.IsNaN(PlannedLanding) || time+tolerance >= PlannedLanding);
  if(!grounded || slot==consumedSlot || (!manual && !automatic)) return false;
  IsAutoRepeat = !manual && automatic && !double.IsNaN(PlannedLanding);
  consumedSlot = slot;
  LastJumpBeat = (long)Math.Floor((time-offset)/duration);
  pendingUntil = double.NegativeInfinity;
  return true;
 }
}}
