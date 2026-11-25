using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class FastRhythmSetup {
 [MenuItem("Tools/Beatsprint/Phase 04.1b/Apply Fast Rhythmic Run")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play and save first.");
  for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)
   if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save pending scene changes first.");
  string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_before_fast_run_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")+".unity";
  if(!AssetDatabase.CopyAsset(ProceduralLevelBaker.Source,backup)) throw new InvalidOperationException("Scene backup failed.");
  var scene=EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var motor=ProceduralSceneGeometry.All<RunnerMotor>(scene)[0];var so=new SerializedObject(motor);
  so.FindProperty("baseRunSpeed").floatValue=16;
  so.FindProperty("maximumJumpGravity").floatValue=220;
  so.FindProperty("normalJumpTiming").FindPropertyRelative("matchBeatCadence").boolValue=true;
  so.FindProperty("rhythmSubdivision").intValue=4;
  so.FindProperty("landingSubdivision").intValue=8;
  so.ApplyModifiedPropertiesWithoutUndo();EditorSceneManager.MarkSceneDirty(scene);
  if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Cannot save run configuration.");
  // Preserve time to read phrases when raising speed; do not compress the
  // existing 5.5–13 s straight sections into short, mostly empty fragments.
  var config=ProceduralLevelBaker.Config();
  config.minStraightLength=Mathf.Max(config.minStraightLength,16*5.5f);
  config.maxStraightLength=Mathf.Max(config.maxStraightLength,16*13);
  config.minimumTurnSeparation=Mathf.Max(config.minimumTurnSeparation,16*1.8f);
  EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
  ProceduralLevelBaker.Generate();
 }
 public static void ValidateAndPlay() {Apply();RefinementValidation.ReleaseCheck();}
}
}
