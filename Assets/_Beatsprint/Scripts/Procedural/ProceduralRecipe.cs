using System;
using System.Collections.Generic;

namespace Beatsprint {
[Serializable]
public sealed class ProceduralMotionProfile {
 public float speed=10, laneChangeSeconds=.16f, radius=.35f, bodyHeight=1.8f;
 public float jumpHeight=1.8f, minJumpHeight=1.2f, maxGravity=120, maxFallSpeed=30, minAirTime=.15f;
 public int subdivisions=4, inputSubdivisions=4;
 public NormalJumpTiming normalJumpTiming=new NormalJumpTiming();
 public float novaPickupRadius=.62f;
 public ProceduralMotionProfile Copy() { var copy=(ProceduralMotionProfile)MemberwiseClone(); copy.normalJumpTiming=normalJumpTiming.Copy(); return copy; }
}
[Serializable]
public struct ProceduralSegment {
 public TrackPieceKind kind;
 // Arc length for turns, ordinary length for straights.
 public float length, radius, width;
 public TrackPiece Definition => new TrackPiece(kind,length,radius,width);
}
[Serializable]
public struct ProceduralHazard { public float distance; public int lane; public float height, width, depth; }
[Serializable]
public struct ProceduralNova { public bool coverage; public float distance; public int lane; public float height; }
[Serializable]
public struct ProceduralWitnessAction {
 public float songTime;
 public int lane;
 public bool jump;
 public ProceduralWitnessAction(float time,int targetLane,bool takeoff=false) { songTime=time; lane=targetLane; jump=takeoff; }
}
[Serializable]
public sealed class ProceduralValidation {
 public bool success;
 public string message;
 public int collectedNovas, simulationSteps;
 public float simulatedSeconds;
}
[Serializable]
public sealed class ProceduralRecipe {
 public const int CurrentVersion=10;
 public int seed, version=CurrentVersion, generationAttempts;
 public string configJson;
 public string[] repairDiagnostics=Array.Empty<string>();
 public float speed, duration, length;
 // Explicit clock and collision contract so replay does not depend on parsing a ScriptableObject.
 public float bpm, beatOffsetSeconds, frameMarginSeconds=.05f;
 public ProceduralMotionProfile motion;
 public ProceduralSegment[] segments=Array.Empty<ProceduralSegment>();
 public ProceduralHazard[] hazards=Array.Empty<ProceduralHazard>();
 public ProceduralNova[] novas=Array.Empty<ProceduralNova>();
 public List<ProceduralWitnessAction> witness=new List<ProceduralWitnessAction>();
 public ProceduralValidation validation;
 public MusicPlanningProfile musicPlanning;
 public MusicalChallengeReport challenges;
 public bool centerlineTiming=true;
 public RhythmHurdleReport hurdleAlignment;
 public List<ProceduralWitnessAction> completionWitness=new List<ProceduralWitnessAction>();
 public ProceduralValidation completionValidation;
 public NovaPatternRecord[] novaPatterns=Array.Empty<NovaPatternRecord>();
 public int rejectedNovaPatterns,repairedNovaPatterns,novaPatternAttempts;
 public TrackCurve CreateCurve() {
  if(segments==null || segments.Length==0) throw new ArgumentException("Recipe has no segments.");
  var pieces=new TrackPiece[segments.Length];
  for(int i=0;i<pieces.Length;i++) pieces[i]=segments[i].Definition;
  return new TrackCurve(new TrackPose(0,0,0),pieces);
 }
}
// PCG's fixed integer output permutation over a Weyl sequence; no global RNG state.
internal struct ProceduralRandom {
 uint state;
 public ProceduralRandom(int seed) { state=unchecked((uint)seed); }
 public uint NextUInt() {
  unchecked {
   state=state*747796405u+2891336453u;
   uint word=((state >> (int)((state >> 28)+4)) ^ state)*277803737u;
   return (word >> 22)^word;
  }
 }
 public double Unit() { return (NextUInt() >> 8)*(1.0/16777216.0); }
 public double Range(double low,double high) { return low+(high-low)*Unit(); }
}
}
