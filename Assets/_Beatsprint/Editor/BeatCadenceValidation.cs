using System;
using System.Text;
namespace Beatsprint.Editor {
public static class BeatCadenceValidation {
 public static void Run(StringBuilder report,ProceduralMotionProfile m) {
  int cases=0,starts=0;double minimum=10,maximum=0;
  foreach(int bpm in new[]{45,60,75,90,100,120,134,150,180,210,240,300,600})
   foreach(int fps in new[]{15,30,60,144,240}) {
    double beat=60.0/bpm,dt=1.0/fps,land=-1;long previous=-1;int count=0;
    var gate=new RhythmJumpGate();gate.Reset();
    for(int frame=0;frame<fps*20;frame++) {
     double time=frame*dt;
     bool launch=gate.TickMusical(time,beat,.137,time>=land,frame==7,frame>=7,true,.125,.06,4,true);
     if(!launch) continue;
     var p=m.normalJumpTiming.Plan(time,beat,.137,8,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     if(p.height<m.minJumpHeight-1e-6 || p.height>m.jumpHeight+1e-6 || p.Duration<.21999 || p.Duration>.56001)
      throw new Exception("Beat flight bounds at BPM "+bpm);
     double gravity=8*p.height/p.Duration/p.Duration;
     if(gravity>m.maxGravity+.001) throw new Exception("Gravity cap exceeded");
     if(count>0 && gate.LastJumpSubdivision%4!=0) throw new Exception("Automatic takeoff is off whole beat");
     if(count>1 && bpm>=60 && bpm<=180 && gate.LastJumpBeat!=previous+1)
      throw new Exception("One-beat cadence missed: BPM="+bpm+" FPS="+fps);
     var flight=new JumpFlight();flight.Start(p.height,p.Duration,p.Duration);
     double y=0,t=0;
     while(t<p.Duration-1e-9) {double slice=Math.Min(dt,p.Duration-t);y+=flight.Step(slice,false);t+=slice;}
     if(Math.Abs(y)>1e-7) throw new Exception("Ballistic endpoint drift");
     previous=gate.LastJumpBeat;land=p.landing;count++;starts++;
     minimum=Math.Min(minimum,p.Duration);maximum=Math.Max(maximum,p.Duration);
    }
    if(count<2) throw new Exception("No repeated jumps: BPM="+bpm+" FPS="+fps);cases++;
   }
  report.AppendLine($"PASS beat cadence: {cases} BPM/FPS combinations, {starts} starts, 45..600 BPM and 15..240 FPS; exact consecutive whole-beat starts at 60..180 BPM; safe bounded fallback at extremes; duration {minimum:F6}..{maximum:F6}s, protected apex, gravity cap and ballistic endpoint verified.");
 }
}
}
