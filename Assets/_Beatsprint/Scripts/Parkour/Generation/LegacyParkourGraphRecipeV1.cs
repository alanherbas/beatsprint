using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
[Serializable] internal sealed class LegacyParkourGraphRecipeV1 {
 public int algorithmVersion=1,seed,attempt;public string fingerprint,configSnapshot,analysisSnapshot,analysisFingerprint,fallbackReason;
 public float bpm,beatOffset,targetDuration,expectedDuration,totalProgress;public string durationPolicy="Physical finish; independent music; silent DSP timeline after natural clip end.";
 public ParkourTraversalProfile motion;public bool usedAnalysis,enableChase;public float chaseSpeed,chasePressure,chaseGrace,initialLead,checkpointLead,sectionGrace;
 public List<ParkourNode> nodes=new List<ParkourNode>();public List<ParkourConnection> edges=new List<ParkourConnection>();public List<ParkourSolid> solids=new List<ParkourSolid>();public List<ParkourGraphNova> novas=new List<ParkourGraphNova>();public List<ParkourSegmentPlan> segments=new List<ParkourSegmentPlan>();public List<MusicalSectionPlan> musicalSections=new List<MusicalSectionPlan>();
 public List<ParkourGraphCheckpoint> checkpoints=new List<ParkourGraphCheckpoint>();
 public List<ParkourWitnessStep> completionWitness=new List<ParkourWitnessStep>(),masteredWitness=new List<ParkourWitnessStep>();public ParkourGraphValidation validation;
}
}