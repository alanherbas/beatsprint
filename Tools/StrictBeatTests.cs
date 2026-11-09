using System;
using Beatsprint;
public static class StrictBeatTests {
 static void Check(bool v,string m) {if(!v) throw new Exception(m);}
 public static string Run() {
  int profiles=0;
  foreach(int grid in new[]{1,2,4}) foreach(double bpm in new[]{90.0,134.0,180.0}) foreach(int fps in new[]{30,60,120}) foreach(double offset in new[]{0.0,.137}) {
   double d=60/bpm,dt=1.0/fps;
   for(int phase=0;phase<100;phase++) {
    var gate=new RhythmJumpGate();gate.Reset();
    double pressAt=offset+(2+phase/100.0)*d;bool sent=false;int jumps=0;
    for(double t=0;t<pressAt+d+.15;t+=dt) {
     bool pressed=!sent && t>=pressAt;if(pressed) sent=true;
     if(!gate.TickStrict(t,d,offset,true,pressed,pressed,false,.125,.06,grid)) continue;
     jumps++;
     Check(t>=pressAt && t-(offset+gate.LastJumpSubdivision*d/grid)<=dt+1e-7,"Tap fired off grid");
     Check(t-pressAt<=d/grid+2*dt,"Tap waited longer than a subdivision plus frame sampling");
    }
    Check(jumps==1,"Released single tap was lost or repeated");profiles++;
   }
   var hold=new RhythmJumpGate();hold.Reset();double landing=-1;long previous=-1;int count=0;bool down=false;
   for(double t=0;t<12;t+=dt) {
    bool press=!down && t>=.21;if(press) down=true;
    bool grounded=t>=landing-1e-8;
    if(!hold.TickStrict(t,d,offset,grounded,press,down,true,.125,.06,grid)) continue;
    if(previous>=0) Check(hold.LastJumpSubdivision==previous+grid,"Hold lost phase or skipped/duplicated beat");
    previous=hold.LastJumpSubdivision;landing=offset+(previous+grid)*d/grid;
    double height=JumpFlight.BeatHopHeight(1.8,landing-t,120,30);
    Check(height>=1.2-1e-6,"Height protection broken");
    hold.PlanLanding(landing);count++;
   }
   Check(count>15,"Too few hold jumps");
  }
  var cancel=new RhythmJumpGate();cancel.Reset();
  cancel.TickStrict(0,.5,0,true,false,false,true,.125,.06);
  cancel.TickStrict(.2,.5,0,true,true,true,true,.125,.06);cancel.Cancel();
  Check(!cancel.TickStrict(.5,.5,0,true,false,true,true,.125,.06),"Cancellation retained held request");
  Check(!cancel.TickStrict(1,.5,0,false,true,true,true,.125,.06),"Airborne double jump");
  var buffered=new RhythmJumpGate();buffered.Reset();double bd=60.0/134;
  buffered.TickStrict(0,bd,0,true,false,false,false,.125,.06,4);
  buffered.PlanLanding(2.25*bd);
  Check(!buffered.TickStrict(1.99*bd,bd,0,false,true,true,false,.125,.06,4),"Buffered press caused airborne jump");
  Check(!buffered.TickStrict(2*bd,bd,0,false,false,false,false,.125,.06,4),"Buffered press launched before ground contact");
  Check(buffered.TickStrict(2.25*bd,bd,0,true,false,false,false,.125,.06,4),"Buffered tap expired at an earlier airborne subdivision");
  return "PASS: "+profiles+" released-tap phases, 54 ten-second-plus hold simulations at 90/134/180 BPM and 30/60/120 FPS with offsets; whole/half/quarter launch grids, bounded input latency, one-beat holds preserving phase, protected height, cancellation and no airborne launch.";
 }
}
