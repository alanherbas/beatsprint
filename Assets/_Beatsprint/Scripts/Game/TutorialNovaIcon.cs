using UnityEngine;
using UnityEngine.UI;
namespace Beatsprint.Game {
public sealed class TutorialNovaIcon : MaskableGraphic {
 protected override void OnPopulateMesh(VertexHelper helper){helper.Clear();Vector2 centre=rectTransform.rect.center,size=rectTransform.rect.size*.5f;helper.AddVert(centre,color,Vector2.zero);for(int i=0;i<8;i++){float a=Mathf.PI*.5f+i*Mathf.PI*.25f,r=i%2==0?1:.22f;helper.AddVert(centre+new Vector2(Mathf.Cos(a)*size.x*r,Mathf.Sin(a)*size.y*r),color,Vector2.zero);}for(int i=0;i<8;i++)helper.AddTriangle(0,i+1,(i+1)%8+1);raycastTarget=false;}
}
}
