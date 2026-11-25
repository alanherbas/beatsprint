using System;
using System.Collections.Generic;

namespace Beatsprint {
// Validates a timed reachability certificate, not an existential search. Failure
// means this witness is not certified; it does not prove every possible route fails.
public static class ProceduralValidator {
 internal static bool Finite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
 public static void CheckProfile(ProceduralMotionProfile m) {
  if(m==null) throw new ArgumentNullException(nameof(m));
  foreach(float v in new[]{m.speed,m.laneChangeSeconds,m.radius,m.bodyHeight,m.jumpHeight,m.minJumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime})
   if(!Finite(v) || v<=0) throw new ArgumentException("Motion profile must contain finite positive values.");
  if(m.inputSubdivisions<1 || m.inputSubdivisions>32) throw new ArgumentException("Invalid input grid.");
  if(m.normalJumpTiming==null || !Finite(m.novaPickupRadius) || m.novaPickupRadius<=0) throw new ArgumentException("Invalid pickup or normal jump profile.");
  foreach(float v in new[]{m.normalJumpTiming.targetFlightSeconds,m.normalJumpTiming.minimumFlightSeconds,m.normalJumpTiming.maximumFlightSeconds,m.normalJumpTiming.maximumLandingAdjustment,m.normalJumpTiming.quantizationTolerance})
   if(!Finite(v) || v<0) throw new ArgumentException("Invalid jump timing values.");
  if(m.normalJumpTiming.matchBeatCadence) {
   var timing=m.normalJumpTiming;
   if(!Finite(timing.minimumBeatFlightSeconds) || !Finite(timing.maximumBeatFlightSeconds) || !Finite(timing.beatLandingLeadSeconds) ||
    timing.minimumBeatFlightSeconds<.15 || timing.maximumBeatFlightSeconds<timing.minimumBeatFlightSeconds || timing.maximumBeatFlightSeconds>.8 || timing.beatLandingLeadSeconds<.01 || timing.beatLandingLeadSeconds>.08)
    throw new ArgumentException("Invalid BPM-adaptive flight limits.");
  }
  if(m.normalJumpTiming.minimumFlightSeconds<=0 || m.normalJumpTiming.maximumFlightSeconds<m.normalJumpTiming.minimumFlightSeconds || m.normalJumpTiming.maximumLandingAdjustment>.08 || m.normalJumpTiming.quantizationTolerance>.001)
   throw new ArgumentException("Invalid jump timing bounds.");
  if(m.speed>100 || m.laneChangeSeconds<.02 || m.bodyHeight<2*m.radius || m.jumpHeight<m.minJumpHeight || m.subdivisions<1 || m.subdivisions>32)
   throw new ArgumentException("Motion profile bounds are invalid.");
 }
 sealed class Flight { public double start,duration,height; }
 sealed class Replay {
  public ProceduralRecipe recipe;
  public ProceduralMotionProfile motion;
  public TrackCurve curve;
  public readonly List<Flight> flights=new List<Flight>();
  public double Lateral(double time) {
   int previous=0;
   foreach(var a in recipe.witness) {
    if(a.songTime>time) break;
    if(a.lane!=previous) {
     double u=Math.Max(0,Math.Min(1,(time-a.songTime)/motion.laneChangeSeconds));
     if(u<1) return (previous+(a.lane-previous)*u*u*(3-2*u))*curve.Width/3;
     previous=a.lane;
    }
   }
   return previous*curve.Width/3;
  }
  public void LateralBounds(double a,double b,out double low,out double high) {
   low=Math.Min(Lateral(a),Lateral(b)); high=Math.Max(Lateral(a),Lateral(b));
   foreach(var action in recipe.witness) {
    double end=action.songTime+motion.laneChangeSeconds;
    if(action.songTime>=a && action.songTime<=b) { double v=Lateral(action.songTime); low=Math.Min(low,v); high=Math.Max(high,v); }
    if(end>=a && end<=b) { double v=Lateral(end); low=Math.Min(low,v); high=Math.Max(high,v); }
   }
  }
  public double Height(double t) {
   foreach(var f in flights) if(t>=f.start && t<=f.start+f.duration) {
    double u=(t-f.start)/f.duration; return 4*f.height*u*(1-u);
   }
   return 0;
  }
  public void HeightBounds(double a,double b,out double low,out double high) {
   low=Math.Min(Height(a),Height(b)); high=Math.Max(Height(a),Height(b));
   foreach(var f in flights) {
    if(f.start>=a && f.start<=b || f.start+f.duration>=a && f.start+f.duration<=b) low=0;
    if(f.start+f.duration/2>=a && f.start+f.duration/2<=b) high=Math.Max(high,f.height);
   }
  }
 }
 static Replay Prepare(ProceduralRecipe r,ProceduralMotionProfile m) {
  CheckProfile(m);
  if(r==null) throw new ArgumentNullException(nameof(r));
  if(r.version<1 || r.version>ProceduralRecipe.CurrentVersion) throw new ArgumentException("Unsupported recipe version.");
  if(!Finite(r.duration) || r.duration<=0 || r.duration>600 || !Finite(r.length) || r.length<=0 || !Finite(r.speed) || Math.Abs(r.speed-m.speed)>1e-5 ||
   !Finite(r.bpm) || r.bpm<1 || r.bpm>1000 || !Finite(r.beatOffsetSeconds) || !Finite(r.frameMarginSeconds) || r.frameMarginSeconds<.05 || r.frameMarginSeconds>.2)
   throw new ArgumentException("Invalid recipe timing, frame margin or speed/profile mismatch.");
  if(r.segments==null || r.segments.Length==0 || r.segments.Length>512 || r.hazards==null || r.novas==null || r.witness==null ||
   r.hazards.Length>20000 || r.novas.Length>20000 || r.witness.Count>20000) throw new ArgumentException("Missing arrays or recipe exceeds bounded-work limits.");
  foreach(var p in r.segments) {
   if(p.kind!=TrackPieceKind.Straight && p.kind!=TrackPieceKind.Left90 && p.kind!=TrackPieceKind.Right90 || !Finite(p.radius) || !Finite(p.length) || !Finite(p.width) || p.length<=0)
    throw new ArgumentException("Invalid segment.");
   if(Math.Abs(p.Definition.Length-p.length)>.002) throw new ArgumentException("Turn arc length does not match its radius.");
  }
  var replay=new Replay { recipe=r,motion=m,curve=r.CreateCurve() };
  if(Math.Abs(replay.curve.Length-r.length)>.01 || replay.curve.Width/3<=2*m.radius) throw new ArgumentException("Recipe length/width mismatch.");
  double last=-1,transitionEnd=-1,land=-1; int lane=0;
  foreach(var a in r.witness) {
   if(!Finite(a.songTime) || a.songTime<0 || a.songTime>=r.duration || a.songTime<last || a.lane < -1 || a.lane>1)
    throw new ArgumentException("Invalid or unsorted witness action.");
   if(a.lane!=lane) {
    if(Math.Abs(a.lane-lane)!=1 || a.songTime<transitionEnd-1e-6) throw new ArgumentException("Overlapping or non-adjacent lane transitions.");
    transitionEnd=a.songTime+m.laneChangeSeconds; lane=a.lane;
   }
   if(a.jump) {
    if(a.songTime<r.beatOffsetSeconds-1e-5) throw new ArgumentException("Jump precedes musical beat zero.");
    double beat=60.0/r.bpm, grid=beat/(r.version>=5?m.inputSubdivisions:m.subdivisions);
    double slot=(a.songTime-r.beatOffsetSeconds)/grid;
    if(((r.version==1 || r.version>=5) && Math.Abs(slot-Math.Round(slot))*grid>1e-4) || a.songTime<land-1e-5)
     throw new ArgumentException("Jump is off the strict input grid or starts while airborne.");
    double minimum=Math.Max(m.minAirTime,JumpFlight.MinimumFlightTime(m.minJumpHeight,m.maxGravity,m.maxFallSpeed));
    double duration=Math.Max(1,Math.Ceiling(minimum/beat-1e-9))*beat;
    double height=Math.Max(m.minJumpHeight,JumpFlight.BeatHopHeight(m.jumpHeight,duration,m.maxGravity,m.maxFallSpeed));
    if(r.version>=2) {
     var plan=m.normalJumpTiming.Plan(a.songTime,beat,r.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     duration=plan.Duration;height=plan.height;
    }
    replay.flights.Add(new Flight { start=a.songTime,duration=duration,height=height }); land=a.songTime+duration;
   }
   last=a.songTime;
  }
  foreach(var h in r.hazards) {
   if(!Finite(h.distance) || !Finite(h.width) || !Finite(h.depth) || !Finite(h.height) || h.distance<0 || h.distance>r.length ||
    h.lane < -1 || h.lane>1 || h.width<=0 || h.depth<=0 || h.height<=0 || h.width>r.length*2 || h.depth>r.length*2)
    throw new ArgumentException("Invalid hazard dimensions or station.");
  }
  foreach(var n in r.novas) if(!Finite(n.distance) || !Finite(n.height) || n.distance<0 || n.distance>r.length || n.height<0 || n.lane < -1 || n.lane>1)
   throw new ArgumentException("Invalid NOVA station.");
  return replay;
 }
 public static ProceduralValidation ValidateCompletion(ProceduralRecipe recipe,ProceduralMotionProfile profile) {
  var clone=UnityEngine.JsonUtility.FromJson<ProceduralRecipe>(UnityEngine.JsonUtility.ToJson(recipe));
  if(clone.version>=2) clone.witness=clone.completionWitness;
  return Validate(clone,profile,false);
 }
 public static ProceduralValidation Validate(ProceduralRecipe recipe,ProceduralMotionProfile profile,bool requireAllNovas) {
  var result=new ProceduralValidation();
  Replay r;
  try { r=Prepare(recipe,profile); }
  catch(ArgumentException e) { result.message=e.Message; return result; }
  if(!ProceduralGeometry.Validate(r.curve,out string geometry)) { result.message=geometry; return result; }
  double dt=Math.Min(1.0/120,Math.Min(profile.laneChangeSeconds/12.0,60.0/recipe.bpm/profile.subdivisions/8));
  if(recipe.duration/dt>1000000) { result.message="Simulation exceeds one million steps."; return result; }
  var collected=new bool[recipe.novas.Length];
  double s=0,t=0,margin=recipe.frameMarginSeconds;
  double minMetric=1;
  for(int i=0;i<r.curve.Count;i++) minMetric=Math.Min(minMetric,1-Math.Abs(r.curve.Piece(i).Curvature)*r.curve.Width/3);
  double longitudinalMargin=profile.speed*margin/minMetric+.002;
  while(t<recipe.duration-1e-8) {
   double next=Math.Min(recipe.duration,t+dt);
   // Split exactly at action/transition boundaries; use the same midpoint-lane metric as RunnerMotor.
   foreach(var a in recipe.witness) {
    if(a.songTime>t+1e-8 && a.songTime<next) next=a.songTime;
    double end=a.songTime+profile.laneChangeSeconds;
    if(end>t+1e-8 && end<next) next=end;
   }
   double ns=r.recipe.version>=7 && r.recipe.centerlineTiming?Math.Min(r.curve.Length,s+profile.speed*(next-t)):r.curve.Advance(s,profile.speed*(next-t),(r.Lateral(t)+r.Lateral(next))*.5);
   r.LateralBounds(t-margin,next+margin,out double lo,out double hi);
   r.HeightBounds(t-margin,next+margin,out double bottom,out double top);
   for(int i=0;i<recipe.hazards.Length;i++) {
    var h=recipe.hazards[i]; if(bottom>h.height+.02) continue;
    var hp=r.curve.Evaluate(h.distance,h.lane*r.curve.Width/3);
    Bounds(r.curve,Math.Max(0,s-longitudinalMargin),Math.Min(r.curve.Length,ns+longitudinalMargin),lo,hi,hp,
     out double minX,out double maxX,out double minZ,out double maxZ);
    double radius=profile.radius+.02;
    if(minX<=h.width/2+radius && maxX>=-h.width/2-radius && minZ<=h.depth/2+radius && maxZ>=-h.depth/2-radius) {
     result.message="Witness swept collision with hazard "+i+" at song time "+t.ToString("F4",System.Globalization.CultureInfo.InvariantCulture)+".";
     result.simulatedSeconds=(float)t; return result;
    }
   }
   for(int i=0;i<recipe.novas.Length;i++) {
    if(collected[i]) continue;
    var n=recipe.novas[i];
    if(n.distance<s-1e-6 || n.distance>ns+1e-6) continue;
    double fraction=ns>s?(n.distance-s)/(ns-s):0;
    double at=t+Math.Max(0,Math.Min(1,fraction))*(next-t);
    r.LateralBounds(at-margin,at+margin,out double nl,out double nh);
    r.HeightBounds(at-margin,at+margin,out double yl,out double yh);
    double x=n.lane*r.curve.Width/3;
    // Require the pickup's centre inside the capsule's cylindrical core for
    // every timing offset. No assumption about the template's pickup radius.
    double dx=Math.Max(Math.Abs(x-nl),Math.Abs(x-nh));
    double dy=Math.Max(0,Math.Max(yh+profile.radius-n.height,n.height-(yl+profile.bodyHeight-profile.radius)));
    double reach=profile.radius+(recipe.version>=2?profile.novaPickupRadius*.75:0);
    if(dx*dx+dy*dy<=reach*reach) {
     collected[i]=true; result.collectedNovas++;
    }
   }
   s=ns; t=next; result.simulationSteps++;
  }
  result.simulatedSeconds=(float)t;
  if(s<r.curve.Length-.01) { result.message="Witness did not reach finish within recipe duration (lane metric included)."; return result; }
  // Early finish is also a bad timing certificate: truncation must not hide a wrong duration.
  double actual=DistanceUnclampedTime(r,recipe.duration-dt);
  if(actual>=r.curve.Length-.001 && dt*profile.speed>.01) { result.message="Witness reaches finish before declared duration."; return result; }
  if(requireAllNovas && result.collectedNovas!=recipe.novas.Length) { result.message="Witness misses NOVAs: collected "+result.collectedNovas+" / "+recipe.novas.Length+"."; return result; }
  result.success=true; result.message="Certified timed witness, swept collision clearance and "+result.collectedNovas+" NOVAs.";
  return result;
 }
 // Public progress for previews/replay diagnostics. It integrates the actual lane
 // metric, never substitutes speed*time on a curved offset lane.
 public static double GetRouteDistanceAtSongTime(ProceduralRecipe recipe,ProceduralMotionProfile profile,double songTime) {
  if(!Finite(songTime)) throw new ArgumentOutOfRangeException(nameof(songTime));
  return DistanceUnclampedTime(Prepare(recipe,profile),Math.Max(0,Math.Min(recipe.duration,songTime)));
 }
 static double DistanceUnclampedTime(Replay r,double time) {
  double s=0,t=0,dt=Math.Min(1.0/240,r.motion.laneChangeSeconds/24.0);
  while(t<time-1e-9) {
   double next=Math.Min(time,t+dt);
   s=r.recipe.version>=7 && r.recipe.centerlineTiming?Math.Min(r.curve.Length,s+r.motion.speed*(next-t)):r.curve.Advance(s,r.motion.speed*(next-t),(r.Lateral(t)+r.Lateral(next))*.5); t=next;
  }
  return s;
 }
 // Exact extrema of offset circular arcs, projected into a hazard's local axes.
 // Taking both lateral extremes encloses every smooth transition between them.
 static void Bounds(TrackCurve curve,double from,double to,double lo,double hi,TrackPose origin,
  out double minX,out double maxX,out double minZ,out double maxZ) {
  double ax=double.MaxValue,bx=double.MinValue,az=double.MaxValue,bz=double.MinValue;
  int first=curve.SegmentAt(from),last=curve.SegmentAt(to);
  for(int i=first;i<=last;i++) {
   var p=curve.Piece(i); var entry=curve.Entry(i);
   double a=Math.Max(0,from-curve.StartDistance(i)),b=Math.Min(p.Length,to-curve.StartDistance(i));
   AddBounds(p,entry,a,lo,hi,origin,ref ax,ref bx,ref az,ref bz);
   AddBounds(p,entry,b,lo,hi,origin,ref ax,ref bx,ref az,ref bz);
   if(p.Curvature!=0) {
    double h0=entry.Heading+a*p.Curvature,h1=entry.Heading+b*p.Curvature;
    int low=(int)Math.Ceiling((Math.Min(h0,h1)-origin.Heading)/(Math.PI/2));
    int high=(int)Math.Floor((Math.Max(h0,h1)-origin.Heading)/(Math.PI/2));
    for(int k=low;k<=high;k++) AddBounds(p,entry,(origin.Heading+k*Math.PI/2-entry.Heading)/p.Curvature,lo,hi,origin,ref ax,ref bx,ref az,ref bz);
   }
  }
  minX=ax; maxX=bx; minZ=az; maxZ=bz;
 }
 static void AddBounds(TrackPiece p,TrackPose entry,double s,double lo,double hi,TrackPose o,ref double minX,ref double maxX,ref double minZ,ref double maxZ) {
  for(int side=0;side<2;side++) {
   var q=TrackCurve.EvaluatePiece(p,entry,s,side==0?lo:hi); double x=q.X-o.X,z=q.Z-o.Z;
   double localX=x*Math.Cos(o.Heading)-z*Math.Sin(o.Heading),localZ=x*Math.Sin(o.Heading)+z*Math.Cos(o.Heading);
   minX=Math.Min(minX,localX); maxX=Math.Max(maxX,localX); minZ=Math.Min(minZ,localZ); maxZ=Math.Max(maxZ,localZ);
  }
 }
}
}
