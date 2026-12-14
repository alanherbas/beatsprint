using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Checks the baked immutable design once, never regenerates during a retry.
[DefaultExecutionOrder(-500)]
public sealed class ParkourGraphWorld : MonoBehaviour {
 public ParkourGraphRoute graph;public ParkourSession session;
 public string RecipeHash=>graph&&graph.Ready?graph.Data.fingerprint:"";
 void Awake(){try{ValidateBakedWorld();ParkourLegacySlideSupports.Apply(gameObject,graph.Data);if(!session.GetComponent<FatalFallGuard>())session.gameObject.AddComponent<FatalFallGuard>().Bind(session,graph.Data);}catch(Exception){if(session){session.enabled=false;if(session.motor){session.motor.Lock(ParkourMotionState.Dead);session.motor.enabled=false;}if(session.chase)session.chase.enabled=false;if(session.clock)session.clock.Stop(BeatClock.MusicState.Waiting);}enabled=false;throw;}}
 void ValidateBakedWorld(){
  if(!graph||!graph.Ready||!session)throw new InvalidOperationException("Missing procedural parkour bindings.");
  var recipe=graph.Data;
  if(recipe.fingerprint!=recipe.ContentHash())throw new InvalidOperationException("Parkour recipe hash mismatch; explicitly regenerate from the Editor tool.");
  if(JsonUtility.ToJson(recipe.motion)!=JsonUtility.ToJson(ParkourTraversalProfile.From(session.settings)))throw new InvalidOperationException("Motor capabilities differ from the validated parkour recipe. Regenerate before playing.");
  if(!recipe.validation.Success)throw new InvalidOperationException(recipe.validation.diagnostic);
  if(recipe.algorithmVersion>=3){if(Mathf.Abs(session.settings.chaseDifficultyMultiplier-Phase071Validation.DifficultyMultiplier(recipe))>.0001f)throw new InvalidOperationException("Chase difficulty changed; regenerate before playing.");var p=recipe.phase071;if(p==null)throw new InvalidOperationException("Missing Phase071 snapshot.");if(p.pressure!=null&&(!session.chase.pressure||JsonUtility.ToJson(p.pressure)!=JsonUtility.ToJson(session.chase.pressure.parameters)))throw new InvalidOperationException("Chase pressure changed; regenerate before playing.");var a=session.motor.advanced;if(a&&a.settings&&(p.alternatingChains!=a.settings.enableAlternatingWallChains||Math.Abs(p.contactGrace-a.settings.wallContactGrace)>.0001||Math.Abs(p.jumpBuffer-a.settings.wallJumpBuffer)>.0001||Math.Abs(p.wallAssistance-a.settings.wallDetectionAssistance)>.0001))throw new InvalidOperationException("Wall chain settings changed; regenerate before playing.");}
  if(recipe.algorithmVersion>=2&&recipe.advanced!=null){
   if(recipe.advanced.links.Count>0&&(!session.motor.advanced||!session.motor.advanced.settings||JsonUtility.ToJson(recipe.advanced.capabilities)!=JsonUtility.ToJson(AdvancedTraversalSnapshot.From(session.motor.advanced.settings))))throw new InvalidOperationException("Advanced capabilities changed; regenerate the recipe.");
   if(recipe.advanced.budget.enabled){if(!session.deadline)throw new InvalidOperationException("Music Deadline component missing.");if(!session.deadline.Enabled)Debug.LogWarning("Music Deadline explicitly disabled in Inspector.",this);else if(session.deadline.MusicDuration>0&&(Math.Abs(recipe.advanced.budget.musicDuration-session.deadline.MusicDuration)>.02||recipe.advanced.budget.safeAllNovaTimeEstimate>session.deadline.Limit))throw new InvalidOperationException("Music/deadline budget changed; regenerate before playing.");}
  }
  graph.Prepare();session.progress.route.Rebuild();
  if(!recipe.usedAnalysis)Debug.LogWarning("BEATSPRINT parkour BPMOnly: "+recipe.fallbackReason,this);
 }
 void OnDrawGizmosSelected(){if(!graph||!graph.Ready)return;foreach(var edge in graph.Data.edges){Gizmos.color=edge.branch==2?Color.magenta:edge.action==ParkourTraversalAction.Walk?Color.cyan:Color.yellow;Gizmos.DrawLine(edge.points[0]+Vector3.up*.15f,edge.points[1]+Vector3.up*.15f);}foreach(var cp in graph.Data.checkpoints){Gizmos.color=Color.green;Gizmos.DrawWireSphere(cp.position,.7f);}}
}
}
