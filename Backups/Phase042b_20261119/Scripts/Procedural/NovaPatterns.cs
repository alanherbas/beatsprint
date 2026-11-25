using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint {
public enum NovaPatternKind { ShortLine, Zigzag, Staircase, Slalom, Burst, Formation, Arc, Reward, RiskReward }
[Serializable] public struct NovaPatternWeight {
 public NovaPatternKind kind;
 [Min(0)] public float weight;
 public NovaPatternWeight(NovaPatternKind k,float w) { kind=k;weight=w; }
}
[Serializable] public struct NovaPatternRecord {
 public NovaPatternKind kind;
 public int firstNova,count;
 public float startTime,endTime;
}
// Authored phrases + a timed collection certificate. Geometry RNG is never used by visuals.
public static class NovaPatterns {
 public static NovaPatternWeight[] DefaultWeights() => new[] {
  new NovaPatternWeight(NovaPatternKind.ShortLine,1),new NovaPatternWeight(NovaPatternKind.Zigzag,1),
  new NovaPatternWeight(NovaPatternKind.Staircase,1),new NovaPatternWeight(NovaPatternKind.Slalom,1),
  new NovaPatternWeight(NovaPatternKind.Burst,1),new NovaPatternWeight(NovaPatternKind.Formation,1),
  new NovaPatternWeight(NovaPatternKind.Arc,.8f),new NovaPatternWeight(NovaPatternKind.Reward,1),
  new NovaPatternWeight(NovaPatternKind.RiskReward,.6f) };
 public static void CheckConfig(ProceduralLevelConfig c) {
  if(!ProceduralValidator.Finite(c.maximumNovaGapSeconds) || c.maximumNovaGapSeconds<.8 || c.maximumNovaGapSeconds>3) throw new ArgumentException("Invalid maximum NOVA gap.");
  if(c.novaPatternWeights==null || c.novaPatternWeights.Length==0 || c.novaPatternWeights.Length>32 ||
   c.maximumSameLaneNovas<2 || c.maximumSameLaneNovas>8 || c.minimumNovaGroup<2 || c.maximumNovaGroup<c.minimumNovaGroup || c.maximumNovaGroup>6 ||
   !ProceduralValidator.Finite(c.minimumNovaSpacingSeconds) || c.minimumNovaSpacingSeconds<.15 ||
   !ProceduralValidator.Finite(c.novaRestSeconds) || c.novaRestSeconds<.1 ||
   !ProceduralValidator.Finite(c.novaVariation) || c.novaVariation<0 || c.novaVariation>1 ||
   !ProceduralValidator.Finite(c.novaPatternDifficulty) || c.novaPatternDifficulty<0 || c.novaPatternDifficulty>1)
   throw new ArgumentException("Invalid NOVA pattern limits.");
  double total=0;
  foreach(var w in c.novaPatternWeights) {
   if(!Enum.IsDefined(typeof(NovaPatternKind),w.kind) || !ProceduralValidator.Finite(w.weight) || w.weight<0)
    throw new ArgumentException("Invalid NOVA pattern weight.");
   total+=w.weight;
  }
  if(total<=0) throw new ArgumentException("Enable at least one NOVA pattern weight.");
 }
 static NovaPatternKind Pick(ProceduralLevelConfig c,double difficulty,MusicPlanningPoint musical,ref ProceduralRandom random) {
  double total=0;
  foreach(var w in c.novaPatternWeights) total+=Weight(w,c,difficulty)*MusicGameplayMapper.PatternWeight(w.kind,musical);
  double roll=random.Unit()*total;
  foreach(var w in c.novaPatternWeights) { roll-=Weight(w,c,difficulty)*MusicGameplayMapper.PatternWeight(w.kind,musical);if(roll<=0 && w.weight>0) return w.kind; }
  return NovaPatternKind.ShortLine;
 }
 static double Weight(NovaPatternWeight w,ProceduralLevelConfig c,double difficulty) {
  bool simple=w.kind==NovaPatternKind.ShortLine || w.kind==NovaPatternKind.Burst;
  return w.weight*(simple?1:Math.Max(.001,c.novaVariation)*(.8+difficulty*c.novaPatternDifficulty));
 }
 static double Grid(double t,double step,double offset) => offset+Math.Ceiling((t-offset)/step-1e-8)*step;
 internal static void Build(ProceduralRecipe r,TrackCurve curve,ProceduralLevelConfig c,ProceduralMotionProfile m,ref ProceduralRandom random) {
  var novas=new List<ProceduralNova>();var records=new List<NovaPatternRecord>();
  r.witness.Add(new ProceduralWitnessAction(0,0));r.completionWitness.Add(new ProceduralWitnessAction(0,0));
  double step=60.0/c.bpm/c.beatSubdivision;
  double lead=m.laneChangeSeconds+2*ProceduralPlanner.FrameMarginSeconds+.04;
  double spacing=Grid(Math.Max(c.minimumNovaSpacingSeconds,Math.Max(c.minimumReactionTime,lead+.12)),step,0);
  int lastLane=2,consecutive=0;
  for(int seg=0;seg<curve.Count;seg++) {
   var piece=curve.Piece(seg);if(piece.Kind!=TrackPieceKind.Straight) continue;
   double from=Math.Max(c.initialSafeSeconds,(curve.StartDistance(seg)+m.speed)/m.speed);
   double end=Math.Min(c.trackDurationSeconds-c.finalSafeSeconds,(curve.StartDistance(seg)+piece.Length-m.speed)/m.speed);
   double cursor=Grid(from+lead,step,c.beatOffsetSeconds);
   while(cursor+2*spacing+lead<end) {
    if(c.novaDensity<=0) {cursor+=spacing+c.novaRestSeconds;cursor=Grid(cursor,step,c.beatOffsetSeconds);continue;}
    r.novaPatternAttempts++;
    var musical=MusicGameplayMapper.At(r,c,cursor);
    var kind=Pick(c,musical.difficulty,musical,ref random);
    int count=c.minimumNovaGroup+(int)(random.Unit()*(c.maximumNovaGroup-c.minimumNovaGroup+1));
    if(musical.musicAware && musical.kind==MusicSectionKind.LowEnergy) count=c.minimumNovaGroup;
    int side=random.Unit()<.5?-1:1;
    bool arc=kind==NovaPatternKind.Arc || kind==NovaPatternKind.RiskReward;
    if(arc) count=Math.Min(3,c.maximumSameLaneNovas);
    if(kind==NovaPatternKind.ShortLine || kind==NovaPatternKind.Burst || kind==NovaPatternKind.Reward) count=Math.Min(count,c.maximumSameLaneNovas);
    double gap=arc?Grid(c.minimumNovaSpacingSeconds,60.0/c.bpm/8,0):(kind==NovaPatternKind.Burst?Grid(c.minimumNovaSpacingSeconds,step,0):spacing);
    if(arc) {
     double span=m.normalJumpTiming.matchBeatCadence?
      m.normalJumpTiming.Plan(c.beatOffsetSeconds,60.0/c.bpm,c.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight).Duration-.05:
      m.normalJumpTiming.targetFlightSeconds-.12;
     int capacity=(int)Math.Floor(span/gap)+1;
     if(capacity<2) {arc=false;kind=NovaPatternKind.ShortLine;gap=spacing;r.repairedNovaPatterns++;}
     else if(count>capacity) {count=capacity;r.repairedNovaPatterns++;}
    }
    // Arc pickups follow one normal flight; all other phrases have full reaction gaps.
    double start=Grid(cursor,arc?60.0/c.bpm/8:step,c.beatOffsetSeconds);
    double finish=start+(count-1)*gap;
    while(count>2 && finish+lead+.3>end) {count--;finish=start+(count-1)*gap;}
    if(finish+lead+.3>end) {r.rejectedNovaPatterns++;break;}
    int first=novas.Count,lane=0;
    double jumpAt=0;JumpTimingPlan jump=default;
    if(arc) {
     double apex=(start+finish)/2;
     double inputStep=60.0/c.bpm/m.inputSubdivisions;
     jumpAt=c.beatOffsetSeconds+Math.Round((apex-m.normalJumpTiming.targetFlightSeconds/2-c.beatOffsetSeconds)/inputStep,MidpointRounding.AwayFromZero)*inputStep;
     if(m.normalJumpTiming.matchBeatCadence) jumpAt=Grid(cursor,60.0/c.bpm,c.beatOffsetSeconds);
     jump=m.normalJumpTiming.Plan(jumpAt,60.0/c.bpm,c.beatOffsetSeconds,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     if(m.normalJumpTiming.matchBeatCadence) {
      start=Grid(jumpAt+.02,60.0/c.bpm/8,c.beatOffsetSeconds);finish=start+(count-1)*gap;
      if(finish>jump.landing-.005 || finish+lead+.3>end) {r.rejectedNovaPatterns++;cursor+=spacing;continue;}
     }
    }
    for(int n=0;n<count;n++) {
     int target=side;
     switch(kind) {
      case NovaPatternKind.Zigzag: target=n%2==0?0:side;break;
      case NovaPatternKind.Staircase: target=new[]{-side,0,side,0}[n%4];break;
      case NovaPatternKind.Slalom: target=new[]{0,side,0,-side}[n%4];break;
      case NovaPatternKind.Formation: target=(n/2)%2==0?0:side;break;
      case NovaPatternKind.ShortLine: case NovaPatternKind.Burst: target=side;break;
     }
     // Also cap chains ACROSS phrase boundaries. Arcs cannot switch lanes mid-flight.
     if(n==0 && target==lastLane && consecutive+(arc?count:1)>c.maximumSameLaneNovas) side=-side;
     if(arc || kind==NovaPatternKind.Reward || kind==NovaPatternKind.RiskReward || kind==NovaPatternKind.ShortLine || kind==NovaPatternKind.Burst) target=side;
     if(target==lastLane && consecutive>=c.maximumSameLaneNovas) target=target==0?side:0;
     double time=start+n*gap;
     if(target!=lane) {
      double actionAt=time-lead;
      if(n==0 && arc) actionAt=Math.Min(actionAt,jumpAt-lead);
      if(Math.Abs(target-lane)==2) r.witness.Add(new ProceduralWitnessAction((float)(actionAt-lead),0));
      r.witness.Add(new ProceduralWitnessAction((float)actionAt,target));lane=target;
     }
     if(arc && n==0) r.witness.Add(new ProceduralWitnessAction((float)jumpAt,lane,true));
     double bottom=0;
     if(arc) {double u=(time-jumpAt)/jump.Duration;bottom=4*jump.height*u*(1-u);}
     novas.Add(new ProceduralNova {distance=(float)(time*m.speed),lane=target,height=(float)(bottom+m.bodyHeight*.5)});
     consecutive=target==lastLane?consecutive+1:1;lastLane=target;
    }
    double returnAt=finish+Math.Max(.18,arc?.55:0);
    if(lane!=0) r.witness.Add(new ProceduralWitnessAction((float)returnAt,0));
    records.Add(new NovaPatternRecord {kind=kind,firstNova=first,count=count,startTime=(float)start,endTime=(float)finish});
    cursor=Grid(returnAt+lead+c.novaRestSeconds*(.8+random.Unit()*.6),step,c.beatOffsetSeconds);
   }
  }
  r.witness.Sort((a,b)=>a.songTime.CompareTo(b.songTime));
  r.novas=novas.ToArray();r.novaPatterns=records.ToArray();
 }
}
}
