using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum ParkourSkillProfile { Skilled,Normal,Beginner }
[Serializable]public sealed class AdvancedTraversalSnapshot {
 public float wallRunSpeed=7,wallDuration=1.2f,wallGravity=.08f,wallReach=.85f,wallCooldown=.28f,wallJumpUp=8,wallJumpAway=5,wallJumpForward=6,padUp=12,padForward=8,zipSpeed=10,zipAcceleration=24;
 public int maximumWalls=2;
 public static AdvancedTraversalSnapshot From(AdvancedParkourSettings s){if(!s)throw new ArgumentException("Advanced settings asset required.");return new AdvancedTraversalSnapshot{wallRunSpeed=s.wallRunSpeed,wallDuration=s.wallRunDuration,wallGravity=s.wallGravityInfluence,wallReach=s.wallReach,wallCooldown=s.wallReattachCooldown,wallJumpUp=s.wallJumpVerticalImpulse,wallJumpAway=s.wallJumpAwayImpulse,wallJumpForward=s.wallJumpForwardSpeed,padUp=s.padVerticalImpulse,padForward=s.padHorizontalImpulse,zipSpeed=s.ziplineSpeed,zipAcceleration=s.ziplineAcceleration,maximumWalls=s.maximumWallsPerFlight};}
}
[Serializable]public sealed class AdvancedTraversalLink {public int edge,module,side,wallCount;public Vector3 launch,velocity,start,end;public float seconds;}
[Serializable]public sealed class ParkourTimeBudget {
 public bool enabled;public float musicDuration,gracePeriod=5,expectedTraversalTime,expectedAllNovaTime,safeTraversalTimeEstimate,safeAllNovaTimeEstimate,estimatedTimeMargin;public ParkourSkillProfile skill;
 public bool Success=>!enabled||(Finite(musicDuration)&&Finite(gracePeriod)&&Finite(expectedTraversalTime)&&Finite(expectedAllNovaTime)&&Finite(safeTraversalTimeEstimate)&&Finite(safeAllNovaTimeEstimate)&&Finite(estimatedTimeMargin)&&musicDuration>0&&gracePeriod>=0&&expectedTraversalTime>=0&&expectedAllNovaTime>=0&&safeTraversalTimeEstimate>=expectedTraversalTime&&safeAllNovaTimeEstimate>=expectedAllNovaTime&&estimatedTimeMargin>=0&&Mathf.Abs(estimatedTimeMargin-(musicDuration+gracePeriod-Mathf.Max(safeTraversalTimeEstimate,safeAllNovaTimeEstimate)))<.01f);
 static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value);
}
[Serializable]public sealed class AdvancedParkourRecipe {
 public AdvancedTraversalSnapshot capabilities;public List<AdvancedTraversalLink> links=new List<AdvancedTraversalLink>();public List<int> wallSolids=new List<int>();public ParkourTimeBudget budget;
}
}
