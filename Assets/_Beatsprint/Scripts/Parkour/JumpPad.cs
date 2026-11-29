using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class JumpPad : MonoBehaviour {
 public Transform visualRoot;public Vector3 launchDirection=Vector3.forward;
 [Min(1)]public float launchSpeed=8,horizontalImpulse=8,verticalImpulse=12;
 [Min(.1f)]public float cooldown=.6f;[Range(0,.2f)]public float visualPulseStrength=.08f;
 Vector3 rest;float envelope;ParkourSession session;
 void Awake(){if(visualRoot)rest=visualRoot.localScale;}
 void OnTriggerEnter(Collider other)=>Try(other);void OnTriggerStay(Collider other)=>Try(other);
 void Try(Collider other){var motor=other.GetComponentInParent<ParkourMotor>();if(!motor||!motor.advanced||!motor.session.ControlsAllowed)return;
  Vector3 delta=motor.transform.position-transform.position;delta.y=0;
  if(delta.magnitude>.55f||Mathf.Abs(motor.transform.position.y-transform.position.y)>.25f||motor.VerticalSpeed>1.5f)return;
  Vector3 direction=Vector3.ProjectOnPlane(transform.TransformDirection(launchDirection),Vector3.up).normalized;
  if(motor.advanced.TryPad(this,direction*Mathf.Min(launchSpeed,horizontalImpulse),verticalImpulse,cooldown)){session=motor.session;envelope=1;}
 }
 void LateUpdate(){if(!visualRoot||session&&session.Paused)return;if(session&&session.State!=ParkourRunState.Active)envelope=0;envelope=Mathf.MoveTowards(envelope,0,Time.deltaTime*4);visualRoot.localScale=rest*(1+envelope*visualPulseStrength);}
}
}
