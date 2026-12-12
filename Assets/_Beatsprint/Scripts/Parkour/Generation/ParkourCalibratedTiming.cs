using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Versioned planning data lives in the recipe snapshot, keeping v1-v5 serialized hashes intact.
[Serializable] public sealed class ParkourTimingTuning {
 public float easyTarget=.86f,normalTarget=.89f,hardTarget=.92f,expertTarget=.93f;
 public float minimumRatio=.85f,maximumRatio=.95f,typicalSpeedFraction=.94f;
 public float turnSecondsPer90=.12f,jumpSetupSeconds=.12f,climbSetupSeconds=.12f,transitionSeconds=.05f;
 public float deceleration=48,slideEntry=.8f,slideFriction=3.5f;
 public float maximumManoeuvreSeconds=3.5f,chaseAcceleration=2.8f,chaseDeceleration=6,maximumOverSprint=.35f;
 public float pressureBlend=.48f,pressureRecovery=1.2f,maximumRecovery=2.1f,maximumLeadSeconds=5;
 public void Capture(ParkourSettings settings){deceleration=settings.deceleration;slideEntry=settings.slideEntryBoost;slideFriction=settings.slideFlatFriction;}
 public float Target(float difficulty)=>difficulty<.3f?easyTarget:difficulty<.6f?normalTarget:difficulty<.85f?hardTarget:expertTarget;
 public void Validate(){foreach(float f in new[]{easyTarget,normalTarget,hardTarget,expertTarget,minimumRatio,maximumRatio,typicalSpeedFraction,turnSecondsPer90,jumpSetupSeconds,climbSetupSeconds,transitionSeconds,deceleration,slideEntry,slideFriction,pressureBlend,pressureRecovery,maximumRecovery,maximumLeadSeconds,maximumManoeuvreSeconds,chaseAcceleration,chaseDeceleration,maximumOverSprint})if(!float.IsFinite(f)||f<0)throw new ArgumentException("Invalid timing/pressure tuning.");if(minimumRatio<.5f||maximumRatio>1||minimumRatio>maximumRatio||typicalSpeedFraction<.8f||typicalSpeedFraction>1||pressureBlend<.15f||pressureBlend>.8f||maximumRecovery>3||maximumLeadSeconds<1||deceleration<1)throw new ArgumentException("Timing tuning outside supported bounds.");foreach(float t in new[]{easyTarget,normalTarget,hardTarget,expertTarget})if(t<minimumRatio||t>maximumRatio)throw new ArgumentException("Timing target outside configured interval.");}
}
[Serializable] public sealed class ParkourTimingReport {
 public int version=1;public ParkourTimingTuning tuning;public bool musicalTarget;
 public float audioSeconds,targetSeconds,fastSeconds,typicalSeconds,masteredSeconds,length,ascent,descent;
 public int repairs,shortcutCandidates;public float centerlineFastSeconds;public string limitation="Analytical estimate; physical QA required, not a human performance guarantee.";
}
public static class ParkourCalibratedTiming {
 const string Marker="|timing-v6:";
 public static ParkourTimingReport Read(ParkourGraphRecipe recipe){int p=recipe.configSnapshot?.IndexOf(Marker,StringComparison.Ordinal)??-1;if(p<0)return null;return JsonUtility.FromJson<ParkourTimingReport>(recipe.configSnapshot.Substring(p+Marker.Length).Split('|')[0]);}
 public static void Store(ParkourGraphRecipe recipe,ParkourTimingReport report){int p=recipe.configSnapshot?.IndexOf(Marker,StringComparison.Ordinal)??-1;if(p>=0){int end=recipe.configSnapshot.IndexOf('|',p+Marker.Length);string suffix=end>=0?recipe.configSnapshot.Substring(end):"";recipe.configSnapshot=recipe.configSnapshot.Substring(0,p)+Marker+JsonUtility.ToJson(report)+suffix;}else recipe.configSnapshot+=Marker+JsonUtility.ToJson(report);}
 public static float Module(ParkourGraphRecipe r,ParkourSegmentPlan m,ParkourTimingTuning t,bool longest=false){return new[]{false,true}.Select(branch=>Path(r,ParkourGraphWitness.Path(r,m,branch),t,false)).Aggregate(longest?Mathf.Max:Mathf.Min);}
 public static float Fast(ParkourGraphRecipe r,ParkourTimingTuning t)=>r.segments.Sum(m=>Module(r,m,t))+r.motion.sprintSpeed/(2*r.motion.acceleration);
 public static float Typical(ParkourGraphRecipe r,ParkourTimingTuning t)=>r.segments.Sum(m=>Path(r,ParkourGraphWitness.Path(r,m,false),t,true))+r.motion.sprintSpeed*t.typicalSpeedFraction/(2*r.motion.acceleration);
 public static float Mastered(ParkourGraphRecipe r,ParkourTimingTuning t){float result=0;foreach(var m in r.segments){var edges=ParkourGraphWitness.Path(r,m,true);result+=Path(r,edges,t,false);foreach(var e in edges){if(e.action!=ParkourTraversalAction.Walk&&e.action!=ParkourTraversalAction.Crouch)continue;Vector3 last=e.points[0];float detour=0;foreach(var nova in r.novas.Where(n=>n.edge==e.id&&!n.airborne)){detour+=Vector3.Distance(last,nova.feet);last=nova.feet;}detour+=Vector3.Distance(last,e.points[1]);result+=Mathf.Max(0,detour-Vector3.Distance(e.points[0],e.points[1]))/(e.action==ParkourTraversalAction.Crouch?r.motion.crouchSpeed:r.motion.sprintSpeed);}}return result+r.motion.sprintSpeed/(2*r.motion.acceleration);}
 static float Path(ParkourGraphRecipe r,List<ParkourConnection> edges,ParkourTimingTuning t,bool typical){float total=0,speed=r.motion.sprintSpeed*(typical?t.typicalSpeedFraction:1);Vector3 previousDirection=Vector3.zero;foreach(var e in edges){Vector3 delta=e.points[1]-e.points[0];float entrySpeed=speed;float length=delta.magnitude,cruise=r.motion.sprintSpeed*(typical?t.typicalSpeedFraction:1),cost;Vector3 direction=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;
   if(e.action==ParkourTraversalAction.Walk){cost=Accelerating(length,speed,cruise,r.motion.acceleration);speed=cruise;}
   else if(e.action==ParkourTraversalAction.Crouch){float initial=Mathf.Min(r.motion.slideSpeed,cruise)+t.slideEntry;float slide=r.motion.slideSeconds,covered=Mathf.Max(0,initial*slide-.5f*t.slideFriction*slide*slide);cost=length<=covered?length/Mathf.Max(r.motion.crouchSpeed,initial-t.slideFriction*slide*.5f):slide+(length-covered)/r.motion.crouchSpeed;cost+=.1f;speed=r.motion.crouchSpeed;}
   else if(e.action==ParkourTraversalAction.Climb){cost=r.motion.HeldFlight*.5f+r.motion.climbSeconds+t.climbSetupSeconds;speed=0;}
   else if((int)e.action>=(int)ParkourTraversalAction.WallRun){var link=r.advanced.links.Find(l=>l.edge==e.id);cost=link.seconds+t.jumpSetupSeconds;if(e.action==ParkourTraversalAction.Zipline)cost=Accelerating(length,0,r.advanced.capabilities.zipSpeed,r.advanced.capabilities.zipAcceleration)+.15f;speed=0;}
   else{cost=e.flightSeconds+t.jumpSetupSeconds;speed=Mathf.Min(cruise,Mathf.Max(0,e.requiredSpeed));}
   if(e.action==ParkourTraversalAction.ShortJump||e.action==ParkourTraversalAction.HeldJump)cost+=Mathf.Max(0,entrySpeed-e.requiredSpeed)/(2*Mathf.Max(1,t.deceleration));
   if(previousDirection.sqrMagnitude>.1f&&direction.sqrMagnitude>.1f)cost+=Vector3.Angle(previousDirection,direction)/90*t.turnSecondsPer90;
   if(typical&&e.action!=ParkourTraversalAction.Walk)cost+=.08f;
   total+=cost+(e.action==ParkourTraversalAction.Walk?0:t.transitionSeconds);previousDirection=direction;
  }return total;}
 public static float Accelerating(float distance,float initial,float target,float acceleration){float duration=Mathf.Max(0,target-initial)/Mathf.Max(1,acceleration),covered=(initial+target)*.5f*duration;return distance>=covered?duration+(distance-covered)/Mathf.Max(.1f,target):(-initial+Mathf.Sqrt(initial*initial+2*acceleration*distance))/Mathf.Max(1,acceleration);}
}
}
