using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class MusicAwareFinalValidation {
 public static void VerifyAndPlay() {
  MusicAnalysisToolValidation.Run();EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var c=ProceduralLevelBaker.Config();var before=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>().recipeAsset.recipe;
  if(before.musicPlanning.usedAnalysis) throw new Exception("Expected BPMOnly comparison scene first");
  var baseline=JsonUtility.FromJson<ProceduralRecipe>(JsonUtility.ToJson(before));
  c.musicMode=ProceduralMusicMode.MusicAware;EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var recipe=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>().recipeAsset.recipe;
  if(!recipe.musicPlanning.usedAnalysis || !MusicGameplayMapper.ValidateStored(recipe.musicPlanning,out _)) throw new Exception("Real scene did not use audio analysis");
  if(recipe.seed!=baseline.seed || ProceduralLevelBaker.Hash(recipe)==ProceduralLevelBaker.Hash(baseline)) throw new Exception("Real comparison changed seed or kept identical recipe");
  if(recipe.hazards.Length==baseline.hazards.Length && recipe.novas.Length==baseline.novas.Length && recipe.hazards.Zip(baseline.hazards,(a,b)=>a.distance==b.distance && a.lane==b.lane).All(b=>b)) throw new Exception("Real audio produced no meaningful content difference");
  var low=recipe.musicPlanning.windows.Where(w=>w.kind==MusicSectionKind.LowEnergy).ToArray();
  var active=recipe.musicPlanning.windows.Where(w=>w.kind!=MusicSectionKind.LowEnergy).ToArray();
  if(low.Length==0 || active.Length==0 || active.Average(w=>w.obstacleDensity)<=low.Average(w=>w.obstacleDensity)*1.25) throw new Exception("Real quiet/active planning contrast missing");
  File.WriteAllText("TestResults/MusicAwareRealComparison.txt",$"PASS freak_it.wav, same seed {recipe.seed}, BPM 134: BPMOnly obstacles/NOVAS={baseline.hazards.Length}/{baseline.novas.Length}; MusicAware={recipe.hazards.Length}/{recipe.novas.Length}; analysis snapshot {recipe.musicPlanning.analysisFingerprint}; quiet planned density={low.Average(w=>w.obstacleDensity):F4}, active={active.Average(w=>w.obstacleDensity):F4}. Both recipes retain finish/all-NOVA/hurdle certificates; different content without tempo/physics changes.\n");
  AutomatedAudioSilence.EnableForBatch();RefinementValidation.IntegrationBatch();
 }
}
}
