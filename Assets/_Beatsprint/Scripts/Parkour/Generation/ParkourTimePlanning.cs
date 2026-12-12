using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class ParkourTimePlanning {
 public static ParkourTimeBudget Evaluate(ParkourGraphRecipe r,ParkourWorldConfig config){
  if(r.algorithmVersion>=6){var metrics=ParkourCalibratedTiming.Read(r);if(metrics==null)throw new InvalidOperationException("Missing versioned timing profile.");return new ParkourTimeBudget{enabled=config.enableMusicDeadline,musicDuration=metrics.audioSeconds,gracePeriod=config.deadlineGraceSeconds,skill=config.skillProfile,expectedTraversalTime=metrics.fastSeconds,expectedAllNovaTime=metrics.masteredSeconds,safeTraversalTimeEstimate=Mathf.Max(metrics.fastSeconds,metrics.typicalSeconds)+config.deadlineReserveSeconds,safeAllNovaTimeEstimate=Mathf.Max(metrics.masteredSeconds,metrics.typicalSeconds)+config.deadlineReserveSeconds,estimatedTimeMargin=metrics.audioSeconds+config.deadlineGraceSeconds-Mathf.Max(metrics.typicalSeconds,metrics.masteredSeconds)-config.deadlineReserveSeconds};}
  float complete=EstimateWitness(r,r.completionWitness),all=EstimateWitness(r,r.masteredWitness);float factor=config.skillProfile==ParkourSkillProfile.Skilled?1:config.skillProfile==ParkourSkillProfile.Beginner?1.25f:1.1f;
  var b=new ParkourTimeBudget{enabled=config.enableMusicDeadline,musicDuration=config.track&&config.track.Clip?config.track.Clip.length:0,gracePeriod=config.deadlineGraceSeconds,skill=config.skillProfile,expectedTraversalTime=complete,expectedAllNovaTime=all};
  b.safeTraversalTimeEstimate=Mathf.Max(complete,r.expectedDuration*.85f)*factor+config.deadlineReserveSeconds;b.safeAllNovaTimeEstimate=Mathf.Max(all,r.expectedDuration)*factor+config.deadlineReserveSeconds;
  b.estimatedTimeMargin=b.musicDuration+b.gracePeriod-Mathf.Max(b.safeTraversalTimeEstimate,b.safeAllNovaTimeEstimate);return b;
 }
 static float EstimateWitness(ParkourGraphRecipe r,System.Collections.Generic.List<ParkourWitnessStep> steps){float seconds=0;Vector3 previous=r.nodes[0].position;foreach(var step in steps){var e=r.edges[step.edge];
  if(step.action==ParkourTraversalAction.Walk||step.action==ParkourTraversalAction.Crouch)seconds+=Vector3.Distance(previous,step.feet)/(step.action==ParkourTraversalAction.Crouch?r.motion.crouchSpeed:r.motion.runSpeed*.85f)+.06f;
  else if((int)step.action>=(int)ParkourTraversalAction.WallRun){var link=r.advanced.links.Find(l=>l.edge==e.id);seconds+=link.seconds+.8f;}
  else seconds+=step.action==ParkourTraversalAction.Climb?r.motion.HeldFlight+r.motion.climbSeconds+.4f:e.flightSeconds+.7f;
  previous=step.action==ParkourTraversalAction.Walk||step.action==ParkourTraversalAction.Crouch?step.feet:e.points[1];
 }return seconds;}
}
}
