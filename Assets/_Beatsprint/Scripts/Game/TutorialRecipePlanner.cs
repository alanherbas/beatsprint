using System;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEngine;
namespace Beatsprint.Game {
public static class TutorialRecipePlanner {
 public const int AuthoringVersion=3;
 static void PreserveTeachingNovas(ParkourGraphRecipe r){
  // The old single-jump lesson offered four NOVAS. Keep its reward count on safe approach/landing ground.
  foreach(var m in r.segments.Where(s=>s.definition.kind==ParkourModuleKind.WallJumpChain)){
   int count=r.novas.Count(n=>r.edges[n.edge].module==m.id);foreach(int id in m.edges){if(count>=4)break;var e=r.edges[id];if(e.action!=ParkourTraversalAction.Walk)continue;var feet=ParkourGraphGeometry.At(e,.25f);r.novas.Add(new ParkourGraphNova{id=r.novas.Count,edge=id,feet=feet,position=feet+Vector3.up*.85f});count++;}
  }
  r.completionWitness=ParkourGraphWitness.Build(r,false,false);r.masteredWitness=ParkourGraphWitness.Build(r,true,true);
 }
 public static int[] RemapCollected(ParkourGraphRecipe before,ParkourGraphRecipe after,int[] ids){
  var used=new System.Collections.Generic.HashSet<int>();var mapped=new System.Collections.Generic.List<int>();
  foreach(int id in ids){if(id<0||id>=before.novas.Count)throw new InvalidOperationException("Saved tutorial NOVA is invalid.");var old=before.novas[id];int module=before.edges[old.edge].module;var oldSegment=before.segments[module];var nextSegment=after.segments[module];Vector3 local=Quaternion.Inverse(oldSegment.rotation)*(old.feet-oldSegment.position);
   var candidates=after.novas.Where(n=>after.edges[n.edge].module==module&&!used.Contains(n.id)).OrderBy(n=>(Quaternion.Inverse(nextSegment.rotation)*(n.feet-nextSegment.position)-local).sqrMagnitude).ThenBy(n=>n.id);var match=candidates.FirstOrDefault();if(match==null)throw new InvalidOperationException("Tutorial progress cannot be migrated without losing NOVAS; previous save retained.");used.Add(match.id);mapped.Add(match.id);
  }return mapped.ToArray();
 }
 public static ParkourGraphRecipe Build(ParkourWorldConfig config,ParkourSettings movement,GameLevel lesson){
  var a=config.advancedSettings;var r=new ParkourGraphRecipe{algorithmVersion=3,seed=lesson.seed,attempt=1,motion=ParkourTraversalProfile.From(movement),bpm=(float)config.track.Bpm,beatOffset=(float)config.track.BeatOffsetSeconds,enableChase=lesson.enableChase,chaseSpeed=config.baseChaseSpeed,chasePressure=config.chasePressure,chaseGrace=3,initialLead=40,checkpointLead=30,sectionGrace=.8f,targetDuration=lesson.duration,configSnapshot="tutorial-authoring-v1:"+lesson.id+(lesson.continuousTutorial?":continuous-v2-bar-loop":""),usedAnalysis=false,fallbackReason="Tutorial authored with validated generator modules",advanced=new AdvancedParkourRecipe{capabilities=AdvancedTraversalSnapshot.From(a)},phase071=new Phase071RecipeData{alternatingChains=a.enableAlternatingWallChains,contactGrace=a.wallContactGrace,jumpBuffer=a.wallJumpBuffer,wallAssistance=a.wallDetectionAssistance}};
  Vector3 p=Vector3.zero;Quaternion q=Quaternion.identity;int previous=-1,checkpoint=0;r.musicalSections.Add(new MusicalSectionPlan{phrase=0,start=0,end=config.track.Clip?config.track.Clip.length:lesson.duration,intensity=.25f,section=MusicSectionKind.LowEnergy});
  if(lesson.continuousTutorial)r.configSnapshot+="|teaching-authoring:"+AuthoringVersion;
  foreach(var authoredKind in lesson.modules){var kind=lesson.continuousTutorial&&authoredKind==ParkourModuleKind.WallJump?ParkourModuleKind.WallJumpChain:authoredKind;var definition=config.catalog.First(d=>d.kind==kind);var segment=ParkourModuleGeometry.Build(r,definition.Snapshot(),p,q,previous);segment.expectedStart=r.expectedDuration;segment.expectedDuration=ParkourGraphWitness.EstimateModule(r,segment)+.8f;segment.musicalSection=0;segment.intensity=.25f;r.expectedDuration+=segment.expectedDuration;if(segment.id>0&&(segment.id%4==0||segment.id==lesson.stageTwoModule-1||segment.id==lesson.stageThreeModule-1)&&segment.id<lesson.modules.Length-1)segment.checkpointIndex=++checkpoint;p=segment.exitPosition;q=segment.exitRotation;previous=segment.exit;}
  ParkourGraphWitness.Populate(r,3.5f);if(lesson.continuousTutorial)PreserveTeachingNovas(r);r.advanced.budget=ParkourTimePlanning.Evaluate(r,config);if(lesson.continuousTutorial){var b=r.advanced.budget;float period=(float)TutorialMusic.LoopFrames(config.track)/config.track.Clip.frequency;b.musicDuration=Mathf.Ceil((b.safeAllNovaTimeEstimate+15)/period)*period;b.estimatedTimeMargin=b.musicDuration+b.gracePeriod-b.safeAllNovaTimeEstimate;r.targetDuration=300;}r.validation=ParkourGraphValidator.Validate(r);if(!r.validation.Success)throw new InvalidOperationException("Tutorial no válido: "+r.validation.diagnostic);r.fingerprint=r.ContentHash();return r;
 }
}
}
