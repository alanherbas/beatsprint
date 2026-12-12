using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public struct ParkourRouteMotion {
 public Vector3 from,to;public ParkourRouteFrame before,after;public double startTime,endTime;
 public double At(float u)=>startTime+(endTime-startTime)*Mathf.Clamp01(u);
}
[DefaultExecutionOrder(80)]
public sealed class ParkourProgress : MonoBehaviour {
 public ParkourRoute route;public ParkourMotor motor;public ParkourSession session;
 public float Distance {get;private set;}public float Furthest {get;private set;}
 public ParkourRouteFrame Frame {get;private set;}
 public event Action<ParkourRouteMotion> Traversed;
 Vector3 lastPosition;double lastSongTime;bool ready;
 void OnEnable(){if(motor)motor.Traversed+=ObserveMotion;}
 void OnDisable(){if(motor)motor.Traversed-=ObserveMotion;}
 public void ResetAt(float distance,Vector3 position,int segment=-1){route.Rebuild();Distance=Mathf.Clamp(distance,0,route.Length);Furthest=Distance;Frame=route.Evaluate(Distance);if(segment>=0&&route.graph&&route.graph.Ready&&segment<route.graph.Data.edges.Count){var edge=route.graph.Data.edges[segment];Frame=new ParkourRouteFrame{segment=segment,distance=Distance,position=position,tangent=(edge.points[1]-edge.points[0]).normalized};}lastPosition=position;lastSongTime=session&&session.clock?session.clock.MusicTime:0;ready=true;}
 public void ObserveMotion(Vector3 from,Vector3 to){
  if(!ready||!motor||!route||!session)return;if(!session.ControlsAllowed){lastPosition=to;lastSongTime=session.clock?session.clock.MusicTime:0;return;}
  double now=session.clock.MusicTime;float travelled=Vector3.Distance(lastPosition,to);if(travelled<.000001f){lastSongTime=now;return;}
  var before=Frame;Frame=route.Project(to,Frame.segment,Distance,travelled*2+.01f);Distance=Frame.distance;Furthest=Mathf.Max(Furthest,Distance);
  var sample=new ParkourRouteMotion{from=lastPosition,to=to,before=before,after=Frame,startTime=Math.Min(lastSongTime,now),endTime=now};lastPosition=to;lastSongTime=now;Traversed?.Invoke(sample);
 }
 void LateUpdate(){if(motor)ObserveMotion(lastPosition,motor.transform.position);}
}
}
