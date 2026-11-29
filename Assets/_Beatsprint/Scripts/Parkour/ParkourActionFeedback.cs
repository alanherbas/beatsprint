using UnityEngine;
namespace Beatsprint.Parkour {
// One bounded pool, allocated once. Nothing here can move the physics root.
public sealed class ParkourActionFeedback : MonoBehaviour {
 public RhythmActionEvaluator evaluator;public ParkourSession session;public ParkourBouncyVisual bouncy;
 public ParkourRhythmFeelSettings settings;public Material effectMaterial;
 [Range(2,12)] public int ringPoolSize=6;
 struct Ring {public LineRenderer line;public Vector3 center;public float age,strength;public Color color;public bool active;}
 Ring[] rings;LineRenderer[] slideLines;int cursor;float flash;
 public float EmissionAccent=>flash;
 public int EffectsPlayed {get;private set;}public int ActiveRings {get;private set;}
 public int PoolObjectCount=>rings==null?0:rings.Length+2;
 void OnEnable(){if(evaluator)evaluator.Evaluated+=OnAction;if(session){session.Respawned+=ResetEffects;session.Died+=ResetEffects;session.Finished+=ResetEffects;session.GameOver+=ResetEffects;}}
 void OnDisable(){if(evaluator)evaluator.Evaluated-=OnAction;if(session){session.Respawned-=ResetEffects;session.Died-=ResetEffects;session.Finished-=ResetEffects;session.GameOver-=ResetEffects;}ResetEffects();}
 LineRenderer CreateLine(string label,int points,float width){
  var go=new GameObject(label);go.transform.SetParent(transform,false);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=effectMaterial;
  line.useWorldSpace=true;line.positionCount=points;line.startWidth=line.endWidth=width;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;line.enabled=false;return line;
 }
 void Start(){
  if(!settings||!evaluator||!session||!effectMaterial){Debug.LogError("Parkour action feedback is missing bindings.",this);enabled=false;return;}
  rings=new Ring[Mathf.Clamp(ringPoolSize,2,12)];for(int i=0;i<rings.Length;i++){rings[i].line=CreateLine("Pooled musical ring "+i,33,.035f);}
  slideLines=new[]{CreateLine("Slide streak L",2,.045f),CreateLine("Slide streak R",2,.045f)};
 }
 void OnAction(ParkourRhythmResult action){
  if(rings==null)return;EffectsPlayed++;
  float multiplier=action.grade==ParkourRhythmGrade.Perfect?settings.perfectMultiplier:action.grade==ParkourRhythmGrade.Good?settings.goodMultiplier:1;
  multiplier=Mathf.Clamp(multiplier,1,1.5f);Color color=action.grade==ParkourRhythmGrade.Perfect?settings.perfectColor:action.grade==ParkourRhythmGrade.Good?settings.goodColor:settings.freeColor;
  int slot=cursor++%rings.Length;rings[slot].active=true;rings[slot].age=0;rings[slot].center=transform.position+Vector3.up*.06f;rings[slot].strength=Mathf.Clamp(action.magnitude,.5f,1.3f)*multiplier;rings[slot].color=color;rings[slot].line.enabled=true;
  flash=Mathf.Max(flash,settings.emissionAccent*multiplier);
  if(bouncy){bouncy.Accent((multiplier-1)*.12f+(action.action==ParkourRhythmAction.Bounce?.05f:0));
   if(bouncy.landingDust && action.action!=ParkourRhythmAction.Landing)bouncy.landingDust.Emit(action.action==ParkourRhythmAction.Jump?4:3);}
 }
 public void ResetEffects(){flash=0;ActiveRings=0;cursor=0;if(rings!=null)for(int i=0;i<rings.Length;i++){rings[i].active=false;rings[i].line.enabled=false;}if(slideLines!=null)foreach(var line in slideLines)line.enabled=false;}
 void LateUpdate(){
  if(!settings||!session||!session.ControlsAllowed)return;float dt=Time.deltaTime;flash*=Mathf.Exp(-dt/Mathf.Max(.03f,settings.pulseDecay));ActiveRings=0;
  if(rings!=null)for(int i=0;i<rings.Length;i++){
   if(!rings[i].active)continue;var ring=rings[i];ring.age+=dt;float t=ring.age/Mathf.Clamp(settings.ringDuration,.15f,.8f);
   if(t>=1){ring.active=false;ring.line.enabled=false;}else{
    ActiveRings++;float radius=(.14f+(1-(1-t)*(1-t))*Mathf.Clamp(settings.ringRadius,.2f,1.5f))*ring.strength;
    Color color=ring.color;color.a=(1-t)*(1-t)*.75f;ring.line.startColor=ring.line.endColor=color;
    for(int p=0;p<=32;p++){float angle=p*Mathf.PI/16;ring.line.SetPosition(p,ring.center+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*radius);}
   }rings[i]=ring;
  }
  if(slideLines!=null)for(int i=0;i<2;i++){
   var line=slideLines[i];line.enabled=session.motor.State==ParkourMotionState.Sliding;
   if(line.enabled){float pressure=session.motor.SlideFeedback;Vector3 point=transform.position+Vector3.up*.12f+transform.right*(i==0?-.3f:.3f);line.SetPosition(0,point);line.SetPosition(1,point-transform.forward*Mathf.Clamp(session.motor.Speed*.09f*(1+pressure*.3f),.2f,1.1f));var start=settings.freeColor;start.a=Mathf.Clamp01(start.a*(1+pressure*.15f));line.startColor=start;var end=start;end.a=0;line.endColor=end;}
  }
 }
}
}
