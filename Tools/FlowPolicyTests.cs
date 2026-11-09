using System;
public static class FlowPolicyTests {
 static void Check(bool value,string message) {if(!value) throw new Exception(message);}
 public static string Run() {
  int count=0;
  foreach(double bpm in new[]{90.0,134.0,180.0}) foreach(double offset in new[]{0.0,.137}) {
   double beat=60/bpm, preferred=.44+(Math.Max(.36,Math.Min(.5,beat))-.44)*.35;
   double minimum=Math.Max(.36,Beatsprint.JumpFlight.MinimumFlightTime(1.8,120,30));
   double shortest=10,longest=0;
   for(int phase=0;phase<100;phase++) {
    double now=offset+beat*(10+phase/100.0);
    double landing=Beatsprint.JumpFlight.StableLanding(now,beat,offset,8,preferred,minimum,.5);
    double duration=landing-now,grid=(landing-offset)/beat*8;
    Check(duration>=minimum-1e-8 && duration<=.5+1e-8,"Normal flight out of bounds");
    Check(Math.Abs(grid-Math.Round(grid))<1e-7,"Landing off grid");
    Check(8*1.8/(duration*duration)<=120+1e-6,"Gravity bound");
    shortest=Math.Min(shortest,duration);longest=Math.Max(longest,duration);
    var flight=new Beatsprint.JumpFlight();flight.Start(1.8,duration,duration);
    double y=0,peak=0,time=0;
    while(time<duration) {double dt=Math.Min(1.0/120,duration-time);y+=flight.Step(dt,false);time+=dt;peak=Math.Max(peak,y);}
    Check(Math.Abs(y)<1e-6 && peak>=1.797 && peak<=1.8001,"Height/integration mismatch");
    // A slow rendering frame must not turn a short flight into a slow-motion jump.
    flight.Start(1.8,duration,duration);y=flight.Step(.18,false)+flight.Step(duration-.18,false);
    Check(Math.Abs(y)<1e-6,"Dropped elapsed time during slow frame");
    count++;
   }
   Check(longest-shortest<=beat/8+1e-6,"Phase variation exceeds one subdivision");
  }
  double safe=Beatsprint.JumpFlight.StableLanding(0,60.0/134,0,8,.44,1.1,.5);
  Check(safe>=1.1,"Custom physical minimum was truncated");
  return "PASS: "+count+" profiles at 90/134/180 BPM, two offsets; 0.36..0.5s normal flights, musical grid, 1.8m apex, gravity/fall limits, phase spread <= one eighth beat; slow-frame integration and custom safety fallback.";
 }
}
