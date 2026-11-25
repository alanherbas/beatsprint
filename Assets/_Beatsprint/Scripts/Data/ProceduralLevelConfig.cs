using UnityEngine;
namespace Beatsprint {
[CreateAssetMenu(menuName="Beatsprint/Procedural Level Config")]
public sealed class ProceduralLevelConfig : ScriptableObject {
 [Header("Offline music-aware planning")]
 public ProceduralMusicMode musicMode=ProceduralMusicMode.BPMOnly;
 public bool enableMusicAwareGeneration=true;
 public MusicAnalysisSettings analysisSettings;
 public MusicAnalysisProfileAsset analysisProfile;
 public MusicAwareExpressiveProfile expressiveSettings;
 public MusicGameplayParameters musicGameplay=new MusicGameplayParameters();
 [HideInInspector] public string expectedAudioSourceIdentifier;
 [HideInInspector] public string analysisFailureReason;
 public bool enabledGenerator=true;
 public int seed=4101;
 public bool useRandomSeed;
 [Min(20)] public float trackDurationSeconds=42;
 [Min(1)] public float bpm=134;
 public float beatOffsetSeconds;
 [Min(1)] public float initialSafeSeconds=3, finalSafeSeconds=3;
 [Min(25)] public float minStraightLength=55, maxStraightLength=130;
 [Min(5)] public float minimumTurnSeparation=18;
 [Range(0,1)] public float turnProbability=.65f;
 [Range(0,1)] public float obstacleDensity=.45f, novaDensity=.7f;
 [Range(0,1)] public float difficultyStart=.15f, difficultyEnd=.65f;
 [Range(1,8)] public int beatSubdivision=2;
 [Tooltip("Grid for jumpable hurdles. Only subdivisions with full jump clearance are accepted.")]
 [Range(2,8)] public int hurdleBeatSubdivision=2;
 [Min(.1f)] public float minimumReactionTime=.6f;
 [Min(1)] public int maximumConsecutiveHazards=2;
 public bool useMovingObstacles;
 [Header("NOVA patterns")]
 public NovaPatternWeight[] novaPatternWeights=NovaPatterns.DefaultWeights();
 [Range(2,8)] public int maximumSameLaneNovas=4;
 [Range(0,1)] public float novaVariation=.75f, novaPatternDifficulty=.7f;
 [Min(.15f)] public float minimumNovaSpacingSeconds=.3f;
 [Min(.1f)] public float novaRestSeconds=.2f;
 [Tooltip("Maximum empty interval inside the collectible zone; invalid candidates are regenerated.")]
 [Range(.8f,3)] public float maximumNovaGapSeconds=1.5f;
 [Range(2,6)] public int minimumNovaGroup=3, maximumNovaGroup=5;
 [Header("Deterministic route geometry")]
 [Min(3)] public float trackWidth=9;
 [Min(2)] public float turnRadius=12;
 [Range(1,256)] public int maximumGenerationAttempts=64;
 // Generate(config, motion, explicitSeed) never reads external randomness.
 // seed/useRandomSeed select that argument in the owning mode/editor tool.
 void OnValidate() {
  maximumSameLaneNovas=Mathf.Clamp(maximumSameLaneNovas,2,8);
  minimumNovaSpacingSeconds=Mathf.Max(.15f,minimumNovaSpacingSeconds);
  novaRestSeconds=Mathf.Max(.1f,novaRestSeconds);
  minimumNovaGroup=Mathf.Clamp(minimumNovaGroup,2,6);maximumNovaGroup=Mathf.Clamp(maximumNovaGroup,minimumNovaGroup,6);
  trackDurationSeconds=Mathf.Max(20,trackDurationSeconds);
  hurdleBeatSubdivision=Mathf.Clamp(hurdleBeatSubdivision,2,8);
  bpm=Mathf.Max(1,bpm); beatSubdivision=Mathf.Clamp(beatSubdivision,1,8);
  minStraightLength=Mathf.Max(25,minStraightLength);
  maxStraightLength=Mathf.Max(minStraightLength,maxStraightLength);
  minimumTurnSeparation=Mathf.Max(5,minimumTurnSeparation);
  initialSafeSeconds=Mathf.Max(1,initialSafeSeconds); finalSafeSeconds=Mathf.Max(1,finalSafeSeconds);
  minimumReactionTime=Mathf.Max(.1f,minimumReactionTime);
  maximumConsecutiveHazards=Mathf.Max(1,maximumConsecutiveHazards);
  trackWidth=Mathf.Max(3,trackWidth); turnRadius=Mathf.Max(trackWidth/2+1,turnRadius);
  maximumGenerationAttempts=Mathf.Clamp(maximumGenerationAttempts,1,256);
  turnProbability=Mathf.Clamp01(turnProbability);
  obstacleDensity=Mathf.Clamp01(obstacleDensity); novaDensity=Mathf.Clamp01(novaDensity);
  difficultyStart=Mathf.Clamp01(difficultyStart); difficultyEnd=Mathf.Clamp01(difficultyEnd);
 }
}
}
