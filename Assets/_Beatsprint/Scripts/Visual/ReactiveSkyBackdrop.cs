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
 [Range(0,1)] public float visualizerOverdrive=.85f;
 readonly float[] wave=new float[64];
 public float AppliedTime {get; private set;}
 void LateUpdate() {
  if(!theme || !visuals || !visuals.clock || !theme.RuntimeSky) return;
  var material=theme.RuntimeSky;
  AppliedTime=(float)(visuals.clock.MusicTime%10000);
  material.SetFloat("_BackdropStrength",enableBackdrop?Mathf.Clamp01(backdropIntensity):0);
  material.SetFloat("_SkyMotion",(float)(visuals.MotionTime%10000)*Mathf.Clamp01(layerMovementSpeed));
  float expression=visuals.signal && visuals.signal.UseExpressiveProfile?visuals.signal.VisualResponseScale:1;
  material.SetFloat("_WaveAmplitude",Mathf.Clamp(largeWaveAmplitude*expression,.02f,.35f));
  material.SetFloat("_BeatPulse",Mathf.Clamp01(visuals.Pulse));
  material.SetFloat("_AudioEnergy",visuals.signal?visuals.signal.Rms*Mathf.Clamp01(audioInfluence):0);
  material.SetFloat("_Overdrive",Mathf.Clamp01(visualizerOverdrive*(visuals.signal && visuals.signal.UseExpressiveProfile?Mathf.Lerp(.25f,1.1f,visuals.signal.ExpressiveIntensity):1)));
  var bands=visuals.signal?visuals.signal.Bands:null;
  material.SetVector("_SpectrumA",bands!=null?new Vector4(bands[0],bands[1],bands[2],bands[3]):Vector4.zero);
  material.SetVector("_SpectrumB",bands!=null?new Vector4(bands[4],bands[5],bands[6],bands[7]):Vector4.zero);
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
