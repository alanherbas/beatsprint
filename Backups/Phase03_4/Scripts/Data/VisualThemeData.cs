using System;
using UnityEngine;
namespace Beatsprint {
[Serializable]
public struct VisualPalette {
 public Color primary, secondary, accent, track, centerLane, edge, sky, horizon, emission;
 public static VisualPalette Blend(VisualPalette a,VisualPalette b,float t) {
  return new VisualPalette {primary=Color.Lerp(a.primary,b.primary,t),secondary=Color.Lerp(a.secondary,b.secondary,t),
   accent=Color.Lerp(a.accent,b.accent,t),track=Color.Lerp(a.track,b.track,t),centerLane=Color.Lerp(a.centerLane,b.centerLane,t),
   edge=Color.Lerp(a.edge,b.edge,t),sky=Color.Lerp(a.sky,b.sky,t),horizon=Color.Lerp(a.horizon,b.horizon,t),emission=Color.Lerp(a.emission,b.emission,t)};
 }
}
[CreateAssetMenu(menuName="Beatsprint/Visual Theme")]
public sealed class VisualThemeData : ScriptableObject {
 public VisualPalette palette=new VisualPalette {
  primary=new Color(.02f,.81f,.94f), secondary=new Color(1,.16f,.53f),accent=new Color(.72f,.98f,.1f),
  track=new Color(.32f,.7f,.84f),centerLane=new Color(.65f,.9f,.95f),edge=new Color(.04f,.94f,.91f),
  sky=new Color(.04f,.45f,.9f),horizon=new Color(.48f,.86f,1),emission=new Color(.03f,.75f,.91f)};
 [Range(.3f,1.8f)] public float baseLightIntensity=1.1f;
 [Range(0,.2f)] public float lightPulse=.07f;
 [Range(0,2)] public float baseEmission=.35f;
 [Range(0,2)] public float pulseEmission=.8f;
 [Range(.25f,20)] public float transitionSeconds=3;
 [Range(.1f,1)] public float pulseDurationBeats=.7f;
 public AnimationCurve pulseFalloff=AnimationCurve.EaseInOut(0,1,1,0);
 [Range(0,.8f)] public float bloomIntensity=.28f;
 void OnValidate() {
  baseLightIntensity=Mathf.Clamp(baseLightIntensity,.3f,1.8f); lightPulse=Mathf.Clamp(lightPulse,0,.2f);
  baseEmission=Mathf.Clamp(baseEmission,0,2); pulseEmission=Mathf.Clamp(pulseEmission,0,2);
  transitionSeconds=Mathf.Clamp(transitionSeconds,.25f,20); pulseDurationBeats=Mathf.Clamp(pulseDurationBeats,.1f,1);
  bloomIntensity=Mathf.Clamp(bloomIntensity,0,.8f);
 }
}}
