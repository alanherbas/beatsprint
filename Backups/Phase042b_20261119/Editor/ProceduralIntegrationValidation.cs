using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ProceduralIntegrationValidation {
 public static void AuditAndPlay() {
  Run();
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(scene.IsValid()) EditorSceneManager.CloseScene(scene,true);
  ProceduralPlayCheck.Batch();
 }
 static void Check(bool value,string reason) {if(!value) throw new InvalidOperationException(reason);}
 static string FixedFingerprint() {
  var scene=EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  var mode=ProceduralSceneGeometry.All<ProceduralLevelMode>(scene).Single();mode.PreviewFixed();
  var motor=ProceduralSceneGeometry.All<RunnerMotor>(scene).Single();
  return string.Join("|",ProceduralSceneGeometry.All<Hazard>(scene).Where(x=>x.gameObject.activeInHierarchy).Select(x=>x.name+x.transform.position.ToString("F4")+x.transform.localScale.ToString("F4")))+
   string.Join("|",ProceduralSceneGeometry.All<NovaPickup>(scene).Where(x=>x.gameObject.activeInHierarchy).Select(x=>x.transform.position.ToString("F4")))+motor.Route.Length;
 }
 [MenuItem("Tools/Beatsprint/Phase 04.1/Validate Saved Modes and Regeneration")]
 public static void Run() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++) Check(!UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty,"Save scenes first.");
  string fixedBefore=FixedFingerprint();
  var initial=UnityEngine.Object.FindFirstObjectByType<ProceduralLevelMode>();string hash=ProceduralLevelBaker.Hash(initial.recipeAsset.recipe);
  ProceduralLevelBaker.Generate();
  Check(FixedFingerprint()==fixedBefore,"Fixed prototype changed after regeneration");
  var scene=EditorSceneManager.OpenScene(ProceduralLevelBaker.Output);
  var mode=ProceduralSceneGeometry.All<ProceduralLevelMode>(scene).Single();mode.Apply();
  Check(mode.mode==ProceduralLevelMode.LevelMode.ProceduralPrototype,"Output mode mismatch");
  Check(hash==ProceduralLevelBaker.Hash(mode.recipeAsset.recipe),"Same seed/config changed baked recipe");
  Check(ProceduralSceneGeometry.All<RunnerMotor>(scene).Length==1 && ProceduralSceneGeometry.All<PrototypeRun>(scene).Length==1 && ProceduralSceneGeometry.All<BeatClock>(scene).Length==1,"Competing controllers");
  Check(ProceduralSceneGeometry.All<FinishGate>(scene).Count(x=>x.gameObject.activeInHierarchy)==1,"Duplicate active finish trigger");
  Check(ProceduralSceneGeometry.All<Hazard>(scene).Count(x=>x.gameObject.activeInHierarchy)==mode.recipeAsset.recipe.hazards.Length,"Duplicate active hazards");
  Check(ProceduralSceneGeometry.All<NovaPickup>(scene).Count(x=>x.gameObject.activeInHierarchy)==mode.recipeAsset.recipe.novas.Length,"Wrong active NOVA count");
  var route=mode.GeneratedRoute;ProceduralLevelBaker.ValidateBaked(mode,mode.recipeAsset.recipe);Physics.SyncTransforms();int probes=0;
  for(float s=0;s<route.Length;s+=1) foreach(int lane in new[]{-1,0,1}) {
   var frame=route.Evaluate(s);var hits=Physics.RaycastAll(frame.At(lane*route.LaneSpacing,4),Vector3.down,8,~0,QueryTriggerInteraction.Ignore);
   Check(hits.Any(h=>h.collider.GetComponentInParent<TrackRoute>()==route),"Open surface at "+s+" lane "+lane);probes++;
  }
  var pieces=route.Segments;
  for(int i=0;i<pieces.Length;i++) {
   var t=mode.GeneratedRoot.transform.Find("Generated fascia "+i);Check(t,"Missing fascia "+i);
   Check(Vector3.Distance(t.position,pieces[i].transform.position)<.001 && Quaternion.Angle(t.rotation,pieces[i].transform.rotation)<.001,"Inverted/misaligned fascia");
   var expected=VisualGeometry.Fascia(pieces[i]);var actual=t.GetComponent<MeshFilter>().sharedMesh;
   try {Check(expected.vertexCount==actual.vertexCount,"Fascia topology mismatch");var a=actual.vertices;var b=expected.vertices;for(int v=0;v<a.Length;v++) Check(Vector3.Distance(a[v],b[v])<.0001,"Fascia curve geometry mismatch");}
   finally {UnityEngine.Object.DestroyImmediate(expected);}
  }
  Check(ProceduralSceneGeometry.All<Transform>(scene).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))==0,"Missing scripts");
  VisualSystemValidation.Validate(scene);
  mode.PreviewFixed();Check(ProceduralSceneGeometry.All<FinishGate>(scene).Count(x=>x.gameObject.activeInHierarchy)==1,"Fixed mode duplicate finish");
  Check(!mode.GeneratedRoot.activeSelf,"Generated colliders remain active in fixed mode");
  Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/ProceduralIntegration.txt",$"PASS same-seed regeneration retained recipe {hash}; fixed hazards/NOVAs/route unchanged; one manager/clock/player; mutually exclusive routes/finish/hazards/NOVAs; no missing scripts; {probes} three-lane physics floor probes; all fascia vertices and poses match generated segment orientation; finish centred; URP/visual bindings valid. Preview changes not saved.");
  Debug.Log(File.ReadAllText("TestResults/ProceduralIntegration.txt"));
 }
}
}
