using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourBouncyVisual : MonoBehaviour {
 public ParkourMotor motor;public Transform visualRoot;public ParticleSystem landingDust;
 [Range(0,.3f)] public float squash=.16f,stretch=.13f;
 [Range(0,15)] public float leanDegrees=7;
 [Min(1)] public float recovery=13;
 [Min(.5f)] public float visualStandingHeight=2.12f;
 float bounce;
 float musicalAccent;
 bool dustPaused;
 public void Accent(float strength){musicalAccent=Mathf.Max(musicalAccent,Mathf.Clamp(strength,0,.08f));}
 void Start() {if(landingDust){var main=landingDust.main;main.loop=true;main.simulationSpace=ParticleSystemSimulationSpace.World;landingDust.Play();}}
 void OnEnable() {if(motor){motor.Jumped+=OnJump;motor.Landed+=OnLand;if(motor.session){motor.session.Died+=OnDeath;motor.session.Respawned+=ResetVisual;}}}
 void OnDisable() {if(motor){motor.Jumped-=OnJump;motor.Landed-=OnLand;if(motor.session){motor.session.Died-=OnDeath;motor.session.Respawned-=ResetVisual;}}ResetVisual();}
 void ResetVisual(){bounce=musicalAccent=0;if(landingDust)landingDust.Clear();if(visualRoot){visualRoot.localScale=Vector3.one;visualRoot.localRotation=Quaternion.identity;}}
 void OnDeath() {bounce=-squash*1.5f;if(landingDust) landingDust.Emit(9);}
 void OnJump() {bounce=stretch;}
 void OnLand(float speed) {bounce=-squash*Mathf.Clamp(speed/9,.3f,1.3f);if(landingDust) landingDust.Emit(Mathf.Clamp((int)speed,3,9));}
 void LateUpdate() {
  if(!motor||!visualRoot)return;
  if(motor.session && motor.session.Paused){if(landingDust && !dustPaused){landingDust.Pause();dustPaused=true;}return;}
  if(dustPaused){if(landingDust)landingDust.Play();dustPaused=false;}
  float dt=Time.deltaTime;bounce=Mathf.Lerp(bounce,0,1-Mathf.Exp(-recovery*dt));musicalAccent*=Mathf.Exp(-dt*16);
  float weight=Mathf.InverseLerp(motor.settings.standingHeight,motor.settings.crouchingHeight,motor.CurrentHeight);
  float crouch=Mathf.Lerp(1,Mathf.Min(1,(motor.settings.crouchingHeight-.04f)/visualStandingHeight),weight);
  float accent=bounce>=0?musicalAccent:-musicalAccent;
  Vector3 desired=new Vector3(1-(bounce+accent)*.5f,crouch*(1+bounce+accent),1-(bounce+accent)*.5f);
  visualRoot.localScale=Vector3.Lerp(visualRoot.localScale,desired,1-Mathf.Exp(-dt*22));
  Vector3 local=motor.transform.InverseTransformDirection(motor.Velocity)/Mathf.Max(1,motor.settings.sprintSpeed);
  local+=motor.transform.InverseTransformDirection(motor.WishDirection)*(.12f*(1-Mathf.Clamp01(motor.Speed/motor.settings.runSpeed)));
  float slide=motor.State==ParkourMotionState.Sliding?-12:0;
  visualRoot.localRotation=Quaternion.Slerp(visualRoot.localRotation,Quaternion.Euler(local.z*leanDegrees+slide,0,-local.x*leanDegrees),1-Mathf.Exp(-dt*10));
 }
}
}
