using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Beatsprint.Editor {
public static class FlowTuningSetup {
 [MenuItem("Tools/Beatsprint/Phase 03.4/Apply Backdrop and Flow")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath);
  if(loaded.isLoaded && loaded.isDirty) throw new InvalidOperationException("Save Prototype_01 before applying.");
  string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreFlow.unity";
  if(!File.Exists(backup) && !AssetDatabase.CopyAsset(VisualSystemSetup.ScenePath,backup)) throw new IOException("Backup failed.");
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  if(VisualSystemSetup.Components<ReactiveSkyBackdrop>(scene).Length>0) {Debug.Log("Flow already configured; custom settings preserved.");return;}
  var protectedObjects=VisualSystemSetup.Components<Component>(scene).Where(c=>c is Collider || c is BeatClock || c is AudioSource || c is FollowCamera || c is TrackRoute || c is TrackSegment || c is Hazard || c is NovaPickup || c is FinishGate).ToArray();
  string[] before=protectedObjects.Select(EditorJsonUtility.ToJson).ToArray();
  var run=VisualSystemSetup.Components<PrototypeRun>(scene).Single();
  var motor=VisualSystemSetup.Components<RunnerMotor>(scene).Single();
  var clock=VisualSystemSetup.Components<BeatClock>(scene).Single();
  var route=VisualSystemSetup.Components<RunnerMotor>(scene).Single().Route;route.Rebuild();
  var theme=VisualSystemSetup.Components<VisualThemeController>(scene).Single();
  var sky=VisualSystemSetup.Components<ReactiveSkyController>(scene).Single();
  var rs=new SerializedObject(run);rs.FindProperty("countdownSeconds").floatValue=3;rs.ApplyModifiedPropertiesWithoutUndo();
  var ms=new SerializedObject(motor);ms.FindProperty("baseRunSpeed").floatValue=10;ms.FindProperty("bpmSpeedInfluence").floatValue=.06f;
  ms.FindProperty("landingSubdivision").intValue=8;ms.FindProperty("normalJumpDuration").floatValue=.44f;
  ms.FindProperty("minimumNormalFlight").floatValue=.36f;ms.FindProperty("maximumNormalFlight").floatValue=.5f;
  ms.FindProperty("normalBpmInfluence").floatValue=.35f;ms.ApplyModifiedPropertiesWithoutUndo();
  motor.gameObject.name=motor.gameObject.name.Replace("W sprint ","");
  foreach(var text in VisualSystemSetup.Components<TMPro.TMP_Text>(scene)) {
   if(text.text.Contains("HOLD W  SPRINT")) {text.text=text.text.Replace("HOLD W  SPRINT","AUTO RUN");EditorUtility.SetDirty(text);}
  }
  var backdrop=sky.gameObject.AddComponent<ReactiveSkyBackdrop>();backdrop.theme=theme;backdrop.visuals=sky;
  var skyMaterial=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Aero Sky.mat");
  skyMaterial.SetFloat("_BackdropStrength",.72f);skyMaterial.SetFloat("_WaveAmplitude",.16f);EditorUtility.SetDirty(skyMaterial);
  var sphere=AssetDatabase.LoadAssetAtPath<Mesh>(VisualSystemSetup.Root+"/Meshes/Aero Sphere.asset");
  var glass=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Bubble Glass.mat");
  var root=new GameObject("Flow bubbles - density");root.transform.SetParent(theme.transform,false);
  var bubbles=new List<GameObject>();
  for(int i=0;i<24;i++) {
   var frame=route.Evaluate((i+.5f)*route.Length/24);
   var position=frame.At((i%2==0?-1:1)*(18+i%3*6),3+i%4*2);
   bool clear=true;
   for(float s=0;s<route.Length;s+=2) {var delta=route.Evaluate(s).Center-position;delta.y=0;if(delta.sqrMagnitude<15*15) {clear=false;break;}}
   if(!clear) continue;
   var bubble=VisualGeometry.Shape("Flow Bubble "+i,root.transform,sphere,glass,position,Vector3.one*(2+i%4));
   bubble.AddComponent<BeatReactiveVisual>().Configure(clock,bubble.GetComponent<Renderer>(),.05f);bubbles.Add(bubble);
  }
  root.AddComponent<VisualDecorationSet>().Configure(bubbles.ToArray(),16);
  sky.floatingAccents=theme.GetComponentsInChildren<BeatReactiveVisual>(true).Where(v=>v.transform!=theme.transform).Select(v=>v.transform).ToArray();EditorUtility.SetDirty(sky);
  var ts=new SerializedObject(theme);var targets=ts.FindProperty("targets");var renderers=VisualSystemSetup.Components<Renderer>(scene);
  targets.arraySize=renderers.Length;for(int i=0;i<renderers.Length;i++) targets.GetArrayElementAtIndex(i).objectReferenceValue=renderers[i];ts.ApplyModifiedPropertiesWithoutUndo();
  for(int i=0;i<before.Length;i++) if(before[i]!=EditorJsonUtility.ToJson(protectedObjects[i])) throw new InvalidOperationException("Protected component changed: "+protectedObjects[i]);
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("PASS Flow configured: countdown 3, single run speed, stable flight, skybox backdrop, "+bubbles.Count+" bubble candidates; protected components unchanged.");
 }
 public static void Batch() {Apply();Apply();VisualPlayValidation.BeginBatch();}
}
}
