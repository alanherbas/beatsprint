using System.Collections.Generic;
using Beatsprint.Parkour;
using UnityEngine;
namespace Beatsprint.Game {
// Opt-in policy for the game scenes; prototype and historical recipe policies stay available.
public sealed class ChaseRunBalance : MonoBehaviour {
 [Range(.15f,.8f)]public float walkToSprintBlend=.4f;
 [Min(.1f)]public float acceleration=2.8f,deceleration=6;
 [Range(.5f,5)]public float maximumManoeuvreBudget=3.5f;
 public Beatsprint.Parkour.Generation.ParkourTimingTuning timing;float previousProgress;
 public float ProtectedSeconds {get;private set;}public float CruiseSpeed {get;private set;}
 readonly Dictionary<int,float> spent=new Dictionary<int,float>();
 public void ResetBalance(){spent.Clear();ProtectedSeconds=0;previousProgress=0;}
 public float Step(ChaseZoneController chase,float dt){
  var s=chase.session;CruiseSpeed=Mathf.Lerp(s.settings.runSpeed,s.settings.sprintSpeed,walkToSprintBlend);float desired=CruiseSpeed;
  var graph=s.progress.route.graph;int module=s.progress.Frame.segment;float budget=maximumManoeuvreBudget,pace=s.settings.runSpeed*.65f;bool approach=false;
  if(graph&&graph.Ready){module=graph.Data.edges[Mathf.Clamp(s.progress.Frame.segment,0,graph.Data.edges.Count-1)].module;var m=graph.Data.segments[module];budget=Mathf.Min(budget,m.expectedDuration*.45f);pace=(m.progressEnd-m.progressStart)/Mathf.Max(.1f,m.expectedDuration)*.85f;if(graph.Data.algorithmVersion>=4){var edge=graph.Data.edges[Mathf.Clamp(s.progress.Frame.segment,0,graph.Data.edges.Count-1)];if(edge.action==Beatsprint.Parkour.Generation.ParkourTraversalAction.Walk&&Vector3.Distance(s.motor.transform.position,edge.points[1])<1.8f&&s.motor.Speed>.5f){Beatsprint.Parkour.Generation.ParkourConnection next=null;foreach(var candidate in graph.Data.edges)if(candidate.from==edge.to&&candidate.action!=Beatsprint.Parkour.Generation.ParkourTraversalAction.Walk){next=candidate;break;}if(next!=null){edge=next;approach=true;}}module=graph.Data.segments.Count+edge.id;float handling=edge.flightSeconds+m.definition.reactionAllowance+.5f;if(edge.action==Beatsprint.Parkour.Generation.ParkourTraversalAction.Climb)handling=graph.Data.motion.HeldFlight+graph.Data.motion.climbSeconds+.5f;Beatsprint.Parkour.Generation.AdvancedTraversalLink link=null;if(graph.Data.advanced!=null)foreach(var candidate in graph.Data.advanced.links)if(candidate.edge==edge.id){link=candidate;break;}if(link!=null)handling=link.seconds+.4f;budget=Mathf.Min(maximumManoeuvreBudget,Mathf.Max(.4f,handling));}}
  var state=s.motor.State;bool manoeuvre=approach||state==ParkourMotionState.Jumping||state==ParkourMotionState.Falling||state==ParkourMotionState.Climbing||state==ParkourMotionState.LedgeHanging||state==ParkourMotionState.WallRunning||state==ParkourMotionState.Ziplining||state==ParkourMotionState.Sliding||state==ParkourMotionState.Crouching;
  spent.TryGetValue(module,out float used);if(manoeuvre&&used<budget){spent[module]=used+dt;ProtectedSeconds+=dt;desired=Mathf.Min(desired,Mathf.Max(2,pace));}
  if(timing!=null){bool protecting=manoeuvre&&used<budget;desired=Beatsprint.Parkour.Generation.ParkourChaseBalanceModel.Desired(s.settings.runSpeed,s.settings.sprintSpeed,timing,chase.Lead,protecting,pace,s.progress.Distance<previousProgress-.01f);CruiseSpeed=Mathf.Lerp(s.settings.runSpeed,s.settings.sprintSpeed,timing.pressureBlend);}previousProgress=s.progress.Distance;return Mathf.MoveTowards(chase.CurrentSpeed,desired,(desired>chase.CurrentSpeed?acceleration:deceleration)*dt);
 }
}
}
