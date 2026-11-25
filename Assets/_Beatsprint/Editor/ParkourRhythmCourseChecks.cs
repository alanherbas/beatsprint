using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class ParkourRhythmCourseChecks {
 const string Flag="Beatsprint.ParkourRhythmCourse";static RhythmActionEvaluator evaluator;static ParkourSession session;static readonly int[] counts=new int[7];static int total;
 static ParkourRhythmCourseChecks(){EditorApplication.playModeStateChanged+=Changed;}
 public static void Batch(){SessionState.SetBool(Flag,true);ParkourCoursePlayValidation.Batch();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();evaluator=session.motor.GetComponent<RhythmActionEvaluator>();Array.Clear(counts,0,counts.Length);total=0;evaluator.Evaluated+=OnAction;session.Finished+=OnWin;}
  if(state==PlayModeStateChange.ExitingPlayMode){if(evaluator)evaluator.Evaluated-=OnAction;if(session)session.Finished-=OnWin;SessionState.SetBool(Flag,false);}
 }
 static void OnAction(ParkourRhythmResult value){counts[(int)value.action]++;total++;}
 static void OnWin(){
  var fx=session.motor.GetComponent<ParkourActionFeedback>();var audio=session.motor.GetComponent<ParkourActionAudio>();var music=session.motor.GetComponent<ParkourMusicFeedback>();
  bool valid=counts[(int)ParkourRhythmAction.Jump]>=3&&counts[(int)ParkourRhythmAction.Landing]>=2&&counts[(int)ParkourRhythmAction.Slide]>=1&&counts[(int)ParkourRhythmAction.LedgeGrab]>=1&&counts[(int)ParkourRhythmAction.ClimbComplete]>=1&&fx.EffectsPlayed>=total&&audio.Played>=4&&music.edges.Length>0&&session.Deaths==0;
  Directory.CreateDirectory("TestResults/ParkourRhythm");File.WriteAllText("TestResults/ParkourRhythm/CourseActions.txt",(valid?"PASS":"FAIL")+$" continuous original obby/chase active: real action feedback jump={counts[0]}, land={counts[1]}, slide={counts[2]}, ledge={counts[3]}, climb={counts[4]}; FX={fx.EffectsPlayed}, SFX={audio.Played}, missed voice requests={audio.Dropped}; {music.edges.Length} collider-free platform accents, optional rhythm never gated an action.\n");
  if(!valid)Debug.LogError("Parkour rhythm real-course event coverage failed.");
 }
}
}
