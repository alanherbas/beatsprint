using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourOrbitCamera : MonoBehaviour {
 public ParkourMotor motor;public ParkourInput input;public ParkourSession session;public ParkourSettings settings;public Transform cameraTarget;
 public Camera lens;
 float targetYaw,yaw,pitch=20,targetPitch=20,yawVelocity,pitchVelocity,distance,landingKick,idle,collisionDistance,distanceVelocity,advancedRoll;
 Vector3 followVelocity,pivot;
 readonly RaycastHit[] hits=new RaycastHit[24];
 public Vector3 HorizontalForward=>Quaternion.Euler(0,yaw,0)*Vector3.forward;
 public float Yaw=>yaw;
 public float ActualDistance {get;private set;}
 void OnEnable() {if(motor) motor.Landed+=OnLanding;}
 void OnDisable() {if(motor) motor.Landed-=OnLanding;}
 void Start() {if(!settings||!motor||!input||!session){Debug.LogError("Parkour camera missing references.",this);enabled=false;return;}distance=settings.cameraDistance;Snap(motor.transform.eulerAngles.y);}
 void OnLanding(float speed) {landingKick=Mathf.Min(.22f,speed/12*settings.landingCameraImpulse);}
 public void SetAngles(float newYaw,float newPitch,bool instant=false) {targetYaw=newYaw;targetPitch=Mathf.Clamp(newPitch,settings.minimumPitch,settings.maximumPitch);if(instant){yaw=targetYaw;pitch=targetPitch;yawVelocity=pitchVelocity=0;}}
 public void Snap(float heading) {if(!motor || !settings) return;SetAngles(heading,20,true);distance=settings.cameraDistance;pivot=Anchor;followVelocity=Vector3.zero;landingKick=0;Place(1,true);}
 Vector3 Anchor=>motor.transform.position+Vector3.up*Mathf.Min(cameraTarget?cameraTarget.localPosition.y:1.35f,motor.CurrentHeight*.8f);
 void LateUpdate() {
  if(!motor||!settings||!session||session.Paused) return;
  float dt=Time.deltaTime;
  if(session.ControlsAllowed) {
   targetYaw+=input.Look.x*settings.sensitivityX;targetPitch=Mathf.Clamp(targetPitch+input.Look.y*settings.sensitivityY*(settings.invertY?1:-1),settings.minimumPitch,settings.maximumPitch);
   distance=Mathf.Clamp(distance-input.Scroll*.005f,2,10);
   idle=input.Look.sqrMagnitude>.01f?0:idle+dt;
   if(settings.enableAutoRecenter && idle>2 && motor.Speed>1) targetYaw=Mathf.LerpAngle(targetYaw,motor.transform.eulerAngles.y,1-Mathf.Exp(-dt*.8f));
  }
  yaw=Mathf.SmoothDampAngle(yaw,targetYaw,ref yawVelocity,Mathf.Max(.001f,settings.cameraRotationSmoothness));pitch=Mathf.SmoothDampAngle(pitch,targetPitch,ref pitchVelocity,Mathf.Max(.001f,settings.cameraRotationSmoothness));
  pivot=Vector3.SmoothDamp(pivot,Anchor,ref followVelocity,Mathf.Max(.001f,settings.cameraFollowSmoothness));landingKick=Mathf.Lerp(landingKick,0,1-Mathf.Exp(-dt*12));Place(dt,false);
 }
 void Place(float dt,bool snap) {
  if(Physics.CheckSphere(pivot,.22f,settings.environmentMask,QueryTriggerInteraction.Ignore)) {pivot=Anchor;followVelocity=Vector3.zero;}
  Quaternion rotation=Quaternion.Euler(pitch,yaw,0);Vector3 direction=rotation*Vector3.back;
  float allowed=distance;
  int count=Physics.SphereCastNonAlloc(pivot,.22f,direction,hits,distance,settings.environmentMask,QueryTriggerInteraction.Ignore);
  for(int i=0;i<count;i++) allowed=Mathf.Min(allowed,Mathf.Max(.15f,hits[i].distance-.1f));
  if(snap || allowed<collisionDistance){collisionDistance=allowed;distanceVelocity=0;}else collisionDistance=Mathf.SmoothDamp(collisionDistance,allowed,ref distanceVelocity,.15f);
  ActualDistance=collisionDistance;Vector3 desired=pivot+direction*collisionDistance-Vector3.up*landingKick;
  if(Physics.CheckSphere(desired,.18f,settings.environmentMask,QueryTriggerInteraction.Ignore)) desired+=Vector3.up*landingKick;
  transform.position=desired;
  float side=Vector3.Dot(motor.Velocity,Vector3.Cross(Vector3.up,HorizontalForward))/Mathf.Max(1,settings.sprintSpeed);
  advancedRoll=Mathf.Lerp(advancedRoll,motor.advanced?motor.advanced.CameraRoll:0,snap?1:1-Mathf.Exp(-dt*8));
  transform.rotation=rotation*Quaternion.Euler(0,0,-side*settings.cameraTiltIntensity+advancedRoll);
  if(lens) lens.fieldOfView=Mathf.Lerp(lens.fieldOfView,Mathf.Lerp(settings.cameraFov,settings.sprintFov,Mathf.InverseLerp(settings.runSpeed,settings.sprintSpeed,motor.Speed))+motor.SlideFeedback*1.5f,snap?1:1-Mathf.Exp(-dt*5));
 }
}
}
