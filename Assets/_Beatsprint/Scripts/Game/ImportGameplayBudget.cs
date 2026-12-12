using UnityEngine;
namespace Beatsprint.Game {
// Main-thread observations only. Workers receive the pure gate flags, never Unity objects.
public static class ImportGameplayBudget {
 public static bool GameplayActive {get;private set;}
 public static bool ResourcePause {get;private set;}
 static float average=.0167f;public static float AverageFrameMs=>average*1000;public static long ManagedMemory {get;private set;}
 public static void Tick(GameFlowController flow){
  // Preparation, countdown, pause and results retain the small main-thread budget.
  // A scene/state transition never suspends the persistent import pipeline.
  GameplayActive=flow.Current!=null;
  average=Mathf.Lerp(average,Time.unscaledDeltaTime,.08f);
  ManagedMemory=System.GC.GetTotalMemory(false);ResourcePause=false;
 }
}
}
