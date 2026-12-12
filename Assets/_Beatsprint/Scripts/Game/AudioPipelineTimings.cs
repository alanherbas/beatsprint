namespace Beatsprint.Game {
// Developer evidence only; no paths or song identifiers in player-facing text.
public sealed class AudioPipelineTimings {
 public double readHashMs,cacheMs,decodeMs,clipMs,bpmMs,musicAwareMs,recipeMs,totalMs;
 public bool pcmCacheHit;
}
}
