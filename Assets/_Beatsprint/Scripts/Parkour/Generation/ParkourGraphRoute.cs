using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Optional adapter used by the existing route/progress/session. No player motion authority.
public sealed class ParkourGraphRoute : MonoBehaviour {
 public ParkourGraphRecipeAsset recipeAsset;public Transform branchEnergyWall;
 ParkourGraphRecipe cached;List<int>[] incident;MaterialPropertyBlock wallBlock;
 public ParkourGraphRecipe Data=>recipeAsset?recipeAsset.recipe:null;
 public bool Ready=>Data!=null;
 public void Prepare(){if(cached==Data&&incident!=null)return;cached=Data;if(cached==null)throw new InvalidOperationException("Parkour graph recipe missing.");incident=new List<int>[cached.nodes.Count];for(int i=0;i<incident.Length;i++)incident[i]=new List<int>();foreach(var edge in cached.edges){incident[edge.from].Add(edge.id);incident[edge.to].Add(edge.id);}}
 public ParkourRouteFrame Evaluate(float distance,int branch=1){Prepare();ParkourConnection selected=null;foreach(var edge in cached.edges)if(edge.branch==0||edge.branch==branch){if(distance>=edge.progressStart-.0001f&&distance<=edge.progressEnd+.0001f){selected=edge;break;}}
  if(selected==null)selected=distance<0?cached.edges[0]:cached.edges[cached.edges.Count-1];
  float u=(distance-selected.progressStart)/Mathf.Max(.001f,selected.progressEnd-selected.progressStart);Vector3 position=Vector3.LerpUnclamped(selected.points[0],selected.points[1],u);Vector3 tangent=(selected.points[1]-selected.points[0]).normalized;
  return new ParkourRouteFrame{position=position,tangent=tangent,segment=selected.id,distance=distance};
 }
 public ParkourRouteFrame Project(Vector3 point,int cursor,float previous,float limit){
  Prepare();cursor=Mathf.Clamp(cursor,0,cached.edges.Count-1);var current=cached.edges[cursor];float best=float.PositiveInfinity,result=previous;int chosen=cursor;
  Consider(current,point,previous,limit,ref best,ref result,ref chosen);
  if(Vector3.Distance(point,cached.nodes[current.from].position)<4.5f)foreach(int id in incident[current.from])Consider(cached.edges[id],point,previous,limit,ref best,ref result,ref chosen);
  if(Vector3.Distance(point,cached.nodes[current.to].position)<4.5f)foreach(int id in incident[current.to])Consider(cached.edges[id],point,previous,limit,ref best,ref result,ref chosen);
  var edge=cached.edges[chosen];float t=Mathf.Clamp01((result-edge.progressStart)/Mathf.Max(.001f,edge.progressEnd-edge.progressStart));return new ParkourRouteFrame{position=Vector3.Lerp(edge.points[0],edge.points[1],t),tangent=(edge.points[1]-edge.points[0]).normalized,segment=chosen,distance=Mathf.Clamp(result,0,cached.totalProgress)};
 }
 static void Consider(ParkourConnection edge,Vector3 point,float previous,float limit,ref float best,ref float result,ref int chosen){
  Vector3 delta=Vector3.ProjectOnPlane(edge.points[1]-edge.points[0],Vector3.up),offset=Vector3.ProjectOnPlane(point-edge.points[0],Vector3.up);float u=Mathf.Clamp01(Vector3.Dot(offset,delta)/Mathf.Max(.001f,delta.sqrMagnitude));Vector3 p=Vector3.Lerp(edge.points[0],edge.points[1],u);
  if(Mathf.Abs(point.y-p.y)>3.5f)return;float distance=Mathf.Lerp(edge.progressStart,edge.progressEnd,u);float score=Vector3.ProjectOnPlane(point-p,Vector3.up).sqrMagnitude+(point.y-p.y)*(point.y-p.y)*.5f;
  if(score>=best-.00001f)return;best=score;result=Mathf.Clamp(distance,previous-limit,previous+limit);chosen=edge.id;
 }
 public bool PhysicallyOnCursor(Vector3 feet,ParkourRouteFrame cursor,float radius){
  Prepare();if(cursor.segment<0||cursor.segment>=cached.edges.Count)return false;var edge=cached.edges[cursor.segment];
  if(Vector3.ProjectOnPlane(feet-cursor.position,Vector3.up).magnitude>edge.width*.5f+radius||Mathf.Abs(feet.y-cursor.position.y)>cached.motion.heldHeight+1)return false;
  // Highest actual support below the feet wins; a nearby unrelated upper floor is not this edge.
  ParkourSolid support=null;float highest=float.NegativeInfinity;foreach(var solid in cached.solids)if(ParkourGraphGeometry.Top(solid,feet,out float y)&&y<=feet.y+.12f&&y>highest){highest=y;support=solid;}
  if(support==null)return edge.action==ParkourTraversalAction.HeldJump||edge.action==ParkourTraversalAction.ShortJump||(int)edge.action>=(int)ParkourTraversalAction.WallRun;
  if(support.module==edge.module)return true;
  // Seam straddling is only legal with directly adjacent connected modules.
  foreach(int id in incident[edge.from])if(cached.edges[id].module==support.module)return true;
  foreach(int id in incident[edge.to])if(cached.edges[id].module==support.module)return true;
  return false;
 }
 public float ChaseSpeed(float distance,float cap){Prepare();foreach(var segment in cached.segments)if(distance<segment.progressEnd)return Mathf.Min(cap,(segment.progressEnd-segment.progressStart)/Mathf.Max(.1f,segment.expectedDuration)*cached.chasePressure);return Mathf.Min(cap,cached.chaseSpeed);}
 public void PlaceFrontier(Transform primary,float distance,bool enabled,float visualHeight=6,float visualThickness=.08f){
  if(!primary)return;var frame=Evaluate(distance);Place(primary,frame,visualHeight,visualThickness);primary.gameObject.SetActive(enabled);
  if(!branchEnergyWall)return;var alternate=Evaluate(distance,2);bool split=alternate.segment!=frame.segment&&cached.edges[alternate.segment].branch==2;
  branchEnergyWall.gameObject.SetActive(enabled&&split);if(split){Place(branchEnergyWall,alternate,visualHeight,visualThickness);if(wallBlock==null)wallBlock=new MaterialPropertyBlock();primary.GetComponent<Renderer>().GetPropertyBlock(wallBlock);branchEnergyWall.GetComponent<Renderer>().SetPropertyBlock(wallBlock);}
 }
 void Place(Transform wall,ParkourRouteFrame frame,float height,float thickness){Vector3 forward=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=Vector3.forward;wall.SetPositionAndRotation(frame.position+Vector3.up*(height*.5f),Quaternion.LookRotation(forward));wall.localScale=new Vector3(cached.edges[frame.segment].width+2,height,thickness);}
}
}
