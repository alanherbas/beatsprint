using System;
namespace Beatsprint {
public enum TrackPieceKind { Straight, Right90, Left90 }
public struct TrackPose {
 public double X, Z, Heading;
 public TrackPose(double x,double z,double heading) { X=x; Z=z; Heading=heading; }
}
public struct TrackPiece {
 public TrackPieceKind Kind;
 public double StraightLength, Radius, Width;
 public TrackPiece(TrackPieceKind kind,double length,double radius,double width) {
  Kind=kind; StraightLength=length; Radius=radius; Width=width;
 }
 public double Length { get { return Kind==TrackPieceKind.Straight?StraightLength:Radius*Math.PI/2; } }
 public double Curvature { get { return Kind==TrackPieceKind.Straight?0:(Kind==TrackPieceKind.Right90?1:-1)/Radius; } }
}
// Pure analytic centreline; no camera, player, audio or Unity frame dependency.
public sealed class TrackCurve {
 readonly TrackPiece[] pieces;
 readonly TrackPose[] entries;
 readonly double[] starts;
 public int Count { get { return pieces.Length; } }
 public double Length { get; private set; }
 public double Width { get { return pieces[0].Width; } }
 public TrackCurve(TrackPose origin,TrackPiece[] definitions) {
  if(definitions==null || definitions.Length==0) throw new ArgumentException("Track needs at least one piece.");
  pieces=(TrackPiece[])definitions.Clone(); entries=new TrackPose[pieces.Length]; starts=new double[pieces.Length];
  var entry=origin;
  for(int i=0;i<pieces.Length;i++) {
   var p=pieces[i];
   if(!Finite(p.Length) || p.Length<=0 || !Finite(p.Width) || p.Width<=0 ||
      (p.Kind!=TrackPieceKind.Straight && (!Finite(p.Radius) || p.Radius<=p.Width/2+.5)) ||
      Math.Abs(p.Width-pieces[0].Width)>.001)
    throw new ArgumentException("Pieces need positive dimensions, matching widths and radius > half width + 0.5.");
   starts[i]=Length; entries[i]=entry; Length+=p.Length;
   entry=EvaluatePiece(p,entry,p.Length,0);
  }
 }
 static bool Finite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
 public double StartDistance(int index) { return starts[index]; }
 public TrackPose Entry(int index) { return entries[index]; }
 public TrackPiece Piece(int index) { return pieces[index]; }
 public int SegmentAt(double distance) {
  if(!Finite(distance)) throw new ArgumentOutOfRangeException("distance");
  for(int i=pieces.Length-1;i>0;i--) if(distance>=starts[i]) return i;
  return 0;
 }
 public TrackPose Evaluate(double distance,double lateral) {
  int i=SegmentAt(distance);
  return EvaluatePiece(pieces[i],entries[i],Math.Max(0,Math.Min(pieces[i].Length,distance-starts[i])),lateral);
 }
 public static TrackPose EvaluatePiece(TrackPiece p,TrackPose entry,double s,double lateral) {
  double k=p.Curvature, angle=entry.Heading+s*k, x=entry.X,z=entry.Z;
  if(Math.Abs(k)<1e-12) { x+=Math.Sin(angle)*s; z+=Math.Cos(angle)*s; }
  else { x+=(Math.Cos(entry.Heading)-Math.Cos(angle))/k; z+=(Math.Sin(angle)-Math.Sin(entry.Heading))/k; }
  return new TrackPose(x+Math.Cos(angle)*lateral,z-Math.Sin(angle)*lateral,angle);
 }
 // Converts actual metres along an offset lane to centreline progress.
 // Inner and outer lanes retain the same running speed, including at boundaries.
 public double Advance(double distance,double metres,double lateral) {
  if(!Finite(metres) || metres<0 || !Finite(lateral) || Math.Abs(lateral)>Width/2)
   throw new ArgumentOutOfRangeException("metres/lateral");
  double s=Math.Max(0,Math.Min(Length,distance));
  while(metres>1e-10 && s<Length) {
   int i=SegmentAt(s); double metric=1-pieces[i].Curvature*lateral;
   double available=starts[i]+pieces[i].Length-s;
   double step=Math.Min(available,metres/metric);
   s+=step; metres-=step*metric;
   if(step<1e-10) s=i+1<pieces.Length?starts[i+1]:Length;
  }
  return Math.Min(Length,s);
 }
}}


