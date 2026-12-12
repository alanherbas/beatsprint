using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class ParkourChaseBalanceModel {
 public static float Desired(float walking,float sprint,ParkourTimingTuning tuning,float lead,bool protectedManoeuvre,float pace,bool backtracking){
  float cruise=Mathf.Lerp(walking,sprint,tuning.pressureBlend);
  float recovery=Mathf.Clamp01((lead-cruise*tuning.maximumLeadSeconds)/Mathf.Max(1,cruise*tuning.maximumLeadSeconds*.5f/Mathf.Max(.1f,tuning.pressureRecovery)))*tuning.maximumRecovery;
  float desired=Mathf.Min(sprint+tuning.maximumOverSprint,cruise+recovery+(backtracking?.2f:0));
  return protectedManoeuvre?Mathf.Min(desired,Mathf.Max(2,pace)):desired;
 }
 // Edge traversal, finite manoeuvre allowance; not a PhysX/human proof.
 public static float MinimumLead(ParkourGraphRecipe r,List<ParkourWitnessStep> witness){var report=ParkourCalibratedTiming.Read(r);if(report==null)throw new InvalidOperationException("No timing/pressure snapshot.");var tuning=report.tuning;
  float elapsed=0,frontier=-r.initialLead,speed=r.chaseSpeed*Phase071Validation.DifficultyMultiplier(r),minimum=r.initialLead;
  var visited=new HashSet<int>();foreach(var step in witness){if(!visited.Add(step.edge))continue;var e=r.edges[step.edge];var m=r.segments[e.module];float distance=Vector3.Distance(e.points[0],e.points[1]),seconds;
   if(e.action==ParkourTraversalAction.Walk){float extra=0;Vector3 previous=e.points[0];foreach(var pose in witness.Where(s=>s.edge==e.id)){extra+=Vector3.Distance(previous,pose.feet);previous=pose.feet;}seconds=Mathf.Max(distance,extra)/(r.motion.sprintSpeed*tuning.typicalSpeedFraction)+tuning.transitionSeconds+.03f;}
   else if(e.action==ParkourTraversalAction.Crouch)seconds=distance/r.motion.crouchSpeed+.1f; // conservative: crouch rather than perfect slide
   else if(e.action==ParkourTraversalAction.Climb)seconds=r.motion.HeldFlight*.5f+r.motion.climbSeconds+tuning.climbSetupSeconds;
   else if((int)e.action>=(int)ParkourTraversalAction.WallRun)seconds=r.advanced.links.Find(l=>l.edge==e.id).seconds+.25f;
   else seconds=e.flightSeconds+tuning.jumpSetupSeconds;
   float allowance=Mathf.Min(tuning.maximumManoeuvreSeconds,Mathf.Max(.4f,e.flightSeconds+m.definition.reactionAllowance+.5f));if(e.action==ParkourTraversalAction.Climb)allowance=Mathf.Min(3.5f,r.motion.HeldFlight+r.motion.climbSeconds+.5f);if((int)e.action>=(int)ParkourTraversalAction.WallRun)allowance=Mathf.Min(3.5f,r.advanced.links.Find(l=>l.edge==e.id).seconds+.4f);
   int n=Mathf.Max(1,Mathf.CeilToInt(seconds/.025f));float dt=seconds/n,pace=(m.progressEnd-m.progressStart)/Mathf.Max(.1f,m.expectedDuration)*.85f;
   for(int i=1;i<=n;i++){elapsed+=dt;bool special=e.action!=ParkourTraversalAction.Walk;float progress=Mathf.Lerp(e.progressStart,e.progressEnd,(float)i/n);if(elapsed>r.chaseGrace){float desired=Desired(r.motion.runSpeed,r.motion.sprintSpeed,tuning,progress-frontier,special&&i*dt<allowance,pace,false);speed=Mathf.MoveTowards(speed,desired,(desired>speed?tuning.chaseAcceleration:tuning.chaseDeceleration)*dt);frontier+=speed*dt;}minimum=Mathf.Min(minimum,progress-frontier);}
  }return minimum;
 }
}
}
