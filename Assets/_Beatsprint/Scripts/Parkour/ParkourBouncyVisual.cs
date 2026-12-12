using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourBouncyVisual : MonoBehaviour {
 public ParkourMotor motor;public Transform visualRoot;public ParticleSystem landingDust;
 [Range(0,.3f)] public float squash=.16f,stretch=.13f;
 [Range(0,15)] public float leanDegrees=7;
 [Min(1)] public float recovery=13;
 [Min(.5f)] public float visualStandingHeight=2.12f;
 public bool articulatedCrouch;float bounce;
 [Header("Damped landing response — visual only")]
 [Range(.1f,.32f)] public float landingSquash=.25f;
 [Range(8,22)] public float landingDamping=13;
 [Range(2,5)] public float landingFrequency=3.2f;
 [Range(3,8)] public float softLandingSpeed=5;
 [Range(9,18)] public float hardLandingSpeed=12;
 float landingAge=10,landingAmplitude,jumpAge=10;
 public float LandingResponse=>landingAge<.5f?-landingAmplitude*Mathf.Exp(-landingDamping*landingAge)*Mathf.Cos(2*Mathf.PI*landingFrequency*landingAge):0;
 float musicalAccent;
 bool dustPaused;
 public void Accent(float strength){musicalAccent=Mathf.Max(musicalAccent,Mathf.Clamp(strength,0,.08f));}
 void Start() {if(landingDust){var main=landingDust.main;main.loop=true;main.simulationSpace=ParticleSystemSimulationSpace.World;landingDust.Play();}}
 void OnEnable() {if(motor){motor.Jumped+=OnJump;motor.Landed+=OnLand;if(motor.session){motor.session.Died+=OnDeath;motor.session.GameOver+=ResetVisual;motor.session.Respawned+=ResetVisual;}}}
 void OnDisable() {if(motor){motor.Jumped-=OnJump;motor.Landed-=OnLand;if(motor.session){motor.session.Died-=OnDeath;motor.session.GameOver-=ResetVisual;motor.session.Respawned-=ResetVisual;}}ResetVisual();}
 void ResetVisual(){bounce=musicalAccent=landingAmplitude=0;landingAge=jumpAge=10;if(landingDust)landingDust.Clear();if(visualRoot){visualRoot.localScale=Vector3.one;visualRoot.localRotation=Quaternion.identity;}}
 void OnDeath() {landingAmplitude=squash*1.5f;landingAge=0;jumpAge=10;bounce=-landingAmplitude;if(landingDust) landingDust.Emit(9);}
 void OnJump() {landingAmplitude=0;landingAge=10;jumpAge=0;bounce=stretch;}
 void OnLand(float speed) {landingAmplitude=landingSquash*Mathf.Lerp(.45f,1.1f,Mathf.InverseLerp(softLandingSpeed,hardLandingSpeed,speed));landingAge=0;jumpAge=10;bounce=-landingAmplitude;if(landingDust) landingDust.Emit(Mathf.Clamp((int)speed,3,12));}
 void LateUpdate() {
  if(!motor||!visualRoot)return;
  if(motor.session && motor.session.Paused){if(landingDust && !dustPaused){landingDust.Pause();dustPaused=true;}return;}
  if(dustPaused){if(landingDust)landingDust.Play();dustPaused=false;}
  float dt=Time.deltaTime;landingAge+=dt;jumpAge+=dt;bounce=LandingResponse+stretch*Mathf.Exp(-Mathf.Max(1,recovery)*jumpAge);musicalAccent*=Mathf.Exp(-dt*16);
  float weight=Mathf.InverseLerp(motor.settings.standingHeight,motor.settings.crouchingHeight,motor.CurrentHeight);
  float crouch=articulatedCrouch?Mathf.Lerp(1,.92f,weight):Mathf.Lerp(1,Mathf.Min(1,(motor.settings.crouchingHeight-.04f)/visualStandingHeight),weight);
  float accent=bounce>=0?musicalAccent:-musicalAccent;
  Vector3 desired=new Vector3(1-(bounce+accent)*.5f,crouch*(1+bounce+accent),1-(bounce+accent)*.5f);
  desired.y=Mathf.Clamp(desired.y,crouch*.70f,crouch*1.18f);desired.x=desired.z=Mathf.Clamp(desired.x,.89f,1.15f);visualRoot.localScale=desired;
  Vector3 local=motor.transform.InverseTransformDirection(motor.Velocity)/Mathf.Max(1,motor.settings.sprintSpeed);
  local+=motor.transform.InverseTransformDirection(motor.WishDirection)*(.12f*(1-Mathf.Clamp01(motor.Speed/motor.settings.runSpeed)));
  float slide=motor.State==ParkourMotionState.Sliding?-12:0;
  float wallLean=motor.advanced&&motor.advanced.IsWallRunning?motor.advanced.CameraRoll*2.5f:0;float hang=motor.advanced&&motor.advanced.IsZiplining?-8:0;
  var targetRotation=articulatedCrouch&&weight>.2f?Quaternion.identity:Quaternion.Euler(local.z*leanDegrees+slide+hang,0,-local.x*leanDegrees+wallLean);visualRoot.localRotation=Quaternion.Slerp(visualRoot.localRotation,targetRotation,1-Mathf.Exp(-dt*10));
 }
}
}
