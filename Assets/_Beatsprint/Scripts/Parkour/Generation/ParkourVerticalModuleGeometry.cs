using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Box-only blockout. Public data remains the existing graph/solids/ballistic actions.
public sealed partial class ParkourModuleGeometry {
 bool CreateVertical(ref Vector3 end,ref Quaternion turn){
  if(!ParkourVerticalTuning.IsVertical(s.kind))return false;
  if(s.kind==ParkourModuleKind.MultilevelStructure){Multilevel(ref end,ref turn);return true;}
  if(s.kind==ParkourModuleKind.VerticalBranch){VerticalFork(ref end);return true;}
  bool square=s.kind==ParkourModuleKind.SquareStaircaseLeft||s.kind==ParkourModuleKind.SquareStaircaseRight||s.kind==ParkourModuleKind.TowerAscent||s.kind==ParkourModuleKind.SquareSpiral||s.kind==ParkourModuleKind.MultilevelStructure;
  int count=Mathf.Clamp(Mathf.RoundToInt(s.length),2,10);
  if(square)count=s.kind==ParkourModuleKind.MultilevelStructure?8:s.kind==ParkourModuleKind.TowerAscent||s.kind==ParkourModuleKind.SquareSpiral?8:4;
  if(s.kind==ParkourModuleKind.PrecisionGauntlet)count+=2;
  if(s.kind==ParkourModuleKind.RooftopTransfer)count=2;
  float width=s.width;int variant=(int)(((uint)r.seed^((uint)m.id*2654435761u))%3);
  Vector3 center=new Vector3(0,0,width*.5f),last=Vector3.zero,heading=Vector3.forward;
  Island("Entry terrace",center,width);
  for(int i=0;i<count;i++){
   Vector3 direction=heading;
   if(!square){float angle=(s.kind==ParkourModuleKind.PrecisionPlatformChain||s.kind==ParkourModuleKind.PrecisionGauntlet)?(variant==0?0:variant==1?25:(i%2==0?25:-25)):i%2==0?15:-15;direction=Quaternion.Euler(0,angle,0)*Vector3.forward;}
   float rise=s.kind==ParkourModuleKind.VerticalDescent?-Mathf.Min(1,s.rise):s.kind==ParkourModuleKind.RooftopTransfer?(i==0?s.rise:-s.rise*.5f):s.rise;
   // Four sides must clear both a standing capsule and the solid slab on the next floor.
   if(square)rise=Mathf.Max(1.15f,rise);
   float time=r.motion.Flight(rise,false);if(time<=0)throw new InvalidOperationException("Vertical module exceeds held-jump height.");
   Vector3 launch=center+direction*(width*.5f-.85f);Edge(last,launch,ParkourTraversalAction.Walk,0,width);
   Vector3 landing=launch+direction*(r.motion.runSpeed*time)+Vector3.up*rise;
   float landingWidth=width*(i%3==1?Mathf.Lerp(1,.9f,s.difficulty):1);
   Edge(launch,landing,ParkourTraversalAction.HeldJump,0,landingWidth,time);
   center=landing+direction*(width*.5f-.85f);
   Island("Precision landing "+i,center,landingWidth);
   last=landing;
   if(square)heading=Quaternion.Euler(0,s.kind==ParkourModuleKind.SquareStaircaseLeft?-90:90,0)*heading;
  }
  if(square){
   // A visible central shaft occupies the unused centre, never the traversal volumes.
   var first=new Vector3(0,0,width*.5f);float span=r.motion.runSpeed*r.motion.Flight(Mathf.Max(1.15f,s.rise),false)+width-1.7f;
   float sign=s.kind==ParkourModuleKind.SquareStaircaseLeft?-1:1;
   Box("Tower structural core",new Vector3(sign*span*.5f,center.y*.5f,first.z+span*.5f),new Vector3(1.2f,Mathf.Max(1,center.y),1.2f),Quaternion.identity,false);
  }
  if(s.kind==ParkourModuleKind.CombinedVerticalParkour){
   // Combine an ascending chain with a real marked ledge; old slide/wall/pad/zip modules remain successors.
   Vector3 a=center+Vector3.forward*(width*.5f-.85f);Edge(last,a,ParkourTraversalAction.Walk,0,width);
   float ledge=Mathf.Min(2.1f,r.motion.maximumLedgeHeight);Vector3 b=a+Vector3.forward*2.02f+Vector3.up*ledge;
   Vector3 deckCenter=b+Vector3.forward*(width*.5f-.82f);
   Box("Combined marked ledge",deckCenter-Vector3.up*(ledge+.8f)*.5f,new Vector3(width,ledge+.8f,width),Quaternion.identity,true,true);
   Edge(a,b,ParkourTraversalAction.Climb,0,width);last=b;center=deckCenter;
  }
  Vector3 outward=square?Vector3.back:Vector3.forward;
  end=center+outward*(width*.5f);Edge(last,center,ParkourTraversalAction.Walk,0,width);Edge(center,end,ParkourTraversalAction.Walk,0,width);
  turn=Quaternion.LookRotation(outward,Vector3.up);return true;
 }
 void Multilevel(ref Vector3 end,ref Quaternion turn){
  s.novaLateralAmplitude=0; // Keep pickup poses on the exact ramp centreline at orthogonal joins.
  Vector3[] points={Vector3.zero,new Vector3(0,0,4),new Vector3(9,3.2f,4),new Vector3(12,3.2f,4),new Vector3(12,3.2f,16),new Vector3(0,6.4f,16),new Vector3(-3,6.4f,16),new Vector3(-3,6.4f,0)};
  for(int i=1;i<points.Length;i++){Road(i==points.Length-1?"Upper crossing bridge":"Multifloor ramp and balcony",points[i-1],points[i],s.width);Edge(points[i-1],points[i],ParkourTraversalAction.Walk,0,s.width);}
  Box("Building structural shaft",new Vector3(5,2.8f,9),new Vector3(1.2f,5.6f,1.2f),Quaternion.identity,false);
  end=points[points.Length-1];turn=Quaternion.Euler(0,180,0);
 } void Island(string name,Vector3 center,float width){Box(name,center-Vector3.up*.4f,new Vector3(width,.8f,width),Quaternion.identity);}
 void VerticalFork(ref Vector3 end){
  float w=Mathf.Max(3.6f,s.width),rise=Mathf.Max(1.2f,s.rise*2);Vector3 fork=new Vector3(0,0,3),join=new Vector3(0,0,27);
  Deck("Branch decision",0,4,0,12);Deck("Branch reunion",26,30,0,12);Edge(Vector3.zero,fork);
  for(int branch=1;branch<=2;branch++){
   float side=branch==1?-6:6,y=branch==1?0:rise;
   Vector3 a=new Vector3(side,y,10),b=new Vector3(side,y,20);
   Road("Vertical branch entry "+branch,fork,a,w);Road("Branch elevated balcony "+branch,a,b,w);Road("Vertical branch rejoin "+branch,b,join,w);
   Edge(fork,a,ParkourTraversalAction.Walk,branch,w);Edge(a,b,ParkourTraversalAction.Walk,branch,w);Edge(b,join,ParkourTraversalAction.Walk,branch,w);
  }
  end=new Vector3(0,0,30);Edge(join,end);
 }
}
}
