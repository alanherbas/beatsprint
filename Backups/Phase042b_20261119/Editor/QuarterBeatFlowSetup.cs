using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class QuarterBeatFlowSetup {
 [MenuItem("Tools/Beatsprint/Quarter Beat Flow/Apply")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath);
  if(loaded.isLoaded && loaded.isDirty) throw new InvalidOperationException("Save Prototype_01 first.");
  const string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreQuarterBeatFlow.unity";
  if(!File.Exists(backup) && !AssetDatabase.CopyAsset(VisualSystemSetup.ScenePath,backup)) throw new IOException("Backup failed.");
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  var motor=VisualSystemSetup.Components<RunnerMotor>(scene).Single();
  var settings=new SerializedObject(motor);
  settings.FindProperty("strictBeatJumps").boolValue=true;
  settings.FindProperty("rhythmSubdivision").intValue=4;
  settings.ApplyModifiedPropertiesWithoutUndo();
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("PASS: quarter-beat launch/landing grid applied; one-beat flight retained. Scene backed up.");
 }
 public static void Batch() {Apply();RhythmJumpPlayValidation.Batch();}
}
}
