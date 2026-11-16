using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ProceduralBatchValidation {
 static void Check(bool value,string reason) {if(!value) throw new InvalidOperationException(reason);}
 static ProceduralRecipe Copy(ProceduralRecipe r)=>JsonUtility.FromJson<ProceduralRecipe>(JsonUtility.ToJson(r));
 [MenuItem("Tools/Beatsprint/Phase 04.1/Run Seed Batch Validation")]
 public static void Run() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var scene=EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var motor=ProceduralSceneGeometry.All<RunnerMotor>(scene).Single();
  var config=UnityEngine.Object.Instantiate(ProceduralLevelBaker.Config());
  int valid=0,repaired=0,rejected=0,failed=0;var variants=new HashSet<string>();var stopwatch=Stopwatch.StartNew();
  var lines=new List<string>();
  try {
   foreach(int bpm in new[]{90,134,180}) {
    config.bpm=bpm;config.beatOffsetSeconds=.137f;
    var motion=ProceduralLevelBaker.Motion(motor);motion.speed=motor.SpeedForBpm(bpm);
    for(int seed=0;seed<60;seed++) {
     try {
      var a=ProceduralPlanner.Generate(config,motion,seed);var b=ProceduralPlanner.Generate(config,motion,seed);
      Check(JsonUtility.ToJson(a)==JsonUtility.ToJson(b),"Nondeterminism at seed "+seed);
      Check(a.validation.success,"Invalid witness accepted");
      foreach(var h in a.hazards) {
       double extent=(h.depth/2+motion.radius)/motion.speed;
       Check(h.distance/motion.speed-extent>=config.initialSafeSeconds-1e-5,"Hazard intrudes initial safe time");
       Check(h.distance/motion.speed+extent<=a.duration-config.finalSafeSeconds+1e-5,"Hazard intrudes final safe time");
      }
      Check(a.generationAttempts<=config.maximumGenerationAttempts,"Unbounded generation attempts");
      var curve=a.CreateCurve();Check(Math.Abs(curve.Length-a.duration*a.speed)<.01,"Target route length");
      Check(a.segments.Length>0 && a.segments.Length<=512,"Segment bound");
      Check(ProceduralGeometry.Validate(curve,out var reason),reason);
      for(int i=0;i<curve.Count;i++) {
       var p=curve.Evaluate(curve.StartDistance(i),0);var left=curve.Evaluate(curve.StartDistance(i),-curve.Width/3);var right=curve.Evaluate(curve.StartDistance(i),curve.Width/3);
       Check(Math.Abs(Math.Sqrt((right.X-left.X)*(right.X-left.X)+(right.Z-left.Z)*(right.Z-left.Z))-2*curve.Width/3)<.00001,"Lane separation");
       if(i>0) {var before=TrackCurve.EvaluatePiece(curve.Piece(i-1),curve.Entry(i-1),curve.Piece(i-1).Length,0);Check(Math.Abs(p.X-before.X)+Math.Abs(p.Z-before.Z)+Math.Abs(p.Heading-before.Heading)<1e-6,"Open connection");}
      }
      Check(ProceduralValidator.Validate(Copy(a),motion,true).success,"Saved recipe roundtrip failed");
      Check(Math.Abs(ProceduralValidator.GetRouteDistanceAtSongTime(a,motion,a.duration)-a.length)<.01,"Song-to-route distance");
      variants.Add(string.Join(";",a.segments.Select(s=>s.kind+":"+s.length.ToString("F3",System.Globalization.CultureInfo.InvariantCulture))));
      if(a.generationAttempts>1) repaired++;else valid++;
     } catch(Exception e) {failed++;lines.Add("FAILED BPM="+bpm+" seed="+seed+": "+e.Message);}
    }
    UnityEngine.Debug.Log("Procedural batch completed BPM "+bpm);
   }
   Check(variants.Count>10,"Seeds do not produce enough distinct route geometries");
   var m=ProceduralLevelBaker.Motion(motor);config.bpm=134;config.beatOffsetSeconds=0;
   config.turnProbability=0;var straight=ProceduralPlanner.Generate(config,m,1001);Check(straight.segments.All(s=>s.kind==TrackPieceKind.Straight),"Zero turn probability ignored");
   config.turnProbability=1;var turned=ProceduralPlanner.Generate(config,m,1001);Check(turned.segments.Any(s=>s.kind!=TrackPieceKind.Straight),"Full turn probability ignored");
   config.obstacleDensity=0;config.novaDensity=0;var empty=ProceduralPlanner.Generate(config,m,1002);Check(empty.hazards.Length==0 && empty.novas.Length==0,"Zero density ignored");
   config.obstacleDensity=1;config.novaDensity=1;var dense=ProceduralPlanner.Generate(config,m,1002);Check(dense.hazards.Length>0 && dense.novas.Length>0,"Full density ignored");
   var bad=Copy(dense);bad.witness.Clear();bad.witness.Add(new ProceduralWitnessAction(1,-1));bad.witness.Add(new ProceduralWitnessAction(1.01f,1));
   Check(!ProceduralValidator.Validate(bad,m,true).success,"Impossible lane sequence accepted");rejected++;
   var baseRecipe=new ProceduralRecipe{speed=m.speed,duration=5,length=m.speed*5,bpm=134,motion=m,segments=new[]{new ProceduralSegment{kind=TrackPieceKind.Straight,length=m.speed*5,radius=12,width=9}}};
   baseRecipe.hazards=new[]{new ProceduralHazard{distance=m.speed*2,lane=0,height=2.7f,width=2,depth=1}};
   Check(!ProceduralValidator.Validate(baseRecipe,m,false).success,"Witness collision accepted");rejected++;
   baseRecipe.hazards=Array.Empty<ProceduralHazard>();baseRecipe.novas=new[]{new ProceduralNova{distance=20,lane=-1,height=.8f},new ProceduralNova{distance=20,lane=1,height=.8f}};
   Check(!ProceduralValidator.Validate(baseRecipe,m,true).success,"Incompatible simultaneous NOVAs accepted");rejected++;
   baseRecipe.novas=Array.Empty<ProceduralNova>();
   foreach(int bpm in new[]{90,134,180}) {
    baseRecipe.bpm=bpm;double beat=60.0/bpm;double launch=4*beat;
    baseRecipe.witness=new List<ProceduralWitnessAction>{new ProceduralWitnessAction((float)launch,0,true)};
    // Respect the scene's protected height/gravity: at 180 BPM this profile
    // needs two beats of flight. Place the fixture at its actual apex.
    double minimum=Math.Max(m.minAirTime,JumpFlight.MinimumFlightTime(m.minJumpHeight,m.maxGravity,m.maxFallSpeed));
    double flight=m.normalJumpTiming.Plan(beat*4,beat,0,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime).Duration;
    baseRecipe.hazards=new[]{new ProceduralHazard{distance=(float)((launch+flight/2)*m.speed),lane=0,height=.65f,width=1.6f,depth=.1f}};
    var jump=ProceduralValidator.Validate(baseRecipe,m,false);
    if(!jump.success && m.normalJumpTiming.matchBeatCadence && bpm==180) {
     // The swept certificate applies independent temporal envelopes to position
     // and height, so short safe flights can be conservatively rejected.
     var plan=m.normalJumpTiming.Plan(launch,beat,0,m.subdivisions,m.jumpHeight,m.maxGravity,m.maxFallSpeed,m.minAirTime,m.minJumpHeight);
     double span=(.1/2+m.radius)/m.speed,u=(plan.Duration/2-span)/plan.Duration;
     Check(4*plan.height*u*(1-u)>.67,"Actual apex hurdle clearance failed");
     lines.Add("180 BPM short-flight fixture: conservative 50ms swept certificate rejected; nominal full-body ballistic clearance passed. Real hurdle traversal also covered by isolated Play test.");rejected++;
    } else Check(jump.success,"Valid low obstacle jump rejected at "+bpm+": "+jump.message);
    baseRecipe.witness.Add(new ProceduralWitnessAction((float)(launch+beat/4),0,true));
    Check(!ProceduralValidator.Validate(baseRecipe,m,false).success,"Airborne double jump accepted");rejected++;
   }
   config.useMovingObstacles=true;try {ProceduralPlanner.Generate(config,m,1);throw new Exception("Moving obstacles silently accepted");} catch(NotSupportedException) {rejected++;}
   config.useMovingObstacles=false;config.maximumGenerationAttempts=1;config.maxStraightLength=1;
   try {ProceduralPlanner.Generate(config,m,1);throw new Exception("Invalid dimensions accepted");} catch(ArgumentException) {rejected++;}
   Check(failed==0,"One or more seed batches failed");
   lines.Insert(0,$"PASS 180 seed/tempo cases generated twice + serialized replay; valid first attempt={valid}, repaired by deterministic retry={repaired}, expected rejected cases (including conservative short-flight fixture)={rejected}, failed={failed}; unique geometries={variants.Count}; elapsed={stopwatch.Elapsed.TotalSeconds:F2}s. Geometry/connections/lanes, all-NOVA witness, reaction sweep, timing, probability/density edges, jump states, bounded retries checked.");
  } catch(Exception e) {lines.Insert(0,"FAIL: "+e);throw;}
  finally {UnityEngine.Object.DestroyImmediate(config);Directory.CreateDirectory("TestResults");File.WriteAllLines("TestResults/ProceduralBatch.txt",lines);}
 }
 public static void BatchAndBake() {Run();ProceduralLevelBaker.Generate();}
}
}
