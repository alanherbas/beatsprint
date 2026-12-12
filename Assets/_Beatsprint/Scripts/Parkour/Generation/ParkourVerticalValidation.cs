using System;
using System.Linq;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Additional v4 checks; the previous validator and its two witnesses remain mandatory.
public static class ParkourVerticalValidation {
 public static void Validate(ParkourGraphRecipe r){
  if(r.algorithmVersion<4)return;
  foreach(var e in r.edges){
   if(e.action==ParkourTraversalAction.HeldJump||e.action==ParkourTraversalAction.ShortJump){
    if(Vector3.Distance(ParkourGraphGeometry.JumpAt(r,e,e.flightSeconds),e.points[1])>.015f)throw new InvalidOperationException("Jump connector differs from captured ballistic endpoint.");
    if(ParkourGraphGeometry.Support(r,e.points[0],.12f,r.motion.radius+.1f)<0)throw new InvalidOperationException("Jump launch has no capsule support.");
   }
  }
  foreach(var roof in r.solids.Where(s=>s.roof))foreach(var other in r.solids)if(roof.id!=other.id&&ParkourGraphGeometry.Overlap(roof,other))throw new InvalidOperationException("Roof intersects another physical solid: "+roof.label+" / "+other.label);
  foreach(var n in r.novas)foreach(var solid in r.solids){var p=Quaternion.Inverse(solid.rotation)*(n.position-solid.center);var half=solid.size*.5f;if(Mathf.Abs(p.x)<half.x-.01f&&Mathf.Abs(p.y)<half.y-.01f&&Mathf.Abs(p.z)<half.z-.01f)throw new InvalidOperationException("NOVA inside physical geometry.");}
  if(r.algorithmVersion>=5){if(ParkourLegacySlideSupports.Derive(r).Count!=0)throw new InvalidOperationException("Slide roof has missing side supports.");foreach(var post in r.solids)if(post.label.Contains("side support"))foreach(var other in r.solids)if(post.id!=other.id&&ParkourGraphGeometry.Overlap(post,other))throw new InvalidOperationException("Slide support overlap: "+other.label);}
  if(r.algorithmVersion>=5)foreach(var roof in r.solids.Where(s=>s.roof)){
   var crouch=r.edges.FirstOrDefault(e=>e.module==roof.module&&e.action==ParkourTraversalAction.Crouch);
   if(crouch==null)throw new InvalidOperationException("Slide roof lacks a declared crouch passage.");
   float floor=crouch.points[0].y,clearance=roof.center.y-roof.size.y*.5f-floor;
   if(clearance<r.motion.crouchHeight+.06f||clearance>=r.motion.standingHeight-.1f)throw new InvalidOperationException("Actual roof clearance invalid.");
   if(roof.center.y+roof.size.y*.5f-floor<=r.motion.heldHeight+r.motion.stepHeight+.2f)throw new InvalidOperationException("Required passage has a trivially jumpable roof.");
  }
  foreach(var m in r.segments.Where(m=>m.definition.kind==ParkourModuleKind.SlideTunnel)){
   var roof=r.solids.First(s=>s.module==m.id&&s.roof);float top=(roof.center+roof.rotation*Vector3.up*roof.size.y*.5f).y;
   if(top-m.position.y<=r.motion.heldHeight+r.motion.stepHeight+.2f)throw new InvalidOperationException("Mandatory slide has a trivially jumpable roof.");
   if(m.definition.tunnelClearance<r.motion.crouchHeight+.06f||m.definition.tunnelClearance>=r.motion.standingHeight-.1f)throw new InvalidOperationException("Slide clearance does not distinguish standing/crouching.");
  }
 }
 public static Bounds Envelope(ParkourGraphRecipe r,ParkourSegmentPlan m,float clearance=0){var b=new Bounds(m.position,Vector3.zero);foreach(var s in r.solids)if(s.module==m.id)b.Encapsulate(ParkourGraphGeometry.Bounds(s));b.Expand(clearance*2);return b;}
}
}
