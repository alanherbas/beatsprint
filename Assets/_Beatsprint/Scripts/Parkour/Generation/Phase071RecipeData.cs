using System;
using System.Collections.Generic;
namespace Beatsprint.Parkour.Generation {
[Serializable]public sealed class Phase071Transition {
 public int edge,requiredWallJumps;public float wallSeparation,reverseSeconds;public ZiplineDirectionMode zipMode;
}
[Serializable]public sealed class Phase071RecipeData {
 public ChasePressureParameters pressure;public bool alternatingChains;public float contactGrace,jumpBuffer,wallAssistance;
 public List<Phase071Transition> transitions=new List<Phase071Transition>();
}
}
