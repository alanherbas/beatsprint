using UnityEngine;
namespace Beatsprint.Game {
public static class WorldArtGeometry {
 static Mesh ring,cube,sphere;static Material pearl,cyan,pink;
 public static Material Pearl=>pearl?pearl:pearl=Surface("Aero porcelain",new Color(.88f,.96f,1),.2f);
 public static Material Cyan=>cyan?cyan:cyan=Surface("Aero cyan light",new Color(.02f,.7f,1),1);
 public static Material Pink=>pink?pink:pink=Surface("Aero pink energy",new Color(1,.07f,.45f),.8f);
 static Material Surface(string name,Color color,float emission){var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,enableInstancing=true,hideFlags=HideFlags.DontSave};m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.9f);m.SetFloat("_Metallic",.25f);m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*emission);return m;}
 static Mesh Primitive(PrimitiveType type){var g=GameObject.CreatePrimitive(type);g.SetActive(false);var mesh=g.GetComponent<MeshFilter>().sharedMesh;Object.Destroy(g);return mesh;}
 public static Mesh Cube=>cube?cube:cube=Primitive(PrimitiveType.Cube);
 public static Mesh Sphere=>sphere?sphere:sphere=Primitive(PrimitiveType.Sphere);
 public static Mesh Ring {get {if(ring)return ring;const int count=64,sides=8;var vertices=new Vector3[count*sides];var triangles=new int[vertices.Length*6];for(int i=0;i<count;i++)for(int j=0;j<sides;j++){float a=i*Mathf.PI*2/count,b=j*Mathf.PI*2/sides;var radial=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);int v=i*sides+j;vertices[v]=radial*(1+.035f*Mathf.Cos(b))+Vector3.forward*(.035f*Mathf.Sin(b));int n=((i+1)%count)*sides+j,nj=((i+1)%count)*sides+(j+1)%sides,k=i*sides+(j+1)%sides,t=v*6;triangles[t]=v;triangles[t+1]=n;triangles[t+2]=k;triangles[t+3]=k;triangles[t+4]=n;triangles[t+5]=nj;}ring=new Mesh{name="Aero shared torus",hideFlags=HideFlags.DontSave};ring.vertices=vertices;ring.triangles=triangles;ring.RecalculateNormals();ring.RecalculateBounds();return ring;}}
 public static Transform Piece(Transform parent,string name,Mesh mesh,Material material,Vector3 position,Vector3 scale){var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));g.layer=2;g.transform.SetParent(parent,false);g.transform.localPosition=position;g.transform.localScale=scale;g.GetComponent<MeshFilter>().sharedMesh=mesh;var r=g.GetComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;return g.transform;}
}
}
