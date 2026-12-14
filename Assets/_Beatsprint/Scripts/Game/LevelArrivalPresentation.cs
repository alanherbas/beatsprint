using System.Collections;using Beatsprint.Parkour;using UnityEngine;using UnityEngine.InputSystem;
namespace Beatsprint.Game {
public sealed class LevelArrivalPresentation:MonoBehaviour {
 public float LastDuration {get;private set;}
 public IEnumerator Show(ParkourSession session){
  var flow=GameFlowController.Instance;float duration=ArtPresentationSettings.Current.introSeconds;
  if(!flow||duration<=0)yield break;duration=Mathf.Clamp(duration,4.1f,8);bool reduced=flow.Saves.Data.options.reducedMotion;
  var view=session.view;if(!view||!view.lens)yield break;var camera=view.transform;view.Snap(session.spawn.eulerAngles.y);Vector3 finalPosition=camera.position;Quaternion finalRotation=camera.rotation;view.enabled=false;
  var canvas=GameUI.Canvas("Song arrival",235);var panel=GameUI.Panel(canvas.transform,"Song title",new Color(.015f,.04f,.12f,.12f));panel.raycastTarget=false;
  PremiumUi.Card(panel.transform,"Song arrival glass",65,700,1740,220,new Color(.025f,.13f,.38f,.8f));var destination=flow.Current.destination;string title=destination?.Title??(session.song?session.song.Title:"Beatsprint");
  if(flow.Current.mode==GameMode.Tutorial)GameUI.Text(panel.transform,"TUTORIAL — ENCUENTRA TU FLOW",100,665,1500,45,28,GameUI.Cyan);
  bool art=AlbumCoverImage.Draw(panel.transform,destination?.CoverPath??destination?.AudioPath,string.IsNullOrEmpty(destination?.CoverPath),90,725,160);float textX=art?280:100;GameUI.Text(panel.transform,title,textX,720,art?1470:1600,115,58,Color.white);GameUI.Text(panel.transform,destination?.Artist??(session.song?session.song.Artist:""),textX+5,835,art?1470:1500,60,28,GameUI.Cyan);GameUI.Text(panel.transform,"Espacio · Empezar",105,945,700,50,24,Color.white);
  var group=panel.gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=false;
  flow.BeginArrivalCue();float began=Time.realtimeSinceStartup;try{for(float time=0;time<duration;time+=Time.unscaledDeltaTime){if(session.State==ParkourRunState.Leaving)yield break;float p=Mathf.SmoothStep(0,1,time/duration);Vector3 target=session.motor.transform.position+Vector3.up*1.1f;Vector3 offset=Quaternion.Euler(0,Mathf.Lerp(145,205,p),0)*Vector3.back*3.8f+Vector3.up*.5f;
    // Respect generated architecture instead of sending the hero camera through it.
    if(Physics.SphereCast(target,.18f,offset.normalized,out var hit,offset.magnitude,session.settings.environmentMask,QueryTriggerInteraction.Ignore))offset=offset.normalized*Mathf.Max(.5f,hit.distance-.2f);
    float handoff=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,1,time/duration));Vector3 hero=target+offset;Quaternion heroRotation=Quaternion.LookRotation(target-hero);camera.position=reduced?finalPosition:Vector3.Lerp(hero,finalPosition,handoff);camera.rotation=reduced?finalRotation:Quaternion.Slerp(heroRotation,finalRotation,handoff);group.alpha=Mathf.Min(1,time/.2f,(duration-time)/.25f);
    if(time>=Mathf.Min(4.1f,duration)&&Keyboard.current!=null&&(Keyboard.current.spaceKey.wasPressedThisFrame||Keyboard.current.enterKey.wasPressedThisFrame))break;yield return null;
   }}finally{flow.EndArrivalCue(session.settings.countdownSeconds);LastDuration=Time.realtimeSinceStartup-began;if(canvas)Destroy(canvas.gameObject);if(view&&session.State!=ParkourRunState.Leaving){view.enabled=true;view.Snap(session.spawn.eulerAngles.y);}}
 }
}
}
