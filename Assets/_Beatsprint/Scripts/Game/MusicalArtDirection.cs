using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using Beatsprint.Parkour;
namespace Beatsprint.Game {
[DefaultExecutionOrder(360)]public sealed class MusicalArtDirection:MonoBehaviour {
 ParkourSession session;ParkourMusicFeedback feel;ReactiveSkyController sky;Bloom bloom;ColorAdjustments color;
 void Start(){session=GetComponent<ParkourSession>();feel=session.motor.GetComponent<ParkourMusicFeedback>();sky=Object.FindAnyObjectByType<ReactiveSkyController>();var volume=Object.FindAnyObjectByType<Volume>();if(volume&&volume.profile){volume.profile.TryGet(out bloom);volume.profile.TryGet(out color);}if(sky){sky.visibleStations=12;sky.supportingVisualizerOpacity=.48f;sky.decorationDriftAmplitude=1.15f;sky.waveScrollSpeed=1.15f;}
  var novas=Object.FindObjectsByType<Beatsprint.Parkour.Generation.ParkourNovaVisual>();if(novas.Length>0){var source=novas[0].surface.sharedMaterial;var mat=new Material(source){name="Premium NOVAS gold"};mat.SetFloat("_Smoothness",.95f);mat.SetFloat("_Metallic",.6f);foreach(var nova in novas)nova.surface.sharedMaterial=mat;ownedNovaMaterial=mat;}
 }
 Material ownedNovaMaterial;
 void LateUpdate(){if(!session||!feel)return;var options=GameFlowController.Instance.Saves.Data.options;float strength=Mathf.Clamp01(options.visualIntensity);float reduced=options.reducedFlashes||options.reducedMotion?.2f:1;float pulse=feel.SurfacePulse;
  if(sky){sky.beatPulseIntensity=1+strength*reduced;sky.audioReactivityStrength=1+strength*1.2f*reduced;}
  if(bloom){bloom.active=true;bloom.intensity.Override(Mathf.Clamp(.24f+strength*.55f+pulse*strength*.12f*reduced,0,.9f));bloom.threshold.Override(.95f);bloom.scatter.Override(.68f);}
  if(color){color.active=true;color.saturation.Override(22*strength);color.contrast.Override(12*strength);color.postExposure.Override(.08f*strength);}
 }
 void OnDestroy(){if(ownedNovaMaterial)Destroy(ownedNovaMaterial);}
}
}
