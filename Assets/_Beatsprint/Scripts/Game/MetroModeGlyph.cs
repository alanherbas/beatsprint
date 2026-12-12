using UnityEngine;using UnityEngine.UI;
namespace Beatsprint.Game {
public sealed class MetroModeGlyph:MaskableGraphic {
 public int mode;
 void Tri(VertexHelper v,Vector2 a,Vector2 b,Vector2 c,Color tint){int n=v.currentVertCount;v.AddVert(a,tint,Vector2.zero);v.AddVert(b,tint,Vector2.zero);v.AddVert(c,tint,Vector2.zero);v.AddTriangle(n,n+1,n+2);}
 void Bar(VertexHelper v,float x,float y,float w,float h,Color tint){Tri(v,new Vector2(x,y),new Vector2(x+w,y),new Vector2(x,y+h),tint);Tri(v,new Vector2(x+w,y),new Vector2(x+w,y+h),new Vector2(x,y+h),tint);}
 protected override void OnPopulateMesh(VertexHelper v){v.Clear();var r=rectTransform.rect;float s=Mathf.Min(r.width,r.height)/80;Color tint=color;var center=r.center;
  if(mode==0){Tri(v,center+new Vector2(-20,-27)*s,center+new Vector2(28,0)*s,center+new Vector2(-20,27)*s,tint);}
  else if(mode==1){Vector2[] p={new Vector2(0,36),new Vector2(8,9),new Vector2(29,0),new Vector2(8,-9),new Vector2(0,-36),new Vector2(-8,-9),new Vector2(-29,0),new Vector2(-8,9)};for(int i=0;i<8;i++)Tri(v,center,center+p[i]*s,center+p[(i+1)%8]*s,tint);}
  else if(mode==2){for(int i=0;i<3;i++)Bar(v,center.x+(-30+i*19)*s,center.y+(-25+i*19)*s,24*s,10*s,tint);}
  else if(mode==4){Bar(v,center.x-23*s,center.y-28*s,46*s,36*s,tint);for(int i=0;i<16;i++){float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;Tri(v,center+new Vector2(Mathf.Cos(a)*19,8+Mathf.Sin(a)*23)*s,center+new Vector2(Mathf.Cos(b)*19,8+Mathf.Sin(b)*23)*s,center+new Vector2(Mathf.Cos(a)*11,8+Mathf.Sin(a)*15)*s,tint);Tri(v,center+new Vector2(Mathf.Cos(b)*19,8+Mathf.Sin(b)*23)*s,center+new Vector2(Mathf.Cos(b)*11,8+Mathf.Sin(b)*15)*s,center+new Vector2(Mathf.Cos(a)*11,8+Mathf.Sin(a)*15)*s,tint);}}
  else {for(int i=0;i<5;i++){float h=(i%2==0?24:50)*s;Bar(v,center.x+(-30+i*14)*s,center.y-h/2,7*s,h,tint);}}
 }
}
}
