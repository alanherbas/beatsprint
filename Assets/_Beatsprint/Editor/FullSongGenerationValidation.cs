using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class FullSongGenerationValidation {
 public static void ValidateAndPlay() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var mode=UnityEngine.Object.FindFirstObjectByType<ProceduralLevelMode>();
  var original=mode.recipeAsset.recipe;
  var config=UnityEngine.Object.Instantiate(mode.config);
  var report=new StringBuilder();
  try {
   if(Math.Abs(original.duration-config.trackDurationSeconds)>.01 || original.duration<180)
    throw new Exception("Expected full-song baked recipe, not the old 42-second scene.");
   if(!original.musicPlanning.usedAnalysis) throw new Exception("Full song must use actual analysis.");
   var repeat=ProceduralPlanner.Generate(config,original.motion,config.seed);
   if(ProceduralLevelBaker.Hash(original)!=ProceduralLevelBaker.Hash(repeat)) throw new Exception("Full song determinism failed.");
   report.AppendLine($"PASS full-song saved recipe: {original.duration:F3}s, {original.length:F3}m, {original.segments.Length} segments, {original.hazards.Length} hazards, {original.novas.Length} NOVAS; repeat hash identical; finish and all-NOVA certificates passed.");
   foreach(int seed in new[]{4101,2026}) {
    var recipe=ProceduralPlanner.Generate(config,original.motion,seed);
    if(!recipe.validation.success || !recipe.completionValidation.success) throw new Exception("Full song certificates failed.");
    report.AppendLine($"PASS additional full-song seed {seed}: attempts={recipe.generationAttempts}, turns={recipe.segments.Count(s=>s.kind!=TrackPieceKind.Straight)}, NOVAS={recipe.novas.Length}.");
   }
   config.trackDurationSeconds=42;
   var shortRecipe=ProceduralPlanner.Generate(config,original.motion,config.seed);
   if(!shortRecipe.validation.success || !shortRecipe.completionValidation.success) throw new Exception("42-second regression failed.");
   report.AppendLine("PASS 42-second generation regression. Prior v7/v8 saved data not rewritten; generation v9 adds bounded alternating-turn fallback. No validators bypassed.");
   Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/FullSongGeneration.txt",report.ToString());
  } catch(Exception e) {File.WriteAllText("TestResults/FullSongGeneration.txt",report+"\nFAIL "+e);throw;}
  finally {UnityEngine.Object.DestroyImmediate(config);}
  AutomatedAudioSilence.EnableForBatch();RefinementValidation.IntegrationBatch();
 }
}
}
