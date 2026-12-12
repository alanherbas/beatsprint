using UnityEngine;
using UnityEngine.Rendering;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Parkour {
// Presentation only. The consumed-progress rule remains in ChaseZoneController.
public sealed class ChaseWarningSignals:MonoBehaviour {
 [Min(5),Tooltip("Route metres at which anticipation begins.")]public float warningDistance=40;
 [Range(0,1)]public float visualIntensity=.65f;
 [Min(.05f)]public float transitionSeconds=.45f;
 [Min(10),Tooltip("Both route lead and spatial rendering budget, in metres.")]public float maximumDisplayDistance=100;
 [Range(0,1)]public float soundIntensity=.35f;
 public bool reduceMotion;
 public bool showGroundRim=true;
 public float Approach {get;private set;}public string Status {get;private set;}="Barrera: margen amplio";
 ChaseZoneController chase;ParkourActionAudio audioFeedback;LineRenderer rim;Material material;readonly Vector3[] corners=new Vector3[5];double lastCue=-100;int statusKey=int.MinValue;
 public bool RimVisible=>rim&&rim.enabled;
 public void Initialize(ChaseZoneController owner){chase=owner;audioFeedback=owner.session.motor.GetComponent<ParkourActionAudio>();}
 public void ResetSignals(){Approach=0;lastCue=-100;statusKey=int.MinValue;Status="Barrera: margen amplio";if(rim)rim.enabled=false;}
 public static float Target(float lead,float warning)=>Mathf.Clamp01(1-Mathf.Max(0,lead)/Mathf.Max(1,warning));
 public void Refresh(ParkourRouteFrame frontier){
  if(!chase||!chase.session)return;var session=chase.session;bool enabled=chase.settings.enableChaseZone;float target=enabled?Target(chase.Lead,warningDistance):0;
  Approach=Mathf.MoveTowards(Approach,target,Time.deltaTime/Mathf.Max(.05f,transitionSeconds));
  bool danger=chase.Lead<=Mathf.Max(chase.settings.dangerDistance,chase.CurrentSpeed*1.5f);
  string level=!enabled?"Barrera desactivada":danger?"BARRERA MUY CERCA":target>0?"Barrera: se aproxima":"Barrera: margen amplio";
  int direction=target>0?DirectionIndex(frontier):0,key=(enabled?(danger?2:target>0?1:0):-1)*16+direction;if(key!=statusKey){statusKey=key;Status=level+(target>0?" · "+DirectionLabel(direction):"");}
  // Notices are independent of whether the actual frontier is hidden by a building or another floor.
  if(session.ControlsAllowed&&target>.02f&&soundIntensity>0){double now=session.clock.MusicTime;float interval=Mathf.Lerp(2.6f,.7f,Approach);if(now-lastCue>=interval){lastCue=now;if(audioFeedback)audioFeedback.PlayCue(ParkourSound.Good,soundIntensity*Mathf.Lerp(.35f,1,Approach));}}
  DrawRim(showGroundRim&&session.ControlsAllowed&&Approach>.01f,session.clock.MusicTime);
 }
 int DirectionIndex(ParkourRouteFrame frontier){var session=chase.session;Vector3 delta=frontier.position-session.motor.transform.position;int vertical=delta.y<-2?4:delta.y>2?8:0;var flat=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;Vector3 forward=session.view.HorizontalForward;float dot=Vector3.Dot(flat,forward);return vertical+(dot>.6f?0:dot<-.6f?1:Vector3.Dot(flat,Vector3.Cross(Vector3.up,forward))>0?2:3);}
 static readonly string[] Directions={"DELANTE","ATRÁS","DERECHA","IZQUIERDA"};
 static string DirectionLabel(int code)=>(code>=8?"ARRIBA · ":code>=4?"DEBAJO · ":"")+Directions[code%4];
 void DrawRim(bool show,double songTime){
  var graph=chase.progress.route.graph;if(!show||!graph||!graph.Ready){if(rim)rim.enabled=false;return;}
  var r=graph.Data;var feet=chase.session.motor.transform.position;int module=r.edges[chase.progress.Frame.segment].module;ParkourSolid floor=null;float top=float.NegativeInfinity;
  foreach(var s in r.solids)if(s.module==module&&ParkourGraphGeometry.Top(s,feet,out float y)&&y<=feet.y+.2f&&feet.y-y<3&&y>top){top=y;floor=s;}
  if(floor==null){if(rim)rim.enabled=false;return;}
  if(!rim){var shader=Resources.Load<Shader>("ChaseOutline");if(!shader){Debug.LogError("Chase warning shader missing.",this);return;}material=new Material(shader){name="Chase route warning"};material.SetFloat("_ZTest",(float)CompareFunction.LessEqual);var go=new GameObject("Local route warning (no collider)");go.transform.SetParent(transform,false);rim=go.AddComponent<LineRenderer>();rim.useWorldSpace=true;rim.sharedMaterial=material;rim.positionCount=5;rim.widthMultiplier=.055f;rim.shadowCastingMode=ShadowCastingMode.Off;rim.receiveShadows=false;}
  var local=Quaternion.Inverse(floor.rotation)*(new Vector3(feet.x,top,feet.z)-floor.center);float hx=Mathf.Min(2,floor.size.x*.5f-.08f),hz=Mathf.Min(2,floor.size.z*.5f-.08f);float cx=Mathf.Clamp(local.x,-floor.size.x*.5f+hx,floor.size.x*.5f-hx),cz=Mathf.Clamp(local.z,-floor.size.z*.5f+hz,floor.size.z*.5f-hz);
  for(int i=0;i<5;i++){int j=i%4;corners[i]=floor.center+floor.rotation*new Vector3(cx+(j==0||j==3?-hx:hx),floor.size.y*.5f+.035f,cz+(j<2?-hz:hz));}rim.SetPositions(corners);
  bool reduced=reduceMotion||(Beatsprint.Game.GameFlowController.Instance&&Beatsprint.Game.GameFlowController.Instance.Saves.Data.options.reducedMotion);float pulse=reduced?1:1+.08f*Mathf.Sin((float)(songTime*2*System.Math.PI*.45));material.SetColor("_BaseColor",new Color(1,.22f,.4f,visualIntensity*Approach*.45f*pulse));rim.enabled=true;
 }
 void OnDestroy(){if(rim)Destroy(rim.gameObject);if(material)Destroy(material);}
}
}
