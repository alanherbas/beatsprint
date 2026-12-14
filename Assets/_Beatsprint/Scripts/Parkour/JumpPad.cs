using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class JumpPad : MonoBehaviour {
 public Transform visualRoot;public Vector3 launchDirection=Vector3.forward;
 [Min(1)]public float launchSpeed=8,horizontalImpulse=8,verticalImpulse=12;
 [Min(.1f)]public float cooldown=.6f;[Range(0,.2f)]public float visualPulseStrength=.08f;
 [Min(.1f)]public float footprintRadius=.9f;[Range(.05f,.5f)]public float footClearance=.28f;
 Vector3 rest=Vector3.one;float envelope;ParkourSession session;ParkourMotor observed;Renderer surface;MaterialPropertyBlock glow;
 void Start(){if(visualRoot){rest=visualRoot.localScale;surface=visualRoot.GetComponent<Renderer>();glow=new MaterialPropertyBlock();}var box=GetComponent<BoxCollider>();if(box&&box.isTrigger){box.size=new Vector3(footprintRadius*2,2,footprintRadius*2);box.center=Vector3.up*.85f;}Connect();}
 void OnEnable(){Connect();}
 void Connect(){if(observed)return;observed=FindAnyObjectByType<ParkourMotor>();if(observed)observed.Traversed+=Swept;}
 void OnDisable(){if(observed)observed.Traversed-=Swept;observed=null;}
 void OnTriggerEnter(Collider other)=>Try(other);void OnTriggerStay(Collider other)=>Try(other);
 void Try(Collider other){var motor=other.GetComponentInParent<ParkourMotor>();if(motor)TryContact(motor,motor.transform.position,motor.transform.position);}
 void Swept(Vector3 before,Vector3 after){if(observed)TryContact(observed,before,after);}
 // Triggers and swept feet share the visible footprint, including capsule radius.
 public bool TryContact(ParkourMotor motor,Vector3 before,Vector3 after){
  if(!isActiveAndEnabled||!motor||!motor.advanced||!motor.session||!motor.session.ControlsAllowed||motor.VerticalSpeed>1.5f)return false;
  Vector3 a=transform.InverseTransformPoint(before),b=transform.InverseTransformPoint(after),delta=b-a;
  float planar=delta.x*delta.x+delta.z*delta.z,t=planar>.000001f?Mathf.Clamp01(-(a.x*delta.x+a.z*delta.z)/planar):0;
  if(Mathf.Abs(delta.y)>.001f&&a.y>0&&b.y<=0)t=Mathf.Clamp01(-a.y/delta.y);
  Vector3 feet=Vector3.Lerp(a,b,t);float radius=footprintRadius+motor.settings.radius/Mathf.Max(.01f,transform.lossyScale.x);
  if(feet.x*feet.x+feet.z*feet.z>radius*radius||Mathf.Abs(feet.y)>footClearance+motor.Body.skinWidth)return false;
  Vector3 direction=Vector3.ProjectOnPlane(transform.TransformDirection(launchDirection),Vector3.up).normalized;
  if(!motor.advanced.TryPad(this,direction*Mathf.Min(launchSpeed,horizontalImpulse),verticalImpulse,cooldown))return false;
  session=motor.session;envelope=1;return true;
 }
 void LateUpdate(){if(!visualRoot||session&&session.Paused)return;if(session&&session.State!=ParkourRunState.Active)envelope=0;envelope=Mathf.MoveTowards(envelope,0,Time.deltaTime*4);visualRoot.localScale=rest*(1+envelope*visualPulseStrength);if(surface){surface.GetPropertyBlock(glow);glow.SetColor("_BaseColor",new Color(.5f,1,.03f));glow.SetColor("_EmissionColor",new Color(.5f,1,.03f)*(.5f+Shader.GetGlobalFloat("_BSNightAmount")*4+envelope*2));surface.SetPropertyBlock(glow);}}
}
}
