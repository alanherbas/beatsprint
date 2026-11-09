using UnityEngine;
namespace Beatsprint {
// Animates the existing skybox material owned by VisualThemeController, never a new clock.
[DefaultExecutionOrder(300)]
public sealed class ReactiveSkyBackdrop : MonoBehaviour {
 public VisualThemeController theme;
 public ReactiveSkyController visuals;
 public bool enableBackdrop=true;
 [Range(0,1)] public float backdropIntensity=.72f;
 [Range(0,1)] public float layerMovementSpeed=.18f;
 [Range(.02f,.35f)] public float largeWaveAmplitude=.16f;
 [Range(0,1)] public float audioInfluence=.5f;
 readonly float[] wave=new float[64];
 public float AppliedTime {get; private set;}
 void LateUpdate() {
  if(!theme || !visuals || !visuals.clock || !theme.RuntimeSky) return;
  var material=theme.RuntimeSky;
  AppliedTime=(float)(visuals.clock.MusicTime%10000);
  material.SetFloat("_BackdropStrength",enableBackdrop?Mathf.Clamp01(backdropIntensity):0);
  material.SetFloat("_SkyMotion",AppliedTime*Mathf.Clamp01(layerMovementSpeed));
  material.SetFloat("_WaveAmplitude",Mathf.Clamp(largeWaveAmplitude,.02f,.35f));
  material.SetFloat("_BeatPulse",Mathf.Clamp01(visuals.Pulse));
  material.SetFloat("_AudioEnergy",visuals.signal?visuals.signal.Rms*Mathf.Clamp01(audioInfluence):0);
  material.SetColor("_BackdropPrimary",theme.Current.primary);
  material.SetColor("_BackdropSecondary",theme.Current.secondary);
  material.SetColor("_BackdropAccent",theme.Current.accent);
  for(int i=0;i<64;i++) {
   float raw=visuals.signal?visuals.signal.Samples[i*16]*3:0;
   wave[i]=raw/(1+Mathf.Abs(raw))*Mathf.Clamp01(audioInfluence);
  }
  material.SetFloatArray("_SkyWave",wave);
 }
 void OnDisable() {if(theme && theme.RuntimeSky) theme.RuntimeSky.SetFloat("_BackdropStrength",0);}
}
}
