using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class ParkourGraphWitness {
 public static List<ParkourConnection> Path(ParkourGraphRecipe r,ParkourSegmentPlan module,bool bonus){
  var path=new List<ParkourConnection>();int node=module.entry,guard=0;
  while(node!=module.exit&&guard++<module.edges.Length+2){var candidates=module.edges.Select(id=>r.edges[id]).Where(e=>e.from==node).ToArray();if(candidates.Length==0)throw new InvalidOperationException("Broken module path.");var edge=candidates.FirstOrDefault(e=>e.branch==(bonus?2:1))??candidates.FirstOrDefault(e=>e.branch==0)??candidates[0];path.Add(edge);node=edge.to;}
  if(node!=module.exit)throw new InvalidOperationException("Cyclic module path.");return path;
 }
 public static float EstimateModule(ParkourGraphRecipe r,ParkourSegmentPlan module){
  float worst=0;foreach(bool bonus in new[]{false,true}){float time=0;foreach(var edge in Path(r,module,bonus)){
   float distance=Vector3.Distance(edge.points[0],edge.points[1]);switch(edge.action){
    case ParkourTraversalAction.Climb:time+=r.motion.HeldFlight+r.motion.climbSeconds+.35f;break;
    case ParkourTraversalAction.HeldJump:case ParkourTraversalAction.ShortJump:time+=edge.flightSeconds+.25f;break;
    case ParkourTraversalAction.Crouch:time+=distance/r.motion.crouchSpeed+.2f;break;
    default:if((int)edge.action>=(int)ParkourTraversalAction.WallRun)time+=r.advanced.links.Find(l=>l.edge==edge.id).seconds+.65f;else time+=distance/(r.motion.runSpeed*.85f)*1.18f;break;
   }}worst=Mathf.Max(worst,time);}
  return worst+module.definition.chaseRestAllowance+module.definition.reactionAllowance;
 }
 public static void Populate(ParkourGraphRecipe r,float spacing){
  foreach(var module in r.segments){
   foreach(int id in module.edges){var edge=r.edges[id];bool inBranch=edge.branch>0;
    if(inBranch&&edge.branch==1)continue; // Never place exclusive mandatory currency on both arms.
    bool optional=inBranch;
    if((int)edge.action>=(int)ParkourTraversalAction.WallRun)continue; // Currency stays on certified approach/landing poses.
    if(edge.action==ParkourTraversalAction.HeldJump||edge.action==ParkourTraversalAction.ShortJump){float t=edge.flightSeconds*.5f;Vector3 feet=ParkourGraphGeometry.JumpAt(r,edge,t);Add(r,edge,feet,feet+Vector3.up*.85f,optional,true);continue;}
    if(edge.action==ParkourTraversalAction.Climb){Vector3 feet=edge.points[1];Add(r,edge,feet,feet+Vector3.up*.85f,optional,false);continue;}
    float length=Vector3.Distance(edge.points[0],edge.points[1]);int count=length>1.8f?Mathf.Max(1,Mathf.FloorToInt(length/Mathf.Max(1,spacing))):0;
    Vector3 side=Vector3.Cross(Vector3.up,edge.points[1]-edge.points[0]).normalized;
    for(int n=1;n<=count;n++){
     float amplitude=(int)module.definition.kind>=(int)ParkourModuleKind.WallRunLeft?Mathf.Min(.45f,module.definition.novaLateralAmplitude):module.definition.novaLateralAmplitude;
     float u=(float)n/(count+1);float lateral=edge.action==ParkourTraversalAction.Crouch?0:Mathf.Min(amplitude,edge.width*.5f-r.motion.radius-.5f)*((r.novas.Count%2==0)?1:-1);
     Vector3 feet=ParkourGraphGeometry.At(edge,u)+side*lateral;float height=edge.action==ParkourTraversalAction.Crouch?.5f:.85f;
     Add(r,edge,feet,feet+Vector3.up*height,optional,false);
    }
   }
   if(module.checkpointIndex>0){var last=Path(r,module,false).Last();float length=Vector3.Distance(last.points[0],last.points[1]);float u=Mathf.Clamp01(1-1.8f/Mathf.Max(.1f,length));
    r.checkpoints.Add(new ParkourGraphCheckpoint{index=module.checkpointIndex,module=module.id,edge=last.id,position=ParkourGraphGeometry.At(last,u)+Vector3.up*.05f,rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(last.points[1]-last.points[0],Vector3.up).normalized),progress=Mathf.Lerp(last.progressStart,last.progressEnd,u)});
   }
  }
  r.completionWitness=Build(r,false,false);r.masteredWitness=Build(r,true,true);
 }
 static void Add(ParkourGraphRecipe r,ParkourConnection edge,Vector3 feet,Vector3 position,bool optional,bool airborne){r.novas.Add(new ParkourGraphNova{id=r.novas.Count,edge=edge.id,feet=feet,position=position,optional=optional,airborne=airborne});}
 public static List<ParkourWitnessStep> Build(ParkourGraphRecipe r,bool bonus,bool collect){
  var result=new List<ParkourWitnessStep>();foreach(var module in r.segments)foreach(var edge in Path(r,module,bonus)){
   if(edge.action==ParkourTraversalAction.ShortJump||edge.action==ParkourTraversalAction.HeldJump||edge.action==ParkourTraversalAction.Climb||(int)edge.action>=(int)ParkourTraversalAction.WallRun){result.Add(new ParkourWitnessStep{edge=edge.id,feet=edge.points[0],action=edge.action,holdSeconds=edge.action==ParkourTraversalAction.ShortJump?.06f:.8f});continue;}
   if(collect)foreach(var nova in r.novas.Where(n=>n.edge==edge.id&&!n.airborne))result.Add(new ParkourWitnessStep{edge=edge.id,feet=nova.feet,action=edge.action});
   result.Add(new ParkourWitnessStep{edge=edge.id,feet=edge.points[1],action=edge.action});
  }return result;
 }
}
}
