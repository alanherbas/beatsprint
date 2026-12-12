using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Pure authoring geometry. No GameObjects, clocks or random state are touched here.
public sealed partial class ParkourModuleGeometry {
 readonly ParkourGraphRecipe r;readonly ParkourSegmentPlan m;readonly List<int> edgeIds=new List<int>();readonly List<int> localNodes=new List<int>();
 ParkourModuleSpec s=>m.definition;
 Vector3 P(Vector3 p)=>m.position+m.rotation*p;
 int Node(Vector3 local){Vector3 world=P(local);foreach(int id in localNodes)if((r.nodes[id].position-world).sqrMagnitude<.000001f)return id;int next=r.nodes.Count;r.nodes.Add(new ParkourNode{id=next,module=m.id,position=world});localNodes.Add(next);return next;}
 int Box(string label,Vector3 center,Vector3 size,Quaternion rotation,bool walkable=true,bool climb=false,bool roof=false){int id=r.solids.Count;r.solids.Add(new ParkourSolid{id=id,module=m.id,label=label,center=P(center),size=size,rotation=m.rotation*rotation,walkable=walkable,climbable=climb,roof=roof});return id;}
 void Deck(string label,float start,float end,float top,float width,float x=0,bool climb=false){float depth=climb?top+1:.8f;Box(label,new Vector3(x,top-depth*.5f,(start+end)*.5f),new Vector3(width,depth,end-start),Quaternion.identity,true,climb);}
 void Road(string label,Vector3 a,Vector3 b,float width){Quaternion rotation=Quaternion.LookRotation(b-a,Vector3.up);Box(label,(a+b)*.5f-rotation*Vector3.up*.4f,new Vector3(width,.8f,(b-a).magnitude+.1f),rotation);}
 int Edge(Vector3 a,Vector3 b,ParkourTraversalAction action=ParkourTraversalAction.Walk,int branch=0,float width=-1,float flight=0){int id=r.edges.Count;r.edges.Add(new ParkourConnection{id=id,module=m.id,branch=branch,from=Node(a),to=Node(b),action=action,points=new[]{P(a),P(b)},width=width>0?width:s.width,flightSeconds=flight,requiredSpeed=action==ParkourTraversalAction.Crouch?r.motion.crouchSpeed:r.motion.runSpeed});edgeIds.Add(id);if(action==ParkourTraversalAction.HeldJump||action==ParkourTraversalAction.ShortJump)m.jumps++;if(action==ParkourTraversalAction.Climb)m.climbs++;if(action==ParkourTraversalAction.Crouch)m.slides++;return id;}
 Vector3 Jump(Vector3 launch,float landingY,int branch=0,bool shortJump=false,float width=-1){float time=r.motion.Flight(landingY-launch.y,shortJump);if(time<=0)throw new InvalidOperationException("Jump rise exceeds captured motor height.");var end=launch+Vector3.forward*(time*r.motion.runSpeed);end.y=landingY;Edge(launch,end,shortJump?ParkourTraversalAction.ShortJump:ParkourTraversalAction.HeldJump,branch,width,time);return end;}
 public static ParkourSegmentPlan Build(ParkourGraphRecipe recipe,ParkourModuleSpec spec,Vector3 position,Quaternion rotation,int previousExit){var module=new ParkourSegmentPlan{id=recipe.segments.Count,definition=spec,position=position,rotation=rotation};var builder=new ParkourModuleGeometry(recipe,module,previousExit);builder.Create();return module;}
 ParkourModuleGeometry(ParkourGraphRecipe recipe,ParkourSegmentPlan module,int previousExit){r=recipe;m=module;if(previousExit>=0)localNodes.Add(previousExit);m.entry=Node(Vector3.zero);}
 void Create(){
  Vector3 end=new Vector3(0,0,s.length);Quaternion turn=Quaternion.identity;
  switch(s.kind){
   case ParkourModuleKind.WideCurveLeft:case ParkourModuleKind.WideCurveRight:{
    float sign=s.kind==ParkourModuleKind.WideCurveRight?1:-1;Vector3 last=Vector3.zero;
    for(int i=1;i<=8;i++){float angle=i*Mathf.PI/16;var next=new Vector3(sign*s.curveRadius*(1-Mathf.Cos(angle)),0,s.curveRadius*Mathf.Sin(angle));Road("Curved platform "+i,last,next,s.width);Edge(last,next);last=next;}end=last;turn=Quaternion.Euler(0,sign*90,0);break;
   }
   case ParkourModuleKind.AscendingRamp:case ParkourModuleKind.DescendingRamp:{
    float rise=Mathf.Abs(s.rise)*(s.kind==ParkourModuleKind.AscendingRamp?1:-1);Vector3 a=new Vector3(0,0,3),b=new Vector3(0,rise,s.length-3);Deck("Ramp approach",0,3,0,s.width);Road("Sloped surface",a,b,s.width);Deck("Ramp landing",s.length-3,s.length,rise,s.width);Edge(Vector3.zero,a);Edge(a,b);end.y=rise;Edge(b,end);break;
   }
   case ParkourModuleKind.PlatformGap:{
    Deck("Takeoff island",0,6,0,s.width);Deck("Gap landing island",6+s.gap,s.length,s.rise,s.width);
    var launch=new Vector3(0,0,5.4f);Edge(Vector3.zero,launch);var landed=Jump(launch,s.rise,0,s.gap<=1.2f&&Mathf.Abs(s.rise)<.01f);end.y=s.rise;Edge(landed,end);break;
   }
   case ParkourModuleKind.SteppingPlatforms:{
    float gap=Mathf.Min(1.8f,s.gap);float[] starts={0,6+gap,12+gap*2,18+gap*3};float[] tops={0,.3f,.6f,.3f};Vector3 last=Vector3.zero;
    for(int i=0;i<4;i++)Deck("Stepping island "+i,starts[i],i==3?starts[i]+8:starts[i]+6,tops[i],s.width-1);
    for(int i=0;i<3;i++){var launch=new Vector3(0,tops[i],starts[i]+5.2f);Edge(last,launch);last=Jump(launch,tops[i+1],0,false,s.width-1);}
    end=new Vector3(0,tops[3],starts[3]+8);Edge(last,end);break;
   }
   case ParkourModuleKind.ElevatedPlatform:{
    float rise=Mathf.Clamp(Mathf.Abs(s.rise),.5f,1);Deck("Elevation approach",0,6,0,s.width);Deck("Raised arrival",6,s.length,rise,s.width);
    var launch=new Vector3(0,0,4.9f);Edge(Vector3.zero,launch);var landed=Jump(launch,rise);end.y=rise;Edge(landed,end);break;
   }
   case ParkourModuleKind.LedgeClimb:{
    Deck("Climb approach",0,6,0,s.width);Deck("Authorized ledge",6,s.length,s.ledgeHeight,s.width,0,true);var launch=new Vector3(0,0,4.8f);var landing=new Vector3(0,s.ledgeHeight,6.82f);
    Edge(Vector3.zero,launch);Edge(launch,landing,ParkourTraversalAction.Climb);end.y=s.ledgeHeight;Edge(landing,end);break;
   }
   case ParkourModuleKind.SlideTunnel:{
    Deck("Tunnel deck",0,s.length,0,s.width);if(r.algorithmVersion>=5){SlidePassage("Mandatory tunnel",0,8,s.tunnelClearance);}else{float roofThickness=r.algorithmVersion>=4?3f:.8f;Box("Low roof",new Vector3(0,s.tunnelClearance+roofThickness*.5f,8),new Vector3(s.width,roofThickness,4),Quaternion.identity,false,false,true);
    Box("Tunnel side L",new Vector3(-s.width*.5f+.15f,s.tunnelClearance*.5f,8),new Vector3(.3f,s.tunnelClearance,4),Quaternion.identity,false);Box("Tunnel side R",new Vector3(s.width*.5f-.15f,s.tunnelClearance*.5f,8),new Vector3(.3f,s.tunnelClearance,4),Quaternion.identity,false);
    }
    Edge(Vector3.zero,new Vector3(0,0,4.5f));Edge(new Vector3(0,0,4.5f),new Vector3(0,0,11),ParkourTraversalAction.Crouch);Edge(new Vector3(0,0,11),end);break;
   }
   case ParkourModuleKind.SplitAndRejoin:{
    Deck("Shared decision platform",0,4,0,12);Deck("Shared rejoin platform",20,24,0,12);Vector3 fork=new Vector3(0,0,3),join=new Vector3(0,0,21);Edge(Vector3.zero,fork);
    for(int branch=1;branch<=2;branch++){float x=branch==1?-5:5;Vector3 a=new Vector3(x,0,8),b=new Vector3(x,0,16);Road("Branch entry "+branch,fork,a,3.8f);Road("Branch return "+branch,b,join,3.8f);Edge(fork,a,ParkourTraversalAction.Walk,branch,3.8f);
     if(branch==1){Deck("Broad optional choice",8,16,0,3.8f,x);Edge(a,b,ParkourTraversalAction.Walk,branch,3.8f);}
     else{Deck("Bonus takeoff",8,11,0,3.8f,x);Deck("Bonus arrival",12.1f,16,0,3.8f,x);var launch=new Vector3(x,0,10.2f);Edge(a,launch,ParkourTraversalAction.Walk,branch,3.8f);var landed=Jump(launch,0,branch,false,3.8f);Edge(landed,b,ParkourTraversalAction.Walk,branch,3.8f);}
     Edge(b,join,ParkourTraversalAction.Walk,branch,3.8f);
    }end=new Vector3(0,0,24);Edge(join,end);break;
   }
   default:if(!CreateVertical(ref end,ref turn)&&!CreateAdvanced(ref end)) {Deck("Wide open platform",m.id==0?-3:0,s.length,0,s.width);Edge(Vector3.zero,end);}break;
  }
  m.exit=Node(end);m.exitPosition=P(end);m.exitRotation=m.rotation*turn;m.edges=edgeIds.ToArray();
  // Equivalent branch progress: both choices share one frontier and rejoin budget.
  float commonStart=r.totalProgress;var distances=new Dictionary<int,float>{{m.entry,0}};bool changed=true;int steps=0;
  while(changed&&steps++<edgeIds.Count+2){changed=false;foreach(int id in edgeIds){var edge=r.edges[id];if(!distances.TryGetValue(edge.from,out float from))continue;float length=Vector3.Distance(edge.points[0],edge.points[1]);float target=from+length;if(!distances.TryGetValue(edge.to,out float old)||target>old+.0001f){distances[edge.to]=target;changed=true;}}}
  foreach(int id in edgeIds){var edge=r.edges[id];edge.progressStart=commonStart+distances[edge.from];edge.progressEnd=commonStart+distances[edge.to];}
  m.progressStart=commonStart;m.progressEnd=commonStart+distances[m.exit];r.totalProgress=m.progressEnd;
  // Ground truth surface association is explicit for every landing.
  foreach(int id in edgeIds){var edge=r.edges[id];edge.landingSurface=ParkourGraphGeometry.Support(r,edge.points[1],.08f);}
  r.segments.Add(m);
 }
}
}

