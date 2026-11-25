using UnityEngine;
namespace Beatsprint {
[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public sealed class SkyVisualizerPanel : MonoBehaviour {
 public SkyVisualizerMode mode;
 public int station;
 [Range(.05f,.4f)] public float lineThickness=.18f;
 const int Count=96;
 Mesh mesh;
 MeshRenderer view;
 readonly Vector3[] vertices=new Vector3[Count*4];
 readonly Color[] colors=new Color[Count*4];
 void Awake() {
  mesh=new Mesh {name="Reactive Sky pooled geometry"};mesh.MarkDynamic();
  var indices=new int[Count*6];
  for(int i=0;i<Count;i++) {int v=i*4,t=i*6;indices[t]=v;indices[t+1]=v+1;indices[t+2]=v+2;indices[t+3]=v+2;indices[t+4]=v+1;indices[t+5]=v+3;}
  mesh.vertices=vertices;mesh.triangles=indices;mesh.bounds=new Bounds(Vector3.zero,new Vector3(26,24,2));
  GetComponent<MeshFilter>().sharedMesh=mesh;view=GetComponent<MeshRenderer>();
 }
 public void SetVisible(bool value) {if(!view) view=GetComponent<MeshRenderer>();view.enabled=value;}
 void OnDestroy() {if(mesh) Destroy(mesh);}
 public void Animate(double time,float beat,float weight,SkyAudioSignal signal,float strength,float scroll,Color a,Color b,Color c) {
  if(!mesh) return;
  float t=(float)(time%10000), rms=signal?signal.Rms*strength:0;
  for(int i=0;i<Count;i++) {
   Vector3 p,q;float width=Mathf.Clamp(lineThickness,.05f,.4f)*(1+beat*.35f);
   float u=(float)i/Count, next=(float)(i+1)/Count;
   if(mode==SkyVisualizerMode.EqualizerBars) {
    int bar=i/4;float band=signal?signal.Bands[bar%8]*strength:0;
    float height=.3f+Mathf.Min(5,band*4)+beat*.9f;
    float y=(i%4)*height/4;float x=-10+bar*20f/23;
    p=new Vector3(x,-2+y,0);q=new Vector3(x,-2+y+height/4,0);width=.28f;
   } else if(mode==SkyVisualizerMode.RadialRings || mode==SkyVisualizerMode.PulseDiscs) {
    int ring=i/32;float angle=(i%32)*Mathf.PI*2/32, end=angle+Mathf.PI*2/32;
    float radius=(mode==SkyVisualizerMode.PulseDiscs?1.35f:2+ring*1.3f)*(1+beat*.2f+rms*.1f);
    Vector3 center=mode==SkyVisualizerMode.PulseDiscs?new Vector3((ring-1)*6,0,0):Vector3.zero;
    p=center+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*radius;
    q=center+new Vector3(Mathf.Cos(end),Mathf.Sin(end),0)*radius;
    if(mode==SkyVisualizerMode.PulseDiscs) {Quad(i,center,p,center,q,Shade(i,weight,beat,a,b,c));continue;}
   } else {
    p=Wave(u,t,signal,strength,scroll,beat,rms);q=Wave(next,t,signal,strength,scroll,beat,rms);
    if(mode==SkyVisualizerMode.AbstractRibbons) width*=2.5f;
   }
   Vector3 delta=q-p;Vector3 normal=new Vector3(-delta.y,delta.x,0).normalized*width;
   Quad(i,p-normal,p+normal,q-normal,q+normal,Shade(i,weight,beat,a,b,c));
  }
  mesh.vertices=vertices;mesh.colors=colors;
 }
 Vector3 Wave(float u,float time,SkyAudioSignal signal,float strength,float scroll,float beat,float rms) {
  int index=Mathf.Clamp((int)(u*1023),0,1023);
  float raw=signal?signal.Samples[index]*Mathf.Clamp(signal.sampleGain,1,30)*strength:0;
  float sample=raw/(1+Mathf.Abs(raw));
  float y;
  if(mode==SkyVisualizerMode.Oscilloscope) y=sample*3;
  else if(mode==SkyVisualizerMode.DJWaveform) y=Mathf.Sin(u*38-time*scroll*4)*(.45f+rms*1.6f)+sample*1.7f;
  else y=Mathf.Sin(u*13-time*scroll*2)*1.3f+Mathf.Sin(u*24+time*.7f)*(.2f+rms);
  float expressive=signal?signal.VisualResponseScale:1;
  return new Vector3((u-.5f)*20,Mathf.Clamp(y*expressive,-7,7)*(1+beat*.18f),0);
 }
 Color Shade(int i,float weight,float beat,Color a,Color b,Color c) {
  Color color=i<32?Color.Lerp(a,b,i/32f):i<64?Color.Lerp(b,c,(i-32)/32f):Color.Lerp(c,a,(i-64)/32f);
  color*=1+Mathf.Min(.55f,beat*.4f);color.a=weight*.85f;return color;
 }
 void Quad(int i,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color) {
  int k=i*4;vertices[k]=a;vertices[k+1]=b;vertices[k+2]=c;vertices[k+3]=d;
  colors[k]=colors[k+1]=colors[k+2]=colors[k+3]=color;
 }
}
}
