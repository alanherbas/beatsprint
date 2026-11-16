using System;
using System.Collections.Generic;
namespace Beatsprint {
[Serializable] public sealed class RhythmHurdleReport {
 public int checkedHurdles,shiftedRows,removedHurdles;
 public bool success;
 public string message;
}
// Validate the complete collider's passage, not merely the centre's beat index.
public static class RhythmHurdlePlacement {
 public static bool IsLow(ProceduralHazard h) => h.height<1;
 public static bool CanClear(ProceduralRecipe r,ProceduralMotionProfile m,ProceduralHazard h,double time) {
  double beat=60.0/r.bpm,onset=r.beatOffsetSeconds+Math.Floor((time-r.beatOffsetSeconds)/beat)*beat;
  double extent=(h.depth/2+m.radius+.02)/m.speed;
  double arrival=Math.Max(.05,r.frameMarginSeconds);
  foreach(double latency in new[]{0.0,1.0/60,1.0/30}) {
   var p=m.normalJumpTiming.Plan(onset+latency,beat,r.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
   double a=time-extent-arrival-p.takeoff,b=time+extent+arrival-p.takeoff;
   if(a<=0 || b>=p.Duration) return false;
   double ua=a/p.Duration,ub=b/p.Duration;
   if(Math.Min(4*p.height*ua*(1-ua),4*p.height*ub*(1-ub))<=h.height+.03) return false;
  }
  return true;
 }
 sealed class Row {public double time;public List<ProceduralHazard> items=new List<ProceduralHazard>();}
 static double Clearance(Row row,ProceduralMotionProfile m) {
  double depth=0;foreach(var h in row.items) depth=Math.Max(depth,h.depth);
  return .07+(depth/2+m.radius)/m.speed;
 }
 public static RhythmHurdleReport Align(ProceduralRecipe r,ProceduralLevelConfig c,ProceduralMotionProfile m) {
  var result=new RhythmHurdleReport();var all=new List<ProceduralHazard>(r.hazards);
  all.Sort((a,b)=>a.distance.CompareTo(b.distance));var rows=new List<Row>();
  foreach(var h in all) {
   double t=h.distance/m.speed;
   if(rows.Count==0 || Math.Abs(rows[rows.Count-1].time-t)>.001) rows.Add(new Row {time=t});
   rows[rows.Count-1].items.Add(h);
  }
  double beat=60.0/r.bpm,step=beat/c.hurdleBeatSubdivision;var curve=r.CreateCurve();
  foreach(var row in rows) {
   if(!row.items.Exists(IsLow)) continue;
   var slots=new List<long>();long nearest=(long)Math.Round((row.time-r.beatOffsetSeconds)/step);
   for(int i=-2*c.hurdleBeatSubdivision;i<=2*c.hurdleBeatSubdivision;i++) slots.Add(nearest+i);
   slots.Sort((a,b)=> {int d=Math.Abs(r.beatOffsetSeconds+a*step-row.time).CompareTo(Math.Abs(r.beatOffsetSeconds+b*step-row.time));return d!=0?d:a.CompareTo(b);});
   bool found=false;double original=row.time;
   foreach(long slot in slots) {
    double t=r.beatOffsetSeconds+slot*step,s=t*m.speed,clear=Clearance(row,m);
    if(t-clear<c.initialSafeSeconds || t+clear>r.duration-c.finalSafeSeconds) continue;
    int seg=curve.SegmentAt(s);var piece=curve.Piece(seg);
    if(piece.Kind!=TrackPieceKind.Straight || s-curve.StartDistance(seg)<c.minimumTurnSeparation || curve.StartDistance(seg)+piece.Length-s<c.minimumTurnSeparation) continue;
    bool safe=true;
    foreach(var other in rows) if(other!=row && other.items.Count>0 && Math.Abs(t-other.time)<c.minimumReactionTime+clear+Clearance(other,m)-1e-6) {safe=false;break;}
    if(!safe) continue;
    foreach(var h in row.items) if(IsLow(h) && !CanClear(r,m,h,t)) {safe=false;break;}
    if(!safe) continue;
    row.time=t;found=true;break;
   }
   if(!found) result.removedHurdles+=row.items.RemoveAll(IsLow);
   else if(Math.Abs(row.time-original)>.0001) result.shiftedRows++;
  }
  all.Clear();foreach(var row in rows) foreach(var item in row.items) {var h=item;h.distance=(float)(row.time*m.speed);all.Add(h);}
  all.Sort((a,b)=> {int d=a.distance.CompareTo(b.distance);return d!=0?d:a.lane.CompareTo(b.lane);});
  r.hazards=all.ToArray();
  foreach(var h in r.hazards) if(IsLow(h)) {
   double t=h.distance/m.speed,slot=(t-r.beatOffsetSeconds)/step;
   if(Math.Abs(slot-Math.Round(slot))*step>.0001 || !CanClear(r,m,h,t)) {result.message="Hurdle outside held-jump clearance window.";return result;}
   result.checkedHurdles++;
  }
  result.success=true;result.message="Full hurdle depth/radius and 50ms arrival uncertainty certified for continuous whole-beat jumps (0/16.7/33.3ms launch latency).";
  return result;
 }
}
}
