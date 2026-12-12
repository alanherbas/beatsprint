using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
public static class Phase091Demo {
 public static ParkourGraphRecipe Sequence(ParkourWorldConfig c,ParkourModuleKind[] kinds){
  var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);var r=Phase091Checks.Empty(c,settings);
  r.seed=c.seed;r.configSnapshot="phase091-authored-demonstration:"+JsonUtility.ToJson(c.vertical)+":"+c.difficulty;r.bpm=(float)c.track.Bpm;r.beatOffset=(float)c.track.BeatOffsetSeconds;r.targetDuration=c.targetDurationSeconds;r.enableChase=c.enableChase;r.chaseSpeed=c.baseChaseSpeed;r.initialLead=c.initialLeadDistance;r.checkpointLead=c.checkpointLeadDistance;r.sectionGrace=c.sectionGraceSeconds;
  r.phase071.alternatingChains=c.advancedSettings.enableAlternatingWallChains;r.phase071.contactGrace=c.advancedSettings.wallContactGrace;r.phase071.jumpBuffer=c.advancedSettings.wallJumpBuffer;r.phase071.wallAssistance=c.advancedSettings.wallDetectionAssistance;
  var profile=ParkourMusicPlanning.Resolve(c,out var reason);r.analysisSnapshot=profile!=null?JsonUtility.ToJson(profile):"";r.analysisFingerprint=profile?.fingerprint;r.usedAnalysis=profile!=null;r.fallbackReason=reason;
  Vector3 position=Vector3.zero;Quaternion rotation=Quaternion.identity;int previous=-1;float elapsed=0;
  foreach(var kind in kinds){var spec=c.catalog.First(d=>d.kind==kind).Snapshot();var phrase=ParkourMusicPlanning.Phrase(profile,elapsed,c);c.vertical.Apply(spec,c.difficulty,phrase.intensity);var m=ParkourModuleGeometry.Build(r,spec,position,rotation,previous);m.difficulty=spec.difficulty;m.expectedStart=elapsed;m.expectedDuration=ParkourGraphWitness.EstimateModule(r,m)+c.sectionGraceSeconds;m.intensity=phrase.intensity;m.musicalSection=r.musicalSections.Count;r.musicalSections.Add(phrase);elapsed+=m.expectedDuration;position=m.exitPosition;rotation=m.exitRotation;previous=m.exit;if(m.id>0&&m.id%3==0)m.checkpointIndex=m.id/3;}
  r.expectedDuration=elapsed;ParkourGraphWitness.Populate(r,c.maximumNovaSpacing);r.advanced.budget=ParkourTimePlanning.Evaluate(r,c);r.validation=ParkourGraphValidator.Validate(r);if(!r.validation.Success)throw new InvalidOperationException(r.validation.diagnostic);r.fingerprint=r.ContentHash();return r;
 }
 public static readonly ParkourModuleKind[] Course={ParkourModuleKind.WideStraight,ParkourModuleKind.PrecisionPlatformChain,ParkourModuleKind.SquareStaircaseRight,ParkourModuleKind.VerticalDescent,ParkourModuleKind.CombinedVerticalParkour,ParkourModuleKind.TowerAscent,ParkourModuleKind.MultilevelStructure,ParkourModuleKind.SlideTunnel,ParkourModuleKind.WallRunLeft,ParkourModuleKind.JumpPadLaunch,ParkourModuleKind.ZiplineBidirectional,ParkourModuleKind.VerticalBranch,ParkourModuleKind.WideStraight};
 [MenuItem("Tools/Beatsprint/Phase 09.1/Bake showcase (all spatial forms)")]
 public static void Bake(){var c=Phase091Setup.Install();var r=Sequence(c,Course);ParkourWorldBaker.Bake(c,Phase091Setup.DemoScene,r);}
 [MenuItem("Tools/Beatsprint/Phase 09.1/Open generator and individual modules")]
 public static void Open()=>EditorWindow.GetWindow<Phase091Window>("Vertical parkour");
}
public sealed class Phase091Window:EditorWindow {
 ParkourWorldConfig config;ParkourModuleKind kind=ParkourModuleKind.PrecisionPlatformChain;ParkourGeometryDifficulty difficulty=ParkourGeometryDifficulty.Normal;string status="";
 void OnGUI(){if(!config)config=AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(Phase091Setup.Root+"/VerticalDemoConfig.asset");config=(ParkourWorldConfig)EditorGUILayout.ObjectField("Configuration",config,typeof(ParkourWorldConfig),false);if(!config){if(GUILayout.Button("Install catalogue"))config=Phase091Setup.Install();return;}
  config.seed=EditorGUILayout.IntField("Seed",config.seed);difficulty=(ParkourGeometryDifficulty)EditorGUILayout.EnumPopup("Difficulty",difficulty);config.difficulty=new[]{.15f,.45f,.7f,.95f}[(int)difficulty];config.targetDurationSeconds=EditorGUILayout.Slider("Estimated duration (s)",config.targetDurationSeconds,30,180);config.musicMode=(ParkourMusicGeneration)EditorGUILayout.EnumPopup("Music planning",config.musicMode);config.enableChase=EditorGUILayout.Toggle("Chase",config.enableChase);kind=(ParkourModuleKind)EditorGUILayout.EnumPopup("Individual module",kind);
  if(GUILayout.Button("Generate same seed"))Run(()=>ParkourWorldBaker.Bake(config,Phase091Setup.DemoScene));
  if(GUILayout.Button("Generate new seed")){config.seed=unchecked((int)DateTime.UtcNow.Ticks);Run(()=>ParkourWorldBaker.Bake(config,Phase091Setup.DemoScene));}
  if(GUILayout.Button("Build showcase"))Run(()=>ParkourWorldBaker.Bake(config,Phase091Setup.DemoScene,Phase091Demo.Sequence(config,Phase091Demo.Course)));
  if(GUILayout.Button("Build individual module"))Run(()=>ParkourWorldBaker.Bake(config,Phase091Setup.DemoScene,Phase091Demo.Sequence(config,new[]{ParkourModuleKind.WideStraight,kind,ParkourModuleKind.WideStraight})));
  var graph=UnityEngine.Object.FindAnyObjectByType<ParkourGraphRoute>();if(graph&&graph.Ready){var r=graph.Data;EditorGUILayout.LabelField("Modules / NOVAS",r.segments.Count+" / "+r.novas.Count);EditorGUILayout.LabelField("Estimated / music",r.expectedDuration.ToString("F1")+" / "+r.advanced.budget.musicDuration.ToString("F1")+" s");EditorGUILayout.LabelField("Certificates",r.validation.diagnostic);EditorGUILayout.LabelField("Height range",r.solids.Min(s=>s.center.y).ToString("F1")+" … "+r.solids.Max(s=>s.center.y).ToString("F1")+" m");}EditorGUILayout.HelpBox(status,MessageType.Info);EditorGUILayout.HelpBox("The showcase is separate from all historical scenes. Physics and camera controls remain unchanged. Select the graph root to inspect route connections.",MessageType.None);
 }
 void Run(Action action){try{EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();action();status="Saved, both route certificates validated.";}catch(Exception e){status=e.Message;Debug.LogException(e);}}
}
}
