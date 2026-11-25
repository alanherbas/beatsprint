using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ParkourRhythmSetup {
 public const string SettingsPath="Assets/_Beatsprint/Parkour/ParkourRhythmFeel.asset";
 static T Ensure<T>(GameObject go) where T:Component {var existing=go.GetComponent<T>();return existing?existing:go.AddComponent<T>();}
 [MenuItem("Tools/Beatsprint/Phase 05.1/Apply Parkour Rhythm Feel")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play before configuring parkour feedback.");
  for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before applying feedback.");
  var scene=EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);
  string backup="Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051.unity";
  if(!File.Exists(backup)&&!AssetDatabase.CopyAsset(scene.path,backup))throw new IOException("Cannot back up parkour scene.");
  var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(!session)throw new InvalidOperationException("ParkourSession missing.");
  var settings=AssetDatabase.LoadAssetAtPath<ParkourRhythmFeelSettings>(SettingsPath);if(!settings){settings=ScriptableObject.CreateInstance<ParkourRhythmFeelSettings>();AssetDatabase.CreateAsset(settings,SettingsPath);}
  string matPath="Assets/_Beatsprint/Parkour/Parkour Musical FX.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
  if(!mat){var shader=Shader.Find("Sprites/Default");if(!shader)throw new InvalidOperationException("Sprites/Default FX shader missing.");mat=new Material(shader){name="Parkour Musical FX"};AssetDatabase.CreateAsset(mat,matPath);}
  var motor=session.motor;var evaluator=Ensure<RhythmActionEvaluator>(motor.gameObject);evaluator.motor=motor;evaluator.clock=session.clock;evaluator.settings=settings;
  var feedback=Ensure<ParkourActionFeedback>(motor.gameObject);feedback.evaluator=evaluator;feedback.session=session;feedback.settings=settings;feedback.effectMaterial=mat;feedback.bouncy=motor.GetComponent<ParkourBouncyVisual>();
  ConfigureDust(feedback.bouncy,settings);
  var audio=Ensure<ParkourActionAudio>(motor.gameObject);audio.evaluator=evaluator;audio.session=session;audio.settings=settings;audio.musicSource=session.clock.GetComponent<AudioSource>();
  var music=Ensure<ParkourMusicFeedback>(motor.gameObject);music.session=session;music.settings=settings;music.actions=feedback;
  music.model=feedback.bouncy.visualRoot.Find("BunnybotPlaceholder");music.ears=new[]{music.model.Find("Ear L"),music.model.Find("Ear R")};
  music.signal=UnityEngine.Object.FindAnyObjectByType<SkyAudioSignal>();music.features=UnityEngine.Object.FindAnyObjectByType<MusicFeatureProvider>();music.sky=UnityEngine.Object.FindAnyObjectByType<ReactiveSkyController>();music.theme=UnityEngine.Object.FindAnyObjectByType<VisualThemeController>();
  music.features.interpolatePresentation=true;music.signal.smoothPresentation=true;music.signal.attackTime=.035f;music.signal.releaseTime=.16f;music.sky.transitionDurationSeconds=.65f;music.sky.expressiveMotionSpeed=true;
  var plates=UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None).Where(c=>!c.isTrigger && c.gameObject.layer==0 && c.GetComponent<Renderer>() && !c.name.Contains("roof",StringComparison.OrdinalIgnoreCase)).ToArray();
  var root=GameObject.Find("Parkour rhythm surface accents");if(!root)root=new GameObject("Parkour rhythm surface accents");
  foreach(var plate in plates){
   string label="Musical rim - "+plate.name;if(root.transform.Find(label))continue;
   var go=new GameObject(label);go.transform.SetParent(root.transform,false);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=mat;line.useWorldSpace=true;line.positionCount=5;line.startWidth=line.endWidth=.045f;line.startColor=line.endColor=settings.freeColor;
   var size=plate.size*.5f;var center=plate.center;var corners=new[]{new Vector3(-size.x,size.y+.025f,-size.z),new Vector3(size.x,size.y+.025f,-size.z),new Vector3(size.x,size.y+.025f,size.z),new Vector3(-size.x,size.y+.025f,size.z),new Vector3(-size.x,size.y+.025f,-size.z)};
   for(int i=0;i<corners.Length;i++)line.SetPosition(i,plate.transform.TransformPoint(center+corners[i]));line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;
  }
  music.edges=root.GetComponentsInChildren<LineRenderer>();music.surfaces=plates.Select(c=>c.GetComponent<Renderer>()).Concat(music.model.GetComponentsInChildren<Renderer>().Where(r=>r.name=="Head"||r.name=="Body")).ToArray();
  var debug=Ensure<ParkourRhythmDebug>(motor.gameObject);debug.settings=settings;debug.evaluator=evaluator;debug.music=music;debug.audioFeedback=audio;
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  Directory.CreateDirectory("TestResults/ParkourRhythm");File.WriteAllText("TestResults/ParkourRhythm/Setup.txt",$"PASS phase05.1 scene configured via Editor; {music.edges.Length} surface rims; {music.surfaces.Length} cached reactive renderers; one existing musical clock. Backup saved before changes.\n");
 }
 static void ConfigureDust(ParkourBouncyVisual bouncy,ParkourRhythmFeelSettings settings){
  if(!bouncy||!bouncy.landingDust)return;
  const string texturePath="Assets/_Beatsprint/Parkour/Parkour Soft Particle.asset",materialPath="Assets/_Beatsprint/Parkour/Parkour Soft Dust.mat";
  var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);if(!texture){texture=new Texture2D(32,32,TextureFormat.RGBA32,false){name="Parkour soft radial particle",wrapMode=TextureWrapMode.Clamp};var pixels=new Color[1024];for(int y=0;y<32;y++)for(int x=0;x<32;x++){float radius=new Vector2((x-15.5f)/15.5f,(y-15.5f)/15.5f).magnitude;float alpha=Mathf.Clamp01(1-radius);pixels[y*32+x]=new Color(1,1,1,alpha*alpha);}texture.SetPixels(pixels);texture.Apply();AssetDatabase.CreateAsset(texture,texturePath);}
  var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(!material){material=new Material(Shader.Find("Sprites/Default")){name="Parkour Soft Dust",mainTexture=texture};AssetDatabase.CreateAsset(material,materialPath);}
  bouncy.landingDust.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;var main=bouncy.landingDust.main;Color tint=settings.freeColor;tint.a=.6f;main.startColor=tint;main.startSize=.11f;
  var lifetime=bouncy.landingDust.sizeOverLifetime;lifetime.enabled=true;lifetime.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
 }
}
}
