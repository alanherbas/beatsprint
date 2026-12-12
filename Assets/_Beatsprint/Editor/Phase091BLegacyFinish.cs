using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Beatsprint.Parkour;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase091BLegacyFinish {
 const string Flag="Phase091B.LegacyFinish";static bool placed;static int frame;
 static Phase091BLegacyFinish(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){placed=false;frame=0;}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(0);}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying)return;EditorApplication.QueuePlayerLoopUpdate();var s=Object.FindAnyObjectByType<ParkourSession>();if(!s||!s.ControlsAllowed&&!placed)return;if(!placed){placed=true;s.motor.enabled=false;s.chase.enabled=false;var feet=new Vector3(86.4f,4.26f,42.6f);s.motor.ResetTo(feet,Quaternion.identity);s.progress.ResetAt(s.progress.route.Length-1,feet);Physics.SyncTransforms();var v=s.finishDetector.Volume;bool sweep=v.Sweep(feet,feet,out var u);bool ray=Physics.Raycast(feet+Vector3.up*.2f,Vector3.down,out var hit,v.size.y+.5f,~0,QueryTriggerInteraction.Ignore);File.WriteAllText("TestResults/Phase091B/LegacyFinishDiagnostic.txt",$"state={s.State} controls={s.ControlsAllowed} origin={v.origin} center={v.center} size={v.size} feet={feet} sweep={sweep} ray={ray} hit={(ray?hit.collider.name:"none")} point={hit.point} clock={s.clock.MusicTime}\n");s.finishDetector.CheckCurrent();}if(++frame<4)return;File.AppendAllText("TestResults/Phase091B/LegacyFinishDiagnostic.txt",$"after={s.State} requested={s.finishDetector.AcceptedArrivals}\n");EditorApplication.ExitPlaymode();}
}
}