using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Beatsprint {
public enum VisualColorRole { Primary, Secondary, Accent, Track, CenterLane, Edge }
[Serializable]
public struct ThemeMaterial {
 public Material asset;
 public VisualColorRole role;
 public bool emissive;
}
[DisallowMultipleComponent]
public sealed class VisualThemeController : MonoBehaviour {
 public MusicFeatureProvider features;
 [SerializeField] VisualThemeData initialTheme;
 [SerializeField] BeatClock clock;
 [SerializeField] BeatReactiveVisual pulse;
 [SerializeField] ThemeMaterial[] materials;
 [SerializeField] Renderer[] targets;
 [SerializeField] Material skyMaterial;
 [SerializeField] Light sun;
 [SerializeField] Volume volume;
 [SerializeField] bool allowTransitions=true, reactiveEmission=true;
 VisualPunchSettings punch;
 Material[] live;
 Material liveSky,previousSky;
 Material[][] original;
 Color oldFog; float oldSun;
 Bloom bloom;
 VisualPalette start,target;
 VisualThemeData activeTheme;
 float startLight,startEmission,startBoost,startBloom,lightLevel,emissionLevel,boostLevel,bloomLevel,transitionLength;
 double transitionStart,lastTime;
 bool transitioning,ready;
 public VisualPalette Current { get; private set; }
 public VisualThemeData InitialTheme=>initialTheme;
 public Material RuntimeSky=>liveSky;
 public bool IsTransitioning=>transitioning;
 public void AppendRuntimeTargets(Renderer[] renderers){if(!ready||renderers==null)return;int offset=targets.Length;Array.Resize(ref targets,offset+renderers.Length);Array.Resize(ref original,targets.Length);for(int i=0;i<renderers.Length;i++){var r=renderers[i];targets[offset+i]=r;if(!r)continue;original[offset+i]=r.sharedMaterials;var assigned=(Material[])original[offset+i].Clone();for(int j=0;j<assigned.Length;j++)for(int k=0;k<materials.Length;k++)if(assigned[j]==materials[k].asset&&live[k]){assigned[j]=live[k];break;}r.sharedMaterials=assigned;}}
 public int RuntimeMaterialCount=>live==null?0:live.Length+1;
 public bool ReactiveEmission {get=>reactiveEmission;set=>reactiveEmission=value;}
 public bool AllowTransitions {get=>allowTransitions;set {allowTransitions=value;if(!value) transitioning=false;}}
 public void Configure(VisualThemeData theme,BeatClock conductor,BeatReactiveVisual envelope,ThemeMaterial[] slots,Renderer[] renderers,Material sky,Light light,Volume effects) {
  initialTheme=theme;clock=conductor;pulse=envelope;materials=slots;targets=renderers;skyMaterial=sky;sun=light;volume=effects;
 }
 void OnEnable() {
  if(!Application.isPlaying) return;
  if(!initialTheme || !clock || !pulse || materials==null || targets==null) {Debug.LogError("BEATSPRINT: incomplete visual theme references.",this);return;}
  var map=new Dictionary<Material,Material>(); live=new Material[materials.Length];
  for(int i=0;i<materials.Length;i++) {
   if(!materials[i].asset) continue;
   live[i]=new Material(materials[i].asset) {name=materials[i].asset.name+" (visual runtime)"};
   map.Add(materials[i].asset,live[i]);
  }
  original=new Material[targets.Length][];
  for(int i=0;i<targets.Length;i++) if(targets[i]) {
   original[i]=targets[i].sharedMaterials;
   var assigned=(Material[])original[i].Clone();
   for(int j=0;j<assigned.Length;j++) if(assigned[j] && map.TryGetValue(assigned[j],out var replacement)) assigned[j]=replacement;
   targets[i].sharedMaterials=assigned;
  }
  previousSky=RenderSettings.skybox; oldFog=RenderSettings.fogColor;oldSun=sun?sun.intensity:0;
  if(skyMaterial) {liveSky=new Material(skyMaterial);RenderSettings.skybox=liveSky;}
  if(volume && volume.profile) volume.profile.TryGet(out bloom);
  punch=GetComponent<VisualPunchSettings>(); ready=true; ResetTheme(); lastTime=clock.MusicTime; Apply();
 }
 void OnDisable() {
  if(!ready) return;
  for(int i=0;i<targets.Length;i++) if(targets[i] && original[i]!=null) targets[i].sharedMaterials=original[i];
  foreach(var material in live) if(material) Destroy(material);
  if(liveSky) Destroy(liveSky);
  RenderSettings.skybox=previousSky;RenderSettings.fogColor=oldFog;if(sun) sun.intensity=oldSun;
  ready=false;live=null;original=null;liveSky=null;
 }
 void ResetTheme() {
  activeTheme=initialTheme;Current=initialTheme.palette;target=Current;transitioning=false;
  lightLevel=Mathf.Clamp(initialTheme.baseLightIntensity,.3f,1.8f);
  emissionLevel=Mathf.Clamp(initialTheme.baseEmission,0,2); boostLevel=Mathf.Clamp(initialTheme.pulseEmission,0,2);
  bloomLevel=Mathf.Clamp(initialTheme.bloomIntensity,0,.8f);
  pulse.SetEnvelope(initialTheme.pulseDurationBeats,initialTheme.pulseFalloff);
 }
 public void TransitionTo(VisualThemeData theme) {
  if(!ready || !theme || !allowTransitions) return;
  start=Current;target=theme.palette; activeTheme=theme;
  startLight=lightLevel;startEmission=emissionLevel;startBoost=boostLevel;startBloom=bloomLevel;
  transitionStart=clock.MusicTime;transitionLength=Mathf.Clamp(theme.transitionSeconds,.25f,20);transitioning=true;
  pulse.SetEnvelope(theme.pulseDurationBeats,theme.pulseFalloff);
 }
 void LateUpdate() {
  if(!ready) return;
  if(clock.MusicTime+1e-6<lastTime) ResetTheme();
  lastTime=clock.MusicTime;
  if(!allowTransitions) transitioning=false;
  if(transitioning && allowTransitions) {
   float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((float)(lastTime-transitionStart)/transitionLength));
   Current=VisualPalette.Blend(start,target,t);
   lightLevel=Mathf.Lerp(startLight,Mathf.Clamp(activeTheme.baseLightIntensity,.3f,1.8f),t);
   emissionLevel=Mathf.Lerp(startEmission,Mathf.Clamp(activeTheme.baseEmission,0,2),t);
   boostLevel=Mathf.Lerp(startBoost,Mathf.Clamp(activeTheme.pulseEmission,0,2),t);
   bloomLevel=Mathf.Lerp(startBloom,Mathf.Clamp(activeTheme.bloomIntensity,0,.8f),t);
   if(t>=1) transitioning=false;
  }
  Apply();
 }
 public static Color ColorFor(VisualPalette p,VisualColorRole role) {
  switch(role) {
   case VisualColorRole.Secondary:return p.secondary;case VisualColorRole.Accent:return p.accent;
   case VisualColorRole.Track:return p.track;case VisualColorRole.CenterLane:return p.centerLane;case VisualColorRole.Edge:return p.edge;
   default:return p.primary;
  }
 }
 void Apply() {
  float beat=reactiveEmission?pulse.Pulse:0;
  if(features && features.UsingAnalysis && features.settings) beat*=Mathf.Lerp(.25f,1.2f,features.Current.visualIntensity);
  if(punch && punch.enableStrongBeatReaction) beat*=Mathf.Clamp(punch.beatPulseIntensity,0,2)*Mathf.Clamp(punch.beatEmissionMultiplier,1,3);
  for(int i=0;i<live.Length;i++) if(live[i]) {
   Color c=ColorFor(Current,materials[i].role); c.a=materials[i].asset.GetColor("_BaseColor").a;
   live[i].SetColor("_BaseColor",c);
   if(materials[i].emissive) {
    // Preserve saturated decoration colors; reserve the brighter glow for thin borders.
    bool decoration=punch && (int)materials[i].role<3;
    Color tint=decoration?c:Current.emission;
    float limit=decoration?.85f:1.8f;
    live[i].SetColor("_EmissionColor",tint*Mathf.Clamp(emissionLevel+boostLevel*beat,0,punch?limit:4));
   }
  }
  if(liveSky) {liveSky.SetColor("_SkyColor",Current.sky);liveSky.SetColor("_HorizonColor",Current.horizon);}
  RenderSettings.fogColor=Current.horizon;
  if(sun) sun.intensity=lightLevel+Mathf.Clamp(activeTheme.lightPulse,0,.2f)*Mathf.Clamp01(beat)*(punch?punch.environmentPulseStrength:1);
  if(bloom!=null) bloom.intensity.value=bloomLevel;
 }
}}
