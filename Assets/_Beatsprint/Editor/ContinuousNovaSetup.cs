using System;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ContinuousNovaSetup {
 [MenuItem("Tools/Beatsprint/Phase 04.1b/Apply Continuous NOVAS")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play and save the scene first.");
  for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)
   if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save scene changes before applying continuous NOVAS.");
  var c=ProceduralLevelBaker.Config();Undo.RecordObject(c,"Continuous NOVA configuration");
  c.maximumNovaGapSeconds=1.5f;c.novaRestSeconds=.2f;c.novaVariation=.95f;
  c.novaPatternWeights=NovaPatterns.DefaultWeights();EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
  ProceduralLevelBaker.Generate();
 }
}
}
