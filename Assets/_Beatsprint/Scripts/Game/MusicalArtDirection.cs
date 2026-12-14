using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public enum MusicalWorldMood { DayAero,SunsetPop,NightNeon,ClubRush,DreamHaze,BubblegumDream,AcidEnergy }
[DefaultExecutionOrder(360)]public sealed class MusicalArtDirection:MonoBehaviour {
 public bool overrideMood;public MusicalWorldMood previewMood;
 public MusicalWorldMood Mood {get;private set;}public float NightAmount {get;private set;}
 public Color MoodAccent {get;private set;}=GameUI.Cyan;
 ParkourSession session;ParkourMusicFeedback feel;ReactiveSkyController sky;VisualThemeController theme;Bloom bloom;ColorAdjustments color;Light sun;
 Color skyColor,horizon;float key=1,night;bool previousFog;FogMode oldFogMode;float oldDensity,oldAmbient,oldReflection,oldSun;Color oldFog,oldSky,oldEquator,oldGround;AmbientMode oldAmbientMode;
 void Start(){session=GetComponent<ParkourSession>();if(!session){enabled=false;return;}feel=session.motor.GetComponent<ParkourMusicFeedback>();sky=FindAnyObjectByType<ReactiveSkyController>();theme=FindAnyObjectByType<VisualThemeController>();var volume=FindAnyObjectByType<Volume>();if(volume&&volume.profile){volume.profile.TryGet(out bloom);volume.profile.TryGet(out color);}foreach(var light in FindObjectsByType<Light>())if(light.type==LightType.Directional){sun=light;break;}
  previousFog=RenderSettings.fog;oldFogMode=RenderSettings.fogMode;oldDensity=RenderSettings.fogDensity;oldFog=RenderSettings.fogColor;oldAmbient=RenderSettings.ambientIntensity;oldAmbientMode=RenderSettings.ambientMode;oldSky=RenderSettings.ambientSkyColor;oldEquator=RenderSettings.ambientEquatorColor;oldGround=RenderSettings.ambientGroundColor;oldReflection=RenderSettings.reflectionIntensity;oldSun=sun?sun.intensity:1;
  skyColor=theme?theme.Current.sky:new Color(.18f,.65f,.95f);horizon=theme?theme.Current.horizon:new Color(.5f,.8f,1);
  if(sky){sky.visibleStations=12;sky.supportingVisualizerOpacity=.48f;sky.decorationDriftAmplitude=1.15f;sky.waveScrollSpeed=1.15f;}
  var novas=Object.FindObjectsByType<Beatsprint.Parkour.Generation.ParkourNovaVisual>();if(novas.Length>0){var source=novas[0].surface.sharedMaterial;var mat=new Material(source){name="Premium NOVAS gold"};mat.SetFloat("_Smoothness",.95f);mat.SetFloat("_Metallic",.6f);foreach(var nova in novas)nova.surface.sharedMaterial=mat;ownedNovaMaterial=mat;}
 }
 Material ownedNovaMaterial;
 void LateUpdate(){if(!session||!feel)return;var config=ArtPresentationSettings.Current;var options=GameFlowController.Instance.Saves.Data.options;float strength=Mathf.Clamp01(options.visualIntensity);float reduced=options.reducedFlashes||options.reducedMotion?.2f:1;float pulse=feel.SurfacePulse;
  double beat=(session.clock.MusicTime-session.clock.Offset)/session.clock.BeatDuration;int section=Mathf.Max(0,(int)(beat/(4*Mathf.Max(4,config.barsPerMood))));Mood=overrideMood?previewMood:(MusicalWorldMood)(section%7);
  Color top,edge,accent;float targetNight,targetKey;
  switch(Mood){
   case MusicalWorldMood.BubblegumDream:top=new Color(.35f,.02f,.24f);edge=new Color(1,.18f,.64f);accent=new Color(1,.025f,.45f);targetNight=.42f;targetKey=.9f;break;
   case MusicalWorldMood.AcidEnergy:top=new Color(.004f,.018f,.009f);edge=new Color(.12f,.24f,.01f);accent=new Color(.55f,1,.002f);targetNight=.92f;targetKey=.25f;break;
   case MusicalWorldMood.SunsetPop:top=new Color(.48f,.10f,.35f);edge=new Color(1,.36f,.12f);accent=new Color(1,.17f,.47f);targetNight=.35f;targetKey=.7f;break;
   case MusicalWorldMood.NightNeon:top=new Color(.002f,.004f,.025f);edge=new Color(.045f,.012f,.11f);accent=new Color(.15f,.35f,1);targetNight=1;targetKey=.16f;break;
   case MusicalWorldMood.ClubRush:top=new Color(.004f,.002f,.018f);edge=new Color(.075f,.012f,.08f);accent=new Color(1,.035f,.36f);targetNight=1;targetKey=.12f;break;
   case MusicalWorldMood.DreamHaze:top=new Color(.13f,.08f,.30f);edge=new Color(.46f,.37f,.72f);accent=new Color(.25f,1,.79f);targetNight=.55f;targetKey=.55f;break;
   default:top=new Color(.055f,.45f,.88f);edge=new Color(.48f,.87f,1);accent=new Color(.02f,.85f,1);targetNight=0;targetKey=1.25f;break;
  }
  float blend=1-Mathf.Exp(-Time.unscaledDeltaTime*4/Mathf.Max(.5f,config.moodTransitionSeconds));skyColor=Color.Lerp(skyColor,top,blend);horizon=Color.Lerp(horizon,edge,blend);MoodAccent=Color.Lerp(MoodAccent,accent,blend);night=Mathf.Lerp(night,targetNight,blend);key=Mathf.Lerp(key,targetKey,blend);NightAmount=night;Shader.SetGlobalFloat("_BSNightAmount",night*strength);Shader.SetGlobalFloat("_BSCharacterRim",config.nightCharacterRim);
  if(theme&&theme.RuntimeSky){theme.RuntimeSky.SetColor("_SkyColor",skyColor);theme.RuntimeSky.SetColor("_HorizonColor",horizon);}
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=Mathf.Lerp(.0028f,.009f,night);RenderSettings.fogColor=horizon;
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Color.Lerp(new Color(.55f,.72f,.90f),new Color(.045f,.065f,.14f),night);RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.30f,.43f,.58f),new Color(.035f,.045f,.09f),night);RenderSettings.ambientGroundColor=Color.Lerp(new Color(.18f,.25f,.35f),new Color(.018f,.025f,.05f),night);RenderSettings.ambientIntensity=Mathf.Lerp(.95f,config.nightAmbient,night);RenderSettings.reflectionIntensity=Mathf.Lerp(.85f,.30f,night);if(sun)sun.intensity=key;
  if(sky){sky.beatPulseIntensity=1+strength*reduced;sky.audioReactivityStrength=1+strength*1.5f*reduced;}
  if(bloom){bloom.active=true;bloom.intensity.Override(Mathf.Clamp(.35f+strength*.75f+night*.35f+pulse*strength*.15f*reduced,0,1.6f));bloom.threshold.Override(.9f);bloom.scatter.Override(.7f);}
  if(color){color.active=true;color.saturation.Override(30*strength);color.contrast.Override(14*strength);color.postExposure.Override(Mathf.Lerp(.08f,-.12f,night));}
 }
 void OnDestroy(){Shader.SetGlobalFloat("_BSNightAmount",0);if(ownedNovaMaterial)Destroy(ownedNovaMaterial);RenderSettings.fog=previousFog;RenderSettings.fogMode=oldFogMode;RenderSettings.fogDensity=oldDensity;RenderSettings.fogColor=oldFog;RenderSettings.ambientMode=oldAmbientMode;RenderSettings.ambientIntensity=oldAmbient;RenderSettings.ambientSkyColor=oldSky;RenderSettings.ambientEquatorColor=oldEquator;RenderSettings.ambientGroundColor=oldGround;RenderSettings.reflectionIntensity=oldReflection;if(sun)sun.intensity=oldSun;}
}
}
