using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class SlopeSlidePlayChecks {
 const string Flag="Beatsprint.Phase061.Slopes";
 static ParkourSession session;static ParkourMotor motor;static ParkourSettings tuning;static Keyboard keyboard;static Mouse mouse;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int test=-1,mode,fps,errors,jumps,starts;static float caseAt,slideAt,entry,early,late,peak,maxSurface;static float oldCapture;static bool roofSafe,roofExited;static GameObject fixture;static string result;static double deadline;static readonly StringBuilder report=new StringBuilder();static readonly List<float> startTimes=new List<float>();
 static SlopeSlidePlayChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying&&deadline>0&&EditorApplication.timeSinceStartup>deadline)Finish("FAIL slide fixture timeout");}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;session.captureMouse=false;tuning=UnityEngine.Object.Instantiate(session.settings);tuning.enableChaseZone=false;tuning.enableSlopeSliding=true;tuning.fallDeathY=-500;session.settings=motor.settings=session.view.settings=session.chase.settings=tuning;
   GameObject.Find("Generated parkour graph v1").SetActive(false);keyboard=InputSystem.AddDevice<Keyboard>("Slope-slide fixtures");mouse=InputSystem.AddDevice<Mouse>("Slope fixture camera");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;oldCapture=Time.captureDeltaTime;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;test=-1;errors=0;result=null;report.Clear();deadline=EditorApplication.timeSinceStartup+150;motor.SlideStarted+=Slide;motor.Jumped+=Jump;Application.logMessageReceived+=Error;var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }else if(state==PlayModeStateChange.ExitingPlayMode){motor.SlideStarted-=Slide;motor.Jumped-=Jump;Application.logMessageReceived-=Error;InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(mouse);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;Time.captureDeltaTime=oldCapture;
  }else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Slide(){starts++;startTimes.Add(Time.time);if(slideAt<0){slideAt=Time.time;entry=motor.Speed;}}
 static void Jump(){jumps++;}
 static void Error(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;report.AppendLine("ERROR "+text);}}
 static void Require(bool condition,string reason){if(!condition)throw new InvalidOperationException(reason+" case="+test+" mode="+mode+" fps="+fps);}
 static void Begin(){
  test++;if(test>=17){Finish("PASS 17 real CharacterController/InputSystem fixtures; flat/downhill/uphill at 30/60/120/144 simulated FPS, speed cap, cooldown spam, steering, jump from slide and roof clearance. Isolated fixture resets, not a continuous generated-course proof.\n"+report);return;}
  if(fixture)UnityEngine.Object.Destroy(fixture);fixture=new GameObject("Isolated Phase061 slope fixture");mode=test<12?test%3:test==12?1:0;fps=test<12?new[]{30,60,120,144}[test/3]:60;Application.targetFrameRate=fps;Time.captureDeltaTime=1f/fps;tuning.slideGravityInfluence=test==12?2:1;
  var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Physical slope";floor.transform.SetParent(fixture.transform);floor.transform.SetPositionAndRotation(new Vector3(1500,15,0),Quaternion.Euler(mode==0?0:20,0,0));floor.transform.localScale=new Vector3(30,1,80);
  Vector3 pose=floor.transform.position+floor.transform.rotation*new Vector3(0,.55f,mode==2?16:test==16?-4:-16);motor.ResetTo(pose,Quaternion.Euler(0,mode==2?180:0,0));session.progress.ResetAt(0,pose);session.view.Snap(mode==2?180:0);
  if(test==16){var roof=GameObject.CreatePrimitive(PrimitiveType.Cube);roof.name="Standing clearance test roof";roof.transform.SetParent(fixture.transform);roof.transform.position=new Vector3(1500,17.02f,2.5f);roof.transform.localScale=new Vector3(12,.8f,5);}
  Physics.SyncTransforms();caseAt=Time.time;slideAt=-1;entry=early=late=peak=maxSurface=0;starts=jumps=0;startTimes.Clear();roofSafe=roofExited=false;
 }
 static void Input(){var keys=new List<Key>();if(session.ControlsAllowed&&test>=0){float age=Time.time-caseAt;keys.Add(Key.W);bool crouch=age>=.65f;if(test==13)crouch=age>=.65f&&((int)((age-.65f)/.1f)%2==0);if(test==15)crouch=age>=.65f&&age<.92f;if(test==16)crouch=age>=.65f&&age<1.15f;if(crouch)keys.Add(Key.C);if(test==15&&(age>=.96f&&age<1.02f||age>=1.1f&&age<1.12f))keys.Add(Key.Space);session.view.SetAngles(test==14&&slideAt>=0&&Time.time-slideAt>.15f?30:mode==2?180:0,20,true);}
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.Update();
 }
 static void Tick(){try{
  Require(errors==0,"Runtime console errors");Require(session.Deaths==0,"Unexpected fixture death");if(!session.ControlsAllowed)return;if(test<0){Begin();return;}float age=Time.time-caseAt;if(slideAt>=0){float sliding=Time.time-slideAt;peak=Mathf.Max(peak,motor.Speed);maxSurface=Mathf.Max(maxSurface,motor.SlideSurfaceSpeed);if(early==0&&sliding>=.16f)early=motor.Speed;if(late==0&&sliding>=.5f)late=motor.Speed;}
  if(test==16&&motor.transform.position.z>.5f&&motor.transform.position.z<4.5f&&age>1.2f){Require(motor.CurrentHeight<1.2f,"Stood inside roof");roofSafe=true;}if(test==16&&motor.transform.position.z>5.8f&&motor.CurrentHeight>1.65f)roofExited=true;
  float duration=test==12?2.4f:test==13?2.6f:test==16?4.5f:1.45f;if(age<duration)return;Require(starts>0,"Slide did not start");Require(maxSurface<=tuning.slideMaxSpeed+.01f,"Slide exceeded speed limit");
  if(test<12){Require(early>0&&late>0,"Speed samples missing");if(mode==0)Require(late<early-.25f,"Flat slide did not lose speed");if(mode==1)Require(late>early+.7f,"Downhill did not accelerate");if(mode==2)Require(late<entry-1,"Uphill did not brake");}
  if(test==12)Require(maxSurface>tuning.slideMaxSpeed-.2f,"Speed-limit test never reached cap");if(test==13){for(int i=1;i<startTimes.Count;i++)Require(startTimes[i]-startTimes[i-1]>=tuning.slideCooldown-.025f,"Crouch spam bypassed cooldown");Require(starts<=3,"Spam created repeated impulse");}if(test==14)Require(motor.transform.position.x>1500.2f,"Reduced slide steering failed");if(test==15)Require(jumps==1,"Slide jump missing or double jump accepted");if(test==16)Require(roofSafe&&roofExited,"Roof crouch/standing recovery not exercised");
  report.AppendLine($"PASS case={test} FPS={fps} direction={(mode==0?"flat":mode==1?"downhill +Z":"uphill -Z, same 20-degree ramp")} entry={entry:F3}, at .16s={early:F3}, at .5s={late:F3}, peak horizontal={peak:F3}, peak tangent={maxSurface:F3}m/s; starts={starts}, jumps={jumps}, feet={motor.transform.position}");Begin();
 }catch(Exception e){Finish("FAIL "+e+"\n"+report);}}
 static void Finish(string text){if(result!=null)return;result=text;Directory.CreateDirectory("TestResults/Phase061");File.WriteAllText("TestResults/Phase061/SlopePlay.txt",text);Debug.Log(text);EditorApplication.ExitPlaymode();}
}
}
