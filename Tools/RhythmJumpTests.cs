using System;
using Beatsprint;
public static class RhythmJumpTests {
 static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
 static bool Tick(RhythmJumpGate g,double t,bool ground,bool pressed,bool held,bool autoHold=true) {
  return g.Tick(t,.5,0,ground,pressed,held,autoHold,.125,.06,4);
 }
 public static string Run() {
  var g=new RhythmJumpGate(); g.Reset();
  Check(Tick(g,.17,true,true,false),"Grounded tap must launch in the input frame");
  Check(!Tick(g,.18,true,true,false),"Duplicate impulse in same subdivision");
  Check(!Tick(g,.5,true,false,false),"Released tap repeated");
  g.Reset(); Check(!Tick(g,.4,false,true,false),"Airborne tap caused a double jump");
  Check(Tick(g,.45,true,false,false),"Buffered airborne tap was lost on landing");
  Check(!g.HasPending,"Consumed tap remained queued");
  g.Reset(); Tick(g,.4,false,true,false);
  Check(!Tick(g,.6,true,false,false) && !g.HasPending,"Expired airborne tap survived");
  g.Reset(); Check(!Tick(g,0,true,false,true),"Held input survived restart");
  Tick(g,.1,true,false,false);
  Check(Tick(g,.17,true,true,true),"Fresh press did not rearm");
  g.PlanLanding(.5); g.Cancel();
  Check(!Tick(g,.5,true,false,true),"Hold survived pause/death cancellation");
  Tick(g,.6,true,false,false);
  Check(Tick(g,.7,true,true,false),"Fresh tap after cancellation was ignored");
  double d134=60.0/134;
  double safeMinimum=JumpFlight.MinimumFlightTime(1.2,120,30);
  Check(Math.Abs(JumpFlight.QuantizedLanding(1.1*d134,d134,0,4,safeMinimum)/d134-1.75)<1e-8,"1.1 must land at 1.75 to preserve height at 134 BPM");
  Check(Math.Abs(JumpFlight.QuantizedLanding(2.3*d134,d134,0,4,safeMinimum)/d134-3)<1e-8,"2.3 must land at 3 to preserve height at 134 BPM");
  foreach(double bpm in new double[]{90,134,180})
   foreach(double phase in new double[]{.01,.15,.4,.7,.95})
    foreach(bool autoHold in new bool[]{false,true}) {
     var tap=new RhythmJumpGate(); tap.Reset(); double d=60/bpm,now=d*phase;
     Check(tap.Tick(now,d,0,true,true,false,autoHold,.125,.06),"Tap had input delay");
     for(int i=1;i<200;i++) Check(!tap.Tick(now+i*d/100,d,0,true,false,false,autoHold,.125,.06),"Tap generated multiple jumps");
    }
  var report="PASS: immediate taps at all phases; single impulse; airborne buffer/expiry; cancellation/rearm; 134 BPM protected-height examples 1.1 -> 1.75 and 2.3 -> 3.\n";
  foreach(double bpm in new double[]{90,134,180})
   foreach(int fps in new int[]{30,60,120})
    foreach(int grid in new int[]{2,4,8}) {
     foreach(double offset in new double[]{0,.137}) {
      var gate=new RhythmJumpGate(); gate.Reset(); var flight=new JumpFlight();
      double d=60/bpm,dt=1.0/fps,start=offset+1.1*d,y=0,previousLanding=double.NaN;
      int count=0,releasedCount=0; long previousSlot=long.MinValue;
      for(int frame=0;frame<=12*fps;frame++) {
       double now=start+frame*dt; bool held=frame<10*fps,landed=false;
       if(flight.Active) {
        y+=flight.Step(dt,false);
        Check(y<=1.80001,"Height exceeded");
        if(y<=1e-8 && flight.Velocity<=0) { y=0; flight.Land(); landed=true; }
       }
       bool grounded=!flight.Active;
       bool jump=gate.Tick(now,d,offset,grounded,frame==0,held,true,.125,.06,grid);
       if(frame==0) Check(jump,"Hold initial press did not launch immediately");
       if(jump) {
        Check(grounded,"Midair jump");
        Check(gate.LastJumpSubdivision>previousSlot,"Duplicate subdivision");
        Check(held,"Jump after release");
        double landing=gate.IsAutoRepeat
         ? JumpFlight.RepeatLanding(now,d,gate.PlannedLanding,safeMinimum)
         : JumpFlight.QuantizedLanding(now,d,offset,grid,safeMinimum);
        if(count>0) {
         Check(gate.IsAutoRepeat,"Continuous hold lost repeat state");
         Check(Math.Abs(landing-previousLanding-d)<1e-8,"Cadence skipped a beat or drifted");
        }
        double slot=(landing-offset)/d*grid;
        Check(Math.Abs(slot-Math.Round(slot))<1e-8,"Landing outside musical subdivision");
        double duration=landing-now;
        Check(duration>=safeMinimum-1e-8,"Flight too short for protected height");
        double height=JumpFlight.BeatHopHeight(1.8,duration,120,30);
        Check(height>=1.2-1e-8,"Continuous hop shrank below protected height");
        Check(8*height/(duration*duration)<=120+1e-8,"Gravity limit exceeded");
        gate.PlanLanding(landing); flight.Start(height,duration,duration);
        previousLanding=landing; previousSlot=gate.LastJumpSubdivision; count++;
       }
       if(landed && held) Check(jump,"Added ground dwell between hops");
       if(frame==10*fps) releasedCount=count;
       Check(!gate.HasPending,"Hold accumulated requests");
      }
      Check(count==releasedCount && count>=(int)Math.Floor(10/d),"Hold cadence or release failed");
     }
     report+="PASS: "+bpm+" BPM / "+fps+" FPS / grid 1/"+grid+": immediate input, aligned landings, one-beat repeats, same-frame rebound, release (offset 0/.137).\n";
    }
  int protectedCases=0;
  foreach(double bpm in new double[]{90,134,180})
   foreach(int grid in new int[]{2,4,8})
    foreach(double maxGravity in new double[]{60,120})
     for(int phase=0;phase<100;phase++) {
      double d=60/bpm,now=(1+phase/100.0)*d;
      double required=JumpFlight.MinimumFlightTime(1.2,maxGravity,30);
      double landing=JumpFlight.QuantizedLanding(now,d,0,grid,required);
      double duration=landing-now;
      double height=JumpFlight.BeatHopHeight(1.8,duration,maxGravity,30);
      Check(height>=1.2-1e-8 && height<=1.8+1e-8,"Off-beat tap lost protected height");
      Check(8*height/(duration*duration)<=maxGravity+1e-8,"Protected height exceeded gravity");
      Check(4*height/duration<=30+1e-8,"Protected height exceeded terminal speed");
      double slot=landing/d*grid;
      Check(Math.Abs(slot-Math.Round(slot))<1e-8,"Height protection broke musical grid");
      // Integrate the real flight, not only the planned height.
      var trajectory=new JumpFlight(); trajectory.Start(height,duration,duration);
      double y=0,peak=0,dt=1.0/120;
      for(int frame=0;frame<Math.Ceiling(duration/dt)+1;frame++) {
       y+=trajectory.Step(dt,false); peak=Math.Max(peak,y);
      }
      Check(peak>=1.2-.002 && peak<=1.8+.00001,"Integrated apex fell below minimum");
      protectedCases++;
     }
  Check(JumpFlight.MinimumFlightTime(1.2,120,2)>=2.4,"Slow fall-speed limit did not extend minimum time");
  report+="PASS: "+protectedCases+" off-beat profiles reach >=1.2m (sample tolerance 2mm), preserve grid and physical limits; desired height <=1.8m.\n";
  double[] times=new double[2];
  for(int mode=0;mode<2;mode++) {
   var f=new JumpFlight(); f.Start(1.8,.75,1.2); double y=0;
   for(int i=1;i<400;i++) {
    double old=f.Velocity; y+=f.Step(.005,mode==1);
    Check(f.Velocity<=old+1e-8 && y<=1.80001,"Extension added impulse/height");
    if(y<=0) { times[mode]=i*.005; break; }
   }
  }
  Check(Math.Abs(times[0]-.75)<.01 && Math.Abs(times[1]-1.2)<.01,"Special section extension changed");
  var ceiling=new JumpFlight(); ceiling.Start(1.8,.75,1.2); ceiling.HitCeiling();
  Check(ceiling.Step(.02,true)<=0,"Ceiling added upward motion");
  return report+"PASS: special-section extension and ceiling. Model simulations only; not Unity Play Mode.";
 }
}
