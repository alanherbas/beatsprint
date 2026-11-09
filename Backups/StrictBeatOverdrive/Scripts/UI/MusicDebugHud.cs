using UnityEngine;
using TMPro;
namespace Beatsprint {
public sealed class MusicDebugHud : MonoBehaviour {
 [SerializeField] BeatClock clock;
 [SerializeField] TMP_Text label;
 [SerializeField] GameObject panel;
 [SerializeField] bool showPanel = true;
 public void Configure(BeatClock value, TMP_Text text) { clock = value; label = text; }
 void Update() {
  if (!label) return;
  (panel ? panel : label.gameObject).SetActive(showPanel);
  if (showPanel && clock) label.text = $"MUSIC / {clock.State}\nBPM {clock.Bpm:F1}   TIME {clock.MusicTime:F3}s\nBEAT {clock.BeatIndex}   PHASE {clock.BeatPhase:F2}";
 }
 void OnDisable() { if (panel) panel.SetActive(false); else if (label) label.gameObject.SetActive(false); }
}}

