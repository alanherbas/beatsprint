using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Presentation only: root/trigger and recipe positions remain fixed.
public sealed class ParkourNovaVisual : MonoBehaviour {
 public ParkourNovaVisualSettings settings;public ParkourSession session;public Transform model;public Renderer surface;
 public int id;public float feetHeight;public bool airborne;
 MaterialPropertyBlock block;Transform lens;Color gold=new Color(1,.76f,.04f);
 void OnEnable(){if(block!=null&&settings&&session&&model&&surface)Present(session.clock?System.Math.Max(0,session.clock.MusicTime):0);}
 void Start(){if(!settings||!session||!model||!surface){Debug.LogError("NOVA presentation missing bindings.",this);enabled=false;return;}block=new MaterialPropertyBlock();lens=session.view?session.view.transform:null;Present(0);}
 void LateUpdate(){if(!settings||!session||!model||!surface||session.Paused)return;if(session.ControlsAllowed)Present(session.clock.MusicTime);}
 void Present(double time){
  float breath=Mathf.Sin((float)(time*System.Math.PI*2/Mathf.Clamp(settings.novaScaleBreathPeriodSeconds,1,6)+id*2.399963))*Mathf.Clamp(settings.novaScaleBreathAmplitude,0,.12f);
  float scale=Mathf.Clamp(settings.novaVisualScale,.2f,1)*(1+breath);model.localScale=new Vector3(.9f,1.15f,1)*scale;
  float hover=Mathf.Sin((float)(time*2.1+id*2.399963))*Mathf.Clamp(settings.novaHoverAmplitude,0,.1f);
  // Clear the surface using only the model; never move a collection trigger.
  float bottom=.48f*scale*1.15f;float lift=airborne?0:Mathf.Max(0,feetHeight+Mathf.Clamp(settings.novaGroundClearance,0,.4f)+bottom+settings.novaHoverAmplitude-transform.position.y);
  model.localPosition=Vector3.up*(lift+hover);
  float spin=(float)(time*settings.novaRotationSpeed+id*23)%360;
  if(settings.novaCameraFacingMode==NovaCameraFacingMode.FaceCamera&&lens){Vector3 direction=lens.position-model.position;if(direction.sqrMagnitude>.001f)model.rotation=Quaternion.LookRotation(direction,Vector3.up)*Quaternion.Euler(0,0,spin);}
  else model.localRotation=Quaternion.Euler(0,settings.novaCameraFacingMode==NovaCameraFacingMode.SpinYaw?spin:0,0);
  float beat=session.clock&&session.clock.IsPlaying?Mathf.Exp(-(float)(session.clock.BeatPhase*session.clock.BeatDuration)/.14f):0;
  surface.GetPropertyBlock(block);block.SetColor("_BaseColor",gold);block.SetColor("_EmissionColor",gold*Mathf.Clamp(settings.novaEmissionIntensity*(.7f+beat*.3f),0,2));surface.SetPropertyBlock(block);
 }
}
}
