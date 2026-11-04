using System;
using UnityEngine;
namespace Beatsprint {
public struct TrackFrame {
 public Vector3 Center, Forward, Right;
 public Quaternion Rotation;
 public Vector3 At(float lateral,float height=0) { return Center+Right*lateral+Vector3.up*height; }
}
[DisallowMultipleComponent]
public sealed class TrackRoute : MonoBehaviour {
 [SerializeField] TrackSegment[] segments;
 TrackCurve curve;
 float floorY;
 public TrackSegment[] Segments => segments==null?Array.Empty<TrackSegment>():(TrackSegment[])segments.Clone();
 public TrackCurve Curve { get { EnsureBuilt(); return curve; } }
 public float Length => (float)Curve.Length;
 public float Width => (float)Curve.Width;
 public float LaneSpacing => Width/3;
 public void Configure(TrackSegment[] pieces) { segments=(TrackSegment[])pieces.Clone(); curve=null; Rebuild(); }
 public bool TryRebuild(out string error) {
  try { Rebuild(); error=null; return true; }
  catch(Exception e) { curve=null; error=e.Message; return false; }
 }
 public void Rebuild() {
  if(segments==null || segments.Length==0 || !segments[0]) throw new InvalidOperationException("BEATSPRINT: route has no entry segment.");
  var definitions=new TrackPiece[segments.Length];
  for(int i=0;i<segments.Length;i++) {
   if(!segments[i]) throw new InvalidOperationException("BEATSPRINT: missing route segment "+i);
   definitions[i]=segments[i].Definition;
  }
  var origin=segments[0].transform;
  var built=new TrackCurve(new TrackPose(origin.position.x,origin.position.z,origin.eulerAngles.y*Mathf.Deg2Rad),definitions);
  floorY=origin.position.y;
  for(int i=0;i<segments.Length;i++) {
   var t=segments[i].transform; var p=built.Entry(i);
   var expected=new Vector3((float)p.X,floorY,(float)p.Z);
   if(Vector3.Distance(t.position,expected)>.01f ||
      Quaternion.Angle(t.rotation,Quaternion.Euler(0,(float)p.Heading*Mathf.Rad2Deg,0))>.05f ||
      (t.lossyScale-Vector3.one).sqrMagnitude>.00001f)
    throw new InvalidOperationException("BEATSPRINT: segment "+i+" is not joined/aligned or has non-unit scale. Align its entry to the previous Exit.");
  }
  curve=built;
 }
 void EnsureBuilt() { if(curve==null) Rebuild(); }
 void OnValidate() { curve=null; }
 public TrackFrame Evaluate(double distance) {
  var p=Curve.Evaluate(distance,0);
  var rotation=Quaternion.Euler(0,(float)p.Heading*Mathf.Rad2Deg,0);
  return new TrackFrame { Center=new Vector3((float)p.X,floorY,(float)p.Z),
   Forward=rotation*Vector3.forward, Right=rotation*Vector3.right, Rotation=rotation };
 }
 public double Advance(double distance,double metres,float lateral) => Curve.Advance(distance,metres,lateral);
}}

