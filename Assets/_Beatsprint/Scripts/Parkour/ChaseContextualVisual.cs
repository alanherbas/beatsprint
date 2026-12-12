using UnityEngine;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Parkour {
// Presentation only: disabling this component or its renderers cannot change the lethal frontier.
[DefaultExecutionOrder(200)]
public sealed class ChaseContextualVisual:MonoBehaviour {
 ChaseZoneController chase;Renderer surface;ChaseWallOutline outline;MaterialPropertyBlock block;float alpha;int edge=-1,refreshedFrame=-1;
 public ChaseWarningSignals Warnings {get;private set;}
 public bool Shown {get;private set;}public float Opacity=>alpha;
 public void Initialize(ChaseZoneController owner){chase=owner;Warnings=GetComponent<ChaseWarningSignals>();if(!Warnings)Warnings=gameObject.AddComponent<ChaseWarningSignals>();Warnings.Initialize(owner);if(!owner.energyWall)return;surface=owner.energyWall.GetComponent<Renderer>();outline=owner.energyWall.GetComponent<ChaseWallOutline>();if(!outline)outline=owner.energyWall.gameObject.AddComponent<ChaseWallOutline>();block=new MaterialPropertyBlock();if(surface){surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;surface.receiveShadows=false;}}
 public void ResetVisual(){refreshedFrame=-1;alpha=0;edge=-1;if(Warnings)Warnings.ResetSignals();}
 void LateUpdate(){if(chase&&chase.session&&(!chase.session.Paused||chase.session.TutorialReading)&&(chase.session.State==ParkourRunState.Active||chase.session.State==ParkourRunState.Countdown))Refresh();}
 public void Refresh(){if(refreshedFrame==Time.frameCount||!chase||!chase.energyWall||!chase.settings)return;refreshedFrame=Time.frameCount;var graph=chase.progress.route.graph;ParkourRouteFrame frame;float width=4,height=Mathf.Clamp(chase.frontierVisualHeight,.4f,1.8f);
  bool show=chase.settings.enableChaseZone;int current=chase.progress.Frame.segment;
  if(graph&&graph.Ready){var r=graph.Data;var hero=r.edges[Mathf.Clamp(current,0,r.edges.Count-1)];frame=graph.Evaluate(chase.Distance,hero.branch>0?hero.branch:1);var danger=r.edges[frame.segment];show&=chase.Lead<Warnings.maximumDisplayDistance&&Vector3.Distance(frame.position,chase.session.motor.transform.position)<Warnings.maximumDisplayDistance;
   width=Mathf.Min(4,danger.width-.15f);foreach(var solid in r.solids){var local=Quaternion.Inverse(solid.rotation)*(frame.position-solid.center);if(Mathf.Abs(local.x)>solid.size.x*.5f+.05f||Mathf.Abs(local.z)>solid.size.z*.5f+.05f)continue;float bottom=ParkourGraphGeometry.Bounds(solid).min.y;if(bottom>frame.position.y+.15f)height=Mathf.Min(height,bottom-frame.position.y-.15f);}
   Vector3 face=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized;if(face.sqrMagnitude<.1f)face=Vector3.forward;Vector3 right=Vector3.Cross(Vector3.up,face);float half=width*.5f;var center=frame.position+Vector3.up*Mathf.Max(.25f,height*.5f);
   foreach(var solid in r.solids){var box=new ParkourFinishVolume{origin=solid.center,rotation=solid.rotation,size=solid.size};for(int sign=-1;sign<=1;sign+=2)if(box.Sweep(center,center+right*(sign*half),out float hit))width=Mathf.Min(width,Mathf.Max(0,(hit*half-.08f)*2));}show&=width>.3f;
   if(graph.branchEnergyWall)graph.branchEnergyWall.gameObject.SetActive(false);
  }else{frame=chase.progress.route.Evaluate(chase.Distance);show&=chase.Lead<Warnings.maximumDisplayDistance&&Vector3.Distance(frame.position,chase.session.motor.transform.position)<Warnings.maximumDisplayDistance;}
  Warnings.Refresh(frame);show&=height>.35f;var wall=chase.energyWall;Vector3 forward=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=Vector3.forward;var rotation=Quaternion.LookRotation(forward);Vector3 position=frame.position+Vector3.up*(height*.5f+.03f);
  bool change=edge!=frame.segment&&Vector3.Distance(wall.position,position)>1.5f;
  if(!show){alpha=0;Shown=false;wall.gameObject.SetActive(false);return;}
  if(change&&alpha>.005f){alpha=Mathf.MoveTowards(alpha,0,Time.deltaTime*Mathf.Max(.01f,chase.settings.visualOpacity)/Mathf.Max(.05f,Warnings.transitionSeconds));}else{edge=frame.segment;wall.SetPositionAndRotation(position,rotation);wall.localScale=new Vector3(width,height,chase.frontierVisualThickness);alpha=Mathf.MoveTowards(alpha,chase.settings.visualOpacity,Time.deltaTime*Mathf.Max(.01f,chase.settings.visualOpacity)/Mathf.Max(.05f,Warnings.transitionSeconds));}
  Shown=alpha>.005f;wall.gameObject.SetActive(Shown);if(surface){block.SetColor("_BaseColor",new Color(1,.05f,.4f,alpha));surface.SetPropertyBlock(block);}if(outline)outline.Configure(alpha,false);

 }
}
}
