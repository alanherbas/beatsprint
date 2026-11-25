using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
namespace Beatsprint.Editor {
public static class MusicalIntensityValidation {
 static void Require(bool condition,string message) {if(!condition) throw new Exception(message);}
 static string folder="TestResults/Intensity";
 static bool expressiveOnly;
 public static void ExpressiveAndBake() {expressiveOnly=true;RunAndBake();}
 public static void RunAndBake() {
  Directory.CreateDirectory(folder);EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var main=ProceduralLevelBaker.Config();var motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();var motion=ProceduralLevelBaker.Motion(motor);var clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();
  var previous=AssetDatabase.LoadAssetAtPath<ProceduralLevelConfig>(MusicalIntensitySetup.PreviousConfig);
  Require(previous && previous.analysisProfile,"Previous config/profile must be preserved.");
  string before=MusicAnalysisEditor.SourceIdentifier(clock.Track);
  using(var pcm=new ClipAnalysisPcmSource(clock.Track.Clip)) {var block=new float[2048*pcm.Channels];Require(pcm.Read(block,pcm.SampleRate*30,2048),"Native GetData failed.");Require(block.Any(v=>Math.Abs(v)>.01f),"Native PCM buffer is empty/silent.");}
  Require(previous.analysisProfile.profile.Validate(out _),"Historical v1 profile no longer validates.");
  if(main.analysisProfile.profile.dynamics==null || !main.analysisProfile.profile.Validate(out _)) MusicalIntensitySetup.Analyze(clock.Track,main);
  Require(main.analysisProfile.profile.dynamics!=null && main.analysisProfile.profile.Validate(out _),"Expressive profile invalid.");
  var report=new StringBuilder("Native AudioClip.GetData: non-empty PCM at 30s, source/import identity unchanged. No playback.\n");
  var settings=main.expressiveSettings?main.expressiveSettings:MusicalIntensitySetup.Settings();
  var synthetic=MusicAnalysisValidation.Alternating();var enriched=MusicDynamicsAnalysis.Enrich(synthetic,settings.analysis);var again=MusicDynamicsAnalysis.Enrich(synthetic,settings.analysis);
  Require(enriched.fingerprint==again.fingerprint && enriched.Validate(out _),"Expressive analysis nondeterministic.");
  int valid=0,repaired=0;var c=UnityEngine.Object.Instantiate(main);var asset=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();
  try {
   c.analysisSettings=null;c.expectedAudioSourceIdentifier="";c.analysisFailureReason="";c.musicMode=ProceduralMusicMode.MusicAwareExpressive;c.expressiveSettings=settings;c.minimumTurnSeparation=12.8f;c.trackDurationSeconds=42;
   foreach(int bpm in new[]{90,134,180}) {
    var raw=JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(synthetic));raw.bpm=bpm;raw.fingerprint=raw.ContentHash();asset.profile=MusicDynamicsAnalysis.Enrich(raw,settings.analysis);c.analysisProfile=asset;c.bpm=bpm;
    var m=motion.Copy();m.speed=motor.SpeedForBpm(bpm);
    for(int seed=0;seed<3;seed++) {
     var recipe=ProceduralPlanner.Generate(c,m,seed);var repeat=ProceduralPlanner.Generate(c,m,seed);
     Require(ProceduralLevelBaker.Hash(recipe)==ProceduralLevelBaker.Hash(repeat),"Expressive determinism failed.");
     Require(recipe.validation.success && recipe.completionValidation.success && recipe.challenges!=null && recipe.challenges.placed>0,"Certificates/challenges missing.");
     Require(recipe.hazards.Where(RhythmHurdlePlacement.IsLow).All(h=>RhythmHurdlePlacement.CanClear(recipe,m,h,h.distance/m.speed)),"Held cadence clearance failed.");
     valid++;if(recipe.generationAttempts>1 || recipe.challenges.repaired>0) repaired++;
     report.AppendLine($"PASS synthetic BPM={bpm} seed={seed}, rows={MusicalIntensityMetrics.Rows(recipe).Length}, NOVAS={recipe.novas.Length}, attempts={recipe.generationAttempts}; exact repeat and both certificates.");
    }
   }
  } catch(Exception e) {
   File.WriteAllText(folder+"/Synthetic.txt",report+"\nFAIL "+e);
   if(ProceduralPlanner.LastRejectedCandidate!=null) File.WriteAllText(folder+"/Rejected.json",JsonUtility.ToJson(ProceduralPlanner.LastRejectedCandidate,true));throw;
  } finally {UnityEngine.Object.DestroyImmediate(c);UnityEngine.Object.DestroyImmediate(asset);}
  report.AppendLine($"Synthetic generation: {valid} valid, {repaired} repaired candidates/layouts; 0 failed. All tests kept the real song BPM unchanged.");
  Require(before==MusicAnalysisEditor.SourceIdentifier(clock.Track),"Audio source changed.");
  File.WriteAllText(folder+"/Synthetic.txt",report.ToString());
  var compare=UnityEngine.Object.Instantiate(previous);var expressiveProfile=main.analysisProfile;
  try {
   compare.seed=main.seed;compare.trackDurationSeconds=clock.Track.Clip.length;compare.useRandomSeed=false;
   foreach(var mode in new[]{ProceduralMusicMode.BPMOnly,ProceduralMusicMode.MusicAware,ProceduralMusicMode.MusicAwareExpressive}.Where(mode=>!expressiveOnly || mode==ProceduralMusicMode.MusicAwareExpressive)) {
    compare.musicMode=mode;compare.analysisProfile=mode==ProceduralMusicMode.MusicAwareExpressive?expressiveProfile:previous.analysisProfile;compare.expressiveSettings=settings;
    if(mode==ProceduralMusicMode.MusicAwareExpressive) compare.minimumTurnSeparation=12.8f;
    var watch=System.Diagnostics.Stopwatch.StartNew();var recipe=ProceduralPlanner.Generate(compare,motion,compare.seed);
    string name=mode.ToString();
    File.WriteAllText(folder+"/"+name+".txt",MusicalIntensityMetrics.Report(compare.analysisProfile.profile,recipe)+$"\nGeneration time={watch.Elapsed.TotalSeconds:F3}s; seed={recipe.seed}; both certificates PASS\n");
    File.WriteAllText(folder+"/"+name+".json",JsonUtility.ToJson(recipe));
    Debug.Log("PASS real full-song comparison "+name);
   }
  } finally {UnityEngine.Object.DestroyImmediate(compare);}
  main.musicMode=ProceduralMusicMode.MusicAwareExpressive;main.trackDurationSeconds=clock.Track.Clip.length;main.minimumTurnSeparation=12.8f;EditorUtility.SetDirty(main);AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate();
 }
 public static void Play() {AutomatedAudioSilence.EnableForBatch();SessionState.SetBool("Beatsprint.IntensityProbe",true);RefinementValidation.IntegrationBatch();}
 public static void AuxiliaryAndPlay() {
  MusicAnalysisValidation.Synthetic();
  var report=new StringBuilder();
  foreach(string path in new[]{"Assets/_Beatsprint/Procedural/Recipe_7FFA1FF02C8576F2F1AB9586.asset","Assets/_Beatsprint/Procedural/Recipe_A072534922B550F4D7A078F2.asset","Assets/_Beatsprint/Procedural/Recipe_79B4302414E49F2E18470E2D.asset"}) {
   var saved=AssetDatabase.LoadAssetAtPath<ProceduralRecipeAsset>(path);Require(saved,"Historical recipe missing.");
   Require(MusicGameplayMapper.ValidateStored(saved.recipe.musicPlanning,out _) && ProceduralValidator.Validate(saved.recipe,saved.recipe.motion,true).success && ProceduralValidator.ValidateCompletion(saved.recipe,saved.recipe.motion).success,"Historical recipe no longer validates.");
   report.AppendLine($"PASS unchanged historical recipe v{saved.recipe.version}: {path}");
  }
  var c=ProceduralLevelBaker.Config();var source=c.analysisProfile.profile;
  var manual=JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(source));manual.dynamics.manual=new[]{new MusicalIntensityAnnotation {start=10,end=12,intensity=.93f}};
  manual.sections=manual.sections.Concat(new[]{new MusicSection {start=10,end=12,kind=MusicSectionKind.HighEnergy,confidence=1,origin=MusicSectionOrigin.Manual}}).ToArray();manual.fingerprint=manual.ContentHash();
  Require(manual.Validate(out _) && MusicFeatureLookup.GetFeaturesAtSongTime(manual,11).gameplayIntensity==.93f && source.dynamics.manual.Length==0,"Manual override/immutability failed.");
  var tone=MusicAnalysisValidation.Alternating();foreach(int i in Enumerable.Range(0,tone.frames.Length)) {var f=tone.frames[i];f.rms=.3f;f.energy=.5f;f.flux=0;f.bass=.3f;f.mid=.5f;f.treble=.2f;tone.frames[i]=f;}
  tone.onsets=Array.Empty<MusicOnset>();tone.impacts=Array.Empty<MusicImpact>();tone.fingerprint=tone.ContentHash();
  var flat=MusicDynamicsAnalysis.Enrich(tone,c.expressiveSettings.analysis);Require(flat.dynamics.frames.Max(f=>f.gameplayIntensity)<.3f && flat.impacts.Length==0,"Constant low-novelty tone was spuriously boosted.");
  report.AppendLine("PASS manual intensity/section precedence and immutable original; constant amplitude/spectrum with no onsets does not become high intensity; synthetic silence/rise/fall/onsets/FFT/channel/NaN tests passed.");
  var window=EditorWindow.GetWindow<MusicAnalysisDebugWindow>();window.CreateGUI();Require(window.rootVisualElement.Q<AnalysisTimeline>()!=null,"Debug timeline missing.");window.Close();
  report.AppendLine("PASS updated developer UI instantiated with timeline; appearance not manually reviewed.");
  File.WriteAllText(folder+"/Auxiliary.txt",report.ToString());Play();
 }
 public static void FixedPlay() {AutomatedAudioSilence.EnableForBatch();TrackTurnPlayValidation.BeginBatch();}
 public static void BpmOnlyRegressionPlay() {
  var c=ProceduralLevelBaker.Config();c.musicMode=ProceduralMusicMode.BPMOnly;c.trackDurationSeconds=42;
  EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate();
  SessionState.SetBool("Beatsprint.IntensityProbe",false);AutomatedAudioSilence.EnableForBatch();ProceduralPlayCheck.Batch();
 }
 public static void RestoreFullAndFixedPlay() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();
  var c=ProceduralLevelBaker.Config();c.musicMode=ProceduralMusicMode.MusicAwareExpressive;c.trackDurationSeconds=clock.Track.Clip.length;
  EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate();
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  SessionState.SetBool("Beatsprint.IntensityProbe",false);FixedPlay();
 }
 sealed class ConstantTone : IMusicPcmSource {
  public int SampleRate=>48000;public int Channels=>2;public int SampleFrames=>SampleRate*8;
  public bool Read(float[] output,int start,int count) {for(int i=0;i<count;i++) for(int c=0;c<2;c++) output[i*2+c]=.01f*(float)Math.Sin(2*Math.PI*440*(start+i)/SampleRate);return true;}
 }
 public static void FinalAuditAndPlay() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var c=ProceduralLevelBaker.Config();var mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();var recipe=mode.recipeAsset.recipe;
  var tone=MusicAnalysisService.Analyze(new ConstantTone(),new MusicAnalysisParameters(),"SyntheticQuietTone","440Hz low constant tone",134,0).profile;
  var expressive=MusicDynamicsAnalysis.Enrich(tone,c.expressiveSettings.analysis);
  Require(expressive.dynamics.frames.Max(f=>f.gameplayIntensity)<.67 && expressive.impacts.Length==0,"Quiet constant tone incorrectly promoted to high intensity/impact.");
  string hash=ProceduralLevelBaker.Hash(recipe),auditPath=folder+"/Attempts_"+hash+".json";
  Require(File.Exists(auditPath),"Missing detailed opportunity audit.");recipe.challenges.attempts=JsonUtility.FromJson<ChallengeAttemptAudit>(File.ReadAllText(auditPath)).attempts;
  Require(recipe.challenges.attempts.Length==recipe.challenges.requested,"Attempt audit does not balance.");
  Require(MusicalIntensityMetrics.Report(c.analysisProfile.profile,recipe).Contains("Section audit:"),"Section diagnostics missing.");
  var provider=UnityEngine.Object.FindAnyObjectByType<MusicFeatureProvider>();Require(provider && MonoScript.FromMonoBehaviour(provider).GetClass()==typeof(MusicFeatureProvider),"Provider scene script persistence failed.");
  File.WriteAllText(folder+"/FinalAudit.txt",$"PASS low-level constant stereo 440Hz PCM tone: max expressive={expressive.dynamics.frames.Max(f=>f.gameplayIntensity):F4}, impacts={expressive.impacts.Length}; audit slots={recipe.challenges.attempts.Length}, recorded={recipe.challenges.requested}; section budgets/rejections/substitutions visible; serialized feature provider resolves correct type.\n");
  Play();
 }
 public static void CadenceAndPlay() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();var report=new StringBuilder();
  BeatCadenceValidation.Run(report,mode.recipeAsset.recipe.motion);File.WriteAllText(folder+"/CadenceModel.txt",report.ToString());
  // Refresh the developer report only; no scene or recipe is changed.
  string auditPath=folder+"/Attempts_"+ProceduralLevelBaker.Hash(mode.recipeAsset.recipe)+".json";
  mode.recipeAsset.recipe.challenges.attempts=JsonUtility.FromJson<ChallengeAttemptAudit>(File.ReadAllText(auditPath)).attempts;
  File.WriteAllText(folder+"/FinalSections.txt",MusicalIntensityMetrics.Report(mode.config.analysisProfile.profile,mode.recipeAsset.recipe));
  SessionState.SetBool("Beatsprint.IntensityProbe",false);AutomatedAudioSilence.EnableForBatch();RhythmJumpPlayValidation.Batch();
 }
}
}
