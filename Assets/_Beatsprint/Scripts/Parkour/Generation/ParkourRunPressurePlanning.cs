using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Mirrors the bounded v4 run-pressure policy with estimated inputs, not a PhysX simulation.
public static class ParkourRunPressurePlanning {
 public static float MinimumLead(ParkourGraphRecipe r,List<ParkourWitnessStep> witness){
  if(r.algorithmVersion>=6)return ParkourChaseBalanceModel.MinimumLead(r,witness);float blend=.4f,budget=3.5f;const string key="|run-pressure-v1:";int marker=r.configSnapshot?.IndexOf(key,StringComparison.Ordinal)??-1;
  if(marker>=0){var fields=r.configSnapshot.Substring(marker+key.Length).Split('|')[0].Split(':');if(fields.Length!=2||!float.TryParse(fields[0],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out blend)||!float.TryParse(fields[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out budget)||!float.IsFinite(blend)||!float.IsFinite(budget)||blend<.15f||blend>.8f||budget<.5f||budget>5)throw new InvalidOperationException("Invalid run-pressure planning snapshot.");}
  float frontier=-r.initialLead,speed=r.chaseSpeed*Phase071Validation.DifficultyMultiplier(r),elapsed=0,minimum=r.initialLead,progress=0;
  Vector3 previous=r.nodes[0].position;var spent=new Dictionary<int,float>();
  foreach(var step in witness){var e=r.edges[step.edge];var m=r.segments[e.module];bool walk=step.action==ParkourTraversalAction.Walk,crouch=step.action==ParkourTraversalAction.Crouch,special=!walk&&!crouch;
   Vector3 target=special?e.points[1]:step.feet;float setup=special?.65f:0,seconds=Vector3.Distance(previous,target)/(crouch?r.motion.crouchSpeed:r.motion.sprintSpeed*.9f)+.05f;
   if(special){if(step.action==ParkourTraversalAction.Climb)seconds=r.motion.HeldFlight+r.motion.climbSeconds+setup;else if((int)step.action>=(int)ParkourTraversalAction.WallRun)seconds=r.advanced.links.Find(l=>l.edge==e.id).seconds+setup;else seconds=e.flightSeconds+setup;}
   Vector3 delta=Vector3.ProjectOnPlane(e.points[1]-e.points[0],Vector3.up);float u=special?1:Mathf.Clamp01(Vector3.Dot(Vector3.ProjectOnPlane(target-e.points[0],Vector3.up),delta)/Mathf.Max(.001f,delta.sqrMagnitude));float end=Mathf.Lerp(e.progressStart,e.progressEnd,u),start=progress;
   float allowance=Mathf.Min(budget,Mathf.Max(.4f,e.flightSeconds+m.definition.reactionAllowance+.5f));if(step.action==ParkourTraversalAction.Climb)allowance=Mathf.Min(budget,r.motion.HeldFlight+r.motion.climbSeconds+.5f);if((int)step.action>=(int)ParkourTraversalAction.WallRun)allowance=Mathf.Min(budget,r.advanced.links.Find(l=>l.edge==e.id).seconds+.4f);
   int slices=Mathf.Max(1,Mathf.CeilToInt(seconds/.025f));float dt=seconds/slices;
   for(int i=1;i<=slices;i++){elapsed+=dt;float t=i*dt;progress=Mathf.Lerp(start,end,special?Mathf.Clamp01((t-setup)/Mathf.Max(.01f,seconds-setup)):(float)i/slices);spent.TryGetValue(e.id,out float used);bool protection=(special||crouch)&&used<allowance;if(protection)spent[e.id]=used+dt;
    if(elapsed>r.chaseGrace){float desired=Mathf.Lerp(r.motion.runSpeed,r.motion.sprintSpeed,blend);if(protection)desired=Mathf.Min(desired,Mathf.Max(2,(m.progressEnd-m.progressStart)/Mathf.Max(.1f,m.expectedDuration)*.85f));speed=Mathf.MoveTowards(speed,desired,(desired>speed?2.8f:6)*dt);frontier+=speed*dt;}minimum=Mathf.Min(minimum,progress-frontier);
   }previous=target;
  }return minimum;
 }
}
}
