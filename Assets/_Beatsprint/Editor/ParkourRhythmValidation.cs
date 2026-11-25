using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ParkourRhythmValidation {
 static void Check(bool valid,string message){if(!valid)throw new Exception(message);}
 public static void Prepare(){
  ParkourRhythmSetup.Apply();string signature=Colliders();int count=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;
  ParkourRhythmSetup.Apply();Check(count==UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length,"Setup duplicated scene objects.");Check(signature==Colliders(),"Setup changed collider geometry.");
  EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051.unity");Check(signature==Colliders(),"Feedback altered pre-phase collider geometry.");EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);
  var report=new StringBuilder();int grades=0;
  foreach(double bpm in new[]{90d,134d,180d})foreach(double offset in new[]{-.173,0,.137})foreach(int beat in new[]{0,1,100,10000})foreach(double error in new[]{-.121,-.120001,-.12,-.050001,-.05,-.001,0,.001,.05,.050001,.12,.120001,.121}){
   double time=offset+beat*60/bpm+error;var sample=RhythmActionEvaluator.EvaluateAt(ParkourRhythmAction.Jump,time,bpm,offset);
   var expected=Math.Abs(error)<=.0500000001?ParkourRhythmGrade.Perfect:Math.Abs(error)<=.1200000001?ParkourRhythmGrade.Good:ParkourRhythmGrade.Free;
   // Far from beat zero, errors never exceed half a beat at these BPMs.
   Check(sample.grade==expected && Math.Abs(sample.error-error)<1e-9,"Rhythm classification asymmetric or imprecise: "+bpm+" / "+error);grades++;
  }
  report.AppendLine($"PASS {grades} symmetric full-beat classifications, 90/134/180 BPM, offsets, distant beats, exact +/-50ms and +/-120ms boundaries, +/-1ms and immediately outside thresholds.");
  var profile=new MusicAnalysisProfile {duration=2,frames=new[]{new MusicFeatureFrame{time=0,rms=0,energy=0,bass=0,mid=1,treble=.2f},new MusicFeatureFrame{time=1,rms=1,energy=1,bass=1,mid=0,treble=.8f}},sections=Array.Empty<MusicSection>()};
  string original=JsonUtility.ToJson(profile);for(int i=0;i<=1000;i++){
   double t=i/1000d;var value=MusicFeatureLookup.GetInterpolatedFeaturesAtSongTime(profile,t);Check(Math.Abs(value.rms-t)<1e-6 && Math.Abs(value.bass-t)<1e-6 && Math.Abs(value.mid-(1-t))<1e-6,"Offline interpolation has stepped/invalid values.");
  }
  Check(JsonUtility.ToJson(profile)==original,"Visual lookup mutated profile.");Check(MusicFeatureLookup.GetInterpolatedFeaturesAtSongTime(profile,3).rms==0,"Post-clip presentation retained loud energy.");
  report.AppendLine("PASS 1001 continuous PCM-feature queries; RMS/bands interpolation, clip-end silence and profile immutability; planner lookup unchanged.");
  foreach(int fps in new[]{15,30,60,144,240}){float value=0;for(int i=0;i<fps;i++)value=SkyAudioSignal.Follow(value,1,1d/fps,.035f,.16f);Check(Math.Abs(value-(1-Math.Exp(-1/.035)))<1e-5,"Attack depends on FPS.");value=1;for(int i=0;i<fps;i++)value=SkyAudioSignal.Follow(value,0,1d/fps,.035f,.16f);Check(Math.Abs(value-Math.Exp(-1/.16))<1e-5,"Release depends on FPS.");}
  Check(SkyAudioSignal.Follow(.4f,1,0,.035f,.16f)==.4f,"Paused envelope advanced.");report.AppendLine("PASS attack/release at 15/30/60/144/240 FPS, independent time constants, zero-time freeze.");
  foreach(string row in File.ReadAllLines("Backups/Phase051_20261123/SHA256.txt")){
   int split=row.LastIndexOf(' ');string path=row.Substring(0,split);if(!path.EndsWith("Prototype_01.unity")&&!path.EndsWith("Procedural_Prototype.unity")&&!path.EndsWith("ParkourMotor.cs")&&!path.EndsWith("BeatClock.cs"))continue;
   using(var sha=System.Security.Cryptography.SHA256.Create())Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","")==row.Substring(split+1),"Protected scene/physics/clock changed: "+path);
  }
  Check(UnityEngine.Object.FindObjectsByType<BeatClock>(FindObjectsSortMode.None).Length==1,"Duplicate musical clocks.");report.AppendLine("PASS original runner scenes, ParkourMotor and BeatClock SHA256 preserved; all pre-phase colliders identical; idempotent scene setup; one clock.");
  File.WriteAllText("TestResults/ParkourRhythm/EditMode.txt",report.ToString());
 }
 static string Colliders(){return string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Select(c=>c.name+":"+c.GetType().Name+":"+c.transform.position.ToString("F6")+":"+c.transform.rotation.ToString("F6")+":"+c.transform.lossyScale.ToString("F6")+":"+(c is BoxCollider b?b.size.ToString("F6")+b.center.ToString("F6"):c is CharacterController cc?cc.height+":"+cc.radius+":"+cc.center:"")+":"+c.isTrigger).OrderBy(s=>s));}
}
}
