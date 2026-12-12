using UnityEngine;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Game/Level")]
public sealed class GameLevel : ScriptableObject {
 public bool continuousTutorial;public int stageTwoModule=18,stageThreeModule=42;
 public int revision=1;[Range(.1f,.8f)]public float chaseBlend=.4f;[Range(1,5)]public float manoeuvreBudget=3.5f;public string id,title,artist;public int number,seed=1;public GameMode mode;public MusicTrackData track;public MusicAnalysisProfileAsset analysis;public VisualThemeData theme;
 public bool provisionalAudio=true,enableChase=true,enableDeadline=true;
 [Range(.1f,1)]public float difficulty=.4f;[Range(20,300)]public float duration=60;
 [TextArea]public string lesson,instruction;public ParkourModuleKind[] modules;
 public bool OfficialAudio=>track&&track.Clip&&!provisionalAudio;
 public ParkourGraphRecipeAsset developmentRecipe;
}
}
