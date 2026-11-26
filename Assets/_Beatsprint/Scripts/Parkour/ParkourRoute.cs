using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public struct ParkourRouteFrame {public Vector3 position,tangent;public int segment;public float distance;}
public sealed class ParkourRoute : MonoBehaviour {
 public Generation.ParkourGraphRoute graph;
 public Transform[] nodes=Array.Empty<Transform>();
 [Min(.5f)] public float cornerCaptureRadius=6;
 float[] cumulative=Array.Empty<float>();
 public float Length {get;private set;}
 public void Rebuild() {
  if(graph&&graph.Ready){graph.Prepare();Length=graph.Data.totalProgress;return;}
  if(nodes==null || nodes.Length<2) throw new InvalidOperationException("Parkour route needs at least two nodes.");
  cumulative=new float[nodes.Length];Length=0;
  for(int i=0;i<nodes.Length;i++) {if(!nodes[i]) throw new InvalidOperationException("Missing parkour route node.");if(i>0) {float length=Vector3.Distance(nodes[i-1].position,nodes[i].position);if(length<.05f) throw new InvalidOperationException("Duplicate/degenerate parkour route nodes.");Length+=length;cumulative[i]=Length;}}
 }
 void Ensure() {if(graph&&graph.Ready){if(Length<=0)Rebuild();return;}if(cumulative.Length!=nodes.Length || cumulative.Length<2) Rebuild();}
 public ParkourRouteFrame Evaluate(float distance) {
  if(graph&&graph.Ready){Ensure();return graph.Evaluate(distance);}
  Ensure();int index=0;while(index<nodes.Length-2 && cumulative[index+1]<distance) index++;
  Vector3 tangent=(nodes[index+1].position-nodes[index].position).normalized;
  float along=distance-cumulative[index];if(index>0) along=Mathf.Max(0,along);
  if(index<nodes.Length-2) along=Mathf.Min(along,cumulative[index+1]-cumulative[index]);
  return new ParkourRouteFrame {position=nodes[index].position+tangent*along,tangent=tangent,segment=index,distance=distance};
 }
 // Local continuity prevents nearest-point jumps to unrelated close platforms.
 public ParkourRouteFrame Project(Vector3 point,int previousSegment,float previousDistance,float maxArcChange) {
  if(graph&&graph.Ready)return graph.Project(point,previousSegment,previousDistance,maxArcChange);
  Ensure();float best=float.PositiveInfinity,result=previousDistance;int selected=Mathf.Clamp(previousSegment,0,nodes.Length-2);
  for(int i=Mathf.Max(0,selected-1);i<=Mathf.Min(nodes.Length-2,selected+1);i++) {
   if(i!=selected && Vector3.Distance(point,nodes[i>selected?i:selected].position)>cornerCaptureRadius) continue;
   Vector3 edge=nodes[i+1].position-nodes[i].position;float u=Mathf.Clamp01(Vector3.Dot(point-nodes[i].position,edge)/edge.sqrMagnitude);
   float d=cumulative[i]+u*edge.magnitude;
   Vector3 on=nodes[i].position+edge*u;float error=(point-on).sqrMagnitude;
   if(error<best-.0001f) {best=error;result=Mathf.Clamp(d,previousDistance-maxArcChange,previousDistance+maxArcChange);}
  }
  return Evaluate(Mathf.Clamp(result,0,Length));
 }
 public float ClosestDistanceForAuthoring(Vector3 point) {
  if(graph&&graph.Ready){float graphBest=float.PositiveInfinity,value=0;foreach(var edge in graph.Data.edges){var frame=graph.Project(point,edge.id,edge.progressStart,graph.Data.totalProgress);float score=(frame.position-point).sqrMagnitude;if(score<graphBest){graphBest=score;value=frame.distance;}}return value;}
  Ensure();float best=float.PositiveInfinity,result=0;
  for(int i=0;i<nodes.Length-1;i++) {var edge=nodes[i+1].position-nodes[i].position;float u=Mathf.Clamp01(Vector3.Dot(point-nodes[i].position,edge)/edge.sqrMagnitude);float error=(point-nodes[i].position-edge*u).sqrMagnitude;if(error<best){best=error;result=cumulative[i]+u*edge.magnitude;}}
  return result;
 }
}
}
