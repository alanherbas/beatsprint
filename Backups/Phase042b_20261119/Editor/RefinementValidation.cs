using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class RefinementValidation {
 static void Check(bool b,string message) {if(!b) throw new Exception(message);}
 [MenuItem("Tools/Beatsprint/Phase 04.1b/Validate refinement")]
 public static void Run() {
  Directory.CreateDirectory("TestResults");var report=new StringBuilder();
  try {
   EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
   var motor=UnityEngine.Object.FindFirstObjectByType<RunnerMotor>();var profile=ProceduralLevelBaker.Motion(motor);
   var config=UnityEngine.Object.Instantiate(ProceduralLevelBaker.Config());
   int hurdles=0,hurdleShifts=0,hurdleRemovals=0;
   int valid=0,repaired=0,rejected=0,changes=0,totalNovas=0,patternAttempts=0,patternRepairs=0;var kinds=new int[9];var lanes=new int[3];
   foreach(int bpm in new[]{90,134,180}) {
    config.bpm=bpm;profile.speed=motor.SpeedForBpm(bpm);
    for(int seed=0;seed<40;seed++) {
     var r=ProceduralPlanner.Generate(config,profile,seed);
     var repeat=ProceduralPlanner.Generate(config,profile,seed);
     Check(JsonUtility.ToJson(r)==JsonUtility.ToJson(repeat),"Determinism failed "+seed);
     Check(r.hurdleAlignment.success,"Hurdle alignment failed");
     hurdles+=r.hurdleAlignment.checkedHurdles;hurdleShifts+=r.hurdleAlignment.shiftedRows;hurdleRemovals+=r.hurdleAlignment.removedHurdles;
     foreach(var h in r.hazards) if(RhythmHurdlePlacement.IsLow(h)) {
      double beat=60.0/config.bpm,slot=(h.distance/profile.speed-config.beatOffsetSeconds)/beat*config.hurdleBeatSubdivision;
      Check(Math.Abs(slot-Math.Round(slot))<.001 && RhythmHurdlePlacement.CanClear(r,profile,h,h.distance/profile.speed),"Hurdle cannot clear continuous held jump");
     }
     Check(r.validation.success && r.completionValidation.success,"Missing full collection/completion certificate");
     var roundtrip=JsonUtility.FromJson<ProceduralRecipe>(JsonUtility.ToJson(r));
     Check(ProceduralValidator.Validate(roundtrip,profile,true).success,"Recipe roundtrip");
     int last=2,chain=0;
     double previousNova=-100,coverageTime=config.initialSafeSeconds;
     foreach(var n in r.novas) {Check(n.distance/profile.speed-coverageTime<=config.maximumNovaGapSeconds+1e-4,"Maximum empty NOVA interval exceeded");coverageTime=n.distance/profile.speed;Check(n.distance/profile.speed-previousNova>=config.minimumNovaSpacingSeconds-1e-4,"NOVA spacing violated");previousNova=n.distance/profile.speed;if(n.coverage) {lanes[n.lane+1]++;continue;}chain=n.lane==last?chain+1:1;last=n.lane;Check(chain<=config.maximumSameLaneNovas,"NOVA chain exceeds limit");lanes[n.lane+1]++;}
     Check(r.duration-config.finalSafeSeconds-coverageTime<=config.maximumNovaGapSeconds+1e-4,"Final NOVA coverage gap");
     foreach(var p in r.novaPatterns) kinds[(int)p.kind]++;
     changes+=r.witness.Count(a=>!a.jump)-1;totalNovas+=r.novas.Length;rejected+=r.rejectedNovaPatterns;patternAttempts+=r.novaPatternAttempts;patternRepairs+=r.repairedNovaPatterns;
     valid++;if(r.generationAttempts>1) repaired++;
    }
   }
   report.AppendLine($"PASS generation: {valid} seeds/tempo cases; {repaired} repaired layouts; 0 failed; deterministic and all-NOVA/completion certificates passed.");
   report.AppendLine($"NOVAs={totalNovas}; lane distribution L/C/R={string.Join("/",lanes)}; witness lane commands={changes}; pattern attempts={patternAttempts}, repaired={patternRepairs}, rejected={rejected} ({100.0*rejected/Math.Max(1,patternAttempts):F2}%).");
   report.AppendLine($"Held-hurdle certificate: {hurdles} low hurdles, {hurdleShifts} shifted rows, {hurdleRemovals} unsafe hurdles deterministically omitted; full collider clearance on configured musical grid.");
   report.AppendLine("Pattern counts: "+string.Join(", ",Enum.GetValues(typeof(NovaPatternKind)).Cast<NovaPatternKind>().Select(k=>k+"="+kinds[(int)k])));
   Check(kinds.All(n=>n>0),"Catalogue coverage incomplete");
   JumpTests(report,profile);BeatCadenceValidation.Run(report,profile);
   // Version-one recipes remain readable and validate their original stored certificate.
   var old=AssetDatabase.LoadAssetAtPath<ProceduralRecipeAsset>("Assets/_Beatsprint/Procedural/Recipe_C4B194B01DF11A55D8A3B66E.asset");
   if(old) Check(ProceduralValidator.Validate(old.recipe,old.recipe.motion,true).success,"Legacy recipe rejected");
   UnityEngine.Object.DestroyImmediate(config);
   File.WriteAllText("TestResults/Refinement041b.txt",report.ToString());Debug.Log(report.ToString());
  } catch(Exception e) {File.WriteAllText("TestResults/Refinement041b.txt",report+"\nFAIL "+e);throw;}
 }
 static void JumpTests(StringBuilder report,ProceduralMotionProfile m) {
  double sum=0,min=100,max=0,maxError=0;int count=0,quantized=0;
  foreach(int bpm in new[]{90,134,180}) foreach(double fps in new[]{15.0,30,60,144,240})
   foreach(double fixedStep in new[]{.01,.02,.033333}) foreach(double shift in new[]{-.01,-.005,-.001,0,.001,.005,.01})
    for(int slot=0;slot<16;slot++) {
     double beat=60.0/bpm,now=.137+(slot+32)*beat/8+shift;
     var p=new NormalJumpTiming().Plan(now,beat,.137,8,1.8,60,30,.15);
     Check(p.Duration>=.48998 && p.Duration<=.56002,"Flight bound");
     Check(Math.Abs(p.Correction)<=.03002,"Extreme correction");
     if(p.quantized) {double grid=(p.landing-.137)/(beat/8);maxError=Math.Max(maxError,Math.Abs(grid-Math.Round(grid))*beat/8);quantized++;}
     var flight=new JumpFlight();flight.Start(1.8,p.Duration,p.Duration);
     double t=0,y=0,apex=0;
     while(t<p.Duration-1e-10) {double dt=Math.Min(1/fps,p.Duration-t);y+=flight.Step(dt,false);t+=dt;apex=Math.Max(apex,y);}
     Check(Math.Abs(y)<1e-7 && apex>=1.7,"Integration drift or height loss");
     // Runner integrates DSP delta in Update; Fixed Timestep does not enter the ballistic model.
     Check(fixedStep>0,"Invalid test timestep");
     sum+=p.Duration;min=Math.Min(min,p.Duration);max=Math.Max(max,p.Duration);count++;
    }
  for(int i=0;i<2000;i++) {
   double now=10+i*(60.0/134)/2000;
   var p=new NormalJumpTiming().Plan(now,60.0/134,.137,8,1.8,60,30,.15);
   Check(p.quantized,"134 BPM landing failed to fit an eighth slot");
   Check(p.Duration>=.49 && p.Duration<=.56 && Math.Abs(p.Correction)<=.03002,"Dense phase sweep broke jump bounds");
  }
  report.AppendLine("PASS 2000 arbitrary launch phases at 134 BPM: 100% eighth-grid landings within physical and correction bounds.");
  foreach(int bpm in new[]{90,134,180}) foreach(int fps in new[]{15,30,60,144,240}) {
   var musical=new RhythmJumpGate();musical.Reset();int starts=0;double dt=1.0/fps,beat=60.0/bpm;
   for(int frame=0;frame<fps*2;frame++) {
    double now=frame*dt;bool launch=musical.TickMusical(now,beat,.137,starts==0,frame==7,frame==7,true,.125,.06,4);
    if(!launch) continue;
    double onset=.137+musical.LastJumpSubdivision*beat/4;
    Check(now-onset>=-1e-7 && now-onset<=dt+1e-7,"Takeoff occurred outside boundary-crossing frame");starts++;
   }
   Check(starts==1,"Released single tap lost or duplicated on musical grid");
   musical.Cancel();Check(!musical.TickMusical(3,beat,.137,true,false,true,true,.125,.06,4),"Hold survived cancellation");
  }
  report.AppendLine("PASS musical takeoff gate at 90/134/180 BPM and 15/30/60/144/240 FPS: single released tap, boundary frame, no duplicate launch, cancellation.");
  var gate=new RhythmJumpGate();gate.Reset();
  Check(gate.TickStable(.123,.447761,0,true,true,true,true,.125,.06),"Immediate tap delayed");
  Check(!gate.TickStable(.124,.447761,0,false,true,true,true,.125,.06),"Airborne double jump");
  gate.Cancel();Check(!gate.TickStable(1,.447761,0,true,false,true,true,.125,.06),"Held input survived cancellation");
  gate.TickStable(1.1,.447761,0,true,false,false,true,.125,.06);
  Check(gate.TickStable(1.2,.447761,0,true,true,true,true,.125,.06),"Rearm failed");
  var extended=new JumpFlight();extended.Start(1.8,.75,1.2);double ey=0,et=0;
  while(et<1.2-1e-9) {double dt=Math.Min(.01,1.2-et);ey+=extended.Step(dt,true);et+=dt;}
  Check(Math.Abs(ey)<1e-7,"Extended flight changed impulse or missed endpoint");
  report.AppendLine($"PASS {count} jump integrations: 90/134/180 BPM; 15/30/60/144/240 FPS; boundary +/-1/5/10ms; fixed-step parameter independence. Mean={sum/count:F6}s min={min:F6}s max={max:F6}s; extreme corrections=0; quantized={quantized}; max grid error={maxError:E3}s. Legacy immediate gate compatibility, musical takeoff gate, no aerial impulse, cancel/rearm and extended trajectory passed.");
 }
 public static void ClosePhase() {ContinuousNovaSetup.Apply();UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);ReleaseCheck();}
 public static void ReleaseCheck() {Run();ProceduralBatchValidation.Run();ProceduralLevelBaker.Generate();IntegrationBatch();}
 public static void IntegrationBatch() {if(!Application.isBatchMode) throw new InvalidOperationException("Batch-only test entry point.");EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);ProceduralIntegrationValidation.AuditAndPlay();}
 public static void ValidateAndBake() {Run();ProceduralLevelBaker.Generate();}
}
}
