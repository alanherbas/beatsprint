using Beatsprint.Game;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class Phase08ChaseChecks {
 static Phase08ChaseChecks(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("Phase08.Chase",false)){var s=Object.FindAnyObjectByType<ParkourSession>();s.chase.runBalance=s.chase.gameObject.AddComponent<ChaseRunBalance>();}if(state==PlayModeStateChange.ExitingPlayMode){SessionState.SetBool("Phase08.Chase",false);SessionState.SetBool("Phase08.Sprint",false);SessionState.SetBool("Phase08.Walk",false);}};}
 public static void Sprint(){SessionState.SetBool("Phase08.Chase",true);SessionState.SetBool("Phase08.Sprint",true);ParkourGraphPlayChecks.StableApproachBatch();}
 public static void Walk(){SessionState.SetBool("Phase08.Chase",true);SessionState.SetBool("Phase08.Walk",true);ParkourGraphPlayChecks.StableApproachBatch();}
}
}
