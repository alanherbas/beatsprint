using System;
using Beatsprint;
public static class TrackCurveTests {
 static void Check(bool value,string message) { if(!value) throw new Exception(message); }
 static double Distance(TrackPose a,TrackPose b) { return Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z)); }
 public static string Run() {
  var definitions=new[]{
   new TrackPiece(TrackPieceKind.Straight,120,12,9),new TrackPiece(TrackPieceKind.Right90,0,12,9),
   new TrackPiece(TrackPieceKind.Straight,120,12,9),new TrackPiece(TrackPieceKind.Left90,0,12,9),
   new TrackPiece(TrackPieceKind.Straight,120,12,9)};
  var curve=new TrackCurve(new TrackPose(0,0,0),definitions);
  Check(Math.Abs(curve.Length-(360+12*Math.PI))<1e-9,"Wrong total route length");
  var end=curve.Evaluate(curve.Length,0);
  Check(Distance(end,new TrackPose(144,264,0))<1e-9 && Math.Abs(end.Heading)<1e-9,"Right/left exits incorrect");
  for(int i=1;i<curve.Count;i++)
   foreach(double lane in new double[]{-3,0,3}) {
    double s=curve.StartDistance(i);
    var before=curve.Evaluate(s-1e-7,lane); var after=curve.Evaluate(s+1e-7,lane);
    Check(Distance(before,after)<1e-6 && Math.Abs(before.Heading-after.Heading)<1e-6,"Discontinuous join");
    Check(curve.Advance(s-1e-11,.1,lane)>s,"Stalled at exact boundary");
   }
  foreach(double yaw in new double[]{0,.7,Math.PI/2,Math.PI,-1.3}) {
   var transformed=new TrackCurve(new TrackPose(37,-19,yaw),definitions);
   for(int i=0;i<=400;i++)
    foreach(double lane in new double[]{-3,0,3}) {
     double s=curve.Length*i/400;
     var p=curve.Evaluate(s,lane); var q=transformed.Evaluate(s,lane);
     var expected=new TrackPose(37+Math.Cos(yaw)*p.X+Math.Sin(yaw)*p.Z,-19-Math.Sin(yaw)*p.X+Math.Cos(yaw)*p.Z,p.Heading+yaw);
     Check(Distance(q,expected)<1e-8 && Math.Abs(q.Heading-expected.Heading)<1e-8,"World-axis dependency");
    }
  }
  foreach(double lane in new double[]{-3,0,3}) {
   double s=0,physical=0; int iterations=0;
   while(s<curve.Length-.1001) {
    double next=curve.Advance(s,.1,lane);
    double chord=Distance(curve.Evaluate(s,lane),curve.Evaluate(next,lane));
    Check(Math.Abs(chord-.1)<.00002,"Lane speed changed on curve");
    Check(next>s && next<=curve.Length,"Invalid progress");
    s=next; physical+=.1;
    Check(++iterations<5000,"Route traversal stalled");
   }
   Check(Math.Abs(physical-s)<.01,"Net turn compensation drift");
  }
  // Lane changes across both corners: continuous local offset, no left/right swap.
  foreach(double start in new double[]{119,257.85}) {
   var a=curve.Evaluate(start,-3);
   for(int frame=1;frame<=120;frame++) {
    double s=start+frame/60.0*10, lateral=-3+6*Math.Min(1,frame/10.0);
    var b=curve.Evaluate(s,lateral);
    Check(Distance(a,b)<.85,"Lane transition teleported"); a=b;
    var centre=curve.Evaluate(s,0);
    Check(Math.Abs(Distance(centre,b)-Math.Abs(lateral))<1e-8,"Lane escaped local strip");
   }
  }
  var consecutive=new TrackCurve(new TrackPose(0,0,0),new[]{definitions[1],definitions[1],definitions[3],definitions[3]});
  Check(Math.Abs(consecutive.Evaluate(consecutive.Length,0).Heading)<1e-8,"Consecutive turns broke orientation");
  bool rejected=false;
  try { new TrackCurve(new TrackPose(0,0,0),new[]{new TrackPiece(TrackPieceKind.Right90,0,4,9)}); } catch(ArgumentException) { rejected=true; }
  Check(rejected,"Unsafe inner radius accepted");
  rejected=false;
  try { new TrackCurve(new TrackPose(0,0,0),new[]{definitions[0],new TrackPiece(TrackPieceKind.Straight,5,12,12)}); } catch(ArgumentException) { rejected=true; }
  Check(rejected,"Discontinuous lane width accepted");
  return "PASS: analytic length/end, joins of all three lanes, five world orientations, constant inner/outer lane speed, boundary stepping, lane changes, consecutive turns, invalid radius/width.";
 }
}

