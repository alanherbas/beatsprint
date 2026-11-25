using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ParkourFinalChecks {
 public static void TouchUpAndFunctional() {
  EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);
  string backup="Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_BeforeCameraPolish.unity";
  if(!File.Exists(backup) && !AssetDatabase.CopyAsset(ParkourPrototypeBuilder.ScenePath,backup)) throw new IOException("Parkour scene backup failed.");
  // Lift this owned arrival surface 2cm; eliminate coplanar blue/lime flicker.
  var arrival=GameObject.Find("Arrival island");var p=arrival.transform.position;p.y=3.72f;arrival.transform.position=p;
  var hud=UnityEngine.Object.FindAnyObjectByType<ParkourHud>();
  Panel(hud.transform,"Readability top",new Vector2(0,1),new Vector2(1920,245));Panel(hud.transform,"Readability controls",Vector2.zero,new Vector2(1920,125));
  EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);EditorSceneManager.SaveScene(hud.gameObject.scene);
  ParkourValidation.Batch();
 }
 static void Panel(Transform parent,string name,Vector2 anchor,Vector2 size) {
  if(parent.Find(name)) return;var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));go.transform.SetParent(parent,false);go.transform.SetAsFirstSibling();
  var rect=(RectTransform)go.transform;rect.anchorMin=rect.anchorMax=rect.pivot=anchor;rect.anchoredPosition=Vector2.zero;rect.sizeDelta=size;
  var image=go.GetComponent<UnityEngine.UI.Image>();image.color=new Color(.015f,.04f,.1f,.66f);image.raycastTarget=false;
 }
 public static void LegacyRunnerPlay() {AutomatedAudioSilence.EnableForBatch();ProceduralPlayCheck.Batch();}
 public static void LegacyFixedPlay() {AutomatedAudioSilence.EnableForBatch();TrackTurnPlayValidation.BeginBatch();}
 public static void VerifyLegacyAndScene() {
  ParkourValidation.Audit();var before=File.ReadAllBytes(ParkourPrototypeBuilder.ScenePath);ParkourPrototypeBuilder.Build();
  if(!before.SequenceEqual(File.ReadAllBytes(ParkourPrototypeBuilder.ScenePath))) throw new Exception("Idempotent scene tool rewrote parkour scene.");
  var legacy=AssetDatabase.FindAssets("t:ProceduralRecipeAsset",new[]{"Assets/_Beatsprint/Procedural"}).Select(id=>AssetDatabase.LoadAssetAtPath<ProceduralRecipeAsset>(AssetDatabase.GUIDToAssetPath(id))).Where(a=>a && a.recipe.version>=7).GroupBy(a=>a.recipe.version).Select(g=>g.First()).ToArray();
  foreach(var asset in legacy) if(!MusicGameplayMapper.ValidateStored(asset.recipe.musicPlanning,out _) || !ProceduralValidator.Validate(asset.recipe,asset.recipe.motion,true).success) throw new Exception("Legacy recipe no longer validates: "+asset.name);
  File.AppendAllText("TestResults/Parkour/EditMode.txt",$"PASS idempotent authoring preserves scene bytes; historical recipe versions {string.Join(",",legacy.Select(a=>a.recipe.version))} still pass stored music and all-NOVA validation. No old scene was baked or saved.\n");
 }
}
}
