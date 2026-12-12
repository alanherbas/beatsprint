using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase091BRepro {
 const string Flag="Phase091B.Repro";static ParkourSession session;static int stage;static double due,timeout;static StringBuilder report;
 static Phase091BRepro(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Tick;}
 public static void Batch(){EditorSceneManager.OpenScene(Phase091Setup.DemoScene);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange value){if(!SessionState.GetBool(Flag,false))return;if(value==PlayModeStateChange.EnteredPlayMode){report=new StringBuilder();stage=0;timeout=EditorApplication.timeSinceStartup+35;}if(value==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(0);}}
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying)return;EditorApplication.QueuePlayerLoopUpdate();try{
  if(EditorApplication.timeSinceStartup>timeout)throw new Exception("Reproduction timeout");if(!session)session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(!session||!session.ControlsAllowed||EditorApplication.timeSinceStartup<due)return;
  var r=session.progress.route.graph.Data;var motor=session.motor;
  if(stage==0){motor.enabled=false;session.chase.enabled=false;session.captureMouse=false;
   var module=r.segments.First(m=>m.definition.kind==ParkourModuleKind.WallRunLeft);var edge=module.edges.Select(i=>r.edges[i]).Last();var side=Vector3.Cross(Vector3.up,edge.points[1]-edge.points[0]).normalized;var p=Vector3.Lerp(edge.points[0],edge.points[1],.6f)+side*4.65f;
   motor.ResetTo(p+Vector3.up*.04f,Quaternion.identity);motor.Body.Move(Vector3.down*.05f);float progress=Mathf.Lerp(edge.progressStart,edge.progressEnd,.6f);session.progress.ResetAt(progress,motor.transform.position);session.chase.ResetTo(progress+1);
   report.AppendLine($"Physical side bypass: feet={motor.transform.position}, support={ParkourGraphGeometry.Support(r,motor.transform.position,.15f)}, consumed={progress<session.chase.Distance}, lethal={session.chase.PhysicallyReached(motor.transform.position,progress,motor.Body.radius)}");
   motor.Body.Move(Vector3.up*4);report.AppendLine($"Physical upper bypass: feet={motor.transform.position}, lethal={session.chase.PhysicallyReached(motor.transform.position,progress,motor.Body.radius)}");
   var final=r.segments.Last();Vector3 forward=final.exitRotation*Vector3.forward;motor.ResetTo(final.exitPosition-forward*3+Vector3.up*2.65f,final.exitRotation);session.progress.ResetAt(r.totalProgress-8,motor.transform.position);motor.Body.Move(forward*2.9f);due=EditorApplication.timeSinceStartup+.25;stage++;return;
  }
  report.AppendLine("Physical aerial finish sweep: state="+session.State+", route="+session.progress.Distance+"/"+r.totalProgress+", feet="+motor.transform.position);
  report.AppendLine("Combination roofs without side supports: "+r.solids.Count(s=>s.label=="Combination low roof"));Directory.CreateDirectory("TestResults/Phase091B");File.WriteAllText("TestResults/Phase091B/Before.txt",report.ToString());Debug.Log(report.ToString());EditorApplication.ExitPlaymode();
 }catch(Exception e){Directory.CreateDirectory("TestResults/Phase091B");File.WriteAllText("TestResults/Phase091B/Before.txt",e.ToString());SessionState.SetBool(Flag,false);EditorApplication.Exit(1);}}
}
}
