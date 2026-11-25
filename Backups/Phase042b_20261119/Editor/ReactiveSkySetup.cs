using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Beatsprint.Editor {
public static class ReactiveSkySetup {
 [MenuItem("Tools/Beatsprint/Phase 03.3/Apply Reactive Sky")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath);
  if(loaded.isLoaded && loaded.isDirty) throw new InvalidOperationException("Save Prototype_01 before configuring.");
  string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreReactiveSky.unity";
  if(!File.Exists(backup) && !AssetDatabase.CopyAsset(VisualSystemSetup.ScenePath,backup)) throw new IOException("Backup failed.");
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  if(VisualSystemSetup.Components<ReactiveSkyController>(scene).Length>0) {Debug.Log("Reactive sky already configured; settings preserved.");return;}
  string before=VisualSystemValidation.GameplayFingerprint(scene);
  var theme=VisualSystemSetup.Components<VisualThemeController>(scene).Single();
  var clock=VisualSystemSetup.Components<BeatClock>(scene).Single();
  var route=VisualSystemSetup.Components<RunnerMotor>(scene).Single().Route;route.Rebuild();
  var root=new GameObject("Reactive Sky - Multi Visualizer");root.transform.SetParent(theme.transform,false);
  var signal=root.AddComponent<SkyAudioSignal>();signal.clock=clock;signal.musicSource=clock.GetComponent<AudioSource>();
  var sky=root.AddComponent<ReactiveSkyController>();sky.clock=clock;sky.signal=signal;sky.theme=theme;
  sky.floatingAccents=theme.GetComponentsInChildren<BeatReactiveVisual>(true).Where(v=>v.transform!=theme.transform).Select(v=>v.transform).ToArray();
  string matPath=VisualSystemSetup.Root+"/Materials/Reactive Sky Shared.mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
  if(!mat) {var shader=Shader.Find("Beatsprint/ReactiveSky");if(!shader) throw new InvalidOperationException("Reactive sky shader missing.");mat=new Material(shader);AssetDatabase.CreateAsset(mat,matPath);}
  var panels=new List<SkyVisualizerPanel>();
  for(int i=0;i<12;i++) {
   var frame=route.Evaluate((i+.5f)*route.Length/12);
   int layer=i%3,side=i%2==0?-1:1;
   Vector3 position=frame.At(side*(23+layer*11),3-layer*4);
   // Keep the entire panel footprint away from every part of a folded route.
   bool clear=true;
   for(float d=0;d<route.Length;d+=2) {var delta=route.Evaluate(d).Center-position;delta.y=0;if(delta.sqrMagnitude<18*18) {clear=false;break;}}
   if(!clear) continue;
   var station=new GameObject("Sky station "+i+" layer "+layer);station.transform.SetParent(root.transform,false);
   station.transform.SetPositionAndRotation(position,frame.Rotation*Quaternion.Euler(0,side*18,0));
   int stationIndex=panels.Count/6;
   for(int mode=0;mode<6;mode++) {
    var go=new GameObject(((SkyVisualizerMode)mode).ToString());go.transform.SetParent(station.transform,false);
    var panel=go.AddComponent<SkyVisualizerPanel>();panel.mode=(SkyVisualizerMode)mode;panel.station=stationIndex;
    var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
    panels.Add(panel);
   }
  }
  sky.panels=panels.ToArray();
  if(before!=VisualSystemValidation.GameplayFingerprint(scene)) throw new InvalidOperationException("Gameplay fingerprint changed.");
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("PASS Reactive Sky: "+panels.Count+" pooled panels; gameplay fingerprint unchanged.");
 }
 public static void Batch() {Apply();Apply();VisualPlayValidation.BeginBatch();}
 public static void NormalizeStationsAndTest() {
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  var sky=VisualSystemSetup.Components<ReactiveSkyController>(scene).Single();
  for(int i=0;i<sky.panels.Length;i++) {sky.panels[i].station=i/6;EditorUtility.SetDirty(sky.panels[i]);}
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  ReactiveSkyValidation.Batch();
 }
 public static void FrameBackgroundAndTest() {
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  var sky=VisualSystemSetup.Components<ReactiveSkyController>(scene).Single();
  var route=VisualSystemSetup.Components<RunnerMotor>(scene).Single().Route;route.Rebuild();
  foreach(Transform station in sky.transform) {
   var words=station.name.Split(' ');
   if(words.Length!=5 || !int.TryParse(words[2],out int index) || !int.TryParse(words[4],out int layer)) continue;
   var frame=route.Evaluate((index+.5f)*route.Length/12);
   station.position=frame.At((index%2==0?-1:1)*(23+layer*11),3-layer*4);
  }
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  VisualPlayValidation.BeginBatch();
 }
}
}
