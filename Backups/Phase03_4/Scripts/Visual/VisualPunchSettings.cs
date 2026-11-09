using UnityEngine;
namespace Beatsprint {
[DisallowMultipleComponent]
public sealed class VisualPunchSettings : MonoBehaviour {
 public bool enableStrongBeatReaction=true;
 [Range(0,2)] public float beatPulseIntensity=1.4f;
 [Range(.1f,1)] public float beatPulseDuration=.55f;
 [Range(1,2)] public float beatScaleMultiplier=1.8f;
 [Range(1,3)] public float beatEmissionMultiplier=2.2f;
 [Range(0,1)] public float environmentPulseStrength=.65f;
 public VisualThemeData manualTheme;
 [ContextMenu("Preview Selected Theme (Play Mode)")]
 public void PreviewTheme() {if(Application.isPlaying && manualTheme) GetComponent<VisualThemeController>().TransitionTo(manualTheme);}
}
}
