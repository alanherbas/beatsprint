using System;
using System.IO;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class ChaseMidRouteChecks {
 const string Flag="Beatsprint.ChaseMidRoute";static ParkourSession session;static int index,errors;static bool waiting;static double started;static string result;static readonly StringBuilder report=new StringBuilder();
 static ChaseMidRouteChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false))EditorApplication.QueuePlayerLoopUpdate();};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();session.captureMouse=false;session.deadline.enableMusicDeadline=false;var settings=UnityEngine.Object.Instantiate(session.settings);settings.countdownSeconds=.2f;session.settings=session.motor.settings=session.chase.settings=session.view.settings=settings;index=errors=0;waiting=false;result=null;report.Clear();Application.logMessageReceived+=Error;session.motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>().AfterUpdate=Tick;
 }else if(state==PlayModeStateChange.ExitingPlayMode){Application.logMessageReceived-=Error;}else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}}
 static void Error(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;report.AppendLine(text);}}
 static void Tick(){try{if(errors>0)throw new Exception("Runtime console errors");
  if(waiting){if(session.State==ParkourRunState.Dying){if(session.DeathReason!="Chase zone")throw new Exception("Unexpected death "+session.DeathReason);if(!session.chase.energyWall.gameObject.activeInHierarchy)throw new Exception("Frontier hidden at capture");report.AppendLine($"PASS stopped case {index+1}: caught after {Time.timeAsDouble-started:F2}s incl. grace; route progress={session.progress.Distance:F2}m; visible wall, actual Chase zone death.");waiting=false;index++;if(index==5){Finish("PASS catches throughout saved route\n"+report);return;}session.RestartLevel();return;}if(Time.timeAsDouble-started>12)throw new Exception("Chase did not catch stationary player at case "+index);return;}
  if(!session.ControlsAllowed)return;var data=session.progress.route.graph.Data;int module=Mathf.RoundToInt((data.segments.Count-2)*index/4f);float distance=data.segments[module].progressEnd-1.5f;var frame=session.progress.route.Evaluate(distance);Vector3 feet=frame.position+Vector3.up*.04f;session.motor.ResetTo(feet,Quaternion.LookRotation(Vector3.ProjectOnPlane(frame.tangent,Vector3.up)));session.progress.ResetAt(distance,feet);session.chase.ResetTo(distance-6);session.view.Snap(session.motor.transform.eulerAngles.y);started=Time.timeAsDouble;waiting=true;
 }catch(Exception e){Finish("FAIL "+e+"\n"+report);}}
 static void Finish(string text){if(result!=null)return;result=text;Directory.CreateDirectory("TestResults/Phase071/ChaseVisibility");File.WriteAllText("TestResults/Phase071/ChaseVisibility/CapturePoints.txt",text+"\nPositions were set only between independent cases; no reposition while waiting. Recipe/music assets unchanged; deadline disabled only in fixture.\n");Debug.Log(text);EditorApplication.ExitPlaymode();}
}
}
