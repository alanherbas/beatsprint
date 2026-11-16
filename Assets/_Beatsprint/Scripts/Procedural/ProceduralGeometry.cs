using System;
using System.Collections.Generic;

namespace Beatsprint {
// Conservative road ribbon: padded chords enclose the curved road, SAT rejects
// non-neighbour cells with positive-area overlap. Shared edges are legal.
public static class ProceduralGeometry {
 struct Point { public double x,z; public Point(double a,double b) { x=a; z=b; } }
 sealed class Cell {
  public Point[] p;
  public double minX=double.MaxValue,minZ=double.MaxValue,maxX=double.MinValue,maxZ=double.MinValue;
  public Cell(Point[] points) {
   p=points;
   foreach(var q in p) { minX=Math.Min(minX,q.x); maxX=Math.Max(maxX,q.x); minZ=Math.Min(minZ,q.z); maxZ=Math.Max(maxZ,q.z); }
  }
 }
 static Point Offset(TrackPose p,double lateral) { return new Point(p.X+Math.Cos(p.Heading)*lateral,p.Z-Math.Sin(p.Heading)*lateral); }
 public static bool Validate(TrackCurve curve,out string message) {
  if(curve==null) { message="Missing curve."; return false; }
  var original=curve;
  var pieces=new TrackPiece[original.Count+2];
  pieces[0]=new TrackPiece(TrackPieceKind.Straight,4,1,original.Width);
  for(int i=0;i<original.Count;i++) pieces[i+1]=original.Piece(i);
  pieces[pieces.Length-1]=new TrackPiece(TrackPieceKind.Straight,6,1,original.Width);
  var entry=original.Entry(0);
  curve=new TrackCurve(new TrackPose(entry.X-4*Math.Sin(entry.Heading),entry.Z-4*Math.Cos(entry.Heading),entry.Heading),pieces);
  double pad=.00001;
  int count=0;
  for(int i=0;i<curve.Count;i++) {
   var p=curve.Piece(i);
   int n=(int)Math.Ceiling(p.Length/2);
   if(n<1 || n>4096 || count+n>4096) { message="Geometry exceeds 4096-cell validation budget."; return false; }
   count+=n;
   if(p.Kind!=TrackPieceKind.Straight)
    pad=Math.Max(pad,(p.Radius+p.Width/2)*(1/Math.Cos(p.Length/p.Radius/n/2)-1)+.00001);
  }
  var cells=new List<Cell>(count);
  double half=curve.Width/2+pad;
  var start=curve.Evaluate(0,0);
  var apronStart=new TrackPose(start.X-4*Math.Sin(start.Heading),start.Z-4*Math.Cos(start.Heading),start.Heading);
  cells.Add(new Cell(new[]{Offset(apronStart,-half),Offset(apronStart,half),Offset(start,half),Offset(start,-half)}));
  for(int i=0;i<curve.Count;i++) {
   var p=curve.Piece(i); int n=(int)Math.Ceiling(p.Length/2);
   for(int j=0;j<n;j++) {
    var a=TrackCurve.EvaluatePiece(p,curve.Entry(i),p.Length*j/n,0);
    var b=TrackCurve.EvaluatePiece(p,curve.Entry(i),p.Length*(j+1)/n,0);
    cells.Add(new Cell(new[]{Offset(a,-half),Offset(a,half),Offset(b,half),Offset(b,-half)}));
   }
  }
  var finish=curve.Evaluate(curve.Length,0);
  var apronEnd=new TrackPose(finish.X+6*Math.Sin(finish.Heading),finish.Z+6*Math.Cos(finish.Heading),finish.Heading);
  cells.Add(new Cell(new[]{Offset(finish,-half),Offset(finish,half),Offset(apronEnd,half),Offset(apronEnd,-half)}));
  for(int i=0;i<cells.Count;i++) for(int j=i+2;j<cells.Count;j++) {
   var a=cells[i]; var b=cells[j];
   if(a.maxX<=b.minX+1e-7 || b.maxX<=a.minX+1e-7 || a.maxZ<=b.minZ+1e-7 || b.maxZ<=a.minZ+1e-7) continue;
   if(!Separated(a.p,b.p) && !Separated(b.p,a.p)) { message="Road intersects itself at ribbon cells "+i+" and "+j+"."; return false; }
  }
  message="Non-intersecting road ribbon."; return true;
 }
 static bool Separated(Point[] a,Point[] b) {
  for(int i=0;i<4;i++) {
   var p=a[i]; var q=a[(i+1)%4]; double nx=-(q.z-p.z),nz=q.x-p.x;
   double amin=double.MaxValue,amax=double.MinValue,bmin=double.MaxValue,bmax=double.MinValue;
   foreach(var v in a) { double d=v.x*nx+v.z*nz; amin=Math.Min(amin,d); amax=Math.Max(amax,d); }
   foreach(var v in b) { double d=v.x*nx+v.z*nz; bmin=Math.Min(bmin,d); bmax=Math.Max(bmax,d); }
   if(amax<=bmin+1e-7 || bmax<=amin+1e-7) return true;
  }
  return false;
 }
}
}
