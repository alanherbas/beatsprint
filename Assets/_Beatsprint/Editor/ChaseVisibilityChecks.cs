using System;
using System.IO;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class ChaseVisibilityChecks {
 const string Flag="Beatsprint.ChaseVisibility";static ParkourSession s;static Renderer wall;static int samples,disabled,stalled,edgeOn,covered,lastFrame,backward,missingOutline;static float previous,minLead=999,maxDistance;static double started;static string suffix;
 static ChaseVisibilityChecks(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Sample;}
 public static void Baseline(){Begin("Before");}public static void Verify(){Begin("After");}
 static void Begin(string name){SessionState.SetString(Flag+"Name",name);SessionState.SetBool(Flag,true);ParkourGraphPlayChecks.StableApproachBatch();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;if(state==PlayModeStateChange.EnteredPlayMode){s=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();wall=s.chase.energyWall.GetComponent<Renderer>();samples=disabled=stalled=edgeOn=covered=backward=missingOutline=0;lastFrame=-1;previous=s.chase.Distance;minLead=999;maxDistance=0;started=EditorApplication.timeSinceStartup;suffix=SessionState.GetString(Flag+"Name","Before");s.Finished+=Finished;}else if(state==PlayModeStateChange.ExitingPlayMode){if(s)s.Finished-=Finished;SessionState.SetBool(Flag,false);}}
 static void Sample(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying||!s||!s.ControlsAllowed||Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;if(s.clock.MusicTime<4)return;samples++;
  if(!wall||!wall.enabled||!wall.gameObject.activeInHierarchy)disabled++;
  if(suffix=="After"&&(!wall.GetComponent<ChaseWallOutline>()||!wall.GetComponent<ChaseWallOutline>().Ready))missingOutline++;
  float d=s.chase.Distance;if(d<previous-.0001f)backward++;if(Mathf.Abs(d-previous)<.00001f)stalled++;previous=d;minLead=Mathf.Min(minLead,s.chase.Lead);
  Vector3 from=s.view.transform.position,to=wall.bounds.center;maxDistance=Mathf.Max(maxDistance,Vector3.Distance(from,to));if(Mathf.Abs(Vector3.Dot(wall.transform.forward,(from-to).normalized))<.15f)edgeOn++;
  if(Physics.Linecast(from,to,s.settings.environmentMask,QueryTriggerInteraction.Ignore))covered++;
 }
 static void Finished(){Directory.CreateDirectory("TestResults/Phase071/ChaseVisibility");string text=$"{(disabled==0&&stalled==0&&backward==0&&missingOutline==0?"PASS":"FAIL")} logical frontier continuity ({suffix}): {samples} sampled active frames, renderer inactive={disabled}, stalled={stalled}, backwards={backward}, missing outline={missingOutline}; edge-on-to-camera={edgeOn}, centre occluded by geometry={covered}, maximum camera distance={maxDistance:F2}m, minimum player lead={minLead:F2}m, mean barrier speed={s.chase.AverageSpeed:F2}m/s, elapsed Editor={EditorApplication.timeSinceStartup-started:F2}s. Occlusion/edge-on counts explain visibility, not proof of on-screen pixels. Same saved recipe, real continuous keyboard course.\n";File.WriteAllText("TestResults/Phase071/ChaseVisibility/"+suffix+".txt",text);Debug.Log(text);if(suffix=="After")ChaseOutlineRenderChecks.Verify(s);}
}
}
