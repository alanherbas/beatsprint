using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
namespace Beatsprint.Editor {
public static class VisualGeometry {
 public const string Folder="Assets/_Beatsprint/Visual/Meshes";
 public static Mesh Asset(string name,Func<Mesh> build) {
  string path=Folder+"/"+name+".asset";
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
  if(mesh) return mesh;
  mesh=build();mesh.name=name;AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 public static Mesh Torus() {
  const int rings=48,sides=10;
  var v=new Vector3[(rings+1)*(sides+1)];var n=new Vector3[v.Length];var t=new List<int>();
  for(int u=0;u<=rings;u++) for(int j=0;j<=sides;j++) {
   float a=u*Mathf.PI*2/rings,b=j*Mathf.PI*2/sides;
   var normal=new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b));
   int k=u*(sides+1)+j;n[k]=normal;v[k]=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)+normal*.065f;
   if(u<rings && j<sides) {int q=k+sides+1;t.AddRange(new[]{k,q,k+1,k+1,q,q+1});}
  }
  var mesh=new Mesh();mesh.vertices=v;mesh.normals=n;mesh.SetTriangles(t,0);mesh.RecalculateBounds();return mesh;
 }
 public static Mesh Sphere() {
  const int rows=12,cols=20;var v=new Vector3[(rows+1)*(cols+1)];var n=new Vector3[v.Length];var t=new List<int>();
  for(int r=0;r<=rows;r++) for(int c=0;c<=cols;c++) {
   float a=r*Mathf.PI/rows,b=c*Mathf.PI*2/cols;int k=r*(cols+1)+c;
   n[k]=new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Cos(a),Mathf.Sin(a)*Mathf.Sin(b));v[k]=n[k]*.5f;
   if(r<rows && c<cols) {int q=k+cols+1;t.AddRange(new[]{k,k+1,q,k+1,q+1,q});}
  }
  var mesh=new Mesh();mesh.vertices=v;mesh.normals=n;mesh.SetTriangles(t,0);mesh.RecalculateBounds();return mesh;
 }
 public static Mesh Cloud(Mesh sphere) {
  var parts=new CombineInstance[4];
  for(int i=0;i<parts.Length;i++) parts[i]=new CombineInstance {mesh=sphere,transform=Matrix4x4.TRS(new Vector3((i-1.5f)*1.1f,i==1?.4f:0,0),Quaternion.identity,new Vector3(2.5f,i==1?2.4f:1.65f,1.6f))};
  var mesh=new Mesh();mesh.CombineMeshes(parts,true,true);return mesh;
 }
 public static Mesh Fascia(TrackSegment segment) {
  var vertices=new List<Vector3>();var triangles=new List<int>();
  int steps=Mathf.CeilToInt(segment.Length/.5f);
  foreach(int side in new[]{-1,1}) {
   int start=vertices.Count;
   for(int i=0;i<=steps;i++) {
    var p=TrackCurve.EvaluatePiece(segment.Definition,new TrackPose(0,0,0),segment.Length*i/steps,side*(segment.Width*.5f+.015f));
    vertices.Add(new Vector3((float)p.X,-.38f,(float)p.Z));
    vertices.Add(new Vector3((float)p.X,-.012f,(float)p.Z));
   }
   for(int i=0;i<steps;i++) {int a=start+i*2;triangles.AddRange(side==1?new[]{a,a+1,a+2,a+1,a+3,a+2}:new[]{a,a+2,a+1,a+1,a+2,a+3});}
  }
  var m=new Mesh();m.SetVertices(vertices);m.SetTriangles(triangles,0);m.RecalculateNormals();m.RecalculateBounds();return m;
 }
 public static GameObject Shape(string name,Transform parent,Mesh mesh,Material material,Vector3 position,Vector3 scale) {
  var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);
  go.transform.localPosition=position;go.transform.localScale=scale;
  go.GetComponent<MeshFilter>().sharedMesh=mesh;
  var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=material;
  renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
  return go;
 }
}}
