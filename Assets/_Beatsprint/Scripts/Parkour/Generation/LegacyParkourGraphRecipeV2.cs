using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
[Serializable]internal sealed class LegacyParkourGraphRecipeV2 {
 public int algorithmVersion=2,seed,attempt;public string fingerprint,configSnapshot,analysisSnapshot,analysisFingerprint,fallbackReason;
 public float bpm,beatOffset,targetDuration,expectedDuration,totalProgress;public string durationPolicy;
 public ParkourTraversalProfile motion;public bool usedAnalysis,enableChase;public float chaseSpeed,chasePressure,chaseGrace,initialLead,checkpointLead,sectionGrace;
 public List<ParkourNode> nodes;public List<ParkourConnection> edges;public List<ParkourSolid> solids;public List<ParkourGraphNova> novas;public List<ParkourSegmentPlan> segments;public List<MusicalSectionPlan> musicalSections;
 public List<ParkourGraphCheckpoint> checkpoints;public List<ParkourWitnessStep> completionWitness,masteredWitness;public ParkourGraphValidation validation;
 public AdvancedParkourRecipe advanced;
}
}
