using UnityEngine;
using UnityEngine.UI;
namespace Beatsprint.Game {
// Replaceable provisional portrait. No colliders, camera, listener or model dependency.
public static class BunnybotUiIcon {
 public static RectTransform Draw(Transform parent,float x,float y,float size,Color accent){if(accent.r>.9f&&accent.g>.9f&&accent.b>.9f)accent=GameUI.Cyan;var root=GameUI.Rect(parent,"Bunnybot portrait",x,y,size,size);
  Part(root,"Ear left",.18f,.02f,.18f,.45f,Color.white);Part(root,"Ear right",.63f,.02f,.18f,.45f,Color.white);
  Part(root,"Ear accent left",.22f,.08f,.10f,.29f,accent);Part(root,"Ear accent right",.67f,.08f,.10f,.29f,accent);
  Part(root,"Head",.08f,.40f,.84f,.54f,Color.white);
  Part(root,"Eye left",.29f,.53f,.08f,.17f,new Color(.03f,.3f,.8f));Part(root,"Eye right",.63f,.53f,.08f,.17f,new Color(.03f,.3f,.8f));
  var mouth=GameUI.Rect(root,"Triangular mouth",.40f*size,.74f*size,.20f*size,.13f*size).gameObject.AddComponent<BunnybotMouthGlyph>();mouth.color=new Color(.03f,.3f,.8f);mouth.raycastTarget=false;return root;
 }
 static void Part(RectTransform root,string name,float x,float y,float w,float h,Color color){var r=GameUI.Rect(root,name,x*root.sizeDelta.x,y*root.sizeDelta.y,w*root.sizeDelta.x,h*root.sizeDelta.y);var image=r.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=false;}
}
public sealed class BunnybotMouthGlyph:MaskableGraphic {protected override void OnPopulateMesh(VertexHelper v){v.Clear();var r=rectTransform.rect;v.AddVert(new Vector2(r.xMin,r.yMax),color,Vector2.zero);v.AddVert(new Vector2(r.xMax,r.yMax),color,Vector2.zero);v.AddVert(new Vector2(r.center.x,r.yMin),color,Vector2.zero);v.AddTriangle(0,1,2);}}
}
