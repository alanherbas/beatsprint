using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class TrackSurfaceBuilder {
 [MenuItem("Tools/Beatsprint/Phase 03.1/Rebuild Selected Route Surfaces")]
 public static void RebuildSelectedRoute() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Stop Play mode first.");
  var route=Selection.activeGameObject?Selection.activeGameObject.GetComponent<TrackRoute>():null;
  if(!route || string.IsNullOrEmpty(route.gameObject.scene.path))
   throw new System.InvalidOperationException("Select a TrackRoute in a saved scene.");
  if(route.gameObject.scene.isDirty) throw new System.InvalidOperationException("Save the scene before rebuilding surfaces.");
  var pieces=route.Segments;
  var definitions=new TrackPiece[pieces.Length];
  for(int i=0;i<pieces.Length;i++) {
   if(!pieces[i] || (pieces[i].transform.lossyScale-Vector3.one).sqrMagnitude>.00001f)
    throw new System.InvalidOperationException("All segments must exist and have unit scale.");
   definitions[i]=pieces[i].Definition;
  }
  // Validate dimensions before changing any authored transforms.
  new TrackCurve(new TrackPose(0,0,0),definitions);
  if(Vector3.Angle(pieces[0].transform.up,Vector3.up)>.01f)
   throw new System.InvalidOperationException("The first entry must be horizontal.");
  Undo.RegisterFullObjectHierarchyUndo(route.gameObject,"Rebuild track surfaces");
  var pose=new Pose(pieces[0].transform.position,pieces[0].transform.rotation);
  for(int i=0;i<pieces.Length;i++) {
   Undo.RecordObject(pieces[i].transform,"Join track segment");
   pieces[i].transform.SetPositionAndRotation(pose.position,pose.rotation);
   pose=pieces[i].Exit;
  }
  route.Rebuild();
  for(int i=0;i<pieces.Length;i++) {
   // Persistent scene/object identity keeps each segment's generated assets separate.
   string key="Segment_"+GlobalObjectId.GetGlobalObjectIdSlow(pieces[i]).ToString().Replace("-","_");
   Build(pieces[i],0,key);
  }
  AssetDatabase.SaveAssets();
  UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(route.gameObject.scene);
  Debug.Log("Track entries joined and surfaces rebuilt. Reapply placement anchors and align start/finish aprons before saving.",route);
 }

 const string Folder="Assets/_Beatsprint/Track/Meshes";
 public static void Build(TrackSegment segment,int index,string assetPrefix="Demo") {
  System.IO.Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
  var definition=segment.Definition;
  int slices=Mathf.Max(1,Mathf.CeilToInt(segment.Length/.5f));
  var vertices=new List<Vector3>(); var triangles=new List<int>[3];
  for(int lane=0;lane<3;lane++) {
   triangles[lane]=new List<int>();
   float left=-segment.Width/2+lane*segment.LaneSpacing;
   AddStrip(definition,slices,left,left+segment.LaneSpacing,0,vertices,triangles[lane]);
  }
  var mesh=GetMesh(assetPrefix+"Surface_"+index);
  mesh.Clear(); mesh.SetVertices(vertices); mesh.subMeshCount=3;
  for(int i=0;i<3;i++) mesh.SetTriangles(triangles[i],i);
  mesh.RecalculateNormals(); mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
  var surface=Child(segment.transform,"Surface");
  var filter=Get<MeshFilter>(surface); var renderer=Get<MeshRenderer>(surface); var collider=Get<MeshCollider>(surface);
  filter.sharedMesh=mesh; collider.sharedMesh=null; collider.sharedMesh=mesh;
  var outer=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Track_Pastel.mat");
  var center=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Lane_Mint.mat");
  if(!outer || !center) throw new System.InvalidOperationException("Prototype track materials are missing.");
  renderer.sharedMaterials=new[]{outer,center,outer};
  vertices.Clear(); var lines=new List<int>();
  foreach(float lateral in new[]{-segment.Width/2+.04f,-segment.LaneSpacing/2,segment.LaneSpacing/2,segment.Width/2-.04f})
   AddStrip(definition,slices,lateral-.035f,lateral+.035f,.012f,vertices,lines);
  var markings=GetMesh(assetPrefix+"Markings_"+index); markings.Clear(); markings.SetVertices(vertices); markings.SetTriangles(lines,0); markings.RecalculateNormals(); markings.RecalculateBounds(); EditorUtility.SetDirty(markings);
  var lineObject=Child(segment.transform,"Lane markings");
  Get<MeshFilter>(lineObject).sharedMesh=markings;
  Get<MeshRenderer>(lineObject).sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Materials/Proxy_White.mat");
  Child(segment.transform,"Entry").transform.localPosition=Vector3.zero;
  var exit=Child(segment.transform,"Exit").transform;
  var pose=segment.Exit; exit.SetPositionAndRotation(pose.position,pose.rotation);
 }
 static void AddStrip(TrackPiece definition,int slices,float left,float right,float y,List<Vector3> vertices,List<int> triangles) {
  int start=vertices.Count;
  for(int i=0;i<=slices;i++) {
   double s=definition.Length*i/slices;
   foreach(float lateral in new[]{left,right}) {
    var p=TrackCurve.EvaluatePiece(definition,new TrackPose(0,0,0),s,lateral);
    vertices.Add(new Vector3((float)p.X,y,(float)p.Z));
   }
  }
  for(int i=0;i<slices;i++) {
   int a=start+i*2; triangles.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});
  }
 }
 static Mesh GetMesh(string name) {
  string path=Folder+"/"+name+".asset";
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
  if(!mesh) { mesh=new Mesh { name=name }; AssetDatabase.CreateAsset(mesh,path); }
  return mesh;
 }
 static GameObject Child(Transform parent,string name) {
  var found=parent.Find(name); if(found) return found.gameObject;
  var child=new GameObject(name); child.transform.SetParent(parent,false); return child;
 }
 static T Get<T>(GameObject go) where T:Component { var c=go.GetComponent<T>(); return c?c:go.AddComponent<T>(); }
}}

