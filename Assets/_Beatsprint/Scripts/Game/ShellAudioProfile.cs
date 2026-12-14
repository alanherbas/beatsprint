using UnityEngine;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Audio/Menu and results")]
public sealed class ShellAudioProfile:ScriptableObject {
 public AudioClip menu,victory,defeat,intro;
 [Min(30)]public float menuBpm=134;
 [Tooltip("Positive values place the first beat after clip start.")]public float menuOffsetSeconds;
 [Range(-12,6)]public float menuGainDb=3;
 [Range(0,1)]public float menuGain=.55f,resultGain=.8f,introGain=.65f;
 [Range(.1f,2)]public float fadeSeconds=.35f;
 public bool victoryLoop,defeatLoop;
 static ShellAudioProfile cached;
 public static ShellAudioProfile Current {get{if(!cached)cached=Resources.Load<ShellAudioProfile>("ShellAudio");if(!cached){cached=CreateInstance<ShellAudioProfile>();cached.hideFlags=HideFlags.HideAndDontSave;}return cached;}}
}
}
