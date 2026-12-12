using System;
using UnityEngine;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(250)]
[RequireComponent(typeof(BoxCollider))]
public sealed class ParkourFinishDetector:MonoBehaviour {
 public ParkourSession session;public ParkourFinishVolume Volume {get;private set;}
 public int TriggerObservations {get;private set;}public int SweptEntries {get;private set;}public int AcceptedArrivals {get;private set;}public double LastSongTime {get;private set;}public float LastRouteDistance {get;private set;}public string LastSource {get;private set;}
 bool bound,requested,history;Vector3 previous;double previousTime;
 public static void EnsureBound(ParkourSession s){ParkourTrigger found=null;foreach(var trigger in UnityEngine.Object.FindObjectsByType<ParkourTrigger>()){if(trigger.session!=s||trigger.kind!=ParkourTriggerKind.Finish)continue;if(found)throw new InvalidOperationException("Multiple active finish volumes for one session.");found=trigger;}if(!found)throw new InvalidOperationException("Session has no active finish volume.");var detector=found.GetComponent<ParkourFinishDetector>();if(!detector)detector=found.gameObject.AddComponent<ParkourFinishDetector>();detector.Configure(s);s.finishDetector=detector;}
 public void Configure(ParkourSession s){Unbind();session=s;s.progress.route.Rebuild();var graph=s.progress.route.graph;if(graph&&graph.Ready){if(!ParkourFinishVolume.TryCreate(graph.Data,out var volume,out var reason))throw new InvalidOperationException("Invalid finish: "+reason);Volume=volume;}else{var box=GetComponent<BoxCollider>();var frame=s.progress.route.Evaluate(s.progress.route.Length);Volume=new ParkourFinishVolume{origin=new Vector3(transform.position.x,frame.position.y,transform.position.z),rotation=transform.rotation,center=Vector3.up*1.9f,size=new Vector3(box.size.x*transform.lossyScale.x,4.1f,Mathf.Max(2,box.size.z*transform.lossyScale.z)),module=-1};}s.finishDetector=this;Bind();ResetAttempt();}
 void OnEnable(){Bind();}void OnDisable(){Unbind();}
 void Bind(){if(bound||!session)return;session.progress.Traversed+=Moved;session.Respawned+=ResetAttempt;bound=true;}
 void Unbind(){if(!bound)return;if(session){session.progress.Traversed-=Moved;session.Respawned-=ResetAttempt;}bound=false;}
 void ResetAttempt(){requested=history=false;}
 void Moved(ParkourRouteMotion sample){Check(sample.from,sample.to,sample.startTime,sample.endTime,sample.before,sample.after,"sweep");previous=sample.to;previousTime=sample.endTime;history=true;}
 public void ObserveTrigger(){TriggerObservations++;CheckCurrent();}
 public void CheckCurrent(){if(!session)return;double now=session.clock.MusicTime;var p=session.motor.transform.position;Check(history?previous:p,p,history?previousTime:now,now,session.progress.Frame,session.progress.Frame,"trigger/position");previous=p;previousTime=now;history=true;}
 void LateUpdate(){if(!session||session.State!=ParkourRunState.Active||session.Paused){history=false;return;}CheckCurrent();}
 void Check(Vector3 from,Vector3 to,double start,double end,ParkourRouteFrame before,ParkourRouteFrame after,string source){
  if(requested||!session||session.State!=ParkourRunState.Active||session.Paused||!Volume.Sweep(from,to,out float u))return;
  Vector3 crossing=Vector3.Lerp(from,to,u);var graph=session.progress.route.graph;
  if(graph&&graph.Ready){
   // A real final landing surface is authoritative even if the route cursor lagged behind.
   // Include roofs: crossing a different floor above the finish must never count as an arrival.
   ParkourSolid surface=null;float top=float.NegativeInfinity;
   foreach(var solid in graph.Data.solids)if(ParkourGraphGeometry.Top(solid,crossing,out float y,0,false)&&y<=crossing.y+.2f&&y>top){surface=solid;top=y;}
   if(surface==null||!surface.walkable||surface.module!=Volume.module||Mathf.Abs(top-Volume.origin.y)>.2f)return;
  }else{
   if(!Physics.Raycast(crossing+Vector3.up*.2f,Vector3.down,out var hit,Volume.size.y+.5f,~0,QueryTriggerInteraction.Ignore)||Mathf.Abs(hit.point.y-Volume.origin.y)>.2f)return;
  }
  LastSongTime=start+(end-start)*u;LastRouteDistance=session.progress.Distance;LastSource=source;if(!session.RegisterArrival(LastSongTime))return;requested=true;SweptEntries++;AcceptedArrivals++;
 }
}
}
