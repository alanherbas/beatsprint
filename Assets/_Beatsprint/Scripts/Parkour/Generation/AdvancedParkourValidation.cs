using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class AdvancedParkourValidation {
 static void Need(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
 public static void Validate(ParkourGraphRecipe r,ParkourConnection edge){
  Need(r.advanced!=null&&r.advanced.capabilities!=null,"Missing advanced capability snapshot.");var link=r.advanced.links.Find(l=>l.edge==edge.id);Need(link!=null,"Advanced edge has no transition certificate.");var c=r.advanced.capabilities;
  Need(ParkourGraphGeometry.Support(r,edge.points[0],.12f,r.motion.radius)>=0&&ParkourGraphGeometry.Support(r,edge.points[1],.12f,r.motion.landingMargin)>=0,"Advanced entry/landing has insufficient support.");
  if(edge.action==ParkourTraversalAction.WallRun||edge.action==ParkourTraversalAction.WallToWall||edge.action==ParkourTraversalAction.WallJump)Need(c.wallRunSpeed>=6.5f&&c.wallReach>=.6f&&c.wallGravity<=.12f&&c.wallDuration>=1.05f,"Wall course exceeds the conservatively supported speed/reach/gravity envelope.");
  if(edge.action==ParkourTraversalAction.JumpPad||edge.action==ParkourTraversalAction.WallJump){
   Need(link.seconds>0&&Vector3.ProjectOnPlane(link.velocity,Vector3.up).magnitude<=14,"Advanced launch exceeds speed limit.");Vector3 end=link.launch+link.velocity*link.seconds-Vector3.up*(.5f*r.motion.heldGravity*link.seconds*link.seconds);Need(Vector3.Distance(end,edge.points[1])<.02f,"Ballistic end does not match certified landing.");
   int n=Mathf.CeilToInt(link.seconds*120);for(int i=0;i<=n;i++){float t=link.seconds*i/n;Vector3 p=link.launch+link.velocity*t-Vector3.up*(.5f*r.motion.heldGravity*t*t);Need(ParkourGraphGeometry.CapsuleClear(r,p,r.motion.standingHeight,out _),"Advanced launch intersects geometry.");}
   if(edge.action==ParkourTraversalAction.WallJump)Need(link.wallCount==1&&c.wallJumpUp>=link.velocity.y&&c.wallCooldown<.5f,"Wall-jump capability insufficient.");
   return;
  }
  if(edge.action==ParkourTraversalAction.Zipline){
   Need(c.zipSpeed>=4&&link.seconds>=Vector3.Distance(link.start,link.end)/c.zipSpeed,"Zipline duration underestimates traversal.");
   for(int i=0;i<=80;i++){var p=Vector3.Lerp(link.start,link.end+Vector3.up*.05f,i/80f);Need(ParkourGraphGeometry.CapsuleClear(r,p,r.motion.standingHeight,out _),"Zipline body corridor blocked.");}return;
  }
  Need(link.wallCount>0&&r.advanced.wallSolids.Count>=link.wallCount&&c.wallDuration>=1.05f,"Wall course needs marked surfaces and sufficient duration.");
  if(edge.action==ParkourTraversalAction.WallToWall){Need(c.maximumWalls>=2&&c.wallJumpAway>=4.8f&&c.wallJumpUp>=7.8f&&c.wallCooldown<=.3f,"Wall-to-wall exceeds captured impulses/cooldown.");Need(c.wallRunSpeed*c.wallDuration+2.1f>=8,"Wall-to-wall cannot reach the landing before wall-run expires.");}
  for(int i=0;i<=80;i++){Vector3 p=Vector3.Lerp(edge.points[0],edge.points[1],i/80f)+Vector3.up*(Mathf.Sin(i/80f*Mathf.PI)*1.4f);Need(ParkourGraphGeometry.CapsuleClear(r,p,r.motion.standingHeight,out _),"Wall-run sampled corridor is blocked.");}
 }
}
}
