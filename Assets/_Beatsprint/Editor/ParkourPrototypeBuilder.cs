using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class ParkourPrototypeBuilder {
 public const string ScenePath="Assets/_Beatsprint/Scenes/Parkour_Prototype.unity";
 public const string SettingsPath="Assets/_Beatsprint/Parkour/ParkourSettings.asset";
 static Material floor,pink,lime,pearl,ink,edge;
 static readonly List<Transform> routeNodes=new List<Transform>();
 static Scene scene;
 public static T[] All<T>() where T:UnityEngine.Object=>UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include,FindObjectsSortMode.None);
 static Material Mat(string name) {var m=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Visual/Materials/"+name+".mat");if(!m) throw new InvalidOperationException("Missing shared material: "+name);return m;}
 static GameObject Box(string name,Vector3 center,Vector3 size,Material material,bool collider=true) {
  var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=center;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;
  if(!collider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;
 }
 static void Node(Transform parent,Vector3 p) {var n=new GameObject("Route node "+routeNodes.Count).transform;n.SetParent(parent);n.position=p;routeNodes.Add(n);}
 static GameObject Road(string name,Vector3 a,Vector3 b,float width) {
  var direction=b-a;var rotation=Quaternion.LookRotation(direction,Vector3.up);var normal=rotation*Vector3.up;
  var go=Box(name,(a+b)*.5f-normal*.5f,new Vector3(width,1,direction.magnitude+.2f),floor);go.transform.rotation=rotation;return go;
 }
 static TMP_Text Text(string name,Transform parent,string value,Vector2 anchor,Vector2 size,int font) {
  var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var rect=(RectTransform)go.transform;rect.anchorMin=rect.anchorMax=anchor;rect.pivot=anchor;rect.anchoredPosition=new Vector2(anchor.x<.5f?24:-24,anchor.y<.5f?20:-18);rect.sizeDelta=size;
  var text=go.AddComponent<TextMeshProUGUI>();text.font=TMP_Settings.defaultFontAsset;text.fontSize=font;text.text=value;text.color=Color.white;text.enableWordWrapping=true;text.raycastTarget=false;
  return text;
 }
 static void Label(string value,Vector3 p) {
  var go=new GameObject(value);go.transform.position=p;var text=go.AddComponent<TextMeshPro>();text.font=TMP_Settings.defaultFontAsset;text.text=value;text.fontSize=3;text.alignment=TextAlignmentOptions.Center;text.color=Color.white;text.rectTransform.sizeDelta=new Vector2(10,2);
 }
 static void Checkpoint(ParkourSession session,ParkourRoute route,int index,Vector3 feet,float yaw) {
  var root=new GameObject("Checkpoint "+index);root.transform.position=feet+Vector3.up;var box=root.AddComponent<BoxCollider>();box.isTrigger=true;box.size=new Vector3(1.6f,2,6);
  var marker=Box("Checkpoint pad "+index,feet-Vector3.up*.02f,new Vector3(2,.04f,6),lime,false);marker.transform.SetParent(root.transform,true);
  var safe=new GameObject("Safe feet pose").transform;safe.SetParent(root.transform);safe.SetPositionAndRotation(feet,Quaternion.Euler(0,yaw,0));
  var checkpoint=root.AddComponent<ParkourCheckpoint>();checkpoint.session=session;checkpoint.index=index;checkpoint.safeSpawn=safe;checkpoint.routeDistance=route.ClosestDistanceForAuthoring(feet);
 }
 static void Mesh(Transform parent,string name,PrimitiveType type,Vector3 p,Vector3 scale,Material material) {
  var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=p;go.transform.localScale=scale;go.layer=2;go.GetComponent<Renderer>().sharedMaterial=material;UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
 }
 [MenuItem("Tools/Beatsprint/Phase 05/Create or Open Parkour Prototype")]
 public static void Build() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play before scene authoring.");
  for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save scene edits first.");
  if(File.Exists(ScenePath)) {EditorSceneManager.OpenScene(ScenePath);Debug.Log("Parkour prototype already exists; preserved. Edit it directly or create a separate version.");return;}
  Directory.CreateDirectory("Assets/_Beatsprint/Parkour");AssetDatabase.Refresh();
  var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(SettingsPath);if(!settings){settings=ScriptableObject.CreateInstance<ParkourSettings>();AssetDatabase.CreateAsset(settings,SettingsPath);}
  floor=Mat("Track Satin");pink=Mat("Pop Pink");lime=Mat("Lime Accent");pearl=Mat("Bunnybot Pearl");ink=Mat("Metro Ink");edge=Mat("Luminous Edges");
  var source=EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);var sourceClock=ProceduralSceneGeometry.All<BeatClock>(source).Single();var song=sourceClock.Track;
  var font=ProceduralSceneGeometry.All<TMP_Text>(source).FirstOrDefault()?.font;
  if(!font) font=TMP_Settings.defaultFontAsset;
  scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var routeGo=new GameObject("Parkour progress route");var route=routeGo.AddComponent<ParkourRoute>();routeNodes.Clear();Node(routeGo.transform,new Vector3(0,0,-2));Node(routeGo.transform,new Vector3(0,0,18));
  Box("Start island",new Vector3(0,-.5f,0),new Vector3(12,1,12),floor);Road("Wide free approach",new Vector3(0,0,6),new Vector3(0,0,18),10);
  var previous=new Vector3(0,0,18);
  for(int i=1;i<=8;i++) {float a=i*Mathf.PI*.5f/8;var next=new Vector3(8-8*Mathf.Cos(a),0,18+8*Mathf.Sin(a));Road("Gentle curve "+i,previous,next,10);Node(routeGo.transform,next);previous=next;}
  Road("Ascending ramp",new Vector3(8,0,26),new Vector3(20,3,26),8);Node(routeGo.transform,new Vector3(20,3,26));
  Box("Upper plateau",new Vector3(24,2.5f,26),new Vector3(8,1,8),floor);Node(routeGo.transform,new Vector3(28,3,26));
  Road("Descending ramp",new Vector3(28,3,26),new Vector3(38,1,26),8);Node(routeGo.transform,new Vector3(38,1,26));
  Box("Checkpoint approach",new Vector3(42,.5f,26),new Vector3(8,1,8),floor);Node(routeGo.transform,new Vector3(44,1,26));
  Box("Jump island A",new Vector3(51.4f,1.1f,26),new Vector3(6,1,6),lime);Node(routeGo.transform,new Vector3(51.4f,1.6f,26));
  Box("Jump island B",new Vector3(59.4f,1.5f,26),new Vector3(6,1,6),pink);Node(routeGo.transform,new Vector3(59.4f,2,26));
  Box("Slide deck",new Vector3(69.4f,1.5f,26),new Vector3(14,1,8),floor);Node(routeGo.transform,new Vector3(72,2,26));
  Box("Low clearance roof",new Vector3(67.5f,3.58f,26),new Vector3(5,1,8),pink);
  Box("Roof support north",new Vector3(67.5f,2.6f,29.8f),new Vector3(5,1.2f,.4f),pink);Box("Roof support south",new Vector3(67.5f,2.6f,22.2f),new Vector3(5,1.2f,.4f),pink);
  var ledge=Box("Marked ledge platform",new Vector3(81.4f,2.6f,26),new Vector3(10,3.2f,8),floor);ledge.AddComponent<ParkourClimbable>();Node(routeGo.transform,new Vector3(75.5f,2,26));Node(routeGo.transform,new Vector3(77.1f,4.2f,26));Node(routeGo.transform,new Vector3(86.4f,4.2f,26));
  Road("Diagonal arrival turn",new Vector3(86.4f,4.2f,26),new Vector3(86.4f,4.2f,40),8);Box("Arrival island",new Vector3(86.4f,3.7f,43),new Vector3(12,1,10),lime);Node(routeGo.transform,new Vector3(86.4f,4.2f,43));route.nodes=routeNodes.ToArray();route.Rebuild();
  var spawn=new GameObject("Start feet pose").transform;spawn.position=new Vector3(0,.05f,-2);
  var session=new GameObject("Parkour session").AddComponent<ParkourSession>();var clock=new GameObject("Music — shared BeatClock").AddComponent<BeatClock>();clock.SetTrack(song);
  var player=new GameObject("PlayerRoot");var input=player.AddComponent<ParkourInput>();var physics=new GameObject("PhysicsRoot");physics.transform.SetParent(player.transform);physics.transform.position=spawn.position;physics.layer=2;
  var capsule=physics.AddComponent<CharacterController>();capsule.height=settings.standingHeight;capsule.radius=settings.radius;capsule.center=Vector3.up*(settings.standingHeight/2);capsule.skinWidth=.035f;capsule.stepOffset=settings.stepOffset;capsule.slopeLimit=settings.slopeLimit;capsule.minMoveDistance=0;
  var motor=physics.AddComponent<ParkourMotor>();var ledges=physics.AddComponent<ParkourLedgeTraversal>();ledges.motor=motor;
  var visual=new GameObject("VisualRoot").transform;visual.SetParent(physics.transform,false);var model=new GameObject("BunnybotPlaceholder").transform;model.SetParent(visual,false);
  Mesh(model,"Body",PrimitiveType.Capsule,new Vector3(0,.82f,0),new Vector3(.65f,.5f,.55f),pearl);
  Mesh(model,"Head",PrimitiveType.Sphere,new Vector3(0,1.4f,0),new Vector3(.73f,.57f,.62f),pearl);
  Mesh(model,"Ear L",PrimitiveType.Capsule,new Vector3(-.23f,1.85f,0),new Vector3(.15f,.27f,.15f),floor);Mesh(model,"Ear R",PrimitiveType.Capsule,new Vector3(.23f,1.85f,0),new Vector3(.15f,.27f,.15f),floor);
  Mesh(model,"Face screen",PrimitiveType.Cube,new Vector3(0,1.43f,.29f),new Vector3(.42f,.2f,.04f),ink);
  Mesh(model,"Foot L",PrimitiveType.Cube,new Vector3(-.19f,.12f,.07f),new Vector3(.25f,.22f,.4f),pearl);Mesh(model,"Foot R",PrimitiveType.Cube,new Vector3(.19f,.12f,.07f),new Vector3(.25f,.22f,.4f),pearl);
  var target=new GameObject("CameraTarget").transform;target.SetParent(physics.transform,false);target.localPosition=Vector3.up*1.35f;
  var ground=new GameObject("GroundCheck").transform;ground.SetParent(physics.transform,false);ground.localPosition=Vector3.up*.08f;var checks=new GameObject("LedgeChecks").transform;checks.SetParent(physics.transform,false);checks.localPosition=Vector3.up;
  var cameraGo=new GameObject("Parkour Camera");cameraGo.tag="MainCamera";var lens=cameraGo.AddComponent<Camera>();lens.nearClipPlane=.1f;lens.farClipPlane=400;cameraGo.AddComponent<AudioListener>();var camera=cameraGo.AddComponent<ParkourOrbitCamera>();cameraGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
  var progress=session.gameObject.AddComponent<ParkourProgress>();progress.route=route;progress.motor=motor;progress.session=session;
  var chase=session.gameObject.AddComponent<ChaseZoneController>();chase.session=session;chase.settings=settings;chase.progress=progress;
  var wall=Box("Chase energy wall",new Vector3(0,3,-20),new Vector3(18,8,.08f),EnergyMaterial(settings.visualOpacity),false);chase.energyWall=wall.transform;
  motor.settings=settings;motor.input=input;motor.session=session;motor.view=camera;motor.ledges=ledges;
  camera.motor=motor;camera.input=input;camera.settings=settings;camera.session=session;camera.cameraTarget=target;camera.lens=lens;
  session.settings=settings;session.motor=motor;session.input=input;session.clock=clock;session.song=song;session.progress=progress;session.chase=chase;session.view=camera;session.spawn=spawn;
  var rhythm=physics.AddComponent<RhythmActionEvaluator>();rhythm.motor=motor;rhythm.clock=clock;var bounce=physics.AddComponent<ParkourBouncyVisual>();bounce.motor=motor;bounce.visualRoot=visual;bounce.landingDust=Dust(physics.transform);
  Checkpoint(session,route,1,new Vector3(41,1.05f,26),90);Checkpoint(session,route,2,new Vector3(73,2.05f,26),90);
  var finish=new GameObject("Arrival trigger");finish.transform.position=new Vector3(86.4f,5.2f,43);var finishBox=finish.AddComponent<BoxCollider>();finishBox.isTrigger=true;finishBox.size=new Vector3(9,3,2);var goal=finish.AddComponent<ParkourTrigger>();goal.session=session;goal.kind=ParkourTriggerKind.Finish;
  var voidGo=new GameObject("Void death volume");voidGo.transform.position=new Vector3(40,-14,20);var voidBox=voidGo.AddComponent<BoxCollider>();voidBox.isTrigger=true;voidBox.size=new Vector3(260,2,180);voidGo.AddComponent<ParkourTrigger>().session=session;
  Label("FREE PARKOUR",new Vector3(0,4,5));Label("SHIFT / JUMP",new Vector3(43,4,26));Label("CTRL / C",new Vector3(67.5f,5,26));Label("JUMP + HOLD W / CLIMB",new Vector3(76,6.5f,26));Label("FINISH",new Vector3(86.4f,7.5f,43));
  BuildHud(session,motor,chase,progress,rhythm,font);BuildVisuals(clock,lens);
  camera.Snap(0);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.Refresh();Debug.Log("PASS Parkour_Prototype created; old scenes untouched. Route length "+route.Length);
 }
 static Material EnergyMaterial(float alpha) {
  string path="Assets/_Beatsprint/Parkour/Chase Energy.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material) return material;
  material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.SetColor("_BaseColor",new Color(1,.05f,.4f,alpha));material.SetFloat("_Surface",1);material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.SetFloat("_ZWrite",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;AssetDatabase.CreateAsset(material,path);return material;
 }
 static ParticleSystem Dust(Transform root) {
  var go=new GameObject("Landing particles");go.transform.SetParent(root,false);var ps=go.AddComponent<ParticleSystem>();var main=ps.main;main.playOnAwake=false;main.loop=false;main.startLifetime=.3f;main.startSpeed=.8f;main.startSize=.09f;main.maxParticles=40;main.startColor=new Color(.8f,1,1,.4f);var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=.3f;
  go.GetComponent<ParticleSystemRenderer>().sharedMaterial=pearl;return ps;
 }
 static void BuildHud(ParkourSession session,ParkourMotor motor,ChaseZoneController chase,ParkourProgress progress,RhythmActionEvaluator rhythm,TMP_FontAsset font) {
  var canvasGo=new GameObject("Parkour development HUD",typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler));var canvas=canvasGo.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
  var scaler=canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
  var stats=Text("Stats",canvas.transform,"",new Vector2(0,1),new Vector2(700,230),25);var controls=Text("Controls",canvas.transform,"",Vector2.zero,new Vector2(1300,105),22);var message=Text("State",canvas.transform,"",new Vector2(1,1),new Vector2(630,120),33);message.alignment=TextAlignmentOptions.TopRight;
  foreach(var text in new[]{stats,controls,message}) {text.font=font;text.fontMaterial=font.material;}
  var barGo=new GameObject("Lead bar",typeof(RectTransform),typeof(UnityEngine.UI.Image));barGo.transform.SetParent(canvas.transform,false);var rect=(RectTransform)barGo.transform;rect.anchorMin=rect.anchorMax=new Vector2(1,1);rect.pivot=new Vector2(1,1);rect.anchoredPosition=new Vector2(-24,-145);rect.sizeDelta=new Vector2(360,15);
  var bar=barGo.GetComponent<UnityEngine.UI.Image>();bar.sprite=BarSprite();bar.type=UnityEngine.UI.Image.Type.Filled;bar.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;bar.raycastTarget=false;var hud=canvasGo.AddComponent<ParkourHud>();hud.session=session;hud.motor=motor;hud.chase=chase;hud.progress=progress;hud.rhythm=rhythm;hud.stats=stats;hud.message=message;hud.controls=controls;hud.leadBar=bar;
 }
 static Sprite BarSprite() {
  string path="Assets/_Beatsprint/Parkour/Lead Bar.asset";var existing=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();if(existing) return existing;
  var texture=new Texture2D(2,2);texture.name="Lead bar white";texture.SetPixels(new[]{Color.white,Color.white,Color.white,Color.white});texture.Apply();AssetDatabase.CreateAsset(texture,path);
  var sprite=Sprite.Create(texture,new Rect(0,0,2,2),Vector2.one*.5f,100);sprite.name="Lead bar fill";AssetDatabase.AddObjectToAsset(sprite,texture);return sprite;
 }
 static void BuildVisuals(BeatClock clock,Camera lens) {
  var light=new GameObject("Aero daylight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;light.color=new Color(1,.97f,.93f);light.shadows=LightShadows.Soft;light.transform.rotation=Quaternion.Euler(42,-30,0);RenderSettings.sun=light;RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.65f,.85f,1);RenderSettings.ambientEquatorColor=new Color(.5f,.65f,.8f);RenderSettings.ambientGroundColor=new Color(.3f,.4f,.5f);
  var root=new GameObject("Parkour Aero musical environment");var pulse=root.AddComponent<BeatReactiveVisual>();pulse.Configure(clock,null,0);var theme=root.AddComponent<VisualThemeController>();var palette=root.AddComponent<PaletteTransitionController>();
  var themes=AssetDatabase.FindAssets("t:VisualThemeData",new[]{"Assets/_Beatsprint/Visual"}).Select(id=>AssetDatabase.LoadAssetAtPath<VisualThemeData>(AssetDatabase.GUIDToAssetPath(id))).Where(t=>t).ToArray();var initial=themes.First(t=>t.name.Contains("Punch"));
  palette.Configure(clock,theme,themes.Take(3).ToArray());var volume=root.AddComponent<Volume>();volume.isGlobal=true;var volumeId=AssetDatabase.FindAssets("t:VolumeProfile",new[]{"Assets/_Beatsprint/Visual"}).FirstOrDefault();if(volumeId!=null) volume.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(AssetDatabase.GUIDToAssetPath(volumeId));
  var provider=clock.gameObject.AddComponent<MusicFeatureProvider>();provider.clock=clock;var config=ProceduralLevelBaker.Config();provider.fallbackProfile=config.analysisProfile;provider.settings=config.expressiveSettings;theme.features=provider;
  var signal=root.AddComponent<SkyAudioSignal>();signal.clock=clock;signal.musicSource=clock.GetComponent<AudioSource>();signal.features=provider;
  var sky=root.AddComponent<ReactiveSkyController>();sky.clock=clock;sky.signal=signal;sky.theme=theme;sky.visibleStations=3;
  var panels=new List<SkyVisualizerPanel>();var shared=Mat("Reactive Sky Shared");
  foreach(var p in new[]{new Vector3(-15,12,22),new Vector3(48,16,47),new Vector3(95,17,17)}) {
   var station=new GameObject("Background station");station.transform.SetParent(root.transform);station.transform.position=p;station.transform.rotation=Quaternion.LookRotation((new Vector3(40,0,22)-p).normalized);
   int number=panels.Count/6;for(int i=0;i<6;i++) {var go=new GameObject(((SkyVisualizerMode)i).ToString());go.transform.SetParent(station.transform,false);var panel=go.AddComponent<SkyVisualizerPanel>();panel.mode=(SkyVisualizerMode)i;panel.station=number;go.GetComponent<MeshRenderer>().sharedMaterial=shared;panels.Add(panel);}
  }
  sky.panels=panels.ToArray();var backdrop=root.AddComponent<ReactiveSkyBackdrop>();backdrop.theme=theme;backdrop.visuals=sky;
  string prefabPath="Assets/_Beatsprint/Visual/Prefabs/Aero Satellite.prefab";var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
  if(prefab) foreach(var p in new[]{new Vector3(-12,7,9),new Vector3(20,10,38),new Vector3(48,9,13),new Vector3(80,12,40)}) {var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.transform.SetParent(root.transform);go.transform.position=p;foreach(var effect in go.GetComponentsInChildren<BeatReactiveVisual>()) effect.Configure(clock,go.GetComponentInChildren<Renderer>(),.04f);}
  var slots=new[]{new ThemeMaterial {asset=floor,role=VisualColorRole.Track},new ThemeMaterial {asset=pink,role=VisualColorRole.Secondary},new ThemeMaterial {asset=lime,role=VisualColorRole.Accent},new ThemeMaterial {asset=edge,role=VisualColorRole.Edge,emissive=true}};
  theme.Configure(initial,clock,pulse,slots,All<Renderer>(),Mat("Aero Sky"),light,volume);lens.clearFlags=CameraClearFlags.Skybox;lens.allowHDR=true;
 }
}
}
