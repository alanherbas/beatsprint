using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// A constructive, conservative certificate for the authored box templates, not a PhysX proof.
public static class ParkourGraphValidator {
 public static ParkourGraphValidation Validate(ParkourGraphRecipe r){
  var result=new ParkourGraphValidation();using var geometryQuery=new ParkourGeometryQuery(r);try{
   Require(r.algorithmVersion>=1&&r.algorithmVersion<=ParkourGraphRecipe.CurrentVersion,"Unsupported parkour graph recipe version.");r.motion.Validate();Require(r.segments.Count>=2&&r.nodes.Count>2,"Empty route.");
   if(r.algorithmVersion>=2)Require(r.advanced!=null&&r.advanced.budget!=null&&r.advanced.budget.Success,"Deadline budget invalid/missing.");
   var reached=new HashSet<int>{r.segments[0].entry};int guard=0;bool changed=true;while(changed&&guard++<=r.edges.Count){changed=false;foreach(var edge in r.edges)if(reached.Contains(edge.from)&&reached.Add(edge.to))changed=true;}
   Require(reached.Contains(r.segments.Last().exit),"No start-to-finish route.");
   Require(reached.Count==r.nodes.Count,"Disconnected graph node.");
   var leadsToFinish=new HashSet<int>{r.segments.Last().exit};changed=true;guard=0;while(changed&&guard++<=r.edges.Count){changed=false;foreach(var edge in r.edges)if(leadsToFinish.Contains(edge.to)&&leadsToFinish.Add(edge.from))changed=true;}Require(leadsToFinish.Count==r.nodes.Count,"An offered branch ends before the finish.");
   var incoming=new int[r.nodes.Count];foreach(var e in r.edges)incoming[e.to]++;var pending=new Queue<int>();for(int i=0;i<incoming.Length;i++)if(incoming[i]==0)pending.Enqueue(i);int processed=0;
   while(pending.Count>0){int node=pending.Dequeue();processed++;foreach(var e in r.edges)if(e.from==node&&--incoming[e.to]==0)pending.Enqueue(e.to);}Require(processed==r.nodes.Count,"Graph contains a cycle.");
   foreach(var edge in r.edges){Require(edge.from>=0&&edge.to>=0&&edge.from<r.nodes.Count&&edge.to<r.nodes.Count&&edge.progressEnd>edge.progressStart,"Invalid graph connection/progress.");Require((edge.points[0]-r.nodes[edge.from].position).magnitude<.005f&&(edge.points[1]-r.nodes[edge.to].position).magnitude<.005f,"Disconnected entry/exit.");ValidateEdge(r,edge);}
   if(r.algorithmVersion>=5)Require(ParkourFinishVolume.TryCreate(r,out _,out var finishReason),"Invalid terminal arrival: "+finishReason);
   Phase071Validation.Validate(r);ParkourVerticalValidation.Validate(r);result.finish=result.allBranches=true;
   foreach(var a in r.solids)foreach(var b in r.solids)if(a.id<b.id&&Mathf.Abs(a.module-b.module)>1)Require(!ParkourGraphGeometry.Overlap(a,b),"Nonadjacent module volumes overlap: "+a.module+"/"+b.module);
   result.geometry=true;
   foreach(var cp in r.checkpoints){Require(ParkourGraphGeometry.Support(r,cp.position,.12f,r.motion.radius+.1f)>=0,"Checkpoint has no safe support.");Require(ParkourGraphGeometry.CapsuleClear(r,cp.position,r.motion.standingHeight,out _),"Checkpoint blocked.");Require(r.edges[cp.edge].branch==0,"Checkpoint in exclusive branch.");}
   ValidateWitness(r,r.completionWitness,false,false);ValidateWitness(r,ParkourGraphWitness.Build(r,false,true),true,false);result.mandatoryNovas=true;
   ValidateWitness(r,r.masteredWitness,true,true);result.allRewards=true;
   float frontier=-r.initialLead,elapsed=0,minLead=r.initialLead;
   foreach(var segment in r.segments){int slices=Mathf.Max(1,Mathf.CeilToInt(segment.expectedDuration/.1f));for(int i=0;i<slices;i++){
    float dt=segment.expectedDuration/slices;elapsed+=dt;if(elapsed>r.chaseGrace)frontier+=ChaseSpeed(r,frontier)*dt;
    float player=Mathf.Lerp(segment.progressStart,segment.progressEnd,(i+1f)/slices);minLead=Mathf.Min(minLead,player-frontier);
   }}
   if(r.algorithmVersion>=4&&r.enableChase)minLead=Mathf.Min(minLead,Mathf.Min(ParkourRunPressurePlanning.MinimumLead(r,r.completionWitness),ParkourRunPressurePlanning.MinimumLead(r,r.masteredWitness)));
   Require(!r.enableChase||minLead>=4,"Estimated full-reward traversal is overtaken by chase; minimum lead="+minLead.ToString("F2",System.Globalization.CultureInfo.InvariantCulture));result.minimumLead=minLead;result.chaseFair=true;result.diagnostic="PASS both branch paths, start/finish, constructive mandatory/all-reward witnesses, geometry, checkpoints and estimated fair chase.";
  }catch(InvalidOperationException e){result.diagnostic=e.Message;}return result;
 }
 public static float ChaseSpeed(ParkourGraphRecipe r,float progress){var segment=r.segments.FirstOrDefault(s=>progress<s.progressEnd)??r.segments.Last();float budget=(segment.progressEnd-segment.progressStart)/Mathf.Max(.1f,segment.expectedDuration);return Mathf.Min(r.chaseSpeed,budget*r.chasePressure);}
 // Incremental placement check, only requested by new packaged content. The same
 // exact edge validator remains authoritative; reject a bad candidate, not the whole map.
 internal static void ValidatePlacement(ParkourGraphRecipe r,int module){using var query=new ParkourGeometryQuery(r);var added=r.solids.Where(s=>s.module==module).ToArray();if(added.Length==0)return;var bounds=ParkourGraphGeometry.Bounds(added[0]);foreach(var s in added)bounds.Encapsulate(ParkourGraphGeometry.Bounds(s));foreach(var edge in r.edges){var corridor=new Bounds(edge.points[0],Vector3.zero);foreach(var p in edge.points)corridor.Encapsulate(p);corridor.Expand(new Vector3(r.motion.radius*2+1,40,r.motion.radius*2+1));if(edge.module==module||corridor.Intersects(bounds))ValidateEdge(r,edge);}}
 static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
 static void ValidateEdge(ParkourGraphRecipe r,ParkourConnection e){
  if((int)e.action>=(int)ParkourTraversalAction.WallRun){AdvancedParkourValidation.Validate(r,e);return;}
  Require(e.width>=2*r.motion.radius+1,"Landing corridor too narrow.");
  if(e.action==ParkourTraversalAction.Climb){
   float rise=e.points[1].y-e.points[0].y;Require(rise>0&&rise<=r.motion.maximumLedgeHeight&&rise<r.motion.heldHeight+r.motion.handHeight-.15f,"Climb exceeds motor reach.");
   Require(e.landingSurface>=0&&r.solids[e.landingSurface].climbable,"Climb requires marked upper surface.");
   var direction=Vector3.ProjectOnPlane(e.points[1]-e.points[0],Vector3.up).normalized;Vector3 hang=e.points[1]-direction*1.18f;hang.y=e.points[1].y-r.motion.handHeight;
   Vector3 raised=hang;raised.y=e.points[1].y+.05f;
   Require(ParkourGraphGeometry.CapsuleClear(r,hang,r.motion.standingHeight,out _)&&ParkourGraphGeometry.CapsuleClear(r,raised,r.motion.standingHeight,out _)&&ParkourGraphGeometry.CapsuleClear(r,e.points[1]+Vector3.up*.05f,r.motion.standingHeight,out _),"Climb poses have no clearance.");return;
  }
  if(e.action==ParkourTraversalAction.HeldJump||e.action==ParkourTraversalAction.ShortJump){
   Require(e.flightSeconds>0&&e.requiredSpeed<=r.motion.runSpeed+.001f,"Jump needs excessive horizontal speed.");Require(ParkourGraphGeometry.Support(r,e.points[1],.08f,r.motion.landingMargin)>=0,"Jump landing margin insufficient.");
   int steps=Mathf.CeilToInt(e.flightSeconds*120);for(int i=0;i<=steps;i++)Require(ParkourGraphGeometry.CapsuleClear(r,ParkourGraphGeometry.JumpAt(r,e,e.flightSeconds*i/steps),r.motion.standingHeight,out int blocked),"Jump arc intersects solid "+blocked+" at module "+e.module+" edge "+e.id+" sample "+i+"/"+steps+(blocked>=0?" ("+r.solids[blocked].label+")":""));return;
  }
  float height=e.action==ParkourTraversalAction.Crouch?r.motion.crouchHeight:r.motion.standingHeight;int count=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(e.points[0],e.points[1])/.25f));
  Vector3 routeDelta=e.points[1]-e.points[0];float slope=Mathf.Atan2(Mathf.Abs(routeDelta.y),Vector3.ProjectOnPlane(routeDelta,Vector3.up).magnitude)*Mathf.Rad2Deg;Require(slope<=r.motion.slopeLimit,"Ramp exceeds the real motor slope limit.");
  for(int i=0;i<=count;i++){var p=ParkourGraphGeometry.At(e,(float)i/count);Require(ParkourGraphGeometry.Support(r,p,.12f)>=0,"Walk/crouch path has an open floor joint.");Require(ParkourGraphGeometry.CapsuleClear(r,p,height,out int blocked),"Walk/crouch capsule blocked: edge "+e.id+" at "+p+" solid "+blocked+(blocked>=0?" "+r.solids[blocked].label:""));}
 }
 static void ValidateWitness(ParkourGraphRecipe r,List<ParkourWitnessStep> witness,bool collect,bool bonus){
  Require(witness.Count>0,"Empty traversal witness.");var visited=new HashSet<int>();Vector3 previous=r.nodes[r.segments[0].entry].position;
  foreach(var step in witness){var edge=r.edges[step.edge];visited.Add(edge.id);
   if(step.action==ParkourTraversalAction.Walk||step.action==ParkourTraversalAction.Crouch){float height=step.action==ParkourTraversalAction.Crouch?r.motion.crouchHeight:r.motion.standingHeight;int count=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(previous,step.feet)/.2f));for(int i=1;i<=count;i++){Vector3 p=Vector3.Lerp(previous,step.feet,(float)i/count);if(ParkourGraphGeometry.Support(r,p,.14f)<0||!ParkourGraphGeometry.CapsuleClear(r,p,height,out _))throw new InvalidOperationException("NOVA detour loses floor/clearance: module "+edge.module+" edge "+edge.id+" pose "+p);}previous=step.feet;}
   else previous=edge.points[1];
  }
  if(!collect)return;foreach(var nova in r.novas){if(nova.optional&&!bonus)continue;Require(visited.Contains(nova.edge),"A NOVA lies on an unvisited exclusive route.");var edge=r.edges[nova.edge];
   if(nova.airborne){float nearest=float.MaxValue;for(int i=0;i<=30;i++){Vector3 center=ParkourGraphGeometry.JumpAt(r,edge,edge.flightSeconds*i/30)+Vector3.up*.85f;nearest=Mathf.Min(nearest,Vector3.Distance(center,nova.position));}Require(nearest<.45f,"Air NOVA outside certified jump capsule.");}
   else {Require(Vector3.ProjectOnPlane(nova.position-nova.feet,Vector3.up).magnitude<.05f&&nova.position.y>nova.feet.y&&nova.position.y<nova.feet.y+r.motion.standingHeight+.3f,"NOVA trigger is outside its collection pose.");Require(ParkourGraphGeometry.Support(r,nova.feet,.1f)>=0&&ParkourGraphGeometry.CapsuleClear(r,nova.feet,edge.action==ParkourTraversalAction.Crouch?r.motion.crouchHeight:r.motion.standingHeight,out _),"Ground NOVA has no reachable pose.");Require(edge.action==ParkourTraversalAction.Climb||witness.Any(step=>step.edge==nova.edge&&Vector3.Distance(step.feet,nova.feet)<.1f),"Ground NOVA missing from the continuous collection witness.");}
  }
 }
}
}
