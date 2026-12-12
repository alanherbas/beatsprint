using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Checks concrete supported straight cuts and collision-free ballistic module-to-module cuts.
// It is deliberately not advertised as exhaustive reachability of every point on every surface.
public static class ParkourShortcutAudit {
 public static float Fastest(ParkourGraphRecipe r,ParkourTimingTuning tuning,out int cuts){
  cuts=0;var costs=new float[r.segments.Count+1];for(int i=1;i<costs.Length;i++)costs[i]=float.PositiveInfinity;
  using var query=new ParkourGeometryQuery(r);
  for(int i=0;i<r.segments.Count;i++){var m=r.segments[i];float local=ParkourCalibratedTiming.Module(r,m,tuning);Vector3 start=r.nodes[m.entry].position,end=r.nodes[m.exit].position;
   float direct=Vector3.Distance(start,end)/r.motion.sprintSpeed;
   if(direct<local-.05f&&WalkClear(r,start,end)){local=direct;cuts++;}
   costs[i+1]=Mathf.Min(costs[i+1],costs[i]+local);
   for(int j=i+2;j<r.segments.Count;j++){Vector3 destination=r.nodes[r.segments[j].entry].position,delta=destination-end;float flight=r.motion.Flight(delta.y,false);if(flight<=0||flight>3||Vector3.ProjectOnPlane(delta,Vector3.up).magnitude>r.motion.sprintSpeed*flight)continue;
    Vector3 horizontal=Vector3.ProjectOnPlane(delta,Vector3.up)/flight;bool clear=true;int samples=Mathf.CeilToInt(flight*90);
    for(int k=0;k<=samples;k++){float t=flight*k/samples;Vector3 feet=end+horizontal*t+Vector3.up*(r.motion.HeldVelocity*t-.5f*r.motion.heldGravity*t*t);if(!ParkourGraphGeometry.CapsuleClear(r,feet,r.motion.standingHeight,out _)){clear=false;break;}}
    if(!clear||ParkourGraphGeometry.Support(r,destination,.15f)<0)continue;cuts++;costs[j]=Mathf.Min(costs[j],costs[i+1]+flight+tuning.jumpSetupSeconds);
   }
  }return costs[r.segments.Count]+r.motion.sprintSpeed/(2*r.motion.acceleration);
 }
 static bool WalkClear(ParkourGraphRecipe r,Vector3 a,Vector3 b){int n=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(a,b)/.2f));for(int i=0;i<=n;i++){var p=Vector3.Lerp(a,b,(float)i/n);if(ParkourGraphGeometry.Support(r,p,.12f)<0||!ParkourGraphGeometry.CapsuleClear(r,p,r.motion.standingHeight,out _))return false;}return true;}
}
}
