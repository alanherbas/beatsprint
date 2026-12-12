using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class ParkourGraphGeometry {
 public static Bounds Bounds(ParkourSolid solid){Vector3 extent=solid.size*.5f;var bounds=new Bounds(solid.center,Vector3.zero);for(int i=0;i<8;i++)bounds.Encapsulate(solid.center+solid.rotation*new Vector3((i&1)==0?-extent.x:extent.x,(i&2)==0?-extent.y:extent.y,(i&4)==0?-extent.z:extent.z));return bounds;}
 public static bool Top(ParkourSolid solid,Vector3 point,out float height,float margin=0,bool requireWalkable=true){
  height=0;if(requireWalkable&&!solid.walkable)return false;Vector3 normal=solid.rotation*Vector3.up;if(normal.y<.7f)return false;
  Vector3 top=solid.center+normal*solid.size.y*.5f;height=top.y-(normal.x*(point.x-top.x)+normal.z*(point.z-top.z))/normal.y;
  var local=Quaternion.Inverse(solid.rotation)*(new Vector3(point.x,height,point.z)-solid.center);
  return Mathf.Abs(local.x)<=solid.size.x*.5f-margin+.015f&&Mathf.Abs(local.z)<=solid.size.z*.5f-margin+.015f;
 }
 public static int Support(ParkourGraphRecipe recipe,Vector3 feet,float tolerance,float margin=0){foreach(var solid in ParkourGeometryQuery.Candidates(recipe,new Bounds(feet,Vector3.one*(tolerance*2+.1f))))if(Top(solid,feet,out float y,margin)&&Mathf.Abs(y-feet.y)<=tolerance)return solid.id;return -1;}
 public static bool CapsuleClear(ParkourGraphRecipe recipe,Vector3 feet,float height,out int blocked){
  blocked=-1;float radius=recipe.motion.radius-.015f;var candidates=ParkourGeometryQuery.Candidates(recipe,new Bounds(feet+Vector3.up*(height*.5f+.045f),new Vector3(radius*2+.1f,height+.2f,radius*2+.1f)));for(int k=0;k<7;k++){
   var center=feet+Vector3.up*(.045f+Mathf.Lerp(recipe.motion.radius,height-recipe.motion.radius,k/6f));
   foreach(var solid in candidates){var local=Quaternion.Inverse(solid.rotation)*(center-solid.center);Vector3 half=solid.size*.5f;var nearest=new Vector3(Mathf.Clamp(local.x,-half.x,half.x),Mathf.Clamp(local.y,-half.y,half.y),Mathf.Clamp(local.z,-half.z,half.z));
    if((nearest-local).sqrMagnitude<radius*radius){blocked=solid.id;return false;}
   }
  }return true;
 }
 public static bool Overlap(ParkourSolid a,ParkourSolid b,float shrink=.04f){
  if(!Bounds(a).Intersects(Bounds(b)))return false;
  Vector3[] aa={a.rotation*Vector3.right,a.rotation*Vector3.up,a.rotation*Vector3.forward},bb={b.rotation*Vector3.right,b.rotation*Vector3.up,b.rotation*Vector3.forward};
  Vector3 delta=b.center-a.center,ha=Vector3.Max(Vector3.zero,a.size*.5f-Vector3.one*shrink),hb=Vector3.Max(Vector3.zero,b.size*.5f-Vector3.one*shrink);
  for(int i=0;i<15;i++){Vector3 axis=i<3?aa[i]:i<6?bb[i-3]:Vector3.Cross(aa[(i-6)/3],bb[(i-6)%3]);if(axis.sqrMagnitude<.00001f)continue;axis.Normalize();float ar=ha.x*Mathf.Abs(Vector3.Dot(aa[0],axis))+ha.y*Mathf.Abs(Vector3.Dot(aa[1],axis))+ha.z*Mathf.Abs(Vector3.Dot(aa[2],axis));float br=hb.x*Mathf.Abs(Vector3.Dot(bb[0],axis))+hb.y*Mathf.Abs(Vector3.Dot(bb[1],axis))+hb.z*Mathf.Abs(Vector3.Dot(bb[2],axis));if(Mathf.Abs(Vector3.Dot(delta,axis))>=ar+br)return false;}
  return true;
 }
 public static Vector3 At(ParkourConnection edge,float u)=>Vector3.Lerp(edge.points[0],edge.points[1],u);
 public static Vector3 JumpAt(ParkourGraphRecipe r,ParkourConnection edge,float t){bool shortJump=edge.action==ParkourTraversalAction.ShortJump;float gravity=shortJump?r.motion.shortGravity:r.motion.heldGravity,vertical=shortJump?r.motion.ShortVelocity:r.motion.HeldVelocity;Vector3 heading=Vector3.ProjectOnPlane(edge.points[1]-edge.points[0],Vector3.up).normalized;return edge.points[0]+heading*edge.requiredSpeed*t+Vector3.up*(vertical*t-.5f*gravity*t*t);}
}
}
