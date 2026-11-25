using UnityEngine;
namespace Beatsprint {
[DisallowMultipleComponent]
public sealed class TrackSegment : MonoBehaviour {
 [SerializeField] TrackPieceKind kind;
 [SerializeField, Min(1)] float straightLength=120;
 [SerializeField, Min(1)] float turnRadius=12;
 [SerializeField, Min(3)] float trackWidth=9;
 public TrackPiece Definition => new TrackPiece(kind,straightLength,turnRadius,trackWidth);
 public float Length => (float)Definition.Length;
 public float Width => trackWidth;
 public float LaneSpacing => trackWidth/3;
 public Transform Entry => transform;
 public Vector3 EntryDirection => transform.forward;
 public Pose Exit {
  get {
   var p=TrackCurve.EvaluatePiece(Definition,new TrackPose(0,0,0),Length,0);
   return new Pose(transform.TransformPoint(new Vector3((float)p.X,0,(float)p.Z)),
    transform.rotation*Quaternion.Euler(0,(float)(p.Heading*Mathf.Rad2Deg),0));
  }
 }
 public void Configure(TrackPieceKind value,float length,float radius,float width) {
  kind=value; straightLength=length; turnRadius=radius; trackWidth=width;
 }
 void OnDrawGizmosSelected() {
  Gizmos.color=Color.cyan;
  Vector3 previous=transform.position;
  for(int i=1;i<=32;i++) {
   var p=TrackCurve.EvaluatePiece(Definition,new TrackPose(0,0,0),Length*i/32,0);
   var next=transform.TransformPoint(new Vector3((float)p.X,0,(float)p.Z));
   Gizmos.DrawLine(previous,next); previous=next;
  }
  Gizmos.DrawWireSphere(transform.position,.35f); Gizmos.DrawWireSphere(Exit.position,.35f);
 }
}}

