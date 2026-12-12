using UnityEngine;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(120)]
public sealed class ChaseZoneController : MonoBehaviour {
 public ParkourSession session;public ParkourProgress progress;public ParkourSettings settings;public Transform energyWall;
 public ChasePressureSettings pressure;
 public Beatsprint.Game.ChaseRunBalance runBalance;
 [Header("Frontier visibility — visual only")]
 [Range(.4f,3)]public float frontierVisualHeight=1.8f;
 [Range(.08f,.8f)]public float frontierVisualThickness=.3f;
 public bool showFrontierOutlineThroughGeometry=false;
 ChaseWallOutline outline,branchOutline;
 public Transform VisibleFrontier {get{var branch=progress&&progress.route&&progress.route.graph?progress.route.graph.branchEnergyWall:null;return branch&&branch.gameObject.activeInHierarchy&&session&&session.motor&&energyWall&&Vector3.Distance(session.motor.transform.position,branch.position)<Vector3.Distance(session.motor.transform.position,energyWall.position)?branch:energyWall;}}
 public string FrontierDirection {get{if(!settings||!settings.enableChaseZone)return "DESACTIVADA";var target=VisibleFrontier;if(target&&!target.gameObject.activeInHierarchy)return "EN LA RUTA";if(!target||!session||!session.view||!session.motor)return "ACTIVA";Vector3 delta=Vector3.ProjectOnPlane(target.position-session.motor.transform.position,Vector3.up).normalized;Vector3 forward=session.view.HorizontalForward;float dot=Vector3.Dot(delta,forward);return dot>.65f?"DELANTE":dot<-.65f?"DETRAS":Vector3.Dot(delta,Vector3.Cross(Vector3.up,forward))>0?"DERECHA":"IZQUIERDA";}}
 public float CurrentSpeed {get;private set;}public float AverageSpeed=>activeSeconds>0?advancedDistance/activeSeconds:0;
 public float ExpectedProgressRate {get;private set;}public float EstimatedCatchSeconds=>Lead/Mathf.Max(.1f,CurrentSpeed);
 float previousPlayerDistance,advancedDistance;
 public float Distance {get;private set;}public float Lead=>progress?progress.Distance-Distance:0;
 public float SecondsOfLead=>Lead/Mathf.Max(.01f,pressure?CurrentSpeed:settings.baseChaseSpeed*settings.chaseDifficultyMultiplier);
 float activeSeconds;
 // Bounded, one-use teaching grace provided only by TutorialPopup. Never exempts consumed route.
 public System.Func<bool> EducationalHold {get;set;}
 // Explicitly used only by the tutorial introduction; ordinary reset/grace is unchanged.
 public void PrepareTutorialPursuit(float lead){if(!session||session.CompletionGuard==null)return;ResetTo(progress.Distance-Mathf.Max(settings.dangerDistance+5,lead));var graph=progress.route.graph;activeSeconds=graph&&graph.Ready?graph.Data.chaseGrace+.01f:0;CurrentSpeed=0;PlaceWall();}
 ChaseContextualVisual contextual;
 public void ResetTo(float distance) {Distance=distance;activeSeconds=advancedDistance=0;CurrentSpeed=pressure?settings.baseChaseSpeed*settings.chaseDifficultyMultiplier:0;previousPlayerDistance=progress?progress.Distance:0;if(runBalance)runBalance.ResetBalance();if(contextual)contextual.ResetVisual();PlaceWall();}
 void LateUpdate() {
  if(!settings)return;
  if(!session||!session.ControlsAllowed||!settings.enableChaseZone){if(!settings.enableChaseZone)PlaceWall();return;}
  if(EducationalHold!=null&&EducationalHold()){PlaceWall();if(PhysicallyReached(session.motor.transform.position,progress.Distance,session.motor.Body.radius))session.Die("Chase zone");return;}
  float dt=Time.deltaTime;activeSeconds+=dt;
  var graph=progress.route.graph;
  if(runBalance){if(graph&&graph.Ready&&activeSeconds<=graph.Data.chaseGrace)return;CurrentSpeed=runBalance.Step(this,dt);Distance+=CurrentSpeed*dt;advancedDistance+=CurrentSpeed*dt;}
  else if(pressure){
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
 public bool PhysicallyReached(Vector3 feet,float playerDistance,float radius)=>playerDistance<=Distance+.02f;
 void OnEnable(){if(progress)progress.Traversed+=CheckTraversal;}
 void OnDisable(){if(progress)progress.Traversed-=CheckTraversal;}
 void CheckTraversal(ParkourRouteMotion sample){if(!settings||!settings.enableChaseZone||!session||!session.ControlsAllowed)return;float boundary=Distance+.02f;if(sample.after.distance>boundary&&sample.before.distance>boundary)return;float delta=sample.after.distance-sample.before.distance;float u=delta<-.0001f?Mathf.Clamp01((boundary-sample.before.distance)/delta):0;session.DieAt("Chase zone",sample.At(u));}
 void PlaceWall(){if(!contextual){contextual=GetComponent<ChaseContextualVisual>();if(!contextual)contextual=gameObject.AddComponent<ChaseContextualVisual>();contextual.Initialize(this);}contextual.Refresh();}
}
}
