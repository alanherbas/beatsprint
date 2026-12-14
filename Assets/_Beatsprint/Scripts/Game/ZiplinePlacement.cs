using UnityEngine;using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
public static class ZiplinePlacement {
 public static Vector3 Boarding(ParkourGraphRecipe recipe,Vector3 start,Vector3 end,float beyond){
  Vector3 direction=Vector3.ProjectOnPlane(end-start,Vector3.up).normalized;
  foreach(var s in recipe.solids){if(!s.walkable)continue;var inverse=Quaternion.Inverse(s.rotation);Vector3 p=inverse*(start-s.center),d=inverse*direction,h=s.size*.5f;
   if(Mathf.Abs(p.x)>h.x+.05f||Mathf.Abs(p.z)>h.z+.05f||p.y<h.y-.1f||p.y>h.y+2.5f)continue;
   float tx=Mathf.Abs(d.x)<.001f?float.PositiveInfinity:((d.x>0?h.x:-h.x)-p.x)/d.x;
   float tz=Mathf.Abs(d.z)<.001f?float.PositiveInfinity:((d.z>0?h.z:-h.z)-p.z)/d.z;
   float shift=Mathf.Min(tx,tz)+beyond;if(shift<0||shift>3)return start;Vector3 result=start+direction*shift;
   for(int i=0;i<=32;i++)if(!ParkourGraphGeometry.CapsuleClear(recipe,Vector3.Lerp(result,end,i/32f),recipe.motion.standingHeight,out _))return start;
   return result;
  }return start;
 }
}
}
