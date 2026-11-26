using UnityEngine;
namespace Beatsprint.Parkour {
// Integrates speed along the current surface tangent; cannot reverse an uphill slide.
public static class ParkourSlideDynamics {
 public static Vector3 Step(Vector3 velocity,Vector3 normal,Vector3 wish,ParkourSettings settings,float surfaceFriction,float dt,ref float entryBoost,out float downhill,out float acceleration){
  normal.Normalize();Vector3 tangent=Vector3.ProjectOnPlane(velocity,normal);float speed=tangent.magnitude;
  Vector3 direction=speed>.001f?tangent/speed:Vector3.ProjectOnPlane(wish,normal).normalized;
  Vector3 gravity=Vector3.ProjectOnPlane(Vector3.down*settings.gravity*settings.slideGravityInfluence,normal);
  downhill=Vector3.Dot(direction,Vector3.ProjectOnPlane(Vector3.down,normal));
  float friction=downhill>.01f?settings.slideDownhillFriction:downhill<-.01f?settings.slideUphillFriction:settings.slideFlatFriction;
  float boost=downhill<-.01f?0:Mathf.Min(entryBoost,settings.slideEntryBoost*dt/.12f);entryBoost=Mathf.Max(0,entryBoost-boost);if(downhill<-.01f)entryBoost=0;
  float next=Mathf.Clamp(speed+(Vector3.Dot(gravity,direction)-friction*surfaceFriction)*dt+boost,0,settings.slideMaxSpeed);
  acceleration=(next-speed)/Mathf.Max(.0001f,dt);
  Vector3 desired=Vector3.ProjectOnPlane(wish,normal).normalized;
  if(desired.sqrMagnitude>.1f)direction=Vector3.RotateTowards(direction,desired,settings.slideSteeringStrength*dt,0).normalized;
  return direction*next;
 }
}
}
