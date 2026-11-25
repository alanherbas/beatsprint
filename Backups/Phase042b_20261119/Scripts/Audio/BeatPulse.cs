using UnityEngine;
namespace Beatsprint {
public sealed class BeatPulse : MonoBehaviour {
 [SerializeField] BeatClock clock;
 [SerializeField] Light pulseLight;
 [SerializeField, Range(0,.2f)] float scaleAmount = .08f;
 [SerializeField, Range(0,1)] float intensityAmount = .3f;
 [SerializeField] Color restingColor = new Color(.2f,.6f,.7f), beatColor = new Color(.4f,.85f,.9f);
 Vector3 baseScale;
 float baseIntensity;
 bool hasBeat;
 public void Configure(BeatClock value, Light light) { clock = value; pulseLight = light; }
 void Awake() { baseScale = transform.localScale; if (pulseLight) baseIntensity = pulseLight.intensity; }
 void OnEnable() { if (clock) clock.Beat += OnBeat; }
 void OnDisable() {
  if (clock) clock.Beat -= OnBeat;
  transform.localScale = baseScale;
  if (pulseLight) { pulseLight.intensity = baseIntensity; pulseLight.color = restingColor; }
 }
 void OnBeat(long index) { hasBeat = true; }
 void LateUpdate() {
  if (!clock) return;
  if (clock.State == BeatClock.MusicState.Paused) return;
  if (clock.State != BeatClock.MusicState.Playing) hasBeat = false;
  float pulse = hasBeat ? clock.Pulse : 0;
  transform.localScale = baseScale * (1 + scaleAmount * pulse);
  if (pulseLight) {
   pulseLight.intensity = baseIntensity + intensityAmount * pulse;
   pulseLight.color = Color.Lerp(restingColor, beatColor, pulse);
  }
 }
}}

