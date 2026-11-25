using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class Parkour051BCadenceTests {
 const string Flag="Beatsprint.051B.Cadence";
 sealed class Case {public int fps,bpm,count=6;public double jitter,hold=.07,spacing,first=.2;public string context="Flat";public bool required=true;}
 static readonly List<Case> cases=new List<Case>();static readonly StringBuilder report=new StringBuilder(),csv=new StringBuilder();
 static ParkourSession session;static ParkourMotor motor;static Keyboard keyboard;static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int index,requests,jumps,lands,errors,frames,buffered,nextPress;static bool ready,held,previousHeld;static double releaseAt,began,lastLaunch,lastLand=-100,lastInput,deadline,firstInput,meanInputDelay,maxInputDelay,minFlight,maxFlight,sumFlight,maxGroundDelay;static float peak,launchY,initialY,oldFixed;static string result;
 static readonly List<double> flights=new List<double>();
 static bool rampOnly;
 static Case Current=>cases[index];static double Now=>Time.realtimeSinceStartupAsDouble;
 static Parkour051BCadenceTests(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying&&deadline>0&&EditorApplication.timeSinceStartup>deadline)Finish("FAIL timeout case "+index);}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 public static void RampHeights(){SessionState.SetBool(Flag+"ramps",true);Batch();}
 static void Require(bool valid,string message){if(!valid)throw new Exception(message);}
 static void BuildCases(){cases.Clear();foreach(int fps in new[]{30,60,120,144}){
  foreach(int bpm in new[]{90,134,180})foreach(double jitter in new[]{0,.015,.03})cases.Add(new Case{fps=fps,bpm=bpm,jitter=jitter,spacing=60d/bpm*(bpm==180?2:1)});
  cases.Add(new Case{fps=fps,bpm=134,count=1,hold=.03,spacing=1,context="Tap30ms"});cases.Add(new Case{fps=fps,bpm=134,count=1,hold=.12,spacing=1,context="Tap120ms"});
  cases.Add(new Case{fps=fps,bpm=134,count=1,hold=0,spacing=1,context="IntraFrameTap"});
  cases.Add(new Case{fps=fps,bpm=134,count=1,hold=.9,spacing=1,context="Held"});cases.Add(new Case{fps=fps,bpm=180,spacing=60d/180,context="180OneBeatDiagnostic",required=false});
  cases.Add(new Case{fps=fps,bpm=134,count=2,hold=.05,spacing=.36,context="BeforeLandingBuffer"});
  cases.Add(new Case{fps=fps,bpm=134,count=1,spacing=1,first=1,context="AfterRun"});cases.Add(new Case{fps=fps,bpm=134,count=1,spacing=1,first=1.3,context="AfterStop"});cases.Add(new Case{fps=fps,bpm=134,count=1,spacing=1,first=2.2,context="AfterRamp"});
 }}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){try{
   session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;session.captureMouse=false;session.chase.settings=UnityEngine.Object.Instantiate(session.settings);session.chase.settings.enableChaseZone=false;
   keyboard=InputSystem.AddDevice<Keyboard>("051B cadence");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;oldFixed=Time.fixedDeltaTime;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   BuildCases();rampOnly=SessionState.GetBool(Flag+"ramps",false);SessionState.SetBool(Flag+"ramps",false);if(rampOnly)cases.RemoveAll(c=>c.context!="AfterRamp");index=errors=buffered=0;ready=false;result=null;report.Clear();csv.Clear();flights.Clear();csv.AppendLine("case,fps,bpm,context,event,time,flight_or_input_delay,feet_y,peak,buffer");deadline=EditorApplication.timeSinceStartup+320;
   var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Runtime cadence floor";floor.transform.position=new Vector3(0,-.5f,-80);floor.transform.localScale=new Vector3(100,1,160);
   Vector3 a=new Vector3(18,0,-94),b=new Vector3(18,2,-84);var rotation=Quaternion.LookRotation(b-a);var ramp=GameObject.CreatePrimitive(PrimitiveType.Cube);ramp.name="Runtime cadence ramp";ramp.transform.SetPositionAndRotation((a+b)*.5f-rotation*Vector3.up*.5f,rotation);ramp.transform.localScale=new Vector3(8,1,(b-a).magnitude+.15f);
   var deck=GameObject.CreatePrimitive(PrimitiveType.Cube);deck.name="Runtime post-ramp deck";deck.transform.position=new Vector3(18,1.5f,-78);deck.transform.localScale=new Vector3(8,1,12);
   motor.Jumped+=Jump;motor.Landed+=Land;Application.logMessageReceived+=Log;var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }catch(Exception e){Finish("FAIL initialization "+e);}}
  else if(state==PlayModeStateChange.ExitingPlayMode){if(motor){motor.Jumped-=Jump;motor.Landed-=Land;}Application.logMessageReceived-=Log;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;Time.fixedDeltaTime=oldFixed;}
  else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
 static void Row(string action,double value){csv.AppendLine(FormattableString.Invariant($"{index},{Current.fps},{Current.bpm},{Current.context},{action},{Now:F6},{value:F6},{motor.transform.position.y:F6},{peak:F6},{motor.JumpBufferRemaining:F6}"));}
 static void Jump(){jumps++;if(jumps==1)peak=0;Require(jumps<=lands+1,"Double airborne impulse.");lastLaunch=Now;launchY=motor.transform.position.y;double delay=Now-lastInput;meanInputDelay+=delay;maxInputDelay=Math.Max(maxInputDelay,delay);if(Now-lastLand<.16)maxGroundDelay=Math.Max(maxGroundDelay,Now-lastLand);Row("takeoff",delay);
  if(Current.context=="AfterRun")Require(motor.Speed>4,"Running setup did not run.");if(Current.context=="AfterStop")Require(motor.Speed<.4,"Stop setup did not brake.");if(Current.context=="AfterRamp")Require(launchY>1.9,"Ramp setup did not reach upper surface.");}
 static void Land(float speed){if(jumps<=lands)return;lands++;lastLand=Now;double duration=Now-lastLaunch;minFlight=Math.Min(minFlight,duration);maxFlight=Math.Max(maxFlight,duration);sumFlight+=duration;if(Current.context!="Held")flights.Add(duration);Row("landing",duration);}
 static double PressAt(int n)=>Current.first+n*Current.spacing+(Current.jitter==0?0:(n%2==0?-Current.jitter:Current.jitter));
 static void Input(){var keys=new List<Key>();if(ready&&session.ControlsAllowed){double t=Now-began;
   if(held&&Now>=releaseAt)held=false;
   if(!held&&nextPress<Current.count&&t>=PressAt(nextPress)){held=true;releaseAt=Now+Current.hold;nextPress++;}
   if(Current.context=="AfterRun" || Current.context=="AfterRamp" || (Current.context=="AfterStop"&&t<.8))keys.Add(Key.W);
   if(held&&!previousHeld){lastInput=Now;if(requests==0)firstInput=Now;requests++;Row("input",0);}if(held)keys.Add(Key.Space);
  }else held=false;previousHeld=held;InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));if(held&&Current.context=="IntraFrameTap"){InputSystem.QueueStateEvent(keyboard,new KeyboardState());held=previousHeld=false;}InputSystem.Update();}
 static void Reset(){requests=jumps=lands=frames=nextPress=0;meanInputDelay=maxInputDelay=sumFlight=maxGroundDelay=0;minFlight=100;maxFlight=0;previousHeld=held=false;peak=0;lastLand=-100;
  var position=Current.context=="AfterRamp"?new Vector3(18,.25f,-93):new Vector3(0,.05f,-100);motor.ResetTo(position,Quaternion.identity);session.progress.ResetAt(0,position);session.view.Snap(0);Physics.SyncTransforms();initialY=position.y;Application.targetFrameRate=Current.fps;Time.fixedDeltaTime=Current.fps==30?.01f:Current.fps==120?.033333f:.02f;began=Now;ready=true;}
 static void Tick(){try{
  Require(errors==0,"Runtime console errors.");Require(session.Deaths==0,"Cadence fixture died.");if(!session.ControlsAllowed)return;if(!ready){Reset();return;}frames++;peak=Mathf.Max(peak,motor.transform.position.y-(jumps>0?launchY:initialY));if(motor.JumpBufferRemaining>0 && !motor.Grounded)buffered++;
  double end=PressAt(Current.count-1)+Math.Max(Current.hold,.75)+.15;if(Now-began<end)return;
  if(Current.required){Require(requests==Current.count && jumps==Current.count && lands==jumps,$"Missing input/jump/landing: {requests}/{jumps}/{lands}, expected {Current.count}.");Require(maxInputDelay<=session.settings.jumpBuffer+2d/Current.fps+.02,"Input remained locked beyond buffer/frame tolerance.");
   if(Current.context=="Held"){Require(minFlight>.6 && maxFlight<.8 && peak>1.5,"Held reach/flight was degraded.");}
   else{Require(minFlight>.30 && maxFlight<.46,"Anomalous short flight.");Require(peak>=.7,"Short tap has insufficient useful height.");}
   if(Current.context=="BeforeLandingBuffer")Require(maxGroundDelay<2d/Current.fps+.02,"Landing recovery blocked buffered jump.");
  }
  report.AppendLine(FormattableString.Invariant($"{(Current.required?"PASS":"DIAGNOSTIC")} case={index} targetFPS={Current.fps} observedFPS={frames/(Now-began):F1} BPM cadence={Current.bpm} spacing={Current.spacing:F6}s jitter=+/-{Current.jitter*1000:F0}ms {Current.context}: requests/jumps/landings={requests}/{jumps}/{lands}; flight={minFlight:F6}..{maxFlight:F6}s mean={(lands>0?sumFlight/lands:0):F6}; height={peak:F3}m; max input delay={maxInputDelay*1000:F2}ms; landing-to-buffered-takeoff={maxGroundDelay*1000:F2}ms."));
  index++;if(index>=cases.Count){report.AppendLine($"Completed {cases.Count} cases; {buffered} frames observed a pending single aerial buffer. No music BPM/pitch changes; BPM labels are input metronomes on identical free-jump physics. Global Physics.gravity untouched.");Finish("PASS actual free-jump cadence suite");return;}Reset();
 }catch(Exception e){Finish("FAIL case "+index+" "+Current.context+": "+e);}}
 static void Finish(string value){if(result!=null)return;result=value;Directory.CreateDirectory("TestResults/Phase051B");string name=rampOnly?"RampHeights":"Cadence";File.WriteAllText("TestResults/Phase051B/"+name+".txt",value+"\n"+report);File.WriteAllText("TestResults/Phase051B/"+name+".csv",csv.ToString());Debug.Log(value);EditorApplication.ExitPlaymode();}
}
}
