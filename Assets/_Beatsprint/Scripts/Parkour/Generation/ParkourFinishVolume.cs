using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public struct ParkourFinishVolume {
 public Vector3 origin,center,size;public Quaternion rotation;public int module;
 public Vector3 WorldCenter=>origin+rotation*center;
 public bool Sweep(Vector3 from,Vector3 to,out float enter){
  Vector3 a=Quaternion.Inverse(rotation)*(from-origin)-center,b=Quaternion.Inverse(rotation)*(to-origin)-center;float lo=0,hi=1;var half=size*.5f;
  for(int axis=0;axis<3;axis++){float delta=b[axis]-a[axis];if(Mathf.Abs(delta)<.000001f){if(Mathf.Abs(a[axis])>half[axis]){enter=0;return false;}continue;}float p=(-half[axis]-a[axis])/delta,q=(half[axis]-a[axis])/delta;if(p>q){float swap=p;p=q;q=swap;}lo=Mathf.Max(lo,p);hi=Mathf.Min(hi,q);if(lo>hi){enter=0;return false;}}
  enter=lo;return true;
 }
 public static bool TryCreate(ParkourGraphRecipe r,out ParkourFinishVolume volume,out string reason){
  volume=default;reason="Missing stable final surface.";if(r==null||r.segments.Count==0)return false;var m=r.segments[r.segments.Count-1];Vector3 forward=m.exitRotation*Vector3.forward;
  var probe=m.exitPosition-forward*1.2f;int support=ParkourGraphGeometry.Support(r,probe,.15f,r.motion.radius+.1f);if(support<0)return false;var floor=r.solids[support];if((floor.rotation*Vector3.up).y<.97f)return false;
  float length=0;foreach(int id in m.edges){var e=r.edges[id];if(e.to==m.exit&&e.action==ParkourTraversalAction.Walk)length=Vector3.Distance(e.points[0],e.points[1]);}if(length<1)return false;
  float depth=Mathf.Min(4.5f,length-.2f);foreach(var nova in r.novas)if(r.edges[nova.edge].module==m.id){float z=(Quaternion.Inverse(m.exitRotation)*(nova.feet-m.exitPosition)).z;if(z<=0)depth=Mathf.Min(depth,Mathf.Max(.35f,-z-.35f));}float width=Mathf.Min(m.definition.width,Mathf.Max(floor.size.x,floor.size.z));float upper=Mathf.Max(3f,r.motion.heldHeight+r.motion.standingHeight+.25f);if(r.advanced?.capabilities!=null)upper=Mathf.Max(upper,r.advanced.capabilities.padUp*r.advanced.capabilities.padUp/(2*r.motion.heldGravity)+.4f);
  volume=new ParkourFinishVolume{origin=m.exitPosition,rotation=m.exitRotation,center=new Vector3(0,(upper-.12f)*.5f,-depth*.5f),size=new Vector3(width-.08f,upper+.12f,depth),module=m.id};
  // All four ground corners must remain on the terminal module's stable pad.
  foreach(float x in new[]{-1f,1f})foreach(float z in new[]{-.05f,-depth+.05f}){Vector3 p=m.exitPosition+m.exitRotation*new Vector3(x*(width*.5f-.1f),0,z);if(ParkourGraphGeometry.Support(r,p,.18f)<0){reason="Finish footprint extends beyond stable final support.";return false;}}
  reason="";return true;
 }
}
}
