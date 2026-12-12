using System;using System.Linq;using System.Collections;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 static float ColorGap11(Color a,Color b)=>Vector4.Distance(a,b);
 Color FloorTint11(Parkour.ParkourMusicFeedback feedback,Renderer floor){var block=new MaterialPropertyBlock();floor.GetPropertyBlock(block);float action=feedback.actions?feedback.actions.EmissionAccent:0;return block.GetColor("_BaseColor")/(1+feedback.SurfacePulse*.18f+action*.12f);}
 IEnumerator Phase11PaletteCases(){
  flow.FirstFlow(false);yield return Idle();yield return Until101(()=>Session&&Session.GetComponent<TutorialPopup>()&&Session.GetComponent<TutorialPopup>().IsOpen,60,"first tutorial advice");
  var s=Session;var tutorial=s.GetComponent<TutorialPopup>();var feedback=s.motor.GetComponent<Parkour.ParkourMusicFeedback>();
  Need(feedback&&feedback.theme&&feedback.surfaces.Length>0,"real runtime floor presentation and palette bound");
  yield return new WaitForSecondsRealtime(.4f);var theme=feedback.theme;var floor=feedback.surfaces.First(r=>r&&r.sharedMaterial.HasProperty("_BaseColor"));var edge=feedback.edges.FirstOrDefault(e=>e);
  var source=s.clock.GetComponent<AudioSource>();int generation=s.clock.TimelineGeneration;int sources=UnityEngine.Object.FindObjectsByType<AudioSource>().Length;
  var target=UnityEngine.Object.Instantiate(theme.InitialTheme);target.transitionSeconds=1.6f;var palette=target.palette;
  palette.primary=palette.track=palette.centerLane=palette.secondary=palette.accent=palette.edge=new Color(1,.035f,.09f);palette.sky=new Color(.35f,.02f,.6f);palette.horizon=new Color(1,.5f,.6f);target.palette=palette;
  Color before=FloorTint11(feedback,floor),edgeBefore=edge?edge.startColor:Color.black;Vector3 body=s.motor.transform.position,model=feedback.model.localPosition;float frontier=s.chase.Distance;double remaining=s.deadline.Remaining,time=s.clock.MusicTime;
  theme.TransitionTo(target);yield return Capture095("Palette-before");float began=Time.unscaledTime;Color previous=FloorTint11(feedback,floor);float maxStep=0;int samples=0;bool middle=false;
  while(Time.unscaledTime-began<.85f){yield return new WaitForEndOfFrame();var now=FloorTint11(feedback,floor);maxStep=Mathf.Max(maxStep,ColorGap11(previous,now));previous=now;samples++;if(Time.unscaledTime-began>.35f&&ColorGap11(before,now)>.025f)middle=true;}
  Need(middle&&theme.IsTransitioning,"floor visibly advances through intermediate palette colors while advice stays open");
  Need(ColorGap11(FloorTint11(feedback,floor),floor.sharedMaterial.GetColor("_BaseColor"))<.005f,"rendered property block follows current shared palette during reading");
  Need(edge&&ColorGap11(edgeBefore,edge.startColor)>.02f,"route edge colors also update behind advice");
  Need((s.motor.transform.position-body).sqrMagnitude<.00001f&&(feedback.model.localPosition-model).sqrMagnitude<.00001f,"gameplay body and idle pose remain frozen while colors update");
  Need(Math.Abs(s.chase.Distance-frontier)<.00001&&Math.Abs(s.deadline.Remaining-remaining)<.00001,"palette updates do not advance frontier or consume deadline");
  Need(source.isPlaying&&s.clock.MusicTime>time+.7&&s.clock.TimelineGeneration==generation,"same music and clock continue without restart");yield return Capture095("Palette-reading");
  tutorial.Close();float until=Time.unscaledTime+1.5f;while(Time.unscaledTime<until){yield return new WaitForEndOfFrame();var now=FloorTint11(feedback,floor);maxStep=Mathf.Max(maxStep,ColorGap11(previous,now));previous=now;samples++;}
  Need(!tutorial.IsOpen&&s.ControlsAllowed&&!theme.IsTransitioning,"close returns to gameplay and palette completes naturally");
  Need(maxStep<.18f,"no deferred palette jump when Entendido closes advice");Need(ColorGap11(before,FloorTint11(feedback,floor))>.3f,"test performed a substantial actual color change");
  report.WriteLine($"PALETTE samples={samples} maxFrameColorStep={maxStep:F6} totalChange={ColorGap11(before,FloorTint11(feedback,floor)):F6}");yield return Capture095("Palette-after");
  for(int i=0;i<3;i++){tutorial.RepeatExplanation();yield return Until101(()=>tutorial.IsOpen,3,"repeat advice");theme.TransitionTo(target);yield return new WaitForSecondsRealtime(.2f);yield return Close101(tutorial);}
  Need(UnityEngine.Object.FindObjectsByType<AudioSource>().Length==sources&&s.clock.TimelineGeneration==generation,"three reopen cycles do not duplicate audio or reset music");
  s.SetPaused(true);Color paused=FloorTint11(feedback,floor);double frozen=s.clock.MusicTime;yield return new WaitForSecondsRealtime(.4f);Need(Math.Abs(s.clock.MusicTime-frozen)<.00001&&ColorGap11(paused,FloorTint11(feedback,floor))<.00001,"ordinary pause retains frozen musical presentation");s.SetPaused(false);yield return Until101(()=>s.ControlsAllowed,4,"resume ordinary pause");
  yield return Home();Destroy(target);Need(errors==0,"palette correction has no runtime exceptions");
 }
}
}
