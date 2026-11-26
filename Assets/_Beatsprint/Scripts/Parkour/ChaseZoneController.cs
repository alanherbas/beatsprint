using UnityEngine;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(120)]
public sealed class ChaseZoneController : MonoBehaviour {
 public ParkourSession session;public ParkourProgress progress;public ParkourSettings settings;public Transform energyWall;
 public float Distance {get;private set;}public float Lead=>progress?progress.Distance-Distance:0;
 public float SecondsOfLead=>Lead/Mathf.Max(.01f,settings.baseChaseSpeed*settings.chaseDifficultyMultiplier);
 float activeSeconds;
 Renderer wallRenderer;MaterialPropertyBlock wallProperties;float lastOpacity=-1;
 void Start() {if(energyWall){wallRenderer=energyWall.GetComponent<Renderer>();wallRenderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;wallRenderer.receiveShadows=false;wallProperties=new MaterialPropertyBlock();}}
 public void ResetTo(float distance) {Distance=distance;activeSeconds=0;PlaceWall();}
 void LateUpdate() {
  if(!settings)return;
  if(energyWall && settings) energyWall.gameObject.SetActive(settings.enableChaseZone);
  if(wallRenderer && lastOpacity!=settings.visualOpacity) {lastOpacity=settings.visualOpacity;wallProperties.SetColor("_BaseColor",new Color(1,.05f,.4f,Mathf.Clamp(settings.visualOpacity,0,.4f)));wallRenderer.SetPropertyBlock(wallProperties);}
  if(!settings.enableChaseZone&&progress.route.graph&&progress.route.graph.branchEnergyWall)progress.route.graph.branchEnergyWall.gameObject.SetActive(false);
  if(!session || !session.ControlsAllowed || !settings.enableChaseZone) return;
  float dt=Time.deltaTime;activeSeconds+=dt;
  var graph=progress.route.graph;
  if(graph&&graph.Ready){if(activeSeconds<=graph.Data.chaseGrace)return;Distance+=graph.ChaseSpeed(Distance,settings.baseChaseSpeed)*Mathf.Clamp(settings.chaseDifficultyMultiplier,.1f,3)*dt;}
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
  if(progress&&progress.route&&progress.route.graph&&progress.route.graph.Ready){progress.route.graph.PlaceFrontier(energyWall,Distance,settings.enableChaseZone);return;}
  if(!energyWall||!progress||!progress.route) return;var frame=progress.route.Evaluate(Distance);Vector3 facing=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized;if(facing.sqrMagnitude<.1f) facing=Vector3.forward;
  energyWall.SetPositionAndRotation(frame.position+Vector3.up*3,Quaternion.LookRotation(facing));energyWall.gameObject.SetActive(settings.enableChaseZone);
 }
}
}
