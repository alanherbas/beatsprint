using System;
using UnityEngine;
namespace Beatsprint {
[DefaultExecutionOrder(-50)]
[DisallowMultipleComponent]
public sealed class BeatReactiveVisual : MonoBehaviour {
 [SerializeField] BeatClock clock;
 [SerializeField] bool effectsEnabled=true;
 [SerializeField,Range(.1f,1)] float durationBeats=.7f;
 [SerializeField,Range(0,.15f)] float scaleAmount=.055f;
 [SerializeField,Range(0,1)] float lightAmount=.3f;
 [SerializeField] AnimationCurve falloff=AnimationCurve.EaseInOut(0,1,1,0);
 [SerializeField] Light targetLight;
 [SerializeField] Renderer visibilityRenderer;
 [SerializeField] bool skipInvisible=true;
 VisualPunchSettings punch;
 Vector3 baseScale; float baseLight; bool captured;
 long lastBeat=long.MinValue;
 double beatTime=double.NegativeInfinity;
 public float Pulse { get; private set; }
 public int ReceivedBeats { get; private set; }
 public BeatClock Clock=>clock;
 public bool EffectsEnabled { get=>effectsEnabled; set=>effectsEnabled=value; }
 public void Configure(BeatClock value,Renderer visible=null,float amount=.055f,Light light=null) {
  if(isActiveAndEnabled && clock){clock.Beat-=OnBeat;clock.TimelineReset-=ResetPulse;}
  clock=value; visibilityRenderer=visible; scaleAmount=amount; targetLight=light;
  if(isActiveAndEnabled && Application.isPlaying && clock){clock.Beat+=OnBeat;clock.TimelineReset+=ResetPulse;}
 }
 public void SetEnvelope(float beats,AnimationCurve curve) { durationBeats=Mathf.Clamp(beats,.1f,1); falloff=curve; }
 void OnEnable() {
  if(!Application.isPlaying) return;
  if(!captured) { baseScale=transform.localScale; baseLight=targetLight?targetLight.intensity:0; captured=true; }
  punch=GetComponentInParent<VisualPunchSettings>(); ResetPulse(); if(clock){clock.Beat+=OnBeat;clock.TimelineReset+=ResetPulse;}
 }
 void OnDisable() {
  if(clock){clock.Beat-=OnBeat;clock.TimelineReset-=ResetPulse;}
  ResetPulse();
  if(captured) { transform.localScale=baseScale; if(targetLight) targetLight.intensity=baseLight; }
 }
 void ResetPulse() { lastBeat=long.MinValue; beatTime=double.NegativeInfinity; Pulse=0; }
 void OnBeat(long index) {
  if(index<=lastBeat) return;
  lastBeat=index; beatTime=clock.Offset+index*clock.BeatDuration; ReceivedBeats++;
 }
 public static float Envelope(double now,double onset,double duration,AnimationCurve curve) {
  double age=now-onset;
  if(age<0 || age>=duration || duration<=0 || double.IsNaN(age)) return 0;
  float t=(float)(age/duration);
  return Mathf.Clamp01(curve!=null?curve.Evaluate(t):1-t*t*(3-2*t));
 }
 void LateUpdate() {
  if(!clock) return;
  if(!effectsEnabled) {
   Pulse=0;if(captured && scaleAmount>0) transform.localScale=baseScale;
   if(targetLight) targetLight.intensity=baseLight;return;
  }
  if(clock.State==BeatClock.MusicState.Paused) return;
  // Resume preparation freezes the current pulse. A fresh countdown resets it.
  if(clock.State==BeatClock.MusicState.Countdown && clock.MusicTime>0) return;
  if(clock.State!=BeatClock.MusicState.Playing) ResetPulse();
  else Pulse=effectsEnabled?Envelope(clock.MusicTime,beatTime,Math.Max(.04,clock.BeatDuration*Mathf.Clamp(punch && punch.enableStrongBeatReaction?punch.beatPulseDuration:durationBeats,.1f,1)),falloff):0;
  if(skipInvisible && visibilityRenderer && !visibilityRenderer.isVisible && !targetLight) return;
  if(captured && scaleAmount>0) transform.localScale=baseScale*(1+Mathf.Clamp(scaleAmount*(punch && punch.enableStrongBeatReaction?punch.beatScaleMultiplier:1),0,.2f)*Pulse);
  if(targetLight) targetLight.intensity=Mathf.Clamp(baseLight+Mathf.Clamp01(lightAmount)*Pulse,0,3);
 }
}}
