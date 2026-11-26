using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Checks the baked immutable design once, never regenerates during a retry.
[DefaultExecutionOrder(-500)]
public sealed class ParkourGraphWorld : MonoBehaviour {
 public ParkourGraphRoute graph;public ParkourSession session;
 public string RecipeHash=>graph&&graph.Ready?graph.Data.fingerprint:"";
 void Awake(){try{ValidateBakedWorld();}catch(Exception){if(session){session.enabled=false;if(session.motor){session.motor.Lock(ParkourMotionState.Dead);session.motor.enabled=false;}if(session.chase)session.chase.enabled=false;if(session.clock)session.clock.Stop(BeatClock.MusicState.Waiting);}enabled=false;throw;}}
 void ValidateBakedWorld(){
  if(!graph||!graph.Ready||!session)throw new InvalidOperationException("Missing procedural parkour bindings.");
  var recipe=graph.Data;
  if(recipe.fingerprint!=recipe.ContentHash())throw new InvalidOperationException("Parkour recipe hash mismatch; explicitly regenerate from the Editor tool.");
  if(JsonUtility.ToJson(recipe.motion)!=JsonUtility.ToJson(ParkourTraversalProfile.From(session.settings)))throw new InvalidOperationException("Motor capabilities differ from the validated parkour recipe. Regenerate before playing.");
  if(!recipe.validation.Success)throw new InvalidOperationException(recipe.validation.diagnostic);
  graph.Prepare();session.progress.route.Rebuild();
  if(!recipe.usedAnalysis)Debug.LogWarning("BEATSPRINT parkour BPMOnly: "+recipe.fallbackReason,this);
 }
 void OnDrawGizmosSelected(){if(!graph||!graph.Ready)return;foreach(var edge in graph.Data.edges){Gizmos.color=edge.branch==2?Color.magenta:edge.action==ParkourTraversalAction.Walk?Color.cyan:Color.yellow;Gizmos.DrawLine(edge.points[0]+Vector3.up*.15f,edge.points[1]+Vector3.up*.15f);}foreach(var cp in graph.Data.checkpoints){Gizmos.color=Color.green;Gizmos.DrawWireSphere(cp.position,.7f);}}
}
}
