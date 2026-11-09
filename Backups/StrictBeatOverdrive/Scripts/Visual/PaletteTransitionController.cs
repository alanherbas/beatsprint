using UnityEngine;
namespace Beatsprint {
[DisallowMultipleComponent]
public sealed class PaletteTransitionController : MonoBehaviour {
 [SerializeField] BeatClock clock;
 [SerializeField] VisualThemeController visuals;
 [SerializeField] VisualThemeData[] sequence;
 [SerializeField] bool automaticTransitions=true;
 [SerializeField,Min(8)] int beatsPerPalette=64;
 long lastTrigger=-1;
 public bool AutomaticTransitions {get=>automaticTransitions;set=>automaticTransitions=value;}
 public void Configure(BeatClock conductor,VisualThemeController target,VisualThemeData[] themes) {clock=conductor;visuals=target;sequence=themes;}
 void OnEnable() {if(clock) clock.Beat+=OnBeat;lastTrigger=-1;}
 void OnDisable() {if(clock) clock.Beat-=OnBeat;}
 void OnBeat(long beat) {
  if(beat==0) lastTrigger=-1;
  int interval=Mathf.Max(8,beatsPerPalette);
  if(!automaticTransitions || !visuals || sequence==null || sequence.Length==0 || beat<=0 || beat%interval!=0 || beat==lastTrigger) return;
  lastTrigger=beat;
  visuals.TransitionTo(sequence[(beat/interval)%sequence.Length]);
 }
}}
