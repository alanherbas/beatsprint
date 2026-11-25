using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
namespace Beatsprint.Editor {
public static class MusicAnalysisToolValidation {
 static void Check(bool value,string message) {if(!value) throw new Exception(message);}
 public static void Run() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var config=ProceduralLevelBaker.Config();
  var originalMode=config.musicMode;config.musicMode=ProceduralMusicMode.MusicAware;
  var original=config.analysisProfile;Check(original && original.profile.Validate(out _),"Stored real profile cannot reload");
  var mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();
  string recipe=ProceduralLevelBaker.Hash(mode.recipeAsset.recipe),fingerprint=original.profile.fingerprint;
  var window=ScriptableObject.CreateInstance<MusicAnalysisDebugWindow>();window.CreateGUI();
  try {
   var root=window.rootVisualElement;var graph=root.Q<AnalysisTimeline>();
   Check(graph!=null && graph.Profile.fingerprint==fingerprint && graph.Plan.usedAnalysis,"Debug timeline not using persisted real analysis");
   var list=root.Q<ListView>();Check(list!=null && list.itemsSource.Count>=original.profile.sections.Length,"Sections not inspectable in Edit Mode");
   Check(root.Query<Button>().ToList().Count>=6,"Missing analysis/generation/validation/correction actions");
   root.Query<FloatField>().ToList().First(f=>f.label=="Start (file seconds)").value=1;
   root.Query<FloatField>().ToList().First(f=>f.label=="End (file seconds)").value=2;
   root.Query<EnumField>().ToList().First(f=>f.label=="Corrected section").value=MusicSectionKind.HighEnergy;
   typeof(MusicAnalysisDebugWindow).GetMethod("SaveManual",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(window,null);
   Check(config.analysisProfile!=original && config.analysisProfile.profile.SectionAt(1.5,out _)==MusicSectionKind.HighEnergy,"Manual correction not applied");
   string correctedHash=config.analysisProfile.profile.fingerprint;
   typeof(MusicAnalysisDebugWindow).GetMethod("SaveManual",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(window,null);
   Check(config.analysisProfile.profile.fingerprint==correctedHash,"Reapplying correction duplicated data");
   Check(original.profile.fingerprint==fingerprint && ProceduralLevelBaker.Hash(mode.recipeAsset.recipe)==recipe,"Manual correction overwrote original profile or live recipe");
   File.WriteAllText("TestResults/MusicAnalysisTool.txt","PASS Edit Mode: stored real profile reloads; UI Toolkit timeline populated with energy/planned difficulty, section/event list and actions; manual correction saved to NEW profile and takes precedence; original profile and active recipe unchanged. Controls instantiated programmatically; visual window appearance not manually inspected.\n");
  } finally {config.musicMode=originalMode;config.analysisProfile=original;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();UnityEngine.Object.DestroyImmediate(window);}
  var track=UnityEngine.Object.FindAnyObjectByType<BeatClock>().Track;string source=MusicAnalysisEditor.SourceIdentifier(track),savedReport=File.ReadAllText("TestResults/MusicAnalysisReal.txt");
  var settings=UnityEngine.Object.Instantiate(config.analysisSettings);settings.parameters.maximumNativePcmMegabytes=16;
  try {
   var wav=MusicAnalysisEditor.Analyze(track,settings);
   Check(wav.profile.status==MusicAnalysisStatus.Complete && wav.profile.pcmReader=="Original PCM WAV blocks" && wav.profile.Validate(out _),"Large-clip PCM WAV fallback failed");
   Check(source==MusicAnalysisEditor.SourceIdentifier(track),"WAV fallback changed source or import settings");
   File.WriteAllText("TestResults/MusicAnalysisWavFallback.txt",File.ReadAllText("TestResults/MusicAnalysisReal.txt")+"PASS native PCM budget forces bounded original-WAV reader; source/import unchanged.\n");
  } finally {File.WriteAllText("TestResults/MusicAnalysisReal.txt",savedReport);UnityEngine.Object.DestroyImmediate(settings);}
  File.AppendAllText("TestResults/MusicAnalysisTool.txt","PASS original-WAV block reader budget fallback; no playback.\n");
 }
 public static void DiagnosticsAndBpmPlay() {Run();MusicAwareValidation.BpmOnlyPlay();}
 public static void RestoreAwareAndPlay() {
  var config=ProceduralLevelBaker.Config();config.musicMode=ProceduralMusicMode.MusicAware;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);ProceduralLevelBaker.Generate();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  if(!UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>().recipeAsset.recipe.musicPlanning.usedAnalysis) throw new Exception("Expected MusicAware final scene");
  AutomatedAudioSilence.EnableForBatch();RefinementValidation.IntegrationBatch();
 }
}
}
