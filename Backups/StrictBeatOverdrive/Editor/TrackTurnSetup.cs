using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class TrackTurnSetup {
 public const string ScenePath="Assets/_Beatsprint/Scenes/Prototype_01.unity";
 const string BackupPath="Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreTurns.unity";
 [MenuItem("Tools/Beatsprint/Phase 03.1/Configure Track Turns")]
 public static void ConfigureScene() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode before configuring turns.");
  var previous=SceneManager.GetActiveScene();
  var scene=SceneManager.GetSceneByPath(ScenePath);
  bool opened=!scene.isLoaded;
  if(!opened && scene.isDirty) throw new InvalidOperationException("Save pending Prototype_01 edits first. No edits have been overwritten.");
  Directory.CreateDirectory("Assets/_Beatsprint/Scenes/Backups"); AssetDatabase.Refresh();
  if(!File.Exists(BackupPath) && !AssetDatabase.CopyAsset(ScenePath,BackupPath)) throw new IOException("Could not back up Prototype_01.");
  if(opened) scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
  try {
   SceneManager.SetActiveScene(scene);
   var roots=scene.GetRootGameObjects();
   var motor=roots.SelectMany(r=>r.GetComponentsInChildren<RunnerMotor>(true)).Single();
   var run=roots.SelectMany(r=>r.GetComponentsInChildren<PrototypeRun>(true)).Single();
   var follow=roots.SelectMany(r=>r.GetComponentsInChildren<FollowCamera>(true)).Single();
   var finish=roots.SelectMany(r=>r.GetComponentsInChildren<FinishGate>(true)).Single();
   var existing=roots.SingleOrDefault(r=>r.name=="Modular Track 03.1");
   if(existing) {
    var existingRoute=existing.GetComponent<TrackRoute>();
    if(!existingRoute || motor.Route!=existingRoute) throw new InvalidOperationException("Existing modular track has inconsistent references; refusing to duplicate it.");
    existingRoute.Rebuild();
    WriteReport(scene,existingRoute,"Already configured (idempotent); authored values preserved.");
    return;
   }
   if(motor.HasRoute) throw new InvalidOperationException("Player already has a custom route; refusing to replace it.");
   var course=roots.Single(r=>r.name=="Deterministic Course - 120 beats").transform;
   if((course.lossyScale-Vector3.one).sqrMagnitude>.00001f || Vector3.Angle(course.up,Vector3.up)>.01f)
    throw new InvalidOperationException("Legacy course must have unit scale and horizontal orientation.");
   float oldEnd=new SerializedObject(run).FindProperty("finishZ").floatValue;
   if(oldEnd<=0) throw new InvalidOperationException("Invalid legacy finish distance.");
   var root=new GameObject("Modular Track 03.1");
   var route=root.AddComponent<TrackRoute>();
   var kinds=new[]{TrackPieceKind.Straight,TrackPieceKind.Right90,TrackPieceKind.Straight,TrackPieceKind.Left90,TrackPieceKind.Straight};
   var segments=new TrackSegment[kinds.Length];
   var entry=new Pose(course.position,course.rotation);
   for(int i=0;i<segments.Length;i++) {
    var go=new GameObject((i+1)+" "+kinds[i]); go.transform.SetParent(root.transform,false);
    go.transform.SetPositionAndRotation(entry.position,entry.rotation);
    segments[i]=go.AddComponent<TrackSegment>(); segments[i].Configure(kinds[i],120,12,9);
    entry=segments[i].Exit;
   }
   route.Configure(segments);
   for(int i=0;i<segments.Length;i++) TrackSurfaceBuilder.Build(segments[i],i);
   CreateApron(root.transform,route.Evaluate(0),-2,4,route.Width);
   CreateApron(root.transform,route.Evaluate(route.Length),3,6,route.Width);
   // Preserve hazard station order and spacing; keep every lethal collider away from turns.
   var hazards=course.GetComponentsInChildren<Hazard>(true);
   var stationMap=new Dictionary<float,float>();
   float prior=-100;
   foreach(float source in hazards.Select(h=>course.InverseTransformPoint(h.transform.position).z).Distinct().OrderBy(z=>z)) {
    float mapped=SafeDistance(route,Mathf.Max(source/oldEnd*route.Length,prior+18));
    if(mapped>route.Length-14) throw new InvalidOperationException("Hazard stations do not fit safely in the demo.");
    stationMap.Add(source,mapped); prior=mapped;
   }
   var children=Enumerable.Range(0,course.childCount).Select(i=>course.GetChild(i)).ToArray();
   foreach(var child in children) {
    string n=child.name;
    if(n.StartsWith("Lane ") || n=="Safety Rail" || n.StartsWith("Beat line ")) { child.gameObject.SetActive(false); continue; }
    bool supported=child.GetComponent<Hazard>() || child.GetComponent<NovaPickup>() ||
     n=="Hazard crown" || n=="Metro pylon" || n=="Aero bubble" || n=="Finish banner" || n=="Finish post";
    if(!supported) continue;
    var local=course.InverseTransformPoint(child.position);
    float distance=local.z/oldEnd*route.Length;
    if(n=="Finish banner" || n=="Finish post") distance=route.Length;
    else if(child.GetComponent<Hazard>() || n=="Hazard crown")
     distance=stationMap.OrderBy(pair=>Mathf.Abs(pair.Key-local.z)).First().Value;
    else if(child.GetComponent<NovaPickup>() && stationMap.Count>0) {
     var near=stationMap.OrderBy(pair=>Mathf.Abs(pair.Key-local.z)).First();
     distance=SafeDistance(route,near.Value+(local.z-near.Key)*route.Length/oldEnd);
    } else distance=SafeDistance(route,distance);
    Place(child,route,distance,local.x,local.y,(Quaternion.Inverse(course.rotation)*child.rotation).eulerAngles);
   }
   var finishLocal=course.InverseTransformPoint(finish.transform.position);
   Place(finish.transform,route,route.Length,0,finishLocal.y,Vector3.zero);
   motor.SetRoute(route); motor.ResetRunner(); follow.Snap();
   EditorUtility.SetDirty(motor); EditorUtility.SetDirty(route);
   EditorSceneManager.MarkSceneDirty(scene);
   if(!EditorSceneManager.SaveScene(scene)) throw new IOException("Could not save configured route scene.");
   AssetDatabase.SaveAssets();
   WriteReport(scene,route,"Configured without rebuilding managers, music, HUD, hazards or collectibles.");
  } finally {
   if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   if(opened) EditorSceneManager.CloseScene(scene,true);
  }
 }
 static float SafeDistance(TrackRoute route,float value) {
  float s=Mathf.Max(0,value);
  var curve=route.Curve;
  for(int i=0;i<curve.Count;i++)
   if(curve.Piece(i).Kind!=TrackPieceKind.Straight) {
    float start=(float)curve.StartDistance(i)-10,end=(float)(curve.StartDistance(i)+curve.Piece(i).Length)+10;
    if(s>start && s<end) s=end;
   }
  return Mathf.Min(route.Length,s);
 }
 static void Place(Transform item,TrackRoute route,float distance,float lateral,float height,Vector3 euler) {
  var placement=item.GetComponent<TrackPlacement>();
  if(!placement) placement=item.gameObject.AddComponent<TrackPlacement>();
  int lane=Mathf.Abs(lateral)<=route.LaneSpacing+.01f?Mathf.Clamp(Mathf.RoundToInt(lateral/route.LaneSpacing),-1,1):0;
  placement.Configure(route,distance,lane,lateral-lane*route.LaneSpacing,height,euler);
  placement.Apply(); EditorUtility.SetDirty(placement);
 }
 static void CreateApron(Transform parent,TrackFrame frame,float along,float length,float width) {
  var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=along<0?"Start apron":"Finish apron";
  go.transform.SetParent(parent,false); go.transform.SetPositionAndRotation(frame.Center+frame.Forward*along-Vector3.up*.3f,frame.Rotation);
  go.transform.localScale=new Vector3(width,.6f,length);
  go.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Track_Pastel.mat");
 }
 static void WriteReport(Scene scene,TrackRoute route,string status) {
  Directory.CreateDirectory("TestResults");
  int hazards=scene.GetRootGameObjects().Sum(r=>r.GetComponentsInChildren<Hazard>(true).Length);
  int novas=scene.GetRootGameObjects().Sum(r=>r.GetComponentsInChildren<NovaPickup>(true).Length);
  File.WriteAllText("TestResults/TrackTurnsSetup.result","PASS: "+status+"\nSegments: "+route.Curve.Count+"; length: "+route.Length+"; hazards: "+hazards+"; NOVAS: "+novas+"; backup: "+BackupPath);
  Debug.Log(File.ReadAllText("TestResults/TrackTurnsSetup.result"));
 }
 public static void ApplyBatch() { ConfigureScene(); ConfigureScene(); TrackTurnValidation.ValidateSavedScene(); }
}}


