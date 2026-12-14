using UnityEngine;using UnityEngine.UI;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed class BeatEdgeVignette:MaskableGraphic {
 public ParkourSession session;RhythmActionEvaluator rhythm;float strength,action;float lastValue;
 protected override void Start(){base.Start();raycastTarget=false;if(session){session.motor.Jumped+=Kick;session.motor.Landed+=Land;rhythm=session.motor.GetComponent<RhythmActionEvaluator>();if(rhythm)rhythm.Evaluated+=Judge;}}
 void Judge(ParkourRhythmResult result){if(result.grade==ParkourRhythmGrade.Perfect)action=Mathf.Max(action,.45f);}
 void Kick(){action=.25f;}void Land(float speed){action=Mathf.Clamp01(speed/20)*.35f;}
 void Update(){if(!session)return;var options=GameFlowController.Instance.Saves.Data.options;float danger=session.settings.enableChaseZone?1-Mathf.InverseLerp(3,18,session.chase.Lead):0;float pulse=session.clock.IsPlaying?Mathf.Exp(-(float)session.clock.BeatPhase*10):0;action=Mathf.MoveTowards(action,0,Time.unscaledDeltaTime*3);strength=session.ControlsAllowed&&!options.reducedFlashes?ArtPresentationSettings.Current.whiteBeatVignette*options.visualIntensity*(pulse+action)*(1-danger):0;if(Mathf.Abs(strength-lastValue)>.001f){lastValue=strength;SetVerticesDirty();}}
 protected override void OnPopulateMesh(VertexHelper v){v.Clear();var r=rectTransform.rect;float width=Mathf.Min(r.width,r.height)*.055f;Vector2[] a={new Vector2(r.xMin,r.yMin),new Vector2(r.xMax,r.yMin),new Vector2(r.xMax,r.yMax),new Vector2(r.xMin,r.yMax)};Vector2[] b={a[0]+Vector2.one*width,a[1]+new Vector2(-width,width),a[2]-Vector2.one*width,a[3]+new Vector2(width,-width)};for(int i=0;i<4;i++)v.AddVert(a[i],new Color(1,1,1,strength),Vector2.zero);for(int i=0;i<4;i++)v.AddVert(b[i],new Color(1,1,1,0),Vector2.zero);for(int i=0;i<4;i++){int j=(i+1)%4;v.AddTriangle(i,j,j+4);v.AddTriangle(i,j+4,i+4);}}
 protected override void OnDestroy(){if(session&&session.motor){session.motor.Jumped-=Kick;session.motor.Landed-=Land;}if(rhythm)rhythm.Evaluated-=Judge;base.OnDestroy();}
}
}
