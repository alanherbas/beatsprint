using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public sealed partial class ParkourModuleGeometry {
 void Link(int edge,Vector3 launch,Vector3 velocity,float seconds,int side=0,int walls=0,Vector3? start=null){var e=r.edges[edge];r.advanced.links.Add(new AdvancedTraversalLink{edge=edge,module=m.id,launch=P(launch),velocity=m.rotation*velocity,seconds=seconds,side=side,wallCount=walls,start=start.HasValue?P(start.Value):e.points[0],end=e.points[1]});}
 void Wall(float x,float first,float last){int id=Box("Explicit wall-run surface",new Vector3(x,2.5f,(first+last)*.5f),new Vector3(.5f,5,last-first),Quaternion.identity,false);r.advanced.wallSolids.Add(id);}
 bool CreateAdvanced(ref Vector3 end){
  if((int)s.kind<(int)ParkourModuleKind.WallRunLeft)return false;
  if(r.advanced==null||r.advanced.capabilities==null)throw new InvalidOperationException("Advanced module needs a captured capability profile.");var c=r.advanced.capabilities;
  if(s.kind==ParkourModuleKind.JumpPadLaunch||s.kind==ParkourModuleKind.BounceChain||s.kind==ParkourModuleKind.AdvancedParkourCombination){
   Deck("Pad launch island",0,6,0,s.width);Vector3 pad=new Vector3(0,0,5);Edge(Vector3.zero,pad);float rise=1,time=Flight(c.padUp,r.motion.heldGravity,rise);Vector3 landing=pad+Vector3.forward*c.padForward*time+Vector3.up*rise;Deck("Pad landing",9.2f,s.kind==ParkourModuleKind.BounceChain?15:24,rise,s.width);int e=Edge(pad,landing,ParkourTraversalAction.JumpPad,0,s.width,time);Link(e,pad,new Vector3(0,c.padUp,c.padForward),time);
   if(s.kind==ParkourModuleKind.BounceChain){Vector3 second=new Vector3(0,1,13.8f);Edge(landing,second);float t=Flight(c.padUp,r.motion.heldGravity,.5f);Vector3 last=second+Vector3.forward*c.padForward*t+Vector3.up*.5f;Deck("Chain landing island",18.5f,28,1.5f,s.width);int next=Edge(second,last,ParkourTraversalAction.JumpPad,0,s.width,t);Link(next,second,new Vector3(0,c.padUp,c.padForward),t);end=new Vector3(0,1.5f,28);Edge(last,end);}
   else if(s.kind==ParkourModuleKind.AdvancedParkourCombination){if(r.algorithmVersion>=5)SlidePassage("Mandatory combination",1,18,s.tunnelClearance);else Box("Combination low roof",new Vector3(0,2.5f,18),new Vector3(s.width,.8f,4),Quaternion.identity,false,false,true);Edge(landing,new Vector3(0,1,14.5f));Edge(new Vector3(0,1,14.5f),new Vector3(0,1,21),ParkourTraversalAction.Crouch);end=new Vector3(0,1,24);Edge(new Vector3(0,1,21),end);}
   else{end=new Vector3(0,1,24);Edge(landing,end);}return true;
  }
  if(s.kind==ParkourModuleKind.ZiplineCrossing||s.kind==ParkourModuleKind.ZiplineOneWay||s.kind==ParkourModuleKind.ZiplineBidirectional){
   Deck("Zipline entry platform",0,7,0,s.width);Deck("Zipline exit platform",15,24,1,s.width);Vector3 start=new Vector3(0,0,5),finish=new Vector3(0,1,17);Edge(Vector3.zero,start);int e=Edge(start,finish,ParkourTraversalAction.Zipline);Link(e,start,Vector3.zero,Mathf.Max(2.4f,12/c.zipSpeed+.9f),0,0,new Vector3(0,1.2f,5));if(r.phase071!=null)r.phase071.transitions.Add(new Phase071Transition{edge=e,zipMode=s.kind==ParkourModuleKind.ZiplineBidirectional?ZiplineDirectionMode.Bidirectional:ZiplineDirectionMode.OneWay,reverseSeconds=12/8f+.9f});end=new Vector3(0,1,24);Edge(finish,end);return true;
  }
  int sign=s.kind==ParkourModuleKind.WallRunRight?1:-1;bool chain=s.kind==ParkourModuleKind.WallJumpChain;bool two=s.kind==ParkourModuleKind.WallToWall||chain;float x=sign*(two?1.05f:1.25f);
  Deck("Wall course approach",0,6,0,s.width);float landingStart=chain?22:two?14:s.kind==ParkourModuleKind.WallJump?10:12;Deck("Wall course landing",landingStart,chain?32:24,0,Mathf.Max(10,s.width));Wall(sign*(two?1.8f:2),3,chain?27:15);if(two)Wall(-sign*1.8f,3,chain?29:17);
  Vector3 launch=new Vector3(x,0,5);Edge(Vector3.zero,launch);
  if(s.kind==ParkourModuleKind.WallJump){Vector3 jumpFrom=new Vector3(x,1.3f,6.75f),velocity=new Vector3(-sign*c.wallJumpAway,c.wallJumpUp,c.wallJumpForward);float t=Flight(c.wallJumpUp,r.motion.heldGravity,-1.3f);Vector3 landed=jumpFrom+velocity*t-Vector3.up*(.5f*r.motion.heldGravity*t*t);int e=Edge(launch,landed,ParkourTraversalAction.WallJump);Link(e,jumpFrom,velocity,t,sign,1);Edge(landed,new Vector3(0,0,24));}
  else{Vector3 landed=new Vector3(two?-x:x,0,chain?26:18);int e=Edge(launch,landed,two?ParkourTraversalAction.WallToWall:ParkourTraversalAction.WallRun);Link(e,launch,Vector3.zero,chain?4.5f:two?2.6f:2.3f,sign,two?2:1);if(chain)r.phase071.transitions.Add(new Phase071Transition{edge=e,requiredWallJumps=3,wallSeparation=2.1f});Edge(landed,new Vector3(0,0,chain?32:24));}end=new Vector3(0,0,chain?32:24);return true;
 }
 static float Flight(float up,float gravity,float rise){float d=up*up-2*gravity*rise;if(d<=0)throw new InvalidOperationException("Advanced launch exceeds capability height.");return (up+Mathf.Sqrt(d))/gravity;}
}
}
