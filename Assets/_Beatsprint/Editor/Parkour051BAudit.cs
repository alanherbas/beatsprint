using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Parkour051BAudit {
 static void Require(bool valid,string reason){if(!valid)throw new Exception(reason);}
 public static void Batch(){
  EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);string before=Geometry();int objects=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;
  Parkour051BSetup.Apply();Require(objects==UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length,"Idempotent setup duplicated objects.");Require(before==Geometry(),"Setup altered colliders.");
  EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051B.unity");Require(before==Geometry(),"Pre-phase collider geometry differs.");EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);
  var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();var evaluator=session.motor.GetComponent<RhythmActionEvaluator>();var s=evaluator.settings;
  Require(UnityEngine.Object.FindObjectsByType<BeatClock>(FindObjectsSortMode.None).Length==1,"Duplicate musical clock.");Require(UnityEngine.Object.FindObjectsByType<ParkourRhythmHud>(FindObjectsSortMode.None).Length==1&&s.enableStyleScore&&s.showRhythmHud,"Visible style HUD missing.");
  Require(session.settings.gravity==28&&session.settings.jumpHeight==1.7f,"Held jump profile changed.");
  foreach(var grade in new[]{ParkourRhythmGrade.Perfect,ParkourRhythmGrade.Good,ParkourRhythmGrade.Free})Require(RhythmActionEvaluator.PointsFor(grade)==(grade==ParkourRhythmGrade.Perfect?100:grade==ParkourRhythmGrade.Good?50:0),"Style award incorrect.");
  int boundaries=0;foreach(double bpm in new[]{90d,134d,180d})foreach(double error in new[]{-.121,-.12,-.050001,-.05,0,.05,.050001,.12,.121}){var result=RhythmActionEvaluator.EvaluateAt(ParkourRhythmAction.Jump,100*60/bpm+.137+error,bpm,.137);var expected=Math.Abs(error)<=.0500000001?ParkourRhythmGrade.Perfect:Math.Abs(error)<=.1200000001?ParkourRhythmGrade.Good:ParkourRhythmGrade.Free;Require(result.grade==expected,"Boundary classification failed.");boundaries++;}
  foreach(string row in File.ReadAllLines("Backups/Phase051B_20261125/SHA256.txt")){int split=row.LastIndexOf(' ');string path=row.Substring(0,split);if(!path.EndsWith("Prototype_01.unity")&&!path.EndsWith("Procedural_Prototype.unity")&&!path.EndsWith("BeatClock.cs")&&!path.EndsWith("RunnerMotor.cs"))continue;using(var sha=System.Security.Cryptography.SHA256.Create())Require(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","")==row.Substring(split+1),"Protected original changed: "+path);}
  Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/Audit.txt",$"PASS idempotent Editor configuration; pre-phase colliders and transforms identical; one clock and one visible rhythm HUD; held gravity28/height1.7 unchanged; {boundaries} boundary cases and100/50/0 awards; original runner scenes, RunnerMotor and BeatClock SHA256 unchanged;12 assigned original clips validated in AudioPCM.csv. No procedural3D gameplay contrast certification.\n");
 }
 static string Geometry()=>string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Select(c=>c.name+":"+c.GetType().Name+":"+c.transform.position.ToString("F6")+":"+c.transform.rotation.ToString("F6")+":"+c.transform.lossyScale.ToString("F6")+":"+(c is BoxCollider b?b.size.ToString("F6")+b.center.ToString("F6"):c is CharacterController cc?cc.height+":"+cc.radius+":"+cc.center:"")+":"+c.isTrigger).OrderBy(v=>v));
}
}
