using UnityEngine;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(80)]
public sealed class ParkourProgress : MonoBehaviour {
 public ParkourRoute route;public ParkourMotor motor;public ParkourSession session;
 public float Distance {get;private set;}public float Furthest {get;private set;}
 public ParkourRouteFrame Frame {get;private set;}
 Vector3 lastPosition;
 public void ResetAt(float distance,Vector3 position) {route.Rebuild();Distance=Mathf.Clamp(distance,0,route.Length);Furthest=Distance;Frame=route.Evaluate(Distance);lastPosition=position;}
 void LateUpdate() {
  if(!motor||!route||!session||!session.ControlsAllowed) return;
  Vector3 point=motor.transform.position;float travelled=Vector3.Distance(point,lastPosition);lastPosition=point;
  if(travelled<.00001f) return;
  Frame=route.Project(point,Frame.segment,Distance,travelled*2);Distance=Frame.distance;Furthest=Mathf.Max(Furthest,Distance);
 }
}
}
