using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class VisualSystemSetup {
 public const string Root="Assets/_Beatsprint/Visual";
 public const string ScenePath="Assets/_Beatsprint/Scenes/Prototype_01.unity";
 public const string Backup="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreVisuals.unity";
 public const string ObjectName="Aero Pop Visual System";
 [MenuItem("Tools/Beatsprint/Phase 03.2/Apply Aero Pop")]
 public static void Apply() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode before configuring visuals.");
  var scene=SceneManager.GetSceneByPath(ScenePath);bool opened=!scene.isLoaded;var previous=SceneManager.GetActiveScene();
  if(!opened && scene.isDirty) throw new InvalidOperationException("Save pending Prototype_01 edits before configuring visuals.");
  if(!File.Exists(Backup) && !AssetDatabase.CopyAsset(ScenePath,Backup)) throw new IOException("Scene backup failed.");
  if(opened) scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
  try {
   SceneManager.SetActiveScene(scene);
   var roots=scene.GetRootGameObjects();
   if(roots.Any(r=>r.name==ObjectName)) { VisualSystemValidation.Validate(scene);Debug.Log("Aero Pop already configured; authored values preserved.");return;}
   var clock=Components<BeatClock>(scene).Single();
   var route=Components<RunnerMotor>(scene).Single().Route;route.Rebuild();
   var camera=Components<Camera>(scene).Single(c=>c.CompareTag("MainCamera"));
   var sun=Components<Light>(scene).First(l=>l.type==LightType.Directional);
   if(!UniversalRenderPipeline.asset || !UniversalRenderPipeline.asset.supportsHDR) throw new InvalidOperationException("Active URP pipeline with HDR required.");
   var before=VisualSystemValidation.GameplayFingerprint(scene);
   foreach(string folder in new[]{"Themes","Materials","Meshes","Prefabs","Profiles"}) Directory.CreateDirectory(Root+"/"+folder);
   AssetDatabase.Refresh();
   var primary=CreateTheme("Aero Pop - Cyan Pink Lime",0);
   var citrus=CreateTheme("Citrus Pop - Lime Yellow",1);
   var blue=CreateTheme("Blue Orange",2);
   var outer=Mat("Track Satin",primary.palette.track,.68f);
   var center=Mat("Center Porcelain",primary.palette.centerLane,.72f);
   var edge=Mat("Luminous Edges",primary.palette.edge,.72f,true);
   var cyan=Mat("Aero Cyan",primary.palette.primary,.87f);
   var pink=Mat("Pop Pink",primary.palette.secondary,.8f);
   var lime=Mat("Lime Accent",primary.palette.accent,.78f);
   var glass=Mat("Bubble Glass",new Color(.08f,.85f,.95f,.26f),.96f,false,true);
   var fascia=Mat("Ribbon Fascia",primary.palette.primary*.7f,.65f);
   var cloudMat=Mat("Cloud Porcelain",new Color(.92f,.98f,1),.28f);
   var dark=Mat("Metro Ink",new Color(.015f,.065f,.25f),.55f);
   var hazard=Mat("Hazard Candy",new Color(1,.045f,.3f),.72f);
   var shell=Mat("Bunnybot Pearl",new Color(.92f,.98f,1),.85f);
   var sky=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Aero Sky.mat");
   if(!sky) {sky=new Material(Shader.Find("Beatsprint/AeroSky"));AssetDatabase.CreateAsset(sky,Root+"/Materials/Aero Sky.mat");}
   sky.SetColor("_SkyColor",primary.palette.sky);sky.SetColor("_HorizonColor",primary.palette.horizon);
   var visual=new GameObject(ObjectName);
   var envelope=visual.AddComponent<BeatReactiveVisual>();envelope.Configure(clock,null,0);
   var controller=visual.AddComponent<VisualThemeController>();
   var sequence=visual.AddComponent<PaletteTransitionController>();
   sequence.Configure(clock,controller,new[]{primary,citrus,blue});
   var profile=CreateProfile(primary);
   var volume=visual.AddComponent<Volume>();volume.isGlobal=true;volume.priority=10;volume.sharedProfile=profile;
   var data=camera.GetComponent<UniversalAdditionalCameraData>();
   if(!data) data=camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
   data.renderPostProcessing=true;data.volumeLayerMask|=1;camera.allowHDR=true;camera.clearFlags=CameraClearFlags.Skybox;
   RenderSettings.skybox=sky;RenderSettings.sun=sun;
   RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.68f,.83f,.96f);
   RenderSettings.ambientEquatorColor=new Color(.48f,.65f,.8f);RenderSettings.ambientGroundColor=new Color(.25f,.35f,.48f);
   RenderSettings.fogColor=primary.palette.horizon;RenderSettings.fogStartDistance=85;RenderSettings.fogEndDistance=178;
   sun.color=new Color(1,.97f,.91f);sun.intensity=primary.baseLightIntensity;sun.shadows=LightShadows.Soft;
   int segmentIndex=0;
   foreach(var segment in route.Segments) {
    segment.transform.Find("Surface").GetComponent<Renderer>().sharedMaterials=new[]{outer,center,outer};
    segment.transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial=edge;
    // Visual skirts only; the original surface MeshCollider remains untouched.
    var skirt=VisualGeometry.Shape("Aero ribbon fascia",visual.transform,
     VisualGeometry.Asset("Fascia_"+segmentIndex,()=>VisualGeometry.Fascia(segment)),fascia,Vector3.zero,Vector3.one);
    skirt.transform.SetPositionAndRotation(segment.transform.position,segment.transform.rotation);segmentIndex++;
   }
   foreach(var renderer in Components<Renderer>(scene)) {
    if(renderer.name=="Start apron" || renderer.name=="Finish apron") renderer.sharedMaterial=outer;
    if(renderer.GetComponent<Hazard>()) renderer.sharedMaterial=hazard;
    if(renderer.name=="Hazard crown") renderer.sharedMaterial=dark;
    // Preserve original decorations and objects, but let the new layout establish the silhouette.
    if(renderer.name=="Metro pylon" || renderer.name=="Aero bubble") renderer.enabled=false;
   }
   var player=Components<RunnerMotor>(scene).Single();
   foreach(var renderer in player.GetComponentsInChildren<Renderer>(true)) {
    if(renderer.name=="Head" || renderer.name=="Foot") renderer.sharedMaterial=shell;
    else if(renderer.name=="Body" || renderer.name=="Antenna Ear") renderer.sharedMaterial=cyan;
   }
   // Existing demo beacon is superseded visually; retain its component and references for rollback.
   foreach(var old in Components<BeatPulse>(scene)) {
    old.enabled=false;
    var renderer=old.GetComponent<Renderer>();if(renderer) renderer.enabled=false;
    var light=old.GetComponent<Light>();if(light) light.enabled=false;
   }
   var ring=VisualGeometry.Asset("Aero Ring",VisualGeometry.Torus);
   var sphere=VisualGeometry.Asset("Aero Sphere",VisualGeometry.Sphere);
   var cloud=VisualGeometry.Asset("Soft Cloud",()=>VisualGeometry.Cloud(sphere));
   var prefab=CreateSatellite(ring,sphere,cyan,pink,glass);
   var decorRoot=new GameObject("Floating accents");decorRoot.transform.SetParent(visual.transform,false);
   var decorations=new List<GameObject>();
   for(int i=0;i<24;i++) {
    float s=14+(route.Length-28)*i/23;
    int seg=route.Curve.SegmentAt(s);
    if(route.Curve.Piece(seg).Kind!=TrackPieceKind.Straight) continue;
    var frame=route.Evaluate(s);int side=i%2==0?-1:1;
    Vector3 pos=frame.At(side*(15+i%3*2),7+i%4*1.7f);
    bool clear=true;
    for(float probe=0;probe<route.Length;probe+=2) {
     Vector3 d=route.Evaluate(probe).Center-pos;d.y=0;if(d.sqrMagnitude<13*13) {clear=false;break;}
    }
    if(!clear) continue;
    var item=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
    item.name="Aero satellite "+decorations.Count;item.transform.SetParent(decorRoot.transform,false);
    item.transform.SetPositionAndRotation(pos,frame.Rotation*Quaternion.Euler(i%2==0?12:-15,0,side*20));
    item.transform.localScale=Vector3.one*(2.4f+i%3*.35f);
    item.GetComponent<BeatReactiveVisual>().Configure(clock,item.GetComponentInChildren<Renderer>(),.055f);
    if(decorations.Count%3==1) item.transform.Find("Orbit").GetComponent<Renderer>().sharedMaterial=lime;
    decorations.Add(item);
   }
   decorRoot.AddComponent<VisualDecorationSet>().Configure(decorations.ToArray(),14);
   for(int i=0;i<12;i++) {
    var frame=route.Evaluate((i+.5f)*route.Length/12);
    var puff=VisualGeometry.Shape("Soft cloud "+i,visual.transform,cloud,cloudMat,Vector3.zero,
     new Vector3(3+i%3,2+i%2,3));
    puff.transform.SetPositionAndRotation(frame.At((i%2==0?-1:1)*(35+i%3*9),18+i%4*3),frame.Rotation);
   }
   var slots=new[]{
    new ThemeMaterial{asset=outer,role=VisualColorRole.Track},new ThemeMaterial{asset=center,role=VisualColorRole.CenterLane},
    new ThemeMaterial{asset=edge,role=VisualColorRole.Edge,emissive=true},new ThemeMaterial{asset=cyan,role=VisualColorRole.Primary},
    new ThemeMaterial{asset=pink,role=VisualColorRole.Secondary},new ThemeMaterial{asset=lime,role=VisualColorRole.Accent},
    new ThemeMaterial{asset=glass,role=VisualColorRole.Primary},new ThemeMaterial{asset=fascia,role=VisualColorRole.Primary}
   };
   controller.Configure(primary,clock,envelope,slots,Components<Renderer>(scene),sky,sun,volume);
   if(before!=VisualSystemValidation.GameplayFingerprint(scene)) throw new InvalidOperationException("Gameplay fingerprint changed during visual setup.");
   EditorUtility.SetDirty(sky);EditorSceneManager.MarkSceneDirty(scene);
   AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
   VisualSystemValidation.Validate(scene);
   Debug.Log("BEATSPRINT Aero Pop applied. Gameplay fingerprint unchanged. Backup: "+Backup);
  } finally {
   if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   if(opened) EditorSceneManager.CloseScene(scene,true);
  }
 }
 public static T[] Components<T>(Scene scene) where T:Component => scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
 static VisualThemeData CreateTheme(string name,int variant) {
  string path=Root+"/Themes/"+name+".asset";var theme=AssetDatabase.LoadAssetAtPath<VisualThemeData>(path);if(theme) return theme;
  theme=ScriptableObject.CreateInstance<VisualThemeData>();theme.name=name;
  if(variant==1) {
   theme.palette.primary=new Color(.6f,.9f,.05f);theme.palette.secondary=new Color(1,.72f,.04f);theme.palette.accent=new Color(.12f,.5f,1);
   theme.palette.edge=new Color(.6f,.97f,.18f);theme.palette.emission=new Color(.4f,.75f,.06f);
  } else if(variant==2) {
   theme.palette.primary=new Color(.04f,.48f,1);theme.palette.secondary=new Color(1,.38f,.06f);theme.palette.accent=new Color(1,.23f,.56f);
   theme.palette.edge=new Color(.12f,.63f,1);theme.palette.emission=new Color(.04f,.48f,1);
  }
  AssetDatabase.CreateAsset(theme,path);return theme;
 }
 static Material Mat(string name,Color color,float smooth,bool emission=false,bool transparent=false) {
  string path=Root+"/Materials/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat) return mat;
  mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.name=name;mat.SetColor("_BaseColor",color);
  mat.SetFloat("_Smoothness",smooth);mat.SetFloat("_Metallic",.08f);
  if(emission) {mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.03f,.75f,.91f)*.35f);}
  if(transparent) {
   mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_ZWrite",0);
   mat.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);mat.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
   mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.SetOverrideTag("RenderType","Transparent");mat.renderQueue=(int)RenderQueue.Transparent;
   mat.SetShaderPassEnabled("ShadowCaster",false);
  }
  AssetDatabase.CreateAsset(mat,path);return mat;
 }
 static VolumeProfile CreateProfile(VisualThemeData theme) {
  string path=Root+"/Profiles/Aero Pop Volume.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);if(profile) return profile;
  profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);
  var bloom=profile.Add<Bloom>(true);bloom.threshold.value=1.05f;bloom.intensity.value=theme.bloomIntensity;bloom.scatter.value=.5f;bloom.clamp.value=4;
  var tone=profile.Add<Tonemapping>(true);tone.mode.value=TonemappingMode.Neutral;
  foreach(var component in profile.components) AssetDatabase.AddObjectToAsset(component,profile);
  EditorUtility.SetDirty(profile);return profile;
 }
 static GameObject CreateSatellite(Mesh ring,Mesh sphere,Material cyan,Material pink,Material glass) {
  string path=Root+"/Prefabs/Aero Satellite.prefab";var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prefab) return prefab;
  var root=new GameObject("Aero Satellite");
  try {
   VisualGeometry.Shape("Orbit",root.transform,ring,cyan,Vector3.zero,Vector3.one);
   var echo=VisualGeometry.Shape("Echo wave",root.transform,ring,pink,new Vector3(0,0,.2f),Vector3.one*.76f);
   echo.transform.localRotation=Quaternion.Euler(20,35,0);
   VisualGeometry.Shape("Glass bubble",root.transform,sphere,glass,Vector3.zero,Vector3.one*1.05f);
   var dot=VisualGeometry.Shape("Glossy dot",root.transform,sphere,pink,new Vector3(.83f,.55f,0),Vector3.one*.22f);
   root.AddComponent<BeatReactiveVisual>();
   return PrefabUtility.SaveAsPrefabAsset(root,path);
  } finally {UnityEngine.Object.DestroyImmediate(root);}
 }
 public static void ApplyBatch() {Apply();Apply();}
}}
