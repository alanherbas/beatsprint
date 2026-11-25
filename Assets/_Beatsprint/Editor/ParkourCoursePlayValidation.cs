using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class ParkourCoursePlayValidation {
 const string Flag="Beatsprint.ParkourCourse";
 static ParkourSession session;static ParkourMotor motor;static Keyboard keyboard;static Mouse mouse;
 static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int stage,waypoint,jumps,slides,errors;static bool launched,hanging,climbing;static double jumpAt,deadline,lastFrame;
 static string result;static readonly List<double> frames=new List<double>();
 static ParkourBouncyVisual bounce;static float maximumStretch,minimumSquash;static double landedAt;
 static readonly Vector3[] approach={new Vector3(0,0,15),new Vector3(.8f,0,20.7f),new Vector3(3.5f,0,24.7f),new Vector3(8,0,26),new Vector3(20,3,26),new Vector3(27,3,26),new Vector3(38,1,26),new Vector3(45.05f,1,26)};
 static ParkourCoursePlayValidation() {EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline) Finish("FAIL course timeout stage "+stage+" at "+motor.transform.position);}};}
 public static void Batch() {EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Log(string text,string stack,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void Jump()=>jumps++;static void Slide()=>slides++;
 static void Land(float speed)=>landedAt=Time.time;
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;session.captureMouse=false;
   keyboard=InputSystem.AddDevice<Keyboard>("Parkour full course");mouse=InputSystem.AddDevice<Mouse>("Parkour course camera");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   stage=waypoint=jumps=slides=errors=0;launched=hanging=climbing=false;result=null;frames.Clear();lastFrame=0;deadline=EditorApplication.timeSinceStartup+100;motor.Jumped+=Jump;motor.SlideStarted+=Slide;motor.Landed+=Land;bounce=motor.GetComponent<ParkourBouncyVisual>();maximumStretch=minimumSquash=1;landedAt=-100;Application.logMessageReceived+=Log;
   var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  } else if(state==PlayModeStateChange.ExitingPlayMode) {
   motor.Jumped-=Jump;motor.SlideStarted-=Slide;motor.Landed-=Land;Application.logMessageReceived-=Log;InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(mouse);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  } else if(state==PlayModeStateChange.EnteredEditMode) {SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Face(Vector3 target) {Vector3 delta=target-motor.transform.position;delta.y=0;if(delta.sqrMagnitude>.01f)session.view.SetAngles(Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg,20,true);}
 static void Input() {
  var keys=new List<Key>();Vector3 p=motor.transform.position;
  if(session.ControlsAllowed) {
   if(stage==0) {Face(approach[waypoint]);keys.Add(Key.W);}
   else if(stage==1 || stage==2) {
    session.view.SetAngles(90,20,true);keys.Add(Key.W);
    if(!launched){launched=true;jumpAt=Time.time;}
    if(Time.time-jumpAt<.5) keys.Add(Key.Space);
   } else if(stage==3) {session.view.SetAngles(90,20,true);keys.Add(Key.W);if(p.x>63.6f&&p.x<70.4f)keys.Add(Key.C);}
   else if(stage==4) {session.view.SetAngles(90,20,true);keys.Add(Key.W);if(p.x>=75.2f && !launched) {launched=true;jumpAt=Time.time;}if(launched && Time.time-jumpAt<.5)keys.Add(Key.Space);}
   else if(stage==5) {Face(p.x<84.7f?new Vector3(85,4.2f,26):new Vector3(86.4f,4.2f,43));keys.Add(Key.W);}
  }
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.Update();
 }
 static void Tick() {
  try {
   if(session.Deaths>0) throw new Exception("Course death: "+session.DeathReason+" stage="+stage+" at "+motor.transform.position+" state="+motor.State);
   if(errors>0) throw new Exception("Runtime console errors");
   if(lastFrame>0)frames.Add((EditorApplication.timeSinceStartup-lastFrame)*1000);lastFrame=EditorApplication.timeSinceStartup;
   hanging|=motor.State==ParkourMotionState.LedgeHanging;climbing|=motor.State==ParkourMotionState.Climbing;
   if(motor.CurrentHeight>session.settings.standingHeight-.01f) {if(motor.VerticalSpeed>0)maximumStretch=Mathf.Max(maximumStretch,bounce.visualRoot.localScale.y);if(Time.time-landedAt<.2)minimumSquash=Mathf.Min(minimumSquash,bounce.visualRoot.localScale.y);}
   if(session.State==ParkourRunState.Finished) {
    if(jumps<3||slides<1||!hanging||!climbing||session.Checkpoint.index!=2||session.progress.Distance<session.progress.route.Length-3) throw new Exception("Course completion missing mechanic coverage");
    if(maximumStretch<1.025f || minimumSquash>.98f || motor.transform.lossyScale!=Vector3.one || !bounce.landingDust.isPlaying) throw new Exception("Bouncy visual/particle isolation coverage missing: "+maximumStretch+"/"+minimumSquash);
    VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png","TestResults/Parkour/Arrival.png",true);frames.Sort();
    Finish($"PASS real full obby using keyboard input and camera heading API: approach, gentle turn, ascending/descending ramps, two actual platform gaps, slide tunnel, marked ledge hang/climb, both physical checkpoints, chase enabled, arrival victory. No teleports, no disabled course colliders, no deaths, no runtime errors. Jumps={jumps}, slides={slides}; visual stretch/squash={maximumStretch:F3}/{minimumSquash:F3}, physics root scale unchanged, pooled dust active; route={session.progress.route.Length:F3}m; Editor frame median={frames[frames.Count/2]:F2}ms p95={frames[(int)(frames.Count*.95)]:F2}ms (not standalone 1080p benchmark). Test-controlled camera headings do not assess human mouse feel.");return;
   }
   if(!session.ControlsAllowed) return;
   Vector3 p=motor.transform.position;
   if(stage==0 && Vector2.Distance(new Vector2(p.x,p.z),new Vector2(approach[waypoint].x,approach[waypoint].z))<.3f) {waypoint++;if(waypoint==approach.Length){stage=1;launched=false;}}
   else if(stage==1 && p.x>=53.65f && motor.Grounded){stage=2;launched=false;}
   else if(stage==2 && p.x>=61.7f && motor.Grounded){stage=3;launched=false;}
   else if(stage==3 && p.x>=72.5f){stage=4;launched=false;}
   else if(stage==4 && climbing && motor.Grounded && p.y>4){stage=5;}
  } catch(Exception e){Finish("FAIL "+e);}
 }
 static void Finish(string text){if(result!=null)return;result=text;Directory.CreateDirectory("TestResults/Parkour");File.WriteAllText("TestResults/Parkour/CoursePlay.txt",text);Debug.Log(text);EditorApplication.ExitPlaymode();}
}
}
