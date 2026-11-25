using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class ParkourJumpMeasurement {
 const string Flag="Beatsprint.JumpMeasurement";static ParkourSession session;static ParkourMotor motor;static Keyboard keyboard;
 static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static readonly int[] Fps={30,60,120,144};static int rate,trial,jumps,lands,requests,errors;static bool down,wasDown,ready;static double began,launch,lastLanding=-100,inputAt,deadline;static string result;static float peak,baseY;
 static readonly StringBuilder rows=new StringBuilder();static FieldInfo buffer,sim;
 static ParkourJumpMeasurement(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying && deadline>0 && EditorApplication.timeSinceStartup>deadline)Finish("FAIL measurement timeout");}};}
 public static void Baseline(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();motor=session.motor;session.captureMouse=false;session.chase.settings=UnityEngine.Object.Instantiate(session.settings);session.chase.settings.enableChaseZone=false;
   keyboard=InputSystem.AddDevice<Keyboard>("Jump baseline measurement");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   rows.Clear();rows.AppendLine("fps,trial,event,dsp,flight_or_delay,feet_y,peak,buffer_remaining");rate=trial=jumps=lands=requests=errors=0;ready=down=wasDown=false;result=null;deadline=EditorApplication.timeSinceStartup+120;
   buffer=typeof(ParkourMotor).GetField("jumpUntil",BindingFlags.Instance|BindingFlags.NonPublic);sim=typeof(ParkourMotor).GetField("simulationTime",BindingFlags.Instance|BindingFlags.NonPublic);
   motor.Jumped+=Jump;motor.Landed+=Land;Application.logMessageReceived+=Log;var driver=motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }else if(state==PlayModeStateChange.ExitingPlayMode){motor.Jumped-=Jump;motor.Landed-=Land;Application.logMessageReceived-=Log;InputSystem.RemoveDevice(keyboard);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;}
  else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
 static double Now=>AudioSettings.dspTime;
 static void Row(string label,double value){double remaining=(double)buffer.GetValue(motor)-(double)sim.GetValue(motor);rows.AppendLine(FormattableString.Invariant($"{Fps[rate]},{trial},{label},{Now:F6},{value:F6},{motor.transform.position.y:F6},{peak:F6},{remaining:F6}"));}
 static void Jump(){jumps++;launch=Now;Row("takeoff",Now-inputAt);Row("previous_landing_to_takeoff",Now-lastLanding);}
 static void Land(float impact){lands++;lastLanding=Now;Row("landing",Now-launch);Row("impact_speed",impact);}
 static void Input(){down=false;if(ready && session.ControlsAllowed){double t=Now-began;if(trial<4){double hold=trial==0?.03:trial==1?.07:trial==2?.12:1;down=t>=.2&&t<.2+hold;}else{double beat=60d/134;for(int i=0;i<6;i++){double press=.2+i*beat;if(t>=press&&t<press+.05)down=true;}}}
  if(down&&!wasDown){inputAt=Now;requests++;Row("input",0);}wasDown=down;InputSystem.QueueStateEvent(keyboard,down?new KeyboardState(Key.Space):new KeyboardState());InputSystem.Update();}
 static void ResetTrial(){motor.ResetTo(session.spawn.position,session.spawn.rotation);Application.targetFrameRate=Fps[rate];began=Now;peak=baseY=motor.transform.position.y;jumps=lands=requests=0;ready=true;wasDown=false;}
 static void Tick(){if(errors>0){Finish("FAIL console errors");return;}if(!session.ControlsAllowed)return;if(!ready){ResetTrial();return;}peak=Mathf.Max(peak,motor.transform.position.y-baseY);
  double duration=trial<4?1.45:3.5;if(Now-began<duration)return;Row($"summary_requests_{requests}_jumps_{jumps}_landings_{lands}",0);trial++;if(trial>=5){trial=0;rate++;}if(rate>=Fps.Length){Finish("PASS baseline measured real input/CharacterController; no gameplay tuning applied");return;}ResetTrial();}
 static void Finish(string value){if(result!=null)return;result=value;Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/Baseline.csv",rows.ToString());File.WriteAllText("TestResults/Phase051B/Baseline.txt",value);Debug.Log(value);EditorApplication.ExitPlaymode();}
}
}
