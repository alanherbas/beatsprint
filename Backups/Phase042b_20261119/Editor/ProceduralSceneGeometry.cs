using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ProceduralSceneGeometry {
 public static T[] All<T>(UnityEngine.SceneManagement.Scene scene) where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
 public static GameObject Template(GameObject source,string name) {
  string path="Assets/_Beatsprint/Procedural/"+name+".prefab";
  var saved=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(saved) {ValidateTemplate(saved);return saved;}
  var copy=UnityEngine.Object.Instantiate(source);copy.name=name;
  foreach(var p in copy.GetComponents<TrackPlacement>()) UnityEngine.Object.DestroyImmediate(p);
  if(copy.TryGetComponent<NovaPickup>(out var nova)) nova.Configure(null);
  copy.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);copy.SetActive(true);
  try {ValidateTemplate(copy);return PrefabUtility.SaveAsPrefabAsset(copy,path);} finally {UnityEngine.Object.DestroyImmediate(copy);}
 }
 static void ValidateTemplate(GameObject go) {
  if(go.GetComponent<NovaPickup>()) {
   var sphere=go.GetComponent<SphereCollider>();
   if(!sphere || !sphere.isTrigger || sphere.radius<.6f || sphere.center.sqrMagnitude>.00001f || (go.transform.localScale-Vector3.one).sqrMagnitude>.00001f)
    throw new InvalidOperationException("NOVA prefab trigger differs from the validated collection contract.");
  }
  if(!go.GetComponent<Hazard>()) return;
  var box=go.GetComponent<BoxCollider>();
  if(!box || box.isTrigger || (box.size-Vector3.one).sqrMagnitude>.00001f || box.center.sqrMagnitude>.00001f || go.GetComponentsInChildren<Collider>(true).Length!=1)
   throw new InvalidOperationException("Hazard prefab collision dimensions differ from the recipe contract: "+go.name);
 }
 public static void Place(Transform t,TrackRoute route,double distance,int lane,float height) {
  var p=t.GetComponent<TrackPlacement>();if(!p) p=t.gameObject.AddComponent<TrackPlacement>();
  p.Configure(route,(float)distance,lane,0,height,Vector3.zero);p.Apply();
 }
 public static void Surfaces(TrackRoute route,TrackRoute original,Transform parent,Material fasciaMaterial,string hash) {
  var template=original.Segments[0];var mats=template.transform.Find("Surface").GetComponent<Renderer>().sharedMaterials;
  var lines=template.transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial;
  for(int i=0;i<route.Segments.Length;i++) {
   var p=route.Segments[i];TrackSurfaceBuilder.Build(p,i,"Recipe_"+hash+"_");
   p.transform.Find("Surface").GetComponent<Renderer>().sharedMaterials=mats;
   p.transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial=lines;
   string path="Assets/_Beatsprint/Track/Meshes/Recipe_"+hash+"_Fascia_"+i+".asset";
   var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(!mesh) {mesh=VisualGeometry.Fascia(p);AssetDatabase.CreateAsset(mesh,path);}
   var go=VisualGeometry.Shape("Generated fascia "+i,parent,mesh,fasciaMaterial,Vector3.zero,Vector3.one);
   go.transform.SetPositionAndRotation(p.transform.position,p.transform.rotation);
  }
 }
 public static void CopyEndpoint(GameObject[] roots,TrackRoute from,TrackRoute to,Transform parent,PrototypeRun run) {
  var old=from.Evaluate(from.Length);var end=to.Evaluate(to.Length);
  foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="Finish post" || t.name=="Finish banner" || t.name=="Finish apron" || t.GetComponent<FinishGate>())) {
   var copy=UnityEngine.Object.Instantiate(t.gameObject,parent);copy.name=t.name;
   var delta=Quaternion.Inverse(old.Rotation)*(t.position-old.Center);
   delta.x*=to.Width/from.Width;
   if(t.name!="Finish post") {var scale=copy.transform.localScale;scale.x*=to.Width/from.Width;copy.transform.localScale=scale;}
   copy.transform.SetPositionAndRotation(end.Center+end.Rotation*delta,end.Rotation*Quaternion.Inverse(old.Rotation)*t.rotation);
   var placement=copy.GetComponent<TrackPlacement>();if(placement) UnityEngine.Object.DestroyImmediate(placement);
   if(copy.TryGetComponent<FinishGate>(out var finish)) finish.Configure(run);
   copy.SetActive(true);
  }
  var apron=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).First(t=>t.name=="Start apron");
  var start=UnityEngine.Object.Instantiate(apron.gameObject,parent);start.name="Start apron";
  var startScale=start.transform.localScale;startScale.x*=to.Width/from.Width;start.transform.localScale=startScale;
  start.transform.SetPositionAndRotation(to.Evaluate(0).Center+to.Evaluate(0).Rotation*(Quaternion.Inverse(from.Evaluate(0).Rotation)*(apron.position-from.Evaluate(0).Center)),to.Evaluate(0).Rotation);
 }
 public static ProceduralLevelMode.VisualPose[] RemapDecoration(GameObject[] roots,TrackRoute oldRoute,TrackRoute route) {
  var transforms=new HashSet<Transform>();
  foreach(var set in roots.SelectMany(r=>r.GetComponentsInChildren<VisualDecorationSet>(true))) {
   var array=new SerializedObject(set).FindProperty("decorations");
   for(int i=0;i<array.arraySize;i++) {var go=array.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;if(go) transforms.Add(go.transform);}
  }
  foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
   if(t.name.StartsWith("Soft cloud ") || t.GetComponent<SkyVisualizerPanel>()) transforms.Add(t);
  var result=new List<ProceduralLevelMode.VisualPose>();
  foreach(var t in transforms) {
   // Keep parent/child pairs from being moved twice.
   if(transforms.Any(p=>p!=t && t.IsChildOf(p))) continue;
   float best=0,d=float.PositiveInfinity;
   for(float s=0;s<=oldRoute.Length;s+=1) {float test=(oldRoute.Evaluate(s).Center-t.position).sqrMagnitude;if(test<d){d=test;best=s;}}
   var old=oldRoute.Evaluate(best);var next=route.Evaluate(best/oldRoute.Length*route.Length);
   var local=Quaternion.Inverse(old.Rotation)*(t.position-old.Center);
   local.x=Mathf.Sign(local.x==0?1:local.x)*Mathf.Max(Mathf.Abs(local.x),18);
   local.y=Mathf.Max(local.y,9);
   var pos=next.Center+next.Rotation*local;
   // Increase height when another segment approaches the backdrop footprint.
   for(float s=0;s<route.Length;s+=2) {var v=route.Evaluate(s).Center-pos;v.y=0;if(v.sqrMagnitude<144) pos.y=Mathf.Max(pos.y,28);}
   result.Add(new ProceduralLevelMode.VisualPose{target=t,fixedPosition=t.position,fixedRotation=t.rotation,
    generatedPosition=pos,generatedRotation=next.Rotation*Quaternion.Inverse(old.Rotation)*t.rotation});
  }
  return result.ToArray();
 }
}
}
