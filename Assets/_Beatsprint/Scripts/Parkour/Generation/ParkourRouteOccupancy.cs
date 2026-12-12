using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Occupancy follows the connected graph while airborne; only actual floor contact can reanchor it.
public static class ParkourRouteOccupancy {
 public static ParkourRouteFrame Project(ParkourGraphRecipe r,Vector3 point,int cursor,float previous,float limit){
  cursor=Mathf.Clamp(cursor,0,r.edges.Count-1);var current=r.edges[cursor];float best=float.PositiveInfinity,result=previous;int chosen=cursor;
  int support=ParkourGraphGeometry.Support(r,point,.16f);
  // Actual contact anchors ownership to a declared walkable surface, including a wall-run landing.
  // A different floor above/below the character cannot qualify as support.
  if(support>=0){foreach(var e in r.edges){if(e.module!=r.solids[support].module||e.action!=ParkourTraversalAction.Walk&&e.action!=ParkourTraversalAction.Crouch)continue;float u=Parameter(e,point);var p=Vector3.Lerp(e.points[0],e.points[1],u);float score=(p-point).sqrMagnitude;if(Mathf.Abs(p.y-point.y)>.18f||Vector3.ProjectOnPlane(p-point,Vector3.up).magnitude>e.width*.5f+r.motion.radius||score>=best)continue;best=score;result=Mathf.Lerp(e.progressStart,e.progressEnd,u);chosen=e.id;}if(best<float.PositiveInfinity)return Frame(r,chosen,result);}
  best=float.PositiveInfinity;
  // The progress interval, not a vertical cylinder, bounds reachable neighbours. No global nearest-floor search.
  foreach(var e in r.edges){float lo=Mathf.Min(previous,previous-limit),hi=previous+limit;
   if(e.progressEnd<lo-.01f||e.progressStart>hi+.01f)continue;
   if(e.id!=cursor&&!ConnectedWithin(r,current,e,limit))continue;
   float u=Parameter(e,point),d=Mathf.Lerp(e.progressStart,e.progressEnd,u);
   var p=Vector3.Lerp(e.points[0],e.points[1],u);if(support>=0&&e.id!=cursor&&Mathf.Abs(p.y-point.y)>.35f)continue;
   if(support<0&&(e.action==ParkourTraversalAction.HeldJump||e.action==ParkourTraversalAction.ShortJump))p=ParkourGraphGeometry.JumpAt(r,e,e.flightSeconds*u);
   float score=Vector3.ProjectOnPlane(point-p,Vector3.up).sqrMagnitude+Mathf.Pow(point.y-p.y,2)*.5f;if(score>=best-.00001f)continue;best=score;chosen=e.id;result=Mathf.Clamp(d,lo,hi);
  }
  return Frame(r,chosen,result);
 }
 static bool ConnectedWithin(ParkourGraphRecipe r,ParkourConnection current,ParkourConnection target,float limit){
  if(current.module==target.module){if(current.from==target.from||current.to==target.from||current.from==target.to||current.to==target.to)return true; // short edges traversed in one sample
   return target.branch==current.branch&&Mathf.Abs(target.progressStart-current.progressEnd)<=limit+.01f;}
  return Mathf.Abs(current.module-target.module)==1&&(r.segments[current.module].exit==r.segments[target.module].entry||r.segments[target.module].exit==r.segments[current.module].entry);
 }
 public static float Parameter(ParkourConnection e,Vector3 p){var d=Vector3.ProjectOnPlane(e.points[1]-e.points[0],Vector3.up);return Mathf.Clamp01(Vector3.Dot(Vector3.ProjectOnPlane(p-e.points[0],Vector3.up),d)/Mathf.Max(.00001f,d.sqrMagnitude));}
 static Vector3 Point(ParkourConnection e,float distance)=>Vector3.Lerp(e.points[0],e.points[1],Mathf.Clamp01((distance-e.progressStart)/Mathf.Max(.001f,e.progressEnd-e.progressStart)));
 static ParkourRouteFrame Frame(ParkourGraphRecipe r,int edge,float distance){var e=r.edges[edge];return new ParkourRouteFrame{segment=edge,distance=Mathf.Clamp(distance,0,r.totalProgress),position=Point(e,distance),tangent=(e.points[1]-e.points[0]).normalized};}
}
}
