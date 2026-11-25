using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class MusicAwareValidation {
 [Serializable] sealed class Content {public ProceduralSegment[] segments;public ProceduralHazard[] hazards;public ProceduralNova[] novas;public List<ProceduralWitnessAction> witness;}
 static string Layout(ProceduralRecipe r)=>JsonUtility.ToJson(new Content {segments=r.segments,hazards=r.hazards,novas=r.novas,witness=r.witness});
 static void Check(bool value,string message) {if(!value) throw new Exception(message);}
 static MusicAnalysisProfileAsset Asset(MusicAnalysisProfile p) {var a=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();a.profile=p;return a;}
 public static void RunComparisons() {
  Directory.CreateDirectory("TestResults");var report=new StringBuilder();var watch=Stopwatch.StartNew();
  var scene=EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();var motion=ProceduralLevelBaker.Motion(motor);
  var config=UnityEngine.Object.Instantiate(ProceduralLevelBaker.Config());var objects=new List<UnityEngine.Object>{config};
  int cases=0,repaired=0,changed=0,fallbacks=0;double highHazards=0,lowHazards=0,highSeconds=0,lowSeconds=0;
  try {
   var alternating=MusicAnalysisValidation.Alternating();var asset=Asset(alternating);objects.Add(asset);var equivalent=Asset(JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(alternating)));objects.Add(equivalent);
   config.bpm=134;config.beatOffsetSeconds=0;config.expectedAudioSourceIdentifier="";config.analysisFailureReason="";config.analysisSettings=null;config.analysisProfile=asset;
   config.trackDurationSeconds=42;motion.speed=motor.SpeedForBpm(134);var hashes=new HashSet<string>();
   for(int seed=0;seed<12;seed++) {
    config.musicMode=ProceduralMusicMode.BPMOnly;var baseline=ProceduralPlanner.Generate(config,motion,seed);
    config.musicMode=ProceduralMusicMode.MusicAware;config.analysisProfile=asset;var aware=ProceduralPlanner.Generate(config,motion,seed);
    config.analysisProfile=equivalent;var repeated=ProceduralPlanner.Generate(config,motion,seed);
    Check(aware.musicPlanning.usedAnalysis && MusicGameplayMapper.ValidateStored(aware.musicPlanning,out _),"Real analysis snapshot absent");
    Check(JsonUtility.ToJson(aware)==JsonUtility.ToJson(repeated),"Same data but different Unity reference IDs changed recipe");
    Check(!aware.configJson.Contains("instanceID"),"Session-specific Unity references leaked into recipe");
    Check(aware.validation.success && aware.completionValidation.success && aware.hurdleAlignment.success,"Music-aware safety certificates failed");
    var saved=JsonUtility.FromJson<ProceduralRecipe>(JsonUtility.ToJson(aware));Check(ProceduralValidator.Validate(saved,motion,true).success,"Music-aware recipe roundtrip");
    if(Layout(aware)!=Layout(baseline)) changed++;
    hashes.Add(ProceduralLevelBaker.Hash(aware));cases+=2;if(aware.generationAttempts>1) repaired++;
    double high=aware.musicPlanning.windows.Where(w=>w.energy>.7).Average(w=>w.obstacleDensity);
    double low=aware.musicPlanning.windows.Where(w=>w.energy<.25).Average(w=>w.obstacleDensity);Check(high>low*1.5,"Energy does not meaningfully change planning density");
    foreach(var h in aware.hazards) {float energy=alternating.At(h.distance/motion.speed).energy;if(energy>.7) highHazards++;else if(energy<.25) lowHazards++;}
    for(double t=config.initialSafeSeconds;t<config.trackDurationSeconds-config.finalSafeSeconds;t+=.1) {float energy=alternating.At(t).energy;if(energy>.7) highSeconds+=.1;else if(energy<.25) lowSeconds+=.1;}
    Check(watch.Elapsed.TotalSeconds<180,"Music-aware seed batch exceeded time budget");
   }
   Check(changed>=10 && hashes.Count==12,"Musical/seed variation insufficient");
   Check(highHazards/highSeconds>lowHazards/lowSeconds,"Actual placement did not reflect intensity on aggregate");
   config.analysisProfile=asset;
   void Fallback(string label,Action mutate) {
    config.musicMode=ProceduralMusicMode.MusicAware;config.analysisProfile=asset;config.enableMusicAwareGeneration=true;config.expectedAudioSourceIdentifier="";config.bpm=134;config.beatOffsetSeconds=0;config.analysisSettings=null;config.analysisFailureReason="";
    mutate();var r=ProceduralPlanner.Generate(config,motion,900);
    Check(!r.musicPlanning.usedAnalysis && !string.IsNullOrEmpty(r.musicPlanning.fallbackReason),"No explicit fallback for "+label);
    config.musicMode=ProceduralMusicMode.BPMOnly;var plain=ProceduralPlanner.Generate(config,motion,900);
    Check(Layout(r)==Layout(plain),"Fallback changed BPM-only layout: "+label);fallbacks++;
   }
   Fallback("missing profile",()=>config.analysisProfile=null);
   Fallback("disabled",()=>config.enableMusicAwareGeneration=false);
   Fallback("wrong source",()=>config.expectedAudioSourceIdentifier="different-file");
   Fallback("wrong BPM",()=>config.bpm=90);
   Fallback("wrong offset",()=>config.beatOffsetSeconds=.2f);
   Fallback("last PCM failure",()=>config.analysisFailureReason="Synthetic failed read");
   var corrupt=Asset(JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(alternating)));objects.Add(corrupt);corrupt.profile.frames[0].energy=float.NaN;
   Fallback("non-finite profile",()=>config.analysisProfile=corrupt);
   var silent=Asset(MusicAnalysisService.Analyze(new MusicAnalysisValidation.Signal(48,(t,c)=>0),new MusicAnalysisParameters(),"silent","silent",134,0).profile);objects.Add(silent);
   Fallback("silence",()=>config.analysisProfile=silent);
   var changedSettings=ScriptableObject.CreateInstance<MusicAnalysisSettings>();objects.Add(changedSettings);
   Fallback("settings changed",()=>config.analysisSettings=changedSettings);
   var incomplete=Asset(new MusicAnalysisProfile());objects.Add(incomplete);Fallback("incomplete",()=>config.analysisProfile=incomplete);
   // Stored recipe uses its own snapshot after the live asset is edited.
   config.musicMode=ProceduralMusicMode.MusicAware;config.analysisSettings=null;config.analysisProfile=asset;config.analysisFailureReason="";
   var immutable=ProceduralPlanner.Generate(config,motion,901);string snapshot=immutable.musicPlanning.analysisSnapshotJson;
   asset.profile.frames[0].energy=.42f;Check(snapshot==immutable.musicPlanning.analysisSnapshotJson && MusicGameplayMapper.ValidateStored(immutable.musicPlanning,out _),"Live profile mutation changed saved recipe");
   var old=AssetDatabase.LoadAssetAtPath<ProceduralRecipeAsset>("Assets/_Beatsprint/Procedural/Recipe_7FFA1FF02C8576F2F1AB9586.asset");
   Check(old && old.recipe.version==7 && ProceduralValidator.Validate(old.recipe,old.recipe.motion,true).success,"Version 7 compatibility failed");
   report.AppendLine($"PASS {cases} BPMOnly/MusicAware seed cases (12 seeds); {repaired} aware layouts repaired; 0 failed; {changed}/12 changed content, {hashes.Count} unique aware recipes; deterministic despite different profile object IDs; both safety certificates, hurdle clearance and immutable profile snapshot passed.");
   report.AppendLine($"Synthetic alternating sections: actual high-energy hazards/s={highHazards/highSeconds:F4}, low-energy={lowHazards/lowSeconds:F4}; planned high density >1.5x low in every seed. Conservative safety repairs retained. {fallbacks} fallback scenarios match BPM-only layout and disclose reason; version 7 saved recipe validates. Elapsed={watch.Elapsed.TotalSeconds:F3}s.");
   File.WriteAllText("TestResults/MusicAwareGeneration.txt",report.ToString());UnityEngine.Debug.Log(report.ToString());
  } catch(Exception e) {File.WriteAllText("TestResults/MusicAwareGeneration.txt",report+"\nFAIL "+e);throw;}
  finally {foreach(var o in objects) UnityEngine.Object.DestroyImmediate(o);}
 }
 public static void PrepareReal() {
  MusicAnalysisValidation.AnalyzeReal();RunComparisons();var c=ProceduralLevelBaker.Config();
  c.musicMode=ProceduralMusicMode.MusicAware;c.enableMusicAwareGeneration=true;EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);ProceduralLevelBaker.Generate();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  Check(UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>().recipeAsset.recipe.musicPlanning.usedAnalysis,"Real prototype unexpectedly fell back to BPMOnly");
 }
 public static void BakeAndPlay() {PrepareReal();AutomatedAudioSilence.EnableForBatch();RefinementValidation.IntegrationBatch();}
 public static void BpmOnlyPlay() {
  var c=ProceduralLevelBaker.Config();c.musicMode=ProceduralMusicMode.BPMOnly;EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);ProceduralLevelBaker.Generate();AutomatedAudioSilence.EnableForBatch();RefinementValidation.IntegrationBatch();
 }
 public static void FixedPlay() {AutomatedAudioSilence.EnableForBatch();TrackTurnPlayValidation.BeginBatch();}
}
}
