using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
[Serializable]public sealed class ParkourNode {public int id,module;public Vector3 position;public bool checkpointSafe;}
[Serializable]public sealed class ParkourConnection {
 public int id,module,branch,from,to,landingSurface=-1;public ParkourTraversalAction action;public float progressStart,progressEnd,width,flightSeconds,requiredSpeed;public Vector3[] points;
}
[Serializable]public sealed class ParkourSolid {public int id,module;public string label;public Vector3 center,size;public Quaternion rotation;public bool walkable,climbable,roof;}
[Serializable]public sealed class ParkourGraphNova {public int id,edge;public Vector3 position,feet;public bool optional,airborne;}
[Serializable]public sealed class ParkourGraphCheckpoint {public int index,module,edge;public Vector3 position;public Quaternion rotation;public float progress;}
[Serializable]public sealed class MusicalSectionPlan {public int phrase;public float start,end,intensity;public MusicSectionKind section;}
[Serializable]public sealed class ParkourSegmentPlan {
 public int id,entry,exit,musicalSection;public ParkourModuleSpec definition;public Vector3 position,exitPosition;public Quaternion rotation,exitRotation;
 public float progressStart,progressEnd,expectedStart,expectedDuration,intensity,difficulty;public int jumps,climbs,slides;public int[] edges;public int checkpointIndex;
}
[Serializable]public sealed class ParkourWitnessStep {public int edge;public Vector3 feet;public ParkourTraversalAction action;public float holdSeconds;public bool airborneTarget;}
[Serializable]public sealed class ParkourGraphValidation {
 public bool finish,mandatoryNovas,allRewards,allBranches,chaseFair,geometry;public string diagnostic;public float minimumLead;
 public bool Success=>finish&&mandatoryNovas&&allRewards&&allBranches&&chaseFair&&geometry;
}
[Serializable]public sealed class ParkourGraphRecipe {
 public const int CurrentVersion=6;public int algorithmVersion=5,seed,attempt;public string fingerprint,configSnapshot,analysisSnapshot,analysisFingerprint,fallbackReason;
 public float bpm,beatOffset,targetDuration,expectedDuration,totalProgress;public string durationPolicy="Physical finish; independent music; silent DSP timeline after natural clip end.";
 public ParkourTraversalProfile motion;public bool usedAnalysis,enableChase;public float chaseSpeed,chasePressure,chaseGrace,initialLead,checkpointLead,sectionGrace;
 public List<ParkourNode> nodes=new List<ParkourNode>();public List<ParkourConnection> edges=new List<ParkourConnection>();public List<ParkourSolid> solids=new List<ParkourSolid>();public List<ParkourGraphNova> novas=new List<ParkourGraphNova>();public List<ParkourSegmentPlan> segments=new List<ParkourSegmentPlan>();public List<MusicalSectionPlan> musicalSections=new List<MusicalSectionPlan>();
 public List<ParkourGraphCheckpoint> checkpoints=new List<ParkourGraphCheckpoint>();
 public List<ParkourWitnessStep> completionWitness=new List<ParkourWitnessStep>(),masteredWitness=new List<ParkourWitnessStep>();public ParkourGraphValidation validation;
 public AdvancedParkourRecipe advanced;
 public Phase071RecipeData phase071;
 public string ContentHash(){string old=fingerprint;fingerprint="";string json;try{json=JsonUtility.ToJson(this);if(algorithmVersion==1)json=JsonUtility.ToJson(JsonUtility.FromJson<LegacyParkourGraphRecipeV1>(json));else if(algorithmVersion==2)json=JsonUtility.ToJson(JsonUtility.FromJson<LegacyParkourGraphRecipeV2>(json));}finally{fingerprint=old;}using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(json))).Replace("-","");}
}
}
