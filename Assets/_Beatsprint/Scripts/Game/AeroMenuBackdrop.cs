using UnityEngine;using UnityEngine.UI;
namespace Beatsprint.Game {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class AeroMenuBackdrop:MaskableGraphic {
 public BeatClock musicalReference;
 double last;float pulse,phase;
 protected override void OnEnable(){base.OnEnable();raycastTarget=false;last=Time.unscaledTimeAsDouble;}
 void Update(){var settings=ArtPresentationSettings.Current;var flow=GameFlowController.Instance;bool reduced=flow&&flow.Saves.Data.options.reducedMotion;double now=Time.unscaledTimeAsDouble;if(musicalReference&&musicalReference.IsPlaying)phase=(float)((musicalReference.MusicTime-musicalReference.Offset)/musicalReference.BeatDuration);else if(flow)phase=(float)flow.PresentationBeat;else phase+=(float)(now-last)*settings.menuBpm/60;last=now;pulse=reduced?0:Mathf.Exp(-Mathf.Repeat(phase,1)*7)*settings.visualIntensity*(flow?flow.Saves.Data.options.visualIntensity/.75f:1);SetVerticesDirty();}
 void Quad(VertexHelper v,Vector2 a,Vector2 b,Color ca,Color cb){int n=v.currentVertCount;v.AddVert(new Vector3(a.x,a.y),ca,Vector2.zero);v.AddVert(new Vector3(b.x,a.y),ca,Vector2.zero);v.AddVert(new Vector3(b.x,b.y),cb,Vector2.zero);v.AddVert(new Vector3(a.x,b.y),cb,Vector2.zero);v.AddTriangle(n,n+1,n+2);v.AddTriangle(n,n+2,n+3);}
 void Ring(VertexHelper v,Vector2 center,float radius,float thickness,Color c){for(int i=0;i<64;i++){float a=i*Mathf.PI/32,b=(i+1)*Mathf.PI/32;int n=v.currentVertCount;v.AddVert(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,c,Vector2.zero);v.AddVert(center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius,c,Vector2.zero);v.AddVert(center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*(radius-thickness),c,Vector2.zero);v.AddVert(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(radius-thickness),c,Vector2.zero);v.AddTriangle(n,n+1,n+2);v.AddTriangle(n,n+2,n+3);}}
 protected override void OnPopulateMesh(VertexHelper v){v.Clear();var r=rectTransform.rect;Quad(v,r.min,r.max,new Color(.18f,.78f,.98f),new Color(.75f,.95f,1));float s=r.width/1920;
  for(int i=0;i<32;i++){float x=r.xMin+i*r.width/32;float t=(float)i/31;Color a=Color.Lerp(new Color(.18f,.76f,1,.55f),new Color(.82f,.7f,1,.4f),t);Quad(v,new Vector2(x,r.yMin),new Vector2(x+r.width/32+1,r.yMax),a,new Color(1,1,1,.05f));}
  if(transform.parent && (transform.parent.name=="Page Main"||transform.parent.name=="Page Title")){int n=v.currentVertCount;v.AddVert(new Vector2(r.xMin,r.yMin),new Color(.015f,.08f,.38f,.98f),Vector2.zero);v.AddVert(new Vector2(r.xMin+810*s,r.yMin),new Color(.015f,.24f,.6f,.85f),Vector2.zero);v.AddVert(new Vector2(r.xMin+730*s,r.yMax),new Color(.04f,.4f,.9f,.75f),Vector2.zero);v.AddVert(new Vector2(r.xMin,r.yMax),new Color(.015f,.10f,.4f,.98f),Vector2.zero);v.AddTriangle(n,n+1,n+2);v.AddTriangle(n,n+2,n+3);}
  // Wide metallic record grooves and layered ribbons replace the former pale circles.
  var center=new Vector2(r.xMin+1300*s,r.yMin+500*s);
  for(int i=0;i<8;i++)Ring(v,center,(360+i*27+pulse*8)*s,(i%3==0?9:2)*s,new Color(.035f,.15f,.75f,i%3==0?.12f:.08f));
  for(int i=0;i<12;i++){float x=r.xMin+(100+i*181)*s,y=r.yMin+(100+(i*173)%900+Mathf.Sin(phase*.18f+i)*20)*s;float radius=(18+i%3*17+pulse*5)*s;Ring(v,new Vector2(x,y),radius,5*s,new Color(i%2==0?1:.03f,i%2==0?.3f:.7f,1,.35f));Ring(v,new Vector2(x-3*s,y+4*s),radius-7*s,2*s,new Color(1,1,1,.6f));}
  for(int band=0;band<4;band++)for(int i=0;i<80;i++){float x=r.xMin+i*r.width/80,w=r.width/80+1;float y=r.yMin+(80+band*40+Mathf.Sin(i*.07f+band*.6f+phase*.035f)*75)*s;float y2=r.yMin+(80+band*40+Mathf.Sin((i+1)*.07f+band*.6f+phase*.035f)*75)*s;int n=v.currentVertCount;float thick=(18+pulse*12)*s;v.AddVert(new Vector2(x,y),new Color(.02f,.20f,.80f,.22f),Vector2.zero);v.AddVert(new Vector2(x+w,y2),new Color(.02f,.20f,.80f,.22f),Vector2.zero);v.AddVert(new Vector2(x+w,y2+thick),new Color(.55f,.9f,1,.35f),Vector2.zero);v.AddVert(new Vector2(x,y+thick),new Color(.55f,.9f,1,.35f),Vector2.zero);v.AddTriangle(n,n+1,n+2);v.AddTriangle(n,n+2,n+3);}
  // Mini spectrum shares the decorative menu BPM; it is not an audio analysis claim.
  for(int i=0;i<44;i++){float h=(12+Mathf.Abs(Mathf.Sin(i*.73f+phase*.3f))*35+pulse*(i%4+1)*5)*s;Quad(v,new Vector2(r.xMin+(70+i*40)*s,r.yMin+20*s),new Vector2(r.xMin+(78+i*40)*s,r.yMin+20*s+h),new Color(.03f,.3f,.85f,.28f),new Color(.8f,1,.4f,.4f));}
 }
}
}
