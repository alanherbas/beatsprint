using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourRhythmDebug : MonoBehaviour {
 public ParkourRhythmFeelSettings settings;public RhythmActionEvaluator evaluator;public ParkourMusicFeedback music;public ParkourActionAudio audioFeedback;
 string text="";float nextRefresh;
 void Update(){
  if(!settings||!settings.showDebugPanel||!evaluator||!music||Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+.1f;
  var clock=evaluator.clock;var action=evaluator.Last;
  text=$"PARKOUR / MUSICAL DEBUG\nSong {clock.MusicTime:F3}s   BPM {clock.Bpm:F1}   Beat {clock.BeatIndex}\nNearest beat offset {((clock.MusicTime-clock.Offset)/clock.BeatDuration-System.Math.Round((clock.MusicTime-clock.Offset)/clock.BeatDuration))*clock.BeatDuration*1000:F1} ms\n{action.action}: {action.grade.ToString().ToUpperInvariant()} / {action.error*1000:F1} ms\nSection {music.SectionIntensity:F3} / interpolated visual {music.VisualIntensity:F3}\nVisualizer {(music.sky?music.sky.CurrentMode.ToString():"none")} / analysis {(music.features && music.features.UsingAnalysis?"active":"live fallback")}\nStyle {evaluator.StyleScore} / SFX voices {(audioFeedback?audioFeedback.VoiceCount:0)}";
 }
 void OnGUI(){if(!settings||!evaluator||!music)return;if(settings.showDebugPanel)GUI.Box(new Rect(Screen.width-385,260,375,185),text);
  if(settings.showActionLabel && evaluator.Samples>0 && evaluator.clock.MusicTime-evaluator.Last.songTime<.45 && music.session.ControlsAllowed)GUI.Label(new Rect(Screen.width*.5f-45,Screen.height*.57f,130,30),evaluator.Last.grade.ToString().ToUpperInvariant());}
}
}
