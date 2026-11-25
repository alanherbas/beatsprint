using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Beatsprint.Editor {
public static class StrictBeatOverdriveSetup {
 [MenuItem("Tools/Beatsprint/Strict Beat + Overdrive/Apply")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath);
  if(loaded.isLoaded && loaded.isDirty) throw new InvalidOperationException("Save Prototype_01 first.");
  string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreStrictOverdrive.unity";
  if(!File.Exists(backup) && !AssetDatabase.CopyAsset(VisualSystemSetup.ScenePath,backup)) throw new IOException("Backup failed.");
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  var theme=VisualSystemSetup.Components<VisualThemeController>(scene).Single();
  if(theme.transform.Find("Strict Beat Overdrive Applied")) {Debug.Log("Overdrive already applied; settings preserved.");return;}
  var motor=VisualSystemSetup.Components<RunnerMotor>(scene).Single();
  var settings=new SerializedObject(motor);settings.FindProperty("strictBeatJumps").boolValue=true;settings.ApplyModifiedPropertiesWithoutUndo();
  var sky=VisualSystemSetup.Components<ReactiveSkyController>(scene).Single();
  sky.supportingVisualizerOpacity=.42f;sky.beatPulseIntensity=1.8f;sky.beatPulseDuration=.75f;
  sky.audioReactivityStrength=1.65f;sky.waveScrollSpeed=1.25f;sky.visibleStations=12;
  sky.decorationDriftAmplitude=1.35f;sky.decorationDriftSpeed=1.05f;sky.visualizerChangeInterval=16;
  var backdrop=sky.GetComponent<ReactiveSkyBackdrop>();
  backdrop.visualizerOverdrive=1;backdrop.backdropIntensity=.95f;backdrop.layerMovementSpeed=.32f;
  backdrop.largeWaveAmplitude=.24f;backdrop.audioInfluence=.75f;
  var punch=theme.GetComponent<VisualPunchSettings>();
  punch.beatPulseIntensity=1.8f;punch.beatScaleMultiplier=2;punch.beatEmissionMultiplier=2.5f;
  foreach(var set in theme.GetComponentsInChildren<VisualDecorationSet>(true)) {
   var so=new SerializedObject(set);so.FindProperty("visibleCount").intValue=24;so.ApplyModifiedPropertiesWithoutUndo();set.Apply();
  }
  var mat=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Aero Sky.mat");
  mat.SetFloat("_BackdropStrength",.95f);mat.SetFloat("_WaveAmplitude",.24f);mat.SetFloat("_Overdrive",1);EditorUtility.SetDirty(mat);
  new GameObject("Strict Beat Overdrive Applied").transform.SetParent(theme.transform,false);
  EditorUtility.SetDirty(sky);EditorUtility.SetDirty(backdrop);EditorUtility.SetDirty(punch);
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("PASS Strict Beat + Overdrive applied; scene backed up.");
 }
 public static void Batch() {Apply();Apply();VisualPlayValidation.BeginBatch();}
}
}
