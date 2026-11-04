using UnityEngine;
namespace Beatsprint {
public sealed class FollowCamera : MonoBehaviour {
 [SerializeField] Transform target;
 [SerializeField] Vector3 offset=new Vector3(0,5.8f,-9);
 [SerializeField, Min(.01f)] float damping=.14f;
 [SerializeField, Min(.01f)] float turnDamping=.18f;
 [SerializeField, Range(0,1)] float laneFollow=.25f;
 [SerializeField, Min(.05f)] float collisionRadius=.25f;
 [SerializeField] LayerMask collisionMask=~0;
 Vector3 velocity;
 Quaternion heading;
 RunnerMotor motor;
 readonly RaycastHit[] hits=new RaycastHit[24];
 public void Configure(Transform runner) { target=runner; motor=target?target.GetComponent<RunnerMotor>():null; }
 void Resolve() { if(target && !motor) motor=target.GetComponent<RunnerMotor>(); }
 Vector3 Anchor => motor?motor.PathFrame.At(motor.LateralOffset*laneFollow):target.position;
 Quaternion DesiredHeading => motor?motor.PathFrame.Rotation:Quaternion.Euler(0,target.eulerAngles.y,0);
 public void Snap() {
  if(!target) return;
  Resolve(); heading=DesiredHeading;
  transform.position=Anchor+heading*offset;
  transform.rotation=heading*Quaternion.Euler(24,0,0); velocity=Vector3.zero;
 }
 void LateUpdate() {
  if(!target) return;
  Resolve(); if(motor && motor.MotionPaused) return;
  heading=Quaternion.Slerp(heading,DesiredHeading,1-Mathf.Exp(-Time.deltaTime/turnDamping));
  var desired=Vector3.SmoothDamp(transform.position,Anchor+heading*offset,ref velocity,damping);
  var origin=target.position+Vector3.up*1.5f;
  var delta=desired-origin; float distance=delta.magnitude;
  if(distance>.001f) {
   int count=Physics.SphereCastNonAlloc(origin,collisionRadius,delta/distance,hits,distance,collisionMask,QueryTriggerInteraction.Ignore);
   float allowed=distance;
   for(int i=0;i<count;i++) {
    var hit=hits[i];
    if(hit.transform==target || hit.transform.IsChildOf(target)) continue;
    allowed=Mathf.Min(allowed,Mathf.Max(.1f,hit.distance-.1f));
   }
   if(allowed<distance) { desired=origin+delta/distance*allowed; velocity=Vector3.zero; }
  }
  desired.y=Mathf.Max(desired.y,(motor?motor.PathFrame.Center.y:0)+collisionRadius+.1f);
  transform.SetPositionAndRotation(desired,heading*Quaternion.Euler(24,0,0));
 }
}}
