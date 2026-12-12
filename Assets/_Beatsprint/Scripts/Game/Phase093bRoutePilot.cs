using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Beatsprint.Parkour;using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
// QA input driver only; never moves the body or disables collisions while traversing.
[DefaultExecutionOrder(-450)]public sealed class Phase093bRoutePilot:MonoBehaviour {
 public Phase093InputDriver driver;ParkourSession session;ParkourGraphRecipe recipe;List<ParkourWitnessStep> path;
 public int Step {get;private set;}public bool Done=>path!=null&&Step>=path.Count;public string Outcome=>Done?"path reached":session&&session.Deaths>0?"physical death":"in progress";
 bool collecting;ParkourNovaInventory inventory;bool launched,airborne,staged;double launchTime;Vector3 previous;
 public void Bind(ParkourSession s,ParkourGraphRecipe data,bool mastered){session=s;recipe=data;collecting=mastered;inventory=UnityEngine.Object.FindAnyObjectByType<ParkourNovaInventory>();path=mastered?data.masteredWitness:data.completionWitness;previous=s.motor.transform.position;}
 public void ResumeAtCheckpoint(){int index=path.FindIndex(step=>step.edge==session.progress.Frame.segment);if(index<0)return;Step=index;launched=airborne=staged=false;previous=session.motor.transform.position;}
 void Update(){if(!session||path==null||!driver)return;var keys=new List<Key>();if(!session.ControlsAllowed||Done){driver.keys=Array.Empty<Key>();return;}var step=path[Step];var edge=recipe.edges[step.edge];var motor=session.motor;Vector3 feet=motor.transform.position;bool special=step.action!=ParkourTraversalAction.Walk&&step.action!=ParkourTraversalAction.Crouch;
  if(!special){Vector3 target=step.feet;bool precision=false;if(collecting){var nova=recipe.novas.FirstOrDefault(n=>n.edge==step.edge&&(n.feet-step.feet).sqrMagnitude<.001f);if(nova!=null){if(!inventory.pickups[nova.id].gameObject.activeSelf){Next();return;}Vector3 axis=Vector3.ProjectOnPlane(edge.points[1]-edge.points[0],Vector3.up).normalized;Vector3 center=edge.points[0]+axis*Vector3.Dot(step.feet-edge.points[0],axis);precision=Horizontal(center,step.feet)>.7f;if(!precision)target=center;}}Face(target-feet);keys.Add(Key.W);if(step.action==ParkourTraversalAction.Crouch)keys.Add(Key.C);else if(!precision)keys.Add(Key.LeftShift);if(Horizontal(feet,target)<.35f||Passed(previous,feet,target)){Next();}}
  else if(step.action==ParkourTraversalAction.Zipline){if(motor.advanced.IsZiplining)launched=airborne=true;else if(!launched){Face(step.feet-feet);if(Horizontal(feet,step.feet)>.25f)keys.Add(Key.W);else if(((int)(Time.timeAsDouble*5))%2==0)keys.Add(Key.E);}if(launched&&!motor.advanced.IsZiplining&&Horizontal(feet,edge.points[1])<1)Next();}
  else if(step.action==ParkourTraversalAction.JumpPad){Face(edge.points[1]-feet);keys.Add(Key.W);if(!motor.Grounded)launched=airborne=true;if(airborne&&motor.Grounded&&Horizontal(feet,edge.points[1])<1)Next();}
  else if(launched){Face(edge.points[1]-edge.points[0]);keys.Add(Key.W);if(Time.timeAsDouble-launchTime<step.holdSeconds)keys.Add(Key.Space);if(!motor.Grounded)airborne=true;if(motor.State==ParkourMotionState.LedgeHanging||motor.State==ParkourMotionState.Climbing)keys.Add(Key.W);if((int)step.action>=(int)ParkourTraversalAction.WallRun&&motor.advanced.IsWallRunning&&Time.timeAsDouble-launchTime>.35)keys.Add(Key.Space);if(airborne&&motor.Grounded&&Horizontal(feet,edge.points[1])<1)Next();}
  else{Vector3 direction=Vector3.ProjectOnPlane(edge.points[1]-edge.points[0],Vector3.up).normalized;var target=staged?step.feet:step.feet-direction*.9f;Face(target-feet);keys.Add(Key.W);if(!staged&&Horizontal(feet,target)<.22f)staged=true;else if(staged&&Horizontal(feet,target)<.25f&&motor.Grounded){launched=true;launchTime=Time.timeAsDouble;Face(direction);keys.Add(Key.Space);}}
  previous=feet;driver.keys=keys.ToArray();
 }
 void Next(){Step++;launched=airborne=staged=false;}
 static float Horizontal(Vector3 a,Vector3 b)=>Vector3.ProjectOnPlane(a-b,Vector3.up).magnitude;
 static bool Passed(Vector3 before,Vector3 after,Vector3 point){var d=Vector3.ProjectOnPlane(after-before,Vector3.up);float t=d.sqrMagnitude>.0001f?Mathf.Clamp01(Vector3.Dot(point-before,d)/d.sqrMagnitude):0;return Horizontal(before+d*t,point)<.35f;}
 void Face(Vector3 d){d.y=0;if(d.sqrMagnitude>.001f)session.view.SetAngles(Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,20,true);}
 void OnDisable(){if(driver)driver.keys=Array.Empty<Key>();}
}
}
