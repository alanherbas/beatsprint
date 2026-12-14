using System.Collections;using UnityEngine;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed class VictoryPresentation:MonoBehaviour {
 public static IEnumerator Show(ParkourSession session){var flow=GameFlowController.Instance;flow.VictoryPresentationActive=true;var view=session.view;var mix=session.motor.GetComponent<ParkourActionAudio>();float gain=mix?mix.MusicPresentationGain:1,duration=ArtPresentationSettings.Current.victorySeconds;view.enabled=false;Vector3 start=view.transform.position;var canvas=GameUI.Canvas("Victory celebration",230);var text=GameUI.Text(canvas.transform,"¡RECORRIDO COMPLETADO!",320,160,1280,110,58,Color.white);text.alignment=TMPro.TextAlignmentOptions.Center;
  try{for(float t=0;t<duration;t+=Time.unscaledDeltaTime){if(!session||session.State!=ParkourRunState.Finished)yield break;if(mix)mix.MusicPresentationGain=gain*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(duration-1,duration,t)));if(!flow.Saves.Data.options.reducedMotion){Vector3 target=session.motor.transform.position+Vector3.up*1.1f;Vector3 delta=Quaternion.Euler(0,t*12,0)*(start-target);if(Physics.SphereCast(target,.2f,delta.normalized,out var hit,delta.magnitude,session.settings.environmentMask,QueryTriggerInteraction.Ignore))delta=delta.normalized*Mathf.Max(.5f,hit.distance-.15f);view.transform.position=target+delta;view.transform.rotation=Quaternion.LookRotation(target-view.transform.position);}yield return null;}}
  finally{if(session&&session.State==ParkourRunState.Finished&&session.clock)session.clock.Stop(BeatClock.MusicState.Finished);if(mix)mix.MusicPresentationGain=gain;if(flow)flow.VictoryPresentationActive=false;if(view)view.enabled=true;if(canvas)Object.Destroy(canvas.gameObject);}
 }
}
}
