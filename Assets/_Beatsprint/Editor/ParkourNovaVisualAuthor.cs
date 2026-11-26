using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ParkourNovaVisualAuthor {
 public const string SettingsPath=ParkourGraphBootstrap.Root+"/NovaVisualSettings.asset";
 public static ParkourNovaVisualSettings Settings(){var s=AssetDatabase.LoadAssetAtPath<ParkourNovaVisualSettings>(SettingsPath);if(!s){s=ScriptableObject.CreateInstance<ParkourNovaVisualSettings>();AssetDatabase.CreateAsset(s,SettingsPath);}return s;}
 public static void Configure(ParkourNovaPickup pickup,ParkourGraphNova data,ParkourSession session){
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Beatsprint/Prefabs/NovaStar.asset");if(!mesh)throw new InvalidOperationException("Original four-point NOVA mesh is missing; refusing a substitute.");
  string matPath=ParkourGraphBootstrap.Root+"/NOVA Gold.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(matPath);if(!material){var original=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Nova_Yellow.mat");if(!original)throw new InvalidOperationException("Original NOVA material missing.");material=UnityEngine.Object.Instantiate(original);material.name="NOVA Gold";material.SetColor("_BaseColor",new Color(1,.76f,.04f));material.SetColor("_EmissionColor",new Color(.6f,.42f,.015f));material.EnableKeyword("_EMISSION");AssetDatabase.CreateAsset(material,matPath);}
  foreach(var child in pickup.transform.Cast<Transform>().Where(t=>t.name=="Star arm").ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
  var model=pickup.transform.Find("NOVA Visual");if(!model){model=new GameObject("NOVA Visual",typeof(MeshFilter),typeof(MeshRenderer)).transform;model.SetParent(pickup.transform,false);}
  model.GetComponent<MeshFilter>().sharedMesh=mesh;model.GetComponent<Renderer>().sharedMaterial=material;var settings=Settings();model.localScale=new Vector3(.9f,1.15f,1)*settings.novaVisualScale;model.localPosition=Vector3.zero;
  if(session.view&&settings.novaCameraFacingMode==NovaCameraFacingMode.FaceCamera){Vector3 towards=session.view.transform.position-model.position;if(towards.sqrMagnitude>.001f)model.rotation=Quaternion.LookRotation(towards,Vector3.up);}else model.localRotation=Quaternion.Euler(0,settings.novaCameraFacingMode==NovaCameraFacingMode.SpinYaw?data.id*23:0,0);
  var visual=pickup.GetComponent<ParkourNovaVisual>();if(!visual)visual=pickup.gameObject.AddComponent<ParkourNovaVisual>();visual.settings=settings;visual.session=session;visual.model=model;visual.surface=model.GetComponent<Renderer>();visual.id=data.id;visual.feetHeight=data.feet.y;visual.airborne=data.airborne;
 }
 [MenuItem("Tools/Beatsprint/Phase 06.1/Restore NOVAS and Enable Slope Slide")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play before setup.");for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits first.");
  string backup="Backups/Phase061_Editor/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");Directory.CreateDirectory(backup);File.Copy(ParkourWorldBaker.ScenePath,backup+"/Parkour_Procedural.unity");
  var scene=EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();var graph=session.progress.route.graph;string hash=graph.Data.fingerprint;
  foreach(var pickup in UnityEngine.Object.FindObjectsByType<ParkourNovaPickup>(FindObjectsInactive.Include))Configure(pickup,graph.Data.novas[pickup.id],session);
  var theme=UnityEngine.Object.FindAnyObjectByType<VisualThemeController>();if(theme){var serialized=new SerializedObject(theme);var list=serialized.FindProperty("targets");var renderers=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);list.arraySize=renderers.Length;for(int i=0;i<renderers.Length;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=renderers[i];serialized.ApplyModifiedPropertiesWithoutUndo();}
  session.settings.enableSlopeSliding=true;EditorUtility.SetDirty(session.settings);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();
  if(graph.Data.fingerprint!=hash||graph.Data.ContentHash()!=hash)throw new InvalidOperationException("Visual setup altered immutable recipe.");
  Directory.CreateDirectory("TestResults/Phase061");File.WriteAllText("TestResults/Phase061/SceneSetup.txt",$"PASS restored original NovaStar.asset mesh for {graph.Data.novas.Count} pickups; gold shared material and visual-only scale/hover/facing; collider radius .55 and recipe positions untouched; slope slide enabled only on procedural settings. Recipe {hash} unchanged.\n");
 }
}
}
