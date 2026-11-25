using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class MusicalIntensitySetup {
 public static void SaveDiagnostics(ProceduralRecipe recipe,MusicAnalysisProfile profile) {
  if(recipe.challenges==null) return;Directory.CreateDirectory("TestResults/Intensity");string hash=ProceduralLevelBaker.Hash(recipe);
  File.WriteAllText("TestResults/Intensity/Attempts_"+hash+".json",JsonUtility.ToJson(new ChallengeAttemptAudit {attempts=recipe.challenges.attempts}));
  File.WriteAllText("TestResults/Intensity/Sections_"+hash+".txt",MusicalIntensityMetrics.Report(profile,recipe));
 }
 public const string SettingsPath="Assets/_Beatsprint/MusicAnalysis/MusicAwareExpressive.asset";
 public const string PreviousConfig="Assets/_Beatsprint/Procedural/PreExpressiveConfig.asset";
 public static MusicAwareExpressiveProfile Settings() {
  var s=AssetDatabase.LoadAssetAtPath<MusicAwareExpressiveProfile>(SettingsPath);
  if(!s) {s=ScriptableObject.CreateInstance<MusicAwareExpressiveProfile>();AssetDatabase.CreateAsset(s,SettingsPath);AssetDatabase.SaveAssets();}return s;
 }
 public static MusicAnalysisProfileAsset Analyze(MusicTrackData track,ProceduralLevelConfig c) {
  if(!track || !track.Clip || !c) throw new InvalidOperationException("Select a track with AudioClip and a procedural config.");
  try {
  if(!AssetDatabase.LoadAssetAtPath<ProceduralLevelConfig>(PreviousConfig)) {AssetDatabase.SaveAssets();AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(c),PreviousConfig);}
  var baseProfile=MusicAnalysisEditor.Analyze(track,c.analysisSettings); // real PCM read; no playback
  c.expressiveSettings=c.expressiveSettings?c.expressiveSettings:Settings();
  var expressive=MusicDynamicsAnalysis.Enrich(baseProfile.profile,c.expressiveSettings.analysis);
  c.analysisProfile=MusicAnalysisEditor.SaveProfile(expressive);c.analysisFailureReason="";MusicAnalysisEditor.BindSource(c,track);EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();return c.analysisProfile;
  } catch(Exception e) {c.analysisFailureReason=e.Message;EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();throw;}
 }
 public static void BindVisuals(Scene scene,ProceduralLevelConfig config,BeatClock clock) {
  var providers=ProceduralSceneGeometry.All<MusicFeatureProvider>(scene);
  if(providers.Length>1) throw new InvalidOperationException("Duplicate musical feature providers.");
  var provider=providers.Length==1?providers[0]:clock.gameObject.AddComponent<MusicFeatureProvider>();
  provider.enabled=true;
  provider.clock=clock;provider.fallbackProfile=config.analysisProfile;provider.settings=config.expressiveSettings;
  foreach(var signal in ProceduralSceneGeometry.All<SkyAudioSignal>(scene)) signal.features=provider;
  foreach(var theme in ProceduralSceneGeometry.All<VisualThemeController>(scene)) theme.features=provider;
 }
 [MenuItem("Tools/Beatsprint/Phase 04.2b/Analyze and Generate Expressive Full Song")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save scene edits first.");
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();var c=ProceduralLevelBaker.Config();
  Analyze(clock.Track,c);c.musicMode=ProceduralMusicMode.MusicAwareExpressive;
  c.trackDurationSeconds=clock.Track.Clip.length;
  // The old setting excluded almost two seconds on each side of every turn.
  // Preserve an explicit reaction-length straight buffer; all colliders and
  // curve/hurdle certificates remain unchanged.
  c.minimumTurnSeparation=Math.Max(12.8f,c.minimumReactionTime*16+3.2f);
  EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate();
 }
 public static void Smoke() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();var c=ProceduralLevelBaker.Config();
  var old=c.analysisProfile.profile;if(!old.Validate(out string why)) throw new Exception("Legacy profile compatibility: "+why);
  Analyze(clock.Track,c);var copy=UnityEngine.Object.Instantiate(c);copy.trackDurationSeconds=42;copy.musicMode=ProceduralMusicMode.MusicAwareExpressive;
  var motion=ProceduralLevelBaker.Motion(UnityEngine.Object.FindAnyObjectByType<RunnerMotor>());
  try {var watch=System.Diagnostics.Stopwatch.StartNew();var recipe=ProceduralPlanner.Generate(copy,motion,c.seed);Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/MusicalIntensitySmoke.txt",MusicalIntensityMetrics.Report(c.analysisProfile.profile,recipe)+$"\nGeneration={watch.Elapsed.TotalSeconds:F3}s\n");Debug.Log("PASS expressive smoke");}
  finally {UnityEngine.Object.DestroyImmediate(copy);}
 }
}
}
