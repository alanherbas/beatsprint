using UnityEngine;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
public enum GameMode { Tutorial,Legacy,Practice,Free }
[CreateAssetMenu(menuName="Beatsprint/Game/Catalog")]
public sealed class LevelCatalog : ScriptableObject {
 public GameLevel firstFlow;public GameLevel[] legacy,tutorials;public MusicTrackData developmentTrack;public MusicAnalysisProfileAsset developmentAnalysis;public ParkourWorldConfig generator;
}
public sealed class LevelLaunchContext {
 public LevelDestination destination;
 public string key;public GameMode mode;public GameLevel level;public MusicTrackData track;public MusicAnalysisProfileAsset analysis;public ParkourGraphRecipe recipe;public LocalSong song;
 public bool tutorialAssisted;public int tutorialStartStage;public int seed;public float duration,difficulty,chaseBlend=.4f,manoeuvreBudget=3.5f;public bool chase=true,provisional,restoredRecipe,ownsTrack,ownsAnalysis;
}
}
