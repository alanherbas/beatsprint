using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class VisualPunchSetup {
 [MenuItem("Tools/Beatsprint/Phase 03.2B/Apply Punch Pass")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(VisualSystemSetup.ScenePath);
  if(loaded.isLoaded && loaded.isDirty) throw new InvalidOperationException("Save scene first.");
  string backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PrePunch.unity";
  if(!System.IO.File.Exists(backup)) AssetDatabase.CopyAsset(VisualSystemSetup.ScenePath,backup);
  var scene=EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  var controller=VisualSystemSetup.Components<VisualThemeController>(scene).Single();
  if(controller.GetComponent<VisualPunchSettings>()) return;
  string before=VisualSystemValidation.GameplayFingerprint(scene);
  var settings=controller.gameObject.AddComponent<VisualPunchSettings>();
  var clock=VisualSystemSetup.Components<BeatClock>(scene).Single();
  var route=VisualSystemSetup.Components<RunnerMotor>(scene).Single().Route;
  var themes=new VisualThemeData[3];
  for(int i=0;i<3;i++) {
   themes[i]=UnityEngine.Object.Instantiate(controller.InitialTheme);
   themes[i].name=new[]{"Aero Pop Punch","Sky Blue Yellow Orange","Aqua Magenta White"}[i];
   var p=themes[i].palette;
   p.track=new Color(.12f,.4f,.62f);p.centerLane=new Color(.55f,.9f,.95f);
   if(i==1) {p.primary=new Color(.1f,.48f,1);p.secondary=new Color(1,.45f,.04f);p.accent=new Color(1,.88f,.25f);p.track=new Color(.28f,.42f,.78f);p.centerLane=new Color(1,.86f,.45f);p.sky=new Color(.17f,.35f,.85f);p.horizon=new Color(.65f,.78f,1);p.edge=p.accent;p.emission=p.accent;}
   if(i==2) {p.primary=new Color(.03f,.9f,.75f);p.secondary=new Color(.95f,.05f,.7f);p.accent=Color.white;p.track=new Color(.13f,.52f,.49f);p.centerLane=new Color(.94f,.65f,.92f);p.sky=new Color(.08f,.62f,.7f);p.horizon=new Color(.7f,.95f,.9f);p.edge=p.secondary;p.emission=p.secondary;}
   themes[i].palette=p;themes[i].transitionSeconds=2.5f;themes[i].baseEmission=.15f;themes[i].pulseEmission=1.2f;themes[i].bloomIntensity=.38f;
   AssetDatabase.CreateAsset(themes[i],VisualSystemSetup.Root+"/Themes/"+themes[i].name+".asset");
  }
  var cs=new SerializedObject(controller);cs.FindProperty("initialTheme").objectReferenceValue=themes[0];cs.ApplyModifiedPropertiesWithoutUndo();
  settings.manualTheme=themes[1];
  var seq=controller.GetComponent<PaletteTransitionController>();seq.Configure(clock,controller,themes);
  var ss=new SerializedObject(seq);ss.FindProperty("beatsPerPalette").intValue=24;ss.ApplyModifiedPropertiesWithoutUndo();
  var root=new GameObject("Punch layered backdrop");root.transform.SetParent(controller.transform,false);
  var sphere=AssetDatabase.LoadAssetAtPath<Mesh>(VisualSystemSetup.Root+"/Meshes/Aero Sphere.asset");
  var ring=AssetDatabase.LoadAssetAtPath<Mesh>(VisualSystemSetup.Root+"/Meshes/Aero Ring.asset");
  var cyan=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Aero Cyan.mat");
  var pink=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Pop Pink.mat");
  var lime=AssetDatabase.LoadAssetAtPath<Material>(VisualSystemSetup.Root+"/Materials/Lime Accent.mat");
  var wave=VisualGeometry.Asset("Punch Wave Ribbon",Ribbon);
  var template=new GameObject("Metro Wave Panel");
  VisualGeometry.Shape("Ribbon",template.transform,wave,pink,Vector3.zero,Vector3.one);
  VisualGeometry.Shape("Disc",template.transform,sphere,cyan,new Vector3(0,0,.4f),new Vector3(3,3,.18f));
  VisualGeometry.Shape("Orbit",template.transform,ring,lime,Vector3.zero,Vector3.one*3);
  template.AddComponent<BeatReactiveVisual>();
  var prefab=PrefabUtility.SaveAsPrefabAsset(template,VisualSystemSetup.Root+"/Prefabs/Metro Wave Panel.prefab");
  UnityEngine.Object.DestroyImmediate(template);
  var items=new List<GameObject>();
  for(int i=0;i<36;i++) {
   float s=(i+.5f)*route.Length/36;int layer=i%3;int side=i%2==0?-1:1;
   var f=route.Evaluate(s);var pos=f.At(side*(18+layer*14),9+layer*7);
   bool clear=true;
   for(float d=0;d<route.Length;d+=2) {var delta=route.Evaluate(d).Center-pos;delta.y=0;if(delta.sqrMagnitude<(14+layer*5)*(14+layer*5)) {clear=false;break;}}
   if(!clear) continue;
   var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);go.transform.SetParent(root.transform,false);
   go.transform.SetPositionAndRotation(pos,f.Rotation*Quaternion.Euler(0,side*12,side*(15+layer*10)));
   go.transform.localScale=Vector3.one*(1+layer*.65f);
   go.GetComponent<BeatReactiveVisual>().Configure(clock,go.GetComponentInChildren<Renderer>(),.09f);items.Add(go);
  }
  root.AddComponent<VisualDecorationSet>().Configure(items.ToArray(),24);
  foreach(var set in controller.GetComponentsInChildren<VisualDecorationSet>()) {
   var so=new SerializedObject(set);so.FindProperty("visibleCount").intValue=24;so.ApplyModifiedPropertiesWithoutUndo();set.Apply();
  }
  // Reuse the existing shared pool; decoration emission and lane markings pulse together.
  cs=new SerializedObject(controller);
  var slots=cs.FindProperty("materials");
  for(int i=0;i<slots.arraySize;i++) {
   var slot=slots.GetArrayElementAtIndex(i);var mat=(Material)slot.FindPropertyRelative("asset").objectReferenceValue;
   int role=slot.FindPropertyRelative("role").enumValueIndex;
   bool glow=role<3 || role==5;
   slot.FindPropertyRelative("emissive").boolValue=glow;
   var color=VisualThemeController.ColorFor(themes[0].palette,(VisualColorRole)role);color.a=mat.GetColor("_BaseColor").a;mat.SetColor("_BaseColor",color);
   if(glow) mat.EnableKeyword("_EMISSION");
   EditorUtility.SetDirty(mat);
  }
  var targets=VisualSystemSetup.Components<Renderer>(scene);var array=cs.FindProperty("targets");array.arraySize=targets.Length;
  for(int i=0;i<targets.Length;i++) array.GetArrayElementAtIndex(i).objectReferenceValue=targets[i];
  cs.ApplyModifiedPropertiesWithoutUndo();
  if(before!=VisualSystemValidation.GameplayFingerprint(scene)) throw new InvalidOperationException("Gameplay fingerprint changed.");
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("PASS Punch applied; gameplay fingerprint unchanged; new backdrop candidates="+items.Count);
 }
 static Mesh Ribbon() {
  var v=new List<Vector3>();var t=new List<int>();
  for(int i=0;i<=80;i++) {float x=-7+i*14f/80;float y=Mathf.Sin(x*.65f)*2;v.Add(new Vector3(x,y-.28f,0));v.Add(new Vector3(x,y+.28f,0));if(i<80){int a=i*2;t.AddRange(new[]{a,a+1,a+2,a+1,a+3,a+2});}}
  // Separate back-face vertices prevent opposing normals from cancelling.
  int count=v.Count, indices=t.Count;
  v.AddRange(v.ToArray());
  for(int i=0;i<indices;i+=3) {t.Add(t[i]+count);t.Add(t[i+2]+count);t.Add(t[i+1]+count);}
  var m=new Mesh();m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;
 }
 public static void Batch() {Apply();VisualPlayValidation.BeginBatch();}
 public static void RepairRibbonAndTest() {
  var asset=AssetDatabase.LoadAssetAtPath<Mesh>(VisualSystemSetup.Root+"/Meshes/Punch Wave Ribbon.asset");
  if(!asset) throw new InvalidOperationException("Apply Punch Pass first.");
  var mesh=Ribbon();mesh.name=asset.name;EditorUtility.CopySerialized(mesh,asset);
  UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(asset);AssetDatabase.SaveAssets();
  VisualPlayValidation.BeginBatch();
 }
}}
