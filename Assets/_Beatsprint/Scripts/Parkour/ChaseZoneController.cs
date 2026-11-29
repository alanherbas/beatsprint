using UnityEngine;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(120)]
public sealed class ChaseZoneController : MonoBehaviour {
 public ParkourSession session;public ParkourProgress progress;public ParkourSettings settings;public Transform energyWall;
 public ChasePressureSettings pressure;
 [Header("Frontier visibility — visual only")]
 [Range(6,24)]public float frontierVisualHeight=14;
 [Range(.08f,.8f)]public float frontierVisualThickness=.3f;
 public bool showFrontierOutlineThroughGeometry=true;
 ChaseWallOutline outline,branchOutline;
 public Transform VisibleFrontier {get{var branch=progress&&progress.route&&progress.route.graph?progress.route.graph.branchEnergyWall:null;return branch&&branch.gameObject.activeInHierarchy&&session&&session.motor&&energyWall&&Vector3.Distance(session.motor.transform.position,branch.position)<Vector3.Distance(session.motor.transform.position,energyWall.position)?branch:energyWall;}}
 public string FrontierDirection {get{if(!settings||!settings.enableChaseZone)return "DESACTIVADA";var target=VisibleFrontier;if(!target||!session||!session.view||!session.motor)return "ACTIVA";Vector3 delta=Vector3.ProjectOnPlane(target.position-session.motor.transform.position,Vector3.up).normalized;Vector3 forward=session.view.HorizontalForward;float dot=Vector3.Dot(delta,forward);return dot>.65f?"DELANTE":dot<-.65f?"DETRAS":Vector3.Dot(delta,Vector3.Cross(Vector3.up,forward))>0?"DERECHA":"IZQUIERDA";}}
 public float CurrentSpeed {get;private set;}public float AverageSpeed=>activeSeconds>0?advancedDistance/activeSeconds:0;
 public float ExpectedProgressRate {get;private set;}public float EstimatedCatchSeconds=>Lead/Mathf.Max(.1f,CurrentSpeed);
 float previousPlayerDistance,advancedDistance;
 public float Distance {get;private set;}public float Lead=>progress?progress.Distance-Distance:0;
 public float SecondsOfLead=>Lead/Mathf.Max(.01f,pressure?CurrentSpeed:settings.baseChaseSpeed*settings.chaseDifficultyMultiplier);
 float activeSeconds;
 Renderer wallRenderer;MaterialPropertyBlock wallProperties;float lastOpacity=-1;
 void Start() {if(energyWall){wallRenderer=energyWall.GetComponent<Renderer>();wallRenderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;wallRenderer.receiveShadows=false;wallRenderer.allowOcclusionWhenDynamic=false;wallProperties=new MaterialPropertyBlock();outline=Outline(energyWall);var graph=progress&&progress.route?progress.route.graph:null;if(graph&&graph.branchEnergyWall)branchOutline=Outline(graph.branchEnergyWall);}}
 ChaseWallOutline Outline(Transform wall){var visual=wall.GetComponent<ChaseWallOutline>();if(!visual)visual=wall.gameObject.AddComponent<ChaseWallOutline>();visual.Configure(settings.visualOpacity,showFrontierOutlineThroughGeometry);return visual;}
 public void ResetTo(float distance) {Distance=distance;activeSeconds=advancedDistance=0;CurrentSpeed=pressure?settings.baseChaseSpeed*settings.chaseDifficultyMultiplier:0;previousPlayerDistance=progress?progress.Distance:0;PlaceWall();}
 void LateUpdate() {
  if(!settings)return;
  if(outline)outline.Configure(settings.visualOpacity,showFrontierOutlineThroughGeometry);if(branchOutline)branchOutline.Configure(settings.visualOpacity,showFrontierOutlineThroughGeometry);
  if(energyWall && settings) energyWall.gameObject.SetActive(settings.enableChaseZone);
  if(wallRenderer && lastOpacity!=settings.visualOpacity) {lastOpacity=settings.visualOpacity;wallProperties.SetColor("_BaseColor",new Color(1,.05f,.4f,Mathf.Clamp(settings.visualOpacity,0,.4f)));wallRenderer.SetPropertyBlock(wallProperties);}
  if(!settings.enableChaseZone&&progress.route.graph&&progress.route.graph.branchEnergyWall)progress.route.graph.branchEnergyWall.gameObject.SetActive(false);
  if(!session || !session.ControlsAllowed || !settings.enableChaseZone) return;
  float dt=Time.deltaTime;activeSeconds+=dt;
  var graph=progress.route.graph;
  if(pressure){
   if(graph&&graph.Ready&&activeSeconds<=graph.Data.chaseGrace){previousPlayerDistance=progress.Distance;return;}
   ExpectedProgressRate=settings.runSpeed*.7f;if(graph&&graph.Ready)foreach(var segment in graph.Data.segments)if(progress.Distance<=segment.progressEnd){ExpectedProgressRate=(segment.progressEnd-segment.progressStart)/Mathf.Max(.1f,segment.expectedDuration);break;}
   float rate=(progress.Distance-previousPlayerDistance)/Mathf.Max(.001f,dt);previousPlayerDistance=progress.Distance;
   var state=session.motor.State;bool difficult=state==ParkourMotionState.Climbing||state==ParkourMotionState.LedgeHanging||state==ParkourMotionState.WallRunning||state==ParkourMotionState.Ziplining||state==ParkourMotionState.Jumping||state==ParkourMotionState.Falling;
   CurrentSpeed=ChasePressureModel.Step(pressure.parameters,CurrentSpeed,Lead,rate,ExpectedProgressRate,settings.baseChaseSpeed,settings.chaseDifficultyMultiplier,difficult,dt);Distance+=CurrentSpeed*dt;advancedDistance+=CurrentSpeed*dt;
  }
  else if(graph&&graph.Ready){if(activeSeconds<=graph.Data.chaseGrace)return;Distance+=graph.ChaseSpeed(Distance,settings.baseChaseSpeed)*Mathf.Clamp(settings.chaseDifficultyMultiplier,.1f,3)*dt;}
  else Distance+=Mathf.Max(0,settings.baseChaseSpeed+Mathf.Max(0,settings.chaseAcceleration)*activeSeconds)*Mathf.Clamp(settings.chaseDifficultyMultiplier,.1f,3)*dt;
  PlaceWall();if(PhysicallyReached(session.motor.transform.position,progress.Distance,session.motor.Body.radius)) session.Die("Chase zone");
 }
 public bool PhysicallyReached(Vector3 feet,float playerDistance,float radius) {
  if(playerDistance>Distance+radius) return false;
  if(progress.route.graph&&progress.route.graph.Ready)return progress.route.graph.PhysicallyOnCursor(feet,progress.Frame,radius);
  // Occupied route corridor, not a global Z plane or a naked nearest-node test.
  // A vertically adjacent/unrelated platform is not consumed by this volume.
  Vector3 routePoint=progress.route.Evaluate(playerDistance).position;Vector3 delta=feet-routePoint;
  return Vector3.ProjectOnPlane(delta,Vector3.up).magnitude<=settings.chaseCorridorWidth*.5f+radius && Mathf.Abs(delta.y)<=settings.chaseVerticalReach;
 }
 void PlaceWall() {
  if(progress&&progress.route&&progress.route.graph&&progress.route.graph.Ready){progress.route.graph.PlaceFrontier(energyWall,Distance,settings.enableChaseZone,frontierVisualHeight,frontierVisualThickness);return;}
  if(!energyWall||!progress||!progress.route) return;var frame=progress.route.Evaluate(Distance);Vector3 facing=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized;if(facing.sqrMagnitude<.1f) facing=Vector3.forward;
  energyWall.SetPositionAndRotation(frame.position+Vector3.up*(frontierVisualHeight*.5f),Quaternion.LookRotation(facing));energyWall.localScale=new Vector3(energyWall.localScale.x,frontierVisualHeight,frontierVisualThickness);energyWall.gameObject.SetActive(settings.enableChaseZone);
 }
}
}
