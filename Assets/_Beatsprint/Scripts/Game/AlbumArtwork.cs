using UnityEngine;using UnityEngine.UI;using TMPro;
namespace Beatsprint.Game {
public sealed class AlbumArtwork:MaskableGraphic {
 public static void Draw(Transform p,float x,float y,float w,float h){var r=GameUI.Rect(p,"Music artwork",x,y,w,h);var g=r.gameObject.AddComponent<AlbumArtwork>();g.raycastTarget=false;}
 protected override void OnPopulateMesh(VertexHelper v){v.Clear();var r=rectTransform.rect;int n=64;Vector2 center=r.center;float radius=Mathf.Min(r.width*.3f,r.height*.46f);for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;int k=v.currentVertCount;v.AddVert(center,GameUI.Cyan,Vector2.zero);v.AddVert(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,new Color(.02f,.12f,.45f),Vector2.zero);v.AddVert(center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius,new Color(.1f,.3f,.9f),Vector2.zero);v.AddTriangle(k,k+1,k+2);}for(int i=0;i<28;i++){float x=r.xMin+r.width*i/28,h=(.10f+Mathf.Abs(Mathf.Sin(i*1.13f))*.3f)*r.height;int k=v.currentVertCount;Color c=new Color(.85f,1,1,.75f);v.AddVert(new Vector2(x,center.y-h*.5f),c,Vector2.zero);v.AddVert(new Vector2(x+r.width/70,center.y-h*.5f),c,Vector2.zero);v.AddVert(new Vector2(x+r.width/70,center.y+h*.5f),c,Vector2.zero);v.AddVert(new Vector2(x,center.y+h*.5f),c,Vector2.zero);v.AddTriangle(k,k+1,k+2);v.AddTriangle(k,k+2,k+3);}}
}
public sealed class PreviewNowPlaying:MonoBehaviour {
 TMP_Text label;string playing="Reproduciendo muestra";
 public static void Create(Transform p,float x,float y,float w,string caption="Reproduciendo muestra"){var t=GameUI.Text(p,"",x,y,w,40,21);var view=t.gameObject.AddComponent<PreviewNowPlaying>();view.label=t;view.playing=caption;}
 void Update(){var flow=GameFlowController.Instance;if(label&&flow)label.text=flow.EditPreviewLoading?"Preparando muestra…":flow.EditPreviewPlaying?playing:"";}
}
}
