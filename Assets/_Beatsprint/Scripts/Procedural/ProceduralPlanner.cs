using System;
using System.Collections.Generic;
using UnityEngine;

namespace Beatsprint {
public static class ProceduralPlanner {
#if UNITY_EDITOR
 public static ProceduralRecipe LastRejectedCandidate {get;private set;}
#endif
 public const float FrameMarginSeconds=.05f;
 public static string ConfigSnapshot(ProceduralLevelConfig config) {
  // Unity object instance IDs vary across Editor launches. Profile content and
  // parameter snapshots are stored explicitly in musicPlanning instead.
  return System.Text.RegularExpressions.Regex.Replace(JsonUtility.ToJson(config),"\"(analysisSettings|analysisProfile|expressiveSettings)\":\\{[^}]*\\}","\"$1\":null");
 }
 public static double DifficultyAt(ProceduralLevelConfig c,double fraction) {
  fraction=Math.Max(0,Math.Min(1,fraction));
  double middle=c.difficultyEnd>=c.difficultyStart?Math.Max(c.difficultyStart,c.difficultyEnd/1.1):c.difficultyEnd;
  return fraction<=.8?c.difficultyStart+(middle-c.difficultyStart)*fraction/.8:middle+(c.difficultyEnd-middle)*(fraction-.8)/.2;
 }
 struct Layout { public int straights,turns; public double weight; }
 public static ProceduralRecipe Generate(ProceduralLevelConfig config,ProceduralMotionProfile motion,int seed) {
  CheckConfig(config,motion);
  var musicPlanning=MusicGameplayMapper.Build(config);
  var random=new ProceduralRandom(seed);
  double target=(double)motion.speed*config.trackDurationSeconds;
  var layouts=Layouts(config,target);
  if(layouts.Count==0) throw new ArgumentException("Duration/speed cannot fit configured straight lengths, turn radius and turn probability.");
  string last="No candidate.";
  var diagnostics=new List<string>();
  for(int attempt=1;attempt<=config.maximumGenerationAttempts;attempt++) {
   var recipe=new ProceduralRecipe { seed=seed, configJson=ConfigSnapshot(config), speed=motion.speed,
    duration=config.trackDurationSeconds, bpm=config.bpm, beatOffsetSeconds=config.beatOffsetSeconds,
    musicPlanning=musicPlanning,motion=motion.Copy(), generationAttempts=attempt, frameMarginSeconds=FrameMarginSeconds };
   // Reserve the second half of the bounded search for an alternating-turn
   // ribbon. Its headings stay within one quadrant, so long songs cannot
   // repeatedly fold the road back onto itself. Full geometry and gameplay
   // validation still run; this is a candidate strategy, not a bypass.
   bool alternating=attempt>Math.Max(1,config.maximumGenerationAttempts/2);
   recipe.segments=BuildSegments(config,target,layouts,ref random,alternating);
   var curve=recipe.CreateCurve(); recipe.length=(float)curve.Length;
   // Float serialization has sub-millimetre rounding; duration remains the requested duration.
   if(!ProceduralGeometry.Validate(curve,out last)) {diagnostics.Add("Attempt "+attempt+": "+last);continue;}
   NovaPatterns.Build(recipe,curve,config,motion,ref random);
   if(config.musicMode==ProceduralMusicMode.MusicAwareExpressive && musicPlanning.usedAnalysis) {
    // Establish the complete pickup trajectory before adding flights. Otherwise
    // many valid jump starts prevent the later coverage pass from finding a
    // resting sample, leaving gaps at high BPM. Coverage is checked again below.
    if(!NovaCoverage.Apply(recipe,config,motion)) {last="Pre-challenge NOVA coverage exceeds maximum empty interval.";diagnostics.Add(last);continue;}
    MusicalChallengePlanner.Build(recipe,curve,config,motion,ref random);
   }
   else BuildContent(recipe,curve,config,motion,ref random);
   recipe.hurdleAlignment=RhythmHurdlePlacement.Align(recipe,config,motion);
   if(!recipe.hurdleAlignment.success) {last=recipe.hurdleAlignment.message;diagnostics.Add(last);continue;}
   if(!NovaCoverage.Apply(recipe,config,motion)) {last="NOVA coverage exceeds maximum empty interval.";diagnostics.Add(last);continue;}
   recipe.validation=ProceduralValidator.Validate(recipe,motion,true);
   recipe.completionValidation=ProceduralValidator.ValidateCompletion(recipe,motion);
#if UNITY_EDITOR
   LastRejectedCandidate=recipe;
#endif
   if(recipe.validation.success && recipe.completionValidation.success) {recipe.repairDiagnostics=diagnostics.ToArray();return recipe;}
   last=recipe.validation.message;
   diagnostics.Add("Attempt "+attempt+": "+last);
  }
  throw new InvalidOperationException("Procedural generation exhausted "+config.maximumGenerationAttempts+" deterministic attempts: "+last);
 }
 static List<Layout> Layouts(ProceduralLevelConfig c,double target) {
  var result=new List<Layout>(); double arc=c.turnRadius*Math.PI/2;
  double minimum=Math.Max(c.minStraightLength,c.minimumTurnSeparation);
  int maximum=Math.Min(256,(int)(target/minimum));
  for(int n=1;n<=maximum;n++) for(int k=0;k<n;k++) {
   if(c.turnProbability==0 && k!=0 || c.turnProbability==1 && k!=n-1) continue;
   double straight=target-k*arc;
   if(straight<n*minimum-1e-6 || straight>n*c.maxStraightLength+1e-6) continue;
   double weight=1;
   if(c.turnProbability>0 && c.turnProbability<1) {
    // Binomial mass makes probability a per-boundary turn preference, conditioned on feasibility.
    weight=Math.Pow(c.turnProbability,k)*Math.Pow(1-c.turnProbability,n-1-k);
    for(int j=1;j<=k;j++) weight*=((double)n-j)/j;
   }
   result.Add(new Layout { straights=n,turns=k,weight=weight });
  }
  return result;
 }
 static ProceduralSegment[] BuildSegments(ProceduralLevelConfig c,double target,List<Layout> layouts,ref ProceduralRandom random,bool alternating=false) {
  double sum=0; foreach(var candidate in layouts) sum+=candidate.weight;
  double pick=random.Unit()*sum; var layout=layouts[layouts.Count-1];
  foreach(var candidate in layouts) { pick-=candidate.weight; if(pick<=0) { layout=candidate; break; } }
  double remaining=target-layout.turns*c.turnRadius*Math.PI/2;
  int turns=layout.turns; var pieces=new List<ProceduralSegment>();
  bool nextLeft=false,hasTurn=false;
  double minimum=Math.Max(c.minStraightLength,c.minimumTurnSeparation);
  for(int i=0;i<layout.straights;i++) {
   int after=layout.straights-i-1;
   double low=Math.Max(minimum,remaining-after*c.maxStraightLength);
   double high=Math.Min(c.maxStraightLength,remaining-after*minimum);
   float length=(float)(after==0?remaining:random.Range(low,high)); remaining-=length;
   pieces.Add(new ProceduralSegment { kind=TrackPieceKind.Straight,length=length,radius=c.turnRadius,width=c.trackWidth });
   if(after>0 && random.Unit()<(double)turns/after) {
    bool left=alternating && hasTurn?nextLeft:random.Unit()<.5;
    nextLeft=!left;hasTurn=true;
    pieces.Add(new ProceduralSegment { kind=left?TrackPieceKind.Left90:TrackPieceKind.Right90,
     length=(float)(c.turnRadius*Math.PI/2),radius=c.turnRadius,width=c.trackWidth });
    turns--;
   }
  }
  return pieces.ToArray();
 }
 static int SettledLane(ProceduralRecipe r,ProceduralMotionProfile m,double time,double clearance) {
  int lane=0;
  foreach(var a in r.witness) {
   if(a.songTime==0 && a.lane==0) continue;
   if(time>=a.songTime-clearance && time<=a.songTime+m.laneChangeSeconds+clearance) return 2;
   if(a.songTime<=time) lane=a.lane;
  }
  return lane;
 }
 static void BuildContent(ProceduralRecipe r,TrackCurve curve,ProceduralLevelConfig c,ProceduralMotionProfile m,ref ProceduralRandom random) {
  var hazards=new List<ProceduralHazard>();
  foreach(var pattern in r.novaPatterns) {
   if(c.obstacleDensity==0 || (pattern.kind!=NovaPatternKind.Reward && pattern.kind!=NovaPatternKind.RiskReward)) continue;
   double t=pattern.kind==NovaPatternKind.Reward?pattern.startTime-c.minimumReactionTime-.5:(pattern.startTime+pattern.endTime)*.5;
   double d=t*m.speed;int index=curve.SegmentAt(d);
   if(t<c.initialSafeSeconds+.2 || d-curve.StartDistance(index)<c.minimumTurnSeparation || curve.StartDistance(index)+curve.Piece(index).Length-d<c.minimumTurnSeparation) continue;
   hazards.Add(new ProceduralHazard {distance=(float)d,lane=r.novas[pattern.firstNova].lane,height=.65f,width=(float)(curve.Width/3*.55),depth=.6f});
  }
  double step=60.0/c.bpm/c.beatSubdivision;
  long first=Math.Max(0,(long)Math.Ceiling((c.initialSafeSeconds-c.beatOffsetSeconds)/step));
  long last=(long)Math.Floor((c.trackDurationSeconds-c.finalSafeSeconds-c.beatOffsetSeconds)/step);
  double lastHazard=-1e10,lastClearance=0; int streak=0;
  for(long beat=first;beat<=last;beat++) {
   double time=c.beatOffsetSeconds+beat*step, distance=time*m.speed;
   int segment=curve.SegmentAt(distance); var p=curve.Piece(segment);
   var musical=MusicGameplayMapper.At(r,c,time);
   double difficulty=musical.difficulty;
   double depth=.6+.6*difficulty;
   double clearance=FrameMarginSeconds+(depth/2+m.radius)/m.speed+.02;
   int lane=SettledLane(r,m,time,clearance);
   if(lane==2) continue;
   bool straight=p.Kind==TrackPieceKind.Straight && distance-curve.StartDistance(segment)>c.minimumTurnSeparation &&
    curve.StartDistance(segment)+p.Length-distance>c.minimumTurnSeparation;
   if(straight && time-clearance>=c.initialSafeSeconds && time+clearance<=c.trackDurationSeconds-c.finalSafeSeconds &&
    time-lastHazard>=c.minimumReactionTime+lastClearance+clearance) {
    bool nearReward=false;
    foreach(var existing in hazards) if(Math.Abs(existing.distance-distance)/m.speed<c.minimumReactionTime+clearance+.15) {nearReward=true;break;}
    bool place=!nearReward && streak<c.maximumConsecutiveHazards && random.Unit()<musical.obstacleDensity*(.25+.75*difficulty);
    if(place) {
     var available=new List<int>(); for(int l=-1;l<=1;l++) if(l!=lane && l!=0) available.Add(l);
     int selected=(int)(random.Unit()*available.Count);
     int count=Math.Min(available.Count,random.Unit()<difficulty?2:1);
     for(int h=0;h<count;h++) hazards.Add(new ProceduralHazard { distance=(float)distance,
      lane=available[(selected+h)%available.Count],height=random.Unit()<difficulty?2.7f:.65f,width=(float)(curve.Width/3*.55),depth=(float)depth });
     lastHazard=time;lastClearance=clearance;streak++;
    } else streak=0;
   }
  }
  r.hazards=hazards.ToArray();
 }
 static void CheckConfig(ProceduralLevelConfig c,ProceduralMotionProfile m) {
  if(c==null) throw new ArgumentNullException(nameof(c));
  ProceduralValidator.CheckProfile(m);
  NovaPatterns.CheckConfig(c);
  if(!m.normalJumpTiming.matchBeatCadence) throw new ArgumentException("Rhythmic hurdle generation requires Match Beat Cadence.");
  if(!c.enabledGenerator) throw new InvalidOperationException("Procedural generator is disabled.");
  if(c.useMovingObstacles) throw new NotSupportedException("Moving hazards require a versioned motion recipe; Phase 04.1 supports static hazards only.");
  float[] values={c.trackDurationSeconds,c.bpm,c.beatOffsetSeconds,c.initialSafeSeconds,c.finalSafeSeconds,c.minStraightLength,c.maxStraightLength,
   c.minimumTurnSeparation,c.turnProbability,c.obstacleDensity,c.novaDensity,c.difficultyStart,c.difficultyEnd,c.minimumReactionTime,c.trackWidth,c.turnRadius};
  foreach(float v in values) if(!ProceduralValidator.Finite(v)) throw new ArgumentException("Config contains a non-finite number.");
  if(c.trackDurationSeconds<1 || c.trackDurationSeconds>600 || c.bpm<1 || c.bpm>1000 || Math.Abs(c.beatOffsetSeconds)>100000 ||
   c.initialSafeSeconds<0 || c.finalSafeSeconds<0 || c.initialSafeSeconds+c.finalSafeSeconds>=c.trackDurationSeconds ||
   c.minStraightLength<1 || c.maxStraightLength<c.minStraightLength || c.minimumTurnSeparation<0 || c.minimumTurnSeparation>c.maxStraightLength ||
   c.minimumReactionTime<.05 || c.maximumConsecutiveHazards<1 || c.beatSubdivision<1 || c.beatSubdivision>8 ||
   c.hurdleBeatSubdivision<2 || c.hurdleBeatSubdivision>8 || c.maximumGenerationAttempts<1 || c.maximumGenerationAttempts>256 || c.trackWidth<3 || c.turnRadius<=c.trackWidth/2+.5 ||
   c.trackWidth/3<=m.radius*2+.1)
   throw new ArgumentException("Config dimensions, timing or bounded-work limits are invalid.");
  foreach(float v in new[]{c.turnProbability,c.obstacleDensity,c.novaDensity,c.difficultyStart,c.difficultyEnd})
   if(v<0 || v>1) throw new ArgumentException("Probabilities and difficulty must be in [0,1].");
  if(c.trackDurationSeconds*c.bpm/60*c.beatSubdivision>20000) throw new ArgumentException("Musical grid exceeds 20000 stations; reduce duration or subdivision.");
 }
}
}
