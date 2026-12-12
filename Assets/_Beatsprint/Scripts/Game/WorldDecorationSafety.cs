using UnityEngine;using Beatsprint.Parkour.Generation;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public static class WorldDecorationSafety {
 public static bool Clear(Bounds bounds,ParkourGraphRecipe recipe,float margin=2){bounds.Expand(margin*2);foreach(var solid in recipe.solids){var h=solid.size*.5f;Vector3 e=Abs(solid.rotation*Vector3.right)*h.x+Abs(solid.rotation*Vector3.up)*h.y+Abs(solid.rotation*Vector3.forward)*h.z;if(bounds.Intersects(new Bounds(solid.center+Vector3.up,e*2+Vector3.up*2)))return false;}return true;}
 static Vector3 Abs(Vector3 v)=>new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z));
 public static Bounds BoundsOf(Transform root){var b=new Bounds(root.position,Vector3.zero);foreach(var r in root.GetComponentsInChildren<Renderer>())b.Encapsulate(r.bounds);return b;}
 public static bool Occludes(Bounds b,ParkourSession s){if(!s.view||!s.motor)return false;Vector3 origin=s.view.transform.position;Vector3 target=s.motor.transform.position+Vector3.up;var d=target-origin;if(b.IntersectRay(new Ray(origin,d.normalized),out float hit)&&hit<d.magnitude+.5f)return true;if(s.progress&&s.progress.route){target=s.progress.route.Evaluate(Mathf.Min(s.progress.route.Length,s.progress.Distance+10)).position+Vector3.up;d=target-origin;if(b.IntersectRay(new Ray(origin,d.normalized),out hit)&&hit<d.magnitude)return true;}return false;}
}
}
