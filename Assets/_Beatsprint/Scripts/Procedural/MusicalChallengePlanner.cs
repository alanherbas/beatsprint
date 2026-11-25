using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint {
public enum MusicalChallengeKind { JumpThenDodge,DodgeThenJump,DoubleJump,AlternatingLanes,LowHurdle,RewardBurst }
public enum ChallengeAttemptResult { CurveExcluded,ReactionExcluded,FlightOrLaneExcluded,JumpPlaced,DodgePlaced,SubstitutedDodge }
[Serializable] public struct ChallengeAttempt {public float time;public ChallengeAttemptResult result;}
[Serializable] public sealed class ChallengeAttemptAudit {public ChallengeAttempt[] attempts;}
[Serializable] public struct MusicalChallenge {
 public float time;public MusicalChallengeKind pattern;public bool requiresJump;public int safeLane;
}
[Serializable] public sealed class MusicalChallengeReport {
 public int requested,placed,repaired,curveRejected,spacingRejected,physicsRejected;
 public float maxGap;
 public MusicalChallenge[] opportunities=Array.Empty<MusicalChallenge>();
 public string message;
 // Developer diagnostics live in a hash-keyed sidecar, not immutable gameplay data.
 [NonSerialized] public ChallengeAttempt[] attempts=Array.Empty<ChallengeAttempt>();
}
// Schedules musical opportunities globally, then builds against the existing
// all-NOVA witness. Mandatory hurdles add a physically evaluated normal flight;
// gates preserve a witnessed lane change. Both certificates run afterwards.
public static class MusicalChallengePlanner {
 internal static void Build(ProceduralRecipe r,TrackCurve curve,ProceduralLevelConfig c,ProceduralMotionProfile m,ref ProceduralRandom random) {
  var settings=c.expressiveSettings.challenges;settings.Validate();
  var report=new MusicalChallengeReport();var hazards=new List<ProceduralHazard>();var placed=new List<MusicalChallenge>();
  var audit=new List<ChallengeAttempt>();
  void Record(double time,ChallengeAttemptResult result)=>audit.Add(new ChallengeAttempt {time=(float)time,result=result});
  double beat=60.0/r.bpm,step=beat/2,next=c.initialSafeSeconds,last=-1e9;
  int patternOffset=(int)(random.NextUInt()%6),phrase=0;
  for(long slot=(long)Math.Ceiling((c.initialSafeSeconds-r.beatOffsetSeconds)/step);;slot++) {
   double time=r.beatOffsetSeconds+slot*step;
   if(time>r.duration-c.finalSafeSeconds) break;
   if(time<next-1e-8) continue;
   var musical=MusicGameplayMapper.At(r,c,time);double target=musical.challengesPer8Beats;
   if(target<=0 || c.obstacleDensity<=0) {next=time+beat;continue;}
   report.requested++;
   double pressure=musical.kind==MusicSectionKind.HighEnergy || musical.kind==MusicSectionKind.Impact?settings.highEnergyPressure:1;
   double interval=8*beat/Math.Max(.1,target*(.65+.35*pressure));
   double maxGap=(musical.kind==MusicSectionKind.HighEnergy || musical.kind==MusicSectionKind.Impact?settings.maxChallengeGapHighEnergy:settings.maxChallengeGapNormal)*beat;
   if(musical.musicalIntensity>=.3f && musical.kind!=MusicSectionKind.LowEnergy) interval=Math.Min(interval,maxGap);
   // A failed opportunity retries on the next subdivision, rather than silently
   // advancing a whole phrase. Physical exclusions are recorded explicitly.
   next=time+step;
   double distance=time*m.speed;int index=curve.SegmentAt(distance);var piece=curve.Piece(index);
   if(piece.Kind!=TrackPieceKind.Straight || distance-curve.StartDistance(index)<c.minimumTurnSeparation || curve.StartDistance(index)+piece.Length-distance<c.minimumTurnSeparation) {report.curveRejected++;Record(time,ChallengeAttemptResult.CurveExcluded);continue;}
   double clearance=.07+(.3+m.radius)/m.speed;
   if(time-last<c.minimumReactionTime+2*clearance || time-clearance<c.initialSafeSeconds || time+clearance>r.duration-c.finalSafeSeconds) {report.spacingRejected++;Record(time,ChallengeAttemptResult.ReactionExcluded);continue;}
   int lane=LaneAt(r.witness,time);bool stable=true;
   foreach(var a in r.witness) if(!a.jump && Math.Abs(a.songTime-time)<m.laneChangeSeconds+clearance) {stable=false;break;}
   var pattern=(MusicalChallengeKind)((phrase/settings.challengePatternLength+patternOffset)%6);
   bool preferDodge=pattern==MusicalChallengeKind.AlternatingLanes ||
    (pattern==MusicalChallengeKind.DodgeThenJump?phrase%2==0:phrase%2==1 && pattern!=MusicalChallengeKind.DoubleJump);
   bool dodge=stable && RecentLaneChange(r.witness,time,m.minimumReactionTimeFallback(c));
   bool jumped=false;
   if(!preferDodge || !dodge) {
    double onset=r.beatOffsetSeconds+Math.Floor((time-r.beatOffsetSeconds)/beat)*beat;
    var h=new ProceduralHazard {distance=(float)distance,lane=lane,height=.4f,width=(float)(curve.Width/3*.55),depth=.15f};
    bool compatible=stable && RhythmHurdlePlacement.CanClear(r,m,h,time);
    var flight=m.normalJumpTiming.Plan(onset,beat,r.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
    // The independent validator intentionally encloses longitudinal uncertainty
    // as well as vertical timing uncertainty. Budget BOTH here; the older
    // decorative hurdles were not on the witness and never exercised this case.
    double metric=1;for(int k=0;k<curve.Count;k++) metric=Math.Min(metric,1-Math.Abs(curve.Piece(k).Curvature)*curve.Width/3);
    double padding=r.frameMarginSeconds+r.frameMarginSeconds/metric+(h.depth/2+m.radius+.022)/m.speed+1.0/120;
    if(time-padding<=onset || time+padding>=flight.landing || Math.Min(Height(time-padding,onset,flight.Duration,flight.height),Height(time+padding,onset,flight.Duration,flight.height))<=h.height+.025) compatible=false;
    foreach(var a in r.witness) if(a.jump) {
     var old=m.normalJumpTiming.Plan(a.songTime,beat,r.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     if(a.songTime<flight.landing+.04 && old.landing>onset-.04) {compatible=false;break;}
    }
    if(compatible) {
     r.witness.Add(new ProceduralWitnessAction((float)onset,LaneAt(r.witness,onset),true));r.witness.Sort((a,b)=>a.songTime.CompareTo(b.songTime));
     // NOVAs are on the same authored collection trajectory; lift those crossed
     // during this new normal flight instead of making them unreachable below it.
     for(int i=0;i<r.novas.Length;i++) {
      var n=r.novas[i];double at=n.distance/m.speed;
      if(at+r.frameMarginSeconds>=onset && at-r.frameMarginSeconds<=flight.landing) {
       double a=Height(at-r.frameMarginSeconds,onset,flight.Duration,flight.height),b=Height(at+r.frameMarginSeconds,onset,flight.Duration,flight.height);
       double high=Math.Max(a,b);if(Math.Abs(at-(onset+flight.Duration/2))<=r.frameMarginSeconds) high=flight.height;
       n.height=(float)((Math.Min(a,b)+high)/2+m.bodyHeight*.5);r.novas[i]=n;
      }
     }
     for(int l=-1;l<=1;l++) {h.lane=l;hazards.Add(h);}jumped=true;
    }
   }
   if(!jumped) {
    if(!dodge) {report.physicsRejected++;Record(time,ChallengeAttemptResult.FlightOrLaneExcluded);continue;}
    for(int l=-1;l<=1;l++) if(l!=lane) hazards.Add(new ProceduralHazard {distance=(float)distance,lane=l,height=2.7f,width=(float)(curve.Width/3*.55),depth=.6f});
    if(!preferDodge) report.repaired++;
   }
   placed.Add(new MusicalChallenge {time=(float)time,pattern=pattern,requiresJump=jumped,safeLane=lane});
   Record(time,jumped?ChallengeAttemptResult.JumpPlaced:preferDodge?ChallengeAttemptResult.DodgePlaced:ChallengeAttemptResult.SubstitutedDodge);
   phrase++;last=time;next=time+interval;
   if(phrase%settings.challengePatternLength==0) next+=settings.challengeRestInterval*beat;
  }
  r.hazards=hazards.ToArray();r.completionWitness=new List<ProceduralWitnessAction>(r.witness);
  report.placed=placed.Count;report.opportunities=placed.ToArray();
  report.attempts=audit.ToArray();
  double previous=c.initialSafeSeconds;foreach(var p in placed) {report.maxGap=Math.Max(report.maxGap,p.time-(float)previous);previous=p.time;}
  report.maxGap=Math.Max(report.maxGap,(float)(r.duration-c.finalSafeSeconds-previous));
  report.message="Opportunity targets are requests, not quotas. Exclusions include full curve clearance, reaction/collider time, lane transitions and existing flights. All-NOVA and completion certificates remain mandatory.";
  r.challenges=report;
 }
 static int LaneAt(List<ProceduralWitnessAction> witness,double time) {int lane=0;foreach(var a in witness) if(a.songTime<=time) lane=a.lane;return lane;}
 static bool RecentLaneChange(List<ProceduralWitnessAction> witness,double time,double horizon) {
  int old=0;foreach(var a in witness) {if(a.songTime>time) break;if(a.lane!=old && time-a.songTime<horizon && time-a.songTime>.2) return true;old=a.lane;}return false;
 }
 static double Height(double t,double start,double duration,double height) {double u=(t-start)/duration;return u<=0 || u>=1?0:4*height*u*(1-u);}
 static double minimumReactionTimeFallback(this ProceduralMotionProfile m,ProceduralLevelConfig c)=>Math.Max(.8,c.minimumReactionTime+m.laneChangeSeconds+.2);
}
}
