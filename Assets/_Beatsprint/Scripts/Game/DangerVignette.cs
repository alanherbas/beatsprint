using UnityEngine;
using UnityEngine.UI;
namespace Beatsprint.Game {
// Transparent centre, graduated edges; no ground decal or directional instruction.
public sealed class DangerVignette:MaskableGraphic {
 float intensity;
 public void SetDanger(float value){value=Mathf.Clamp01(value);if(Mathf.Abs(value-intensity)<.001f)return;intensity=value;SetVerticesDirty();}
 protected override void OnEnable(){base.OnEnable();raycastTarget=false;}
 protected override void OnPopulateMesh(VertexHelper v){v.Clear();if(intensity<=0)return;var r=rectTransform.rect;float width=Mathf.Min(r.width,r.height)*.095f;for(int layer=0;layer<4;layer++){float a=layer/4f,b=(layer+1)/4f;var outer=new Rect(r.xMin+width*a,r.yMin+width*a,r.width-width*a*2,r.height-width*a*2);var inner=new Rect(r.xMin+width*b,r.yMin+width*b,r.width-width*b*2,r.height-width*b*2);Color ca=new Color(1,.04f,.23f,intensity*(1-a)*(1-a)),cb=new Color(1,.04f,.23f,intensity*(1-b)*(1-b));int n=v.currentVertCount;v.AddVert(new Vector2(outer.xMin,outer.yMin),ca,Vector2.zero);v.AddVert(new Vector2(outer.xMax,outer.yMin),ca,Vector2.zero);v.AddVert(new Vector2(outer.xMax,outer.yMax),ca,Vector2.zero);v.AddVert(new Vector2(outer.xMin,outer.yMax),ca,Vector2.zero);v.AddVert(new Vector2(inner.xMin,inner.yMin),cb,Vector2.zero);v.AddVert(new Vector2(inner.xMax,inner.yMin),cb,Vector2.zero);v.AddVert(new Vector2(inner.xMax,inner.yMax),cb,Vector2.zero);v.AddVert(new Vector2(inner.xMin,inner.yMax),cb,Vector2.zero);for(int k=0;k<4;k++){int next=(k+1)%4;v.AddTriangle(n+k,n+next,n+4+next);v.AddTriangle(n+k,n+4+next,n+4+k);}}}
}
}
