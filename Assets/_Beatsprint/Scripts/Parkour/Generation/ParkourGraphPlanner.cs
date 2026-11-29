using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class ParkourGraphPlanner {
 const int PlacementAttempts=20;
 [Serializable]sealed class Snapshot {public int version=1,seed,phraseBeats,maximumModules,maximumAttempts,checkpointEveryModules;public float targetDuration,difficulty,moduleDensity,chaseSpeed,chasePressure,chaseGrace,initialLead,checkpointLead,sectionGrace,novaSpacing;public bool chase,guaranteeVariety;public ParkourMusicGeneration mode;public ParkourModuleSpec[] modules;}
 public static ParkourGraphRecipe Generate(ParkourWorldConfig config,ParkourSettings settings,int seed){
  config.Validate();var motion=ParkourTraversalProfile.From(settings);motion.Validate();var definitions=config.catalog.Where(d=>d&&d.enabledModule&&d.selectionWeight>0).ToArray();if(!definitions.Any(d=>d.kind==ParkourModuleKind.WideStraight))throw new ArgumentException("WideStraight is required as the safe entry/exit fallback.");
  definitions=definitions.Where(d=>config.enableAdvancedParkour||(int)d.kind<(int)ParkourModuleKind.WallRunLeft).ToArray();
  if(config.enableMusicDeadline&&(!config.track.Clip||config.track.Clip.length<=0))throw new ArgumentException("Music Deadline requires a readable clip duration.");
  var profile=ParkourMusicPlanning.Resolve(config,out string fallback);string last="No candidates.";float planningTarget=config.targetDurationSeconds;
  if(config.enableMusicDeadline)planningTarget=Mathf.Min(planningTarget,Mathf.Max(20,(config.track.Clip.length+config.deadlineGraceSeconds-config.deadlineReserveSeconds)/1.1f-14));
  var snapshot=new Snapshot{seed=seed,phraseBeats=config.phraseBeats,maximumModules=config.maximumModules,maximumAttempts=config.maximumAttempts,guaranteeVariety=config.guaranteeEnabledModuleVariety,checkpointEveryModules=config.checkpointEveryModules,targetDuration=config.targetDurationSeconds,difficulty=config.difficulty,moduleDensity=config.moduleDensity,chaseSpeed=config.baseChaseSpeed,chasePressure=config.chasePressure,chaseGrace=config.chaseGraceSeconds,initialLead=config.initialLeadDistance,checkpointLead=config.checkpointLeadDistance,sectionGrace=config.sectionGraceSeconds,novaSpacing=config.maximumNovaSpacing,chase=config.enableChase,mode=config.musicMode,modules=definitions.Select(d=>d.Snapshot()).ToArray()};
  for(int attempt=0;attempt<config.maximumAttempts;attempt++){
   var random=new ProceduralRandom(unchecked(seed+attempt*7919));var r=new ParkourGraphRecipe{seed=seed,attempt=attempt+1,configSnapshot=JsonUtility.ToJson(snapshot),analysisSnapshot=profile!=null?JsonUtility.ToJson(profile):"",analysisFingerprint=profile?.fingerprint,usedAnalysis=profile!=null,fallbackReason=fallback,motion=motion,bpm=(float)config.track.Bpm,beatOffset=(float)config.track.BeatOffsetSeconds,targetDuration=config.targetDurationSeconds,enableChase=config.enableChase,chaseSpeed=config.baseChaseSpeed,chasePressure=config.chasePressure,chaseGrace=config.chaseGraceSeconds,initialLead=config.initialLeadDistance,checkpointLead=config.checkpointLeadDistance,sectionGrace=config.sectionGraceSeconds};
   try{
    Vector3 position=Vector3.zero;Quaternion rotation=Quaternion.identity;int previous=-1,checkpoint=0;float estimated=0;int heading=0;var used=new HashSet<ParkourModuleKind>();
    r.advanced=new AdvancedParkourRecipe{capabilities=config.enableAdvancedParkour?AdvancedTraversalSnapshot.From(config.advancedSettings):new AdvancedTraversalSnapshot()};r.durationPolicy="Music deadline: clip duration + grace; timeout requires full restart.";
    r.phase071=new Phase071RecipeData{pressure=config.chasePressureSettings?JsonUtility.FromJson<ChasePressureParameters>(JsonUtility.ToJson(config.chasePressureSettings.parameters)):null,alternatingChains=config.advancedSettings&&config.advancedSettings.enableAlternatingWallChains,contactGrace=config.advancedSettings?config.advancedSettings.wallContactGrace:0,jumpBuffer=config.advancedSettings?config.advancedSettings.wallJumpBuffer:0,wallAssistance=config.advancedSettings?config.advancedSettings.wallDetectionAssistance:0};r.configSnapshot+="|phase071:"+JsonUtility.ToJson(r.phase071)+"|chaseDifficulty:"+config.chaseDifficultyMultiplier.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    r.configSnapshot+= "|phase07:"+JsonUtility.ToJson(r.advanced.capabilities)+":"+config.enableMusicDeadline+":"+config.deadlineGraceSeconds+":"+config.deadlineReserveSeconds+":"+config.skillProfile;
    while(estimated<planningTarget && r.segments.Count<config.maximumModules-1){
     var phrase=ParkourMusicPlanning.Phrase(profile,estimated,config);int phraseIndex=r.musicalSections.FindIndex(p=>p.phrase==phrase.phrase);if(phraseIndex<0){phraseIndex=r.musicalSections.Count;r.musicalSections.Add(phrase);}
     float progression=Mathf.Clamp01(estimated/config.targetDurationSeconds);float difficulty=Mathf.Clamp01(config.difficulty*Mathf.Lerp(.65f,1.1f,progression));
     ParkourSegmentPlan placed=null;
     for(int candidate=0;candidate<PlacementAttempts;candidate++){
      var preceding=r.segments.Count>0?r.segments.Last().definition.possibleSuccessors:null;
      var allowed=definitions.Where(d=>Allowed(d.kind,heading,position.y,d.rise)&&(preceding==null||preceding.Length==0||preceding.Contains(d.kind))).ToArray();
      if(r.segments.Count==0 || candidate>=PlacementAttempts-2)allowed=allowed.Where(d=>d.kind==ParkourModuleKind.WideStraight).ToArray();
      else if(config.guaranteeEnabledModuleVariety&&planningTarget>=90&&(r.segments.Count%3==2||config.enableAdvancedParkour&&planningTarget>=120)){var missing=allowed.Where(d=>!used.Contains(d.kind)).ToArray();var newTypes=missing.Where(d=>(int)d.kind>=(int)ParkourModuleKind.ZiplineOneWay).ToArray();if(newTypes.Length>0)allowed=newTypes;else if(missing.Length>0)allowed=missing;}
      if(allowed.Length==0)throw new InvalidOperationException("No enabled module fits heading/height constraints.");
      double sum=allowed.Sum(d=>d.selectionWeight*ParkourMusicPlanning.Weight(d.kind,phrase,difficulty));double selection=random.Unit()*sum;var chosen=allowed[allowed.Length-1];foreach(var item in allowed){selection-=item.selectionWeight*ParkourMusicPlanning.Weight(item.kind,phrase,difficulty);if(selection<=0){chosen=item;break;}}
      var spec=chosen.Snapshot();spec.difficulty=difficulty;
      if(spec.kind==ParkourModuleKind.WideStraight||spec.kind==ParkourModuleKind.AscendingRamp||spec.kind==ParkourModuleKind.DescendingRamp||spec.kind==ParkourModuleKind.SlideTunnel)spec.length=Mathf.Clamp(spec.length/config.moduleDensity,14,40);
      int nodes=r.nodes.Count,edges=r.edges.Count,solids=r.solids.Count,segments=r.segments.Count,links=r.advanced.links.Count,walls=r.advanced.wallSolids.Count,transitions=r.phase071.transitions.Count;float progress=r.totalProgress;
      try{
       placed=ParkourModuleGeometry.Build(r,spec,position,rotation,previous);
       if(!PlacementClear(r,placed.id))throw new InvalidOperationException("Module overlaps earlier nonadjacent physical geometry.");
       break;
      }catch(InvalidOperationException e){last=e.Message;r.nodes.RemoveRange(nodes,r.nodes.Count-nodes);r.edges.RemoveRange(edges,r.edges.Count-edges);r.solids.RemoveRange(solids,r.solids.Count-solids);r.segments.RemoveRange(segments,r.segments.Count-segments);r.advanced.links.RemoveRange(links,r.advanced.links.Count-links);r.advanced.wallSolids.RemoveRange(walls,r.advanced.wallSolids.Count-walls);r.phase071.transitions.RemoveRange(transitions,r.phase071.transitions.Count-transitions);r.totalProgress=progress;placed=null;}
     }
     if(placed==null)throw new InvalidOperationException(last);
     placed.expectedStart=estimated;placed.intensity=phrase.intensity;placed.musicalSection=phraseIndex;placed.difficulty=difficulty;
     placed.expectedDuration=ParkourGraphWitness.EstimateModule(r,placed)+config.sectionGraceSeconds;
     estimated+=placed.expectedDuration;used.Add(placed.definition.kind);
     if(placed.definition.kind==ParkourModuleKind.WideCurveLeft)heading-=1;if(placed.definition.kind==ParkourModuleKind.WideCurveRight)heading+=1;
     if(placed.id>0 && placed.id%config.checkpointEveryModules==0&&placed.definition.checkpointAtExit){placed.checkpointIndex=++checkpoint;r.nodes[placed.exit].checkpointSafe=true;}
     position=placed.exitPosition;rotation=placed.exitRotation;previous=placed.exit;
    }
    if(estimated<planningTarget)throw new InvalidOperationException("MaximumModules cannot fit requested estimated duration.");
    var allowedFinal=r.segments.Last().definition.possibleSuccessors;if(allowedFinal!=null&&allowedFinal.Length>0&&!allowedFinal.Contains(ParkourModuleKind.WideStraight))throw new InvalidOperationException("Final module cannot connect to the configured safe arrival type.");
    var final=ParkourModuleGeometry.Build(r,definitions.First(d=>d.kind==ParkourModuleKind.WideStraight).Snapshot(),position,rotation,previous);final.expectedStart=estimated;final.expectedDuration=ParkourGraphWitness.EstimateModule(r,final)+config.sectionGraceSeconds;final.intensity=.15f;final.musicalSection=r.musicalSections.Count-1;
    if(!PlacementClear(r,final.id))throw new InvalidOperationException("Final zone overlap.");
    r.expectedDuration=estimated+final.expectedDuration;ParkourGraphWitness.Populate(r,config.maximumNovaSpacing);
    r.advanced.budget=ParkourTimePlanning.Evaluate(r,config);if(!r.advanced.budget.Success){planningTarget*=.9f;throw new InvalidOperationException("Deadline budget rejected; reducing planned modules deterministically.");}
    r.validation=ParkourGraphValidator.Validate(r);if(!r.validation.Success)throw new InvalidOperationException(r.validation.diagnostic);
    r.fingerprint=r.ContentHash();return r;
   }catch(InvalidOperationException e){last=e.Message;}
  }
  throw new InvalidOperationException($"Parkour generation rejected after {config.maximumAttempts} bounded attempts: {last}");
 }
 static bool Allowed(ParkourModuleKind kind,int heading,float y,float rise){if(kind==ParkourModuleKind.WideCurveLeft&&heading<0)return false;if(kind==ParkourModuleKind.WideCurveRight&&heading>0)return false;if(kind==ParkourModuleKind.DescendingRamp&&y<Mathf.Abs(rise)+.1f)return false;return true;}
 static bool PlacementClear(ParkourGraphRecipe r,int module){foreach(var a in r.solids)if(a.module==module)foreach(var b in r.solids)if(b.module<module-1&&ParkourGraphGeometry.Overlap(a,b))return false;return true;}
}
}
