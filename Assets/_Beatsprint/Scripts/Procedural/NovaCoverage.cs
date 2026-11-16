using System;
using System.Collections.Generic;
namespace Beatsprint {
// Fill musical gaps on the existing collection witness, including safe curve centres.
// This pass never changes hazards or asks for additional airborne impulses.
public static class NovaCoverage {
 public static bool Apply(ProceduralRecipe r,ProceduralLevelConfig c,ProceduralMotionProfile m) {
  if(c.novaDensity<=0) return true;
  var items=new List<ProceduralNova>(r.novas);var records=new List<NovaPatternRecord>(r.novaPatterns);
  double step=60.0/c.bpm/c.beatSubdivision;
  for(double t=c.beatOffsetSeconds+Math.Ceiling((c.initialSafeSeconds-c.beatOffsetSeconds)/step)*step;
      t<=r.duration-c.finalSafeSeconds;t+=step) {
   double nearest=double.MaxValue;
   foreach(var n in items) nearest=Math.Min(nearest,Math.Abs(n.distance/m.speed-t));
   if(nearest<Math.Max(c.minimumNovaSpacingSeconds,.45+.3*(1-c.novaDensity))) continue;
   int lane=0;bool transitioning=false;double bottom=0;
   foreach(var a in r.witness) {
    if(Math.Abs(t-a.songTime)<m.laneChangeSeconds+.12) transitioning=true;
    if(a.songTime<=t) lane=a.lane;
    if(a.jump) {
     var plan=m.normalJumpTiming.Plan(a.songTime,60.0/r.bpm,r.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     double u=(t-a.songTime)/plan.Duration;
     if(u>=0 && u<=1) bottom=4*plan.height*u*(1-u);
    }
   }
   if(transitioning) continue;
   int index=items.FindIndex(n=>n.distance>t*m.speed);if(index<0) index=items.Count;
   int chain=1;
   for(int i=index-1;i>=0 && items[i].lane==lane;i--) chain++;
   for(int i=index;i<items.Count && items[i].lane==lane;i++) chain++;
   // Continuity bridges may remain central near turns; primary phrases keep the lane-chain cap.
   bool blocked=false;
   foreach(var h in r.hazards) if(h.lane==lane && Math.Abs(h.distance-t*m.speed)<h.depth/2+m.radius+m.speed*.12 && bottom<h.height+.2) blocked=true;
   if(blocked) continue;
   for(int i=0;i<records.Count;i++) {var p=records[i];if(p.firstNova>=index) {p.firstNova++;records[i]=p;} }
   items.Insert(index,new ProceduralNova {distance=(float)(t*m.speed),coverage=true,lane=lane,height=(float)(bottom+m.bodyHeight*.5)});
   records.Add(new NovaPatternRecord {kind=NovaPatternKind.ShortLine,firstNova=index,count=1,startTime=(float)t,endTime=(float)t});
  }
  r.novas=items.ToArray();r.novaPatterns=records.ToArray();
  double previous=c.initialSafeSeconds;
  foreach(var n in r.novas) {double t=n.distance/m.speed;if(t-previous>c.maximumNovaGapSeconds+1e-4) return false;previous=t;}
  return r.duration-c.finalSafeSeconds-previous<=c.maximumNovaGapSeconds+1e-4;
 }
}
}
