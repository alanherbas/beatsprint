using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
namespace Beatsprint.Editor {

public static class RhythmSetup {
 const string ScenePath = "Assets/_Beatsprint/Scenes/Prototype_01.unity";
 const string TrackPath = "Assets/_Beatsprint/Audio/Music/FreakIt.asset";
 [MenuItem("Tools/Beatsprint/Phase 02/Configure Prototype_01")]
 public static void ConfigureScene() {
  if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode first.");
  var previous = SceneManager.GetActiveScene();
  var scene = SceneManager.GetSceneByPath(ScenePath);
  bool opened = !scene.isLoaded;
  if (!opened && scene.isDirty) throw new InvalidOperationException("Save your pending Prototype_01 edits before configuring music.");
  if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
  try {
   var roots = scene.GetRootGameObjects();
   var runs = roots.SelectMany(r => r.GetComponentsInChildren<PrototypeRun>(true)).ToArray();
   var clocks = roots.SelectMany(r => r.GetComponentsInChildren<BeatClock>(true)).ToArray();
   var hud = roots.SelectMany(r => r.GetComponentsInChildren<PrototypeHud>(true)).SingleOrDefault();
   if (runs.Length != 1 || clocks.Length != 1 || !hud) throw new InvalidOperationException("Expected one existing run, beat clock and HUD; no managers will be created.");
   SceneManager.SetActiveScene(scene);
   var clock = clocks[0];
   var track = AssetDatabase.LoadAssetAtPath<MusicTrackData>(TrackPath);
   if (!track) {
    track = ScriptableObject.CreateInstance<MusicTrackData>();
    track.SetClip(AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Beatsprint/Audio/Music/freak_it.wav"));
    AssetDatabase.CreateAsset(track, TrackPath);
   }
   if (!clock.Track) clock.SetTrack(track);
   var source = clock.GetComponent<AudioSource>();
   if (!source) source = clock.gameObject.AddComponent<AudioSource>();
   source.playOnAwake = false; source.pitch = 1; source.spatialBlend = 0; source.loop = false;
   source.clip = clock.Track.Clip;
   if (!roots.SelectMany(r => r.GetComponentsInChildren<BeatPulse>(true)).Any()) {
    var camera = roots.SelectMany(r => r.GetComponentsInChildren<FollowCamera>(true)).Single();
    // Camera-local decoration remains independent of the course's longitudinal axis.
    var orb = new GameObject("Rhythm Beacon", typeof(MeshFilter), typeof(MeshRenderer));
    orb.transform.SetParent(camera.transform, false);
    orb.transform.localPosition = new Vector3(2, -.7f, 5);
    orb.transform.localScale = Vector3.one * .18f;
    orb.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
    var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Proxy_Cyan.mat");
    orb.GetComponent<MeshRenderer>().sharedMaterial = material;
    var light = orb.AddComponent<Light>(); light.type = LightType.Point; light.range = 3; light.intensity = .4f;
    orb.AddComponent<BeatPulse>().Configure(clock, light);
   }
   if (!hud.GetComponent<MusicDebugHud>()) {
    var panel = new GameObject("Music Debug Panel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
    panel.transform.SetParent(hud.transform, false);
    var rect = panel.GetComponent<RectTransform>();
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0,1);
    rect.anchoredPosition = new Vector2(20,-220); rect.sizeDelta = new Vector2(560,130);
    var image = panel.GetComponent<UnityEngine.UI.Image>(); image.color = new Color(.02f,.04f,.1f,.9f); image.raycastTarget = false;
    var labelObject = new GameObject("Music Debug Text", typeof(RectTransform), typeof(TextMeshProUGUI));
    labelObject.transform.SetParent(panel.transform,false);
    var label = labelObject.GetComponent<TextMeshProUGUI>();
    label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
    label.rectTransform.offsetMin = new Vector2(12,8); label.rectTransform.offsetMax = new Vector2(-12,-8);
    label.font = TMP_Settings.defaultFontAsset; label.fontSize = 25; label.color = Color.white; label.raycastTarget = false;
    hud.gameObject.AddComponent<MusicDebugHud>().Configure(clock,label);
    // Hide the whole panel, including its background, via the debug controller.
    var serialized = new SerializedObject(hud.GetComponent<MusicDebugHud>());
    serialized.FindProperty("panel").objectReferenceValue = panel;
    serialized.ApplyModifiedPropertiesWithoutUndo();
   }
   EditorUtility.SetDirty(clock); EditorUtility.SetDirty(source);
   EditorSceneManager.MarkSceneDirty(scene);
   if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Failed to save configured scene.");
   AssetDatabase.SaveAssets();
   Debug.Log("BEATSPRINT phase 02 configured without rebuilding the course.");
  } finally {
   if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   if (opened) EditorSceneManager.CloseScene(scene,true);
  }
 }
 [MenuItem("Tools/Beatsprint/Phase 02/Validate Beat Grid")]
 public static void ValidateGrid() {
  foreach (double bpm in new[] { 90.0,120.0,134.0 }) {
   double duration = 60 / bpm;
   for (int i=0;i<10000;i++) {
    double time = (i+.25)*duration;
    if (BeatGrid.Index(time,bpm,0)!=i || Math.Abs(BeatGrid.Phase(time,bpm,0)-.25)>1e-8)
     throw new Exception("Absolute beat grid drift at " + bpm);
   }
   if (BeatGrid.Index(60.000001,bpm,0)!=(long)bpm) throw new Exception("60-second grid check failed.");
  }
  if (BeatGrid.Index(.499,120,.5)!=-1 || BeatGrid.Index(.5,120,.5)!=0 ||
      BeatGrid.FirstAtOrAfter(.7,120,0)!=2 || BeatGrid.FirstAtOrAfter(1,120,0)!=2 ||
      BeatGrid.Index(0,120,-.5)!=1) throw new Exception("Offset/seek check failed.");
  Debug.Log("PASS: absolute grid 90/120/134 BPM, 60 seconds, 10,000 beats, signed offset and seek boundary.");
 }
}}
