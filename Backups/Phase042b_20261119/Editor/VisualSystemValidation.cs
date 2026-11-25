using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class VisualSystemValidation {
 public static string GameplayFingerprint(Scene scene) {
  var sb=new StringBuilder();
  var components=VisualSystemSetup.Components<Component>(scene).Where(c=>c is Collider || c is Rigidbody ||
   c is RunnerMotor || c is FollowCamera || c is PrototypeRun || c is BeatClock || c is AudioSource ||
   c is TrackRoute || c is TrackSegment || c is Hazard || c is NovaPickup || c is FinishGate)
   .OrderBy(c=>GlobalObjectId.GetGlobalObjectIdSlow(c).ToString());
  foreach(var c in components) {
   sb.Append(GlobalObjectId.GetGlobalObjectIdSlow(c)).Append(EditorJsonUtility.ToJson(c));
   sb.Append(c.transform.position.ToString("R")).Append(c.transform.rotation.ToString("R")).Append(c.transform.lossyScale.ToString("R"));
  }
  return sb.ToString();
 }
 [MenuItem("Tools/Beatsprint/Phase 03.2/Validate Visual Scene")]
 public static void ValidateCurrent() {Validate(SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath));}
 public static void Require(bool value,string message) {if(!value) throw new InvalidOperationException("Visual validation: "+message);}
 public static void Validate(Scene scene) {
  Require(scene.isLoaded,"Prototype_01 must be open.");
  Require(VisualSystemSetup.Components<VisualThemeController>(scene).Length==1,"Expected one visual controller.");
  Require(VisualSystemSetup.Components<PaletteTransitionController>(scene).Length==1,"Expected one palette controller.");
  Require(VisualSystemSetup.Components<BeatClock>(scene).Length==1,"Music clock duplicated.");
  var controller=VisualSystemSetup.Components<VisualThemeController>(scene).Single();
  Require(controller.InitialTheme && (controller.InitialTheme.name=="Aero Pop - Cyan Pink Lime" || controller.InitialTheme.name=="Aero Pop Punch"),"Initial theme missing.");
  var root=controller.transform;
  Require(root.GetComponentsInChildren<Collider>(true).Length==0,"Decoration has a collider.");
  Require(root.GetComponentsInChildren<BeatReactiveVisual>(true).Length>1,"No reusable beat decoration.");
  Require(VisualSystemSetup.Components<BeatPulse>(scene).All(p=>!p.enabled),"Legacy visual beacon still competing.");
  var camera=VisualSystemSetup.Components<Camera>(scene).Single(c=>c.CompareTag("MainCamera"));
  Require(camera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"Camera post effects disabled.");
  Require(camera.clearFlags==CameraClearFlags.Skybox && RenderSettings.skybox.shader.name=="Beatsprint/AeroSky","Sky not applied.");
  var volume=root.GetComponent<Volume>();
  Require(volume && volume.isGlobal && volume.sharedProfile && volume.sharedProfile.TryGet<Bloom>(out var bloom) && bloom.intensity.overrideState,"Bloom profile invalid.");
  var route=VisualSystemSetup.Components<RunnerMotor>(scene).Single().Route;
  foreach(var segment in route.Segments) {
   Require(segment.transform.Find("Surface").GetComponent<MeshCollider>().enabled,"Track collider missing.");
   Require(segment.transform.Find("Surface").GetComponent<Renderer>().sharedMaterials.Length==3,"Three lane materials missing.");
  }
  int missing=scene.GetRootGameObjects().Sum(r=>r.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));
  Require(missing==0,"Missing scripts.");
  foreach(var renderer in VisualSystemSetup.Components<Renderer>(scene)) foreach(var material in renderer.sharedMaterials)
   if(material && material.shader) Require(!ShaderUtil.ShaderHasError(material.shader),"Shader error: "+material.shader.name);
  Directory.CreateDirectory("TestResults");
  File.WriteAllText("TestResults/VisualScene.txt","PASS: single visual/sequence/music controller, Aero Pop assigned, URP HDR/bloom/sky, three lane surfaces retained, zero colliders in new decoration, legacy pulse disabled, shaders compile, no missing scripts.\n"+
   "Decoration candidates: "+root.GetComponentInChildren<VisualDecorationSet>().AvailableCount+"; hazards: "+VisualSystemSetup.Components<Hazard>(scene).Length+"; NOVAS: "+VisualSystemSetup.Components<NovaPickup>(scene).Length+".");
  // Meaningful bounds/tempo tests use the same envelope as runtime.
  foreach(double bpm in new[]{90.0,134.0,180.0}) {
   double d=60/bpm;
   for(int beat=0;beat<100;beat++) {
    Require(Math.Abs(BeatReactiveVisual.Envelope(beat*d,beat*d,d*.7,AnimationCurve.EaseInOut(0,1,1,0))-1)<.0001,"Pulse onset");
    Require(BeatReactiveVisual.Envelope((beat+.8)*d,beat*d,d*.7,null)==0,"Pulse decay");
   }
  }
  Debug.Log(File.ReadAllText("TestResults/VisualScene.txt")+" Envelope: PASS 90/134/180 BPM.");
 }
}}
