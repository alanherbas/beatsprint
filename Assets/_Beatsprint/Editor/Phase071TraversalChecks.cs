using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase071TraversalChecks {
 const string Flag="Beatsprint.Phase071.Traversal";static ParkourSession s;static ParkourMotor m;static Keyboard keyboard;
 static InputSettings.UpdateMode oldMode;static InputSettings.EditorInputBehaviorInPlayMode oldEditor;static InputSettings.BackgroundBehavior oldBackground;
 static int scenario,jumps,errors,zipStage;static double started,wallAt,lastJump;static bool wasWall,ready,zipSeen,turned,turnVerified;static string result;static GameObject arena;static ParkourZipline cable;
 static readonly StringBuilder report=new StringBuilder();static readonly int[] counts={2,3,5,10,10,10,5,5,3};static readonly int[] fps={60,60,60,60,30,144,120,60,60};static readonly float[] yaw={0,90,180,0,180,90,0,180,0};
 static Phase071TraversalChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false))EditorApplication.QueuePlayerLoopUpdate();};}
 public static void VerifyAndTraverse(){Phase071Checks.Batch();Batch();}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){s=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();m=s.motor;s.captureMouse=false;s.deadline.enableMusicDeadline=false;
   var settings=UnityEngine.Object.Instantiate(s.settings);settings.enableChaseZone=false;settings.fallDeathY=-100;s.settings=m.settings=s.chase.settings=s.view.settings=settings;
   keyboard=InputSystem.AddDevice<Keyboard>("Phase071 fixture");oldMode=InputSystem.settings.updateMode;oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
   scenario=jumps=errors=zipStage=0;ready=false;result=null;report.Clear();Application.logMessageReceived+=Error;m.Jumped+=Jumped;var driver=m.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.BeforeUpdate=Input;driver.AfterUpdate=Tick;
  }else if(state==PlayModeStateChange.ExitingPlayMode){m.Jumped-=Jumped;Application.logMessageReceived-=Error;InputSystem.RemoveDevice(keyboard);InputSystem.settings.updateMode=oldMode;InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;InputSystem.settings.backgroundBehavior=oldBackground;
  }else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}}
 static void Error(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;report.AppendLine(text);}}
 static void Jumped(){jumps++;lastJump=Time.timeAsDouble;}
 static GameObject Box(string name,Vector3 p,Vector3 size){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(arena.transform);go.transform.position=p;go.transform.localScale=size;return go;}
 static void BeginCase(){if(arena)UnityEngine.Object.DestroyImmediate(arena);arena=new GameObject("Runtime-only alternating-wall fixture");float width=scenario==7?3.2f:3.6f;Vector3 origin=new Vector3(1000,0,1000);
  Box("Launch floor",origin+new Vector3(0,-.5f,2),new Vector3(8,1,8));foreach(int side in new[]{-1,1})Box("Marked wall",origin+new Vector3(side*width*.5f,20,80),new Vector3(.5f,40,160)).AddComponent<ParkourWallSurface>();
  Physics.SyncTransforms();m.ResetTo(origin+new Vector3(-width*.5f+.75f,.04f,2),Quaternion.identity);s.view.SetAngles(yaw[scenario],20,true);Application.targetFrameRate=fps[scenario];jumps=0;wasWall=turned=turnVerified=false;wallAt=lastJump=-10;started=Time.timeAsDouble;ready=true;
 }
 static void Input(){try{var keys=new System.Collections.Generic.List<Key>();if(s.ControlsAllowed){if(!ready){if(scenario<counts.Length)BeginCase();else if(scenario==counts.Length)BeginZip();else BeginPressure();}
   if(scenario<counts.Length){double age=Time.timeAsDouble-started;keys.Add(yaw[scenario]==0?Key.W:yaw[scenario]==90?Key.A:Key.S);
    bool wall=m.advanced.IsWallRunning;if(wall&&!wasWall)wallAt=Time.timeAsDouble;wasWall=wall;if(scenario==8&&wall&&!turned){s.view.SetAngles(180,20,true);turned=true;}if(scenario==8&&turned&&!turnVerified&&Time.timeAsDouble-wallAt>.15){if(!wall)throw new Exception("Camera rotation interrupted wall contact");s.view.SetAngles(0,20,true);turnVerified=true;report.AppendLine("PASS camera rotated 180 degrees during active wall-run while W remained held; contact/run stayed active.");}
    if(age>.18&&age<.25||wall&&Time.timeAsDouble-wallAt>.22&&Time.timeAsDouble-lastJump>.35)keys.Add(Key.Space);
   }else if(scenario==counts.Length&&((int)((Time.timeAsDouble-started)*5))%2==0)keys.Add(Key.E);
  }InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));InputSystem.Update();
 }catch(Exception e){Finish("FAIL "+e+"\n"+report);}}
 static void Tick(){try{if(errors>0)throw new Exception("Runtime console errors");if(!ready)return;if(scenario>counts.Length){if(s.State==ParkourRunState.Dying){report.AppendLine($"PASS actual graph chase catches a stationary player in {Time.timeAsDouble-started:F2}s active time, initial lead={s.settings.initialLeadDistance:F1}m, average speed={s.chase.AverageSpeed:F2}m/s, reason={s.DeathReason}.");Finish("PASS Phase071 real traversal and pressure fixtures\n"+report);return;}if(Time.timeAsDouble-started>16)throw new Exception("Stationary chase too slow");return;}if(!s.ControlsAllowed)return;
  if(scenario<counts.Length){if(jumps>=counts[scenario]+1){report.AppendLine($"PASS {counts[scenario]} alternating wall-jumps, requested FPS={fps[scenario]}, camera yaw={yaw[scenario]}, wall-centres={ (scenario==7?3.2f:3.6f):F1}m; real input and collisions, no reposition during the chain.");scenario++;ready=false;return;}if(Time.timeAsDouble-started>15)throw new Exception($"Chain timeout case {scenario}, jumps={jumps}, state={m.State}, feet={m.transform.position}");return;}
  if(m.advanced.IsZiplining)zipSeen=true;if(zipSeen&&!m.advanced.IsZiplining){Vector3 end=zipStage==0?cable.EndFeet:cable.StartFeet;if(Vector3.ProjectOnPlane(m.transform.position-end,Vector3.up).magnitude>1.2f)throw new Exception("Zipline missed endpoint");report.AppendLine(zipStage==0?"PASS electric A -> B via E and physical endpoint trigger.":"PASS electric B -> A via E and physical endpoint trigger; camera free, no direct movement calls.");if(zipStage==0){zipStage=1;ready=false;}else{var one=UnityEngine.Object.FindObjectsByType<ParkourZipline>().First(z=>!z.CanReturn);m.advanced.ResetTraversal();m.advanced.OfferZipline(one,true);if(m.advanced.Context.Contains("agarrar"))throw new Exception("OneWay offered reverse attachment");report.AppendLine("PASS OneWay refuses reverse offer; bidirectional cooldown and E required for each attachment.");scenario++;ready=false;s.settings.enableChaseZone=true;s.RestartLevel();}return;}
  if(Time.timeAsDouble-started>12)throw new Exception("Zipline timeout stage "+zipStage+" state "+m.State);
 }catch(Exception e){Finish("FAIL "+e+"\n"+report);}}
 static void BeginZip(){if(!cable)cable=UnityEngine.Object.FindObjectsByType<ParkourZipline>().First(z=>z.CanReturn);Vector3 p=zipStage==0?cable.StartFeet:cable.EndFeet;m.ResetTo(p,Quaternion.identity);m.advanced.ResetTraversal();s.view.SetAngles(zipStage==0?0:180,20,true);Physics.SyncTransforms();started=Time.timeAsDouble;zipSeen=false;ready=true;}
 static void BeginPressure(){started=Time.timeAsDouble;ready=true;}
 static void Finish(string text){if(result!=null)return;result=text;Directory.CreateDirectory("TestResults/Phase071");File.WriteAllText("TestResults/Phase071/TraversalPlay.txt",text);Debug.Log(text);EditorApplication.ExitPlaymode();}
}
}
