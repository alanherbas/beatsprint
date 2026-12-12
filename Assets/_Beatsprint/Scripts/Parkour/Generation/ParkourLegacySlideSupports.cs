using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Explicit runtime integrity overlay for archived recipes; original JSON/hash/layout coordinates are never rewritten.
public static class ParkourLegacySlideSupports {
 public const int Revision=1;
 public static List<ParkourSolid> Derive(ParkourGraphRecipe r){var added=new List<ParkourSolid>();foreach(var roof in r.solids){if(!roof.roof)continue;Vector3 right=roof.rotation*Vector3.right;float bottom=(roof.center-roof.rotation*Vector3.up*(roof.size.y*.5f)).y;
  foreach(float sign in new[]{-1f,1f}){Vector3 center=roof.center+right*(sign*(roof.size.x*.5f-.125f));var feet=new Vector3(center.x,r.segments[roof.module].position.y,center.z);int floor=-1;float floorY=float.NegativeInfinity;foreach(var solid in r.solids)if(solid.module==roof.module&&ParkourGraphGeometry.Top(solid,feet,out float y)&&y<bottom&&y>floorY){floor=solid.id;floorY=y;}if(floor<0)throw new InvalidOperationException("Slide support has no floor.");float height=bottom-floorY;center.y=floorY+height*.5f;var post=new ParkourSolid{id=r.solids.Count+added.Count,module=roof.module,label="Integrity side support",center=center,rotation=roof.rotation,size=new Vector3(.25f,height,roof.size.z),walkable=false};
   bool existing=false;foreach(var other in r.solids){if(!ParkourGraphGeometry.Overlap(post,other))continue;if(other.module==roof.module&&!other.walkable&&!other.roof&&(other.label.Contains("side support")||other.label.Contains("side wall")||other.label.StartsWith("Tunnel side "))&&other.center.y-other.size.y*.5f<=floorY+.06f&&other.center.y+other.size.y*.5f>=bottom-.06f&&Vector3.ProjectOnPlane(other.center-post.center,Vector3.up).magnitude<.6f&&other.size.y>=post.size.y-.06f&&other.size.z>=post.size.z-.06f){existing=true;break;}throw new InvalidOperationException("Slide support intersects "+other.label);}if(!existing)added.Add(post);
  }}return added;}
 public static void Apply(GameObject root,ParkourGraphRecipe r){if(r.algorithmVersion>=5)return;var posts=Derive(r);if(posts.Count==0)return;
  var effective=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(r));effective.solids.AddRange(posts);var valid=ParkourGraphValidator.Validate(effective);if(!valid.Success)throw new InvalidOperationException("Archived slide structural overlay rejected: "+valid.diagnostic);
  var renderers=root.GetComponentsInChildren<Renderer>();foreach(var post in posts){Material material=null;foreach(var renderer in renderers)if(renderer.name.Contains("roof")){material=renderer.sharedMaterial;break;}var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Integrity v1 support M"+post.module;go.transform.SetParent(root.transform);go.transform.SetPositionAndRotation(post.center,post.rotation);go.transform.localScale=post.size;go.GetComponent<Renderer>().sharedMaterial=material;}
 }
}
}
