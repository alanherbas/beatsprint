using UnityEngine;
namespace Beatsprint {
[CreateAssetMenu(menuName = "Beatsprint/Music Track")]
public sealed class MusicTrackData : ScriptableObject {
 [SerializeField] AudioClip clip;
 [SerializeField] string title = "freak_it", artist = "";
 [SerializeField, Min(.001f)] float bpm = 134;
 [Tooltip("Song time of beat zero; positive values delay the beat grid, not the audio.")]
 [SerializeField] float beatOffsetSeconds;
 [SerializeField, Min(1)] int beatsPerBar = 4, beatUnit = 4;
 public AudioClip Clip => clip;
 public string Title => title;
 public string Artist => artist;
 public double Bpm => bpm;
 public double BeatOffsetSeconds => beatOffsetSeconds;
 public int BeatsPerBar => beatsPerBar;
 public int BeatUnit => beatUnit;
 public double BeatDuration => 60.0 / bpm;
 public void SetClip(AudioClip value) { clip = value; }
 public void Configure(AudioClip audio,string trackTitle,string trackArtist,float tempo,float offset){if(tempo<=0||float.IsNaN(tempo)||float.IsInfinity(tempo)||float.IsNaN(offset)||float.IsInfinity(offset))throw new System.ArgumentException("Invalid manual BPM/offset");clip=audio;title=trackTitle??"";artist=trackArtist??"";bpm=tempo;beatOffsetSeconds=offset;}
 public bool IsValid => bpm > 0 && !float.IsInfinity(bpm) && !float.IsNaN(bpm)
     && !float.IsNaN(beatOffsetSeconds) && !float.IsInfinity(beatOffsetSeconds);
 void OnValidate() {
  if (!(bpm > 0) || float.IsInfinity(bpm)) bpm = 134;
  if (float.IsNaN(beatOffsetSeconds) || float.IsInfinity(beatOffsetSeconds)) beatOffsetSeconds = 0;
  beatsPerBar = Mathf.Max(1, beatsPerBar); beatUnit = Mathf.Max(1, beatUnit);
 }
}}

