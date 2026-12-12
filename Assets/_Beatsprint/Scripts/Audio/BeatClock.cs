using System;
using UnityEngine;
namespace Beatsprint {
// Existing component/GUID retained so the prototype and HUD keep their references.
[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(AudioSource))]
public sealed class BeatClock : MonoBehaviour {
 public enum MusicState { Waiting, Countdown, Playing, Paused, Restarting, Finished }
 [SerializeField] MusicTrackData track;
 [SerializeField, Min(.05f)] float preparationSeconds = .2f;
 // Legacy generator fallback. No reference back to PrototypeRun.
 [SerializeField, Min(.001f)] float bpm = 134;
 [SerializeField] float phaseOffsetSeconds;
 AudioSource source;
 double dspStart, songStart, frozenTime, pausedRemaining, activeBpm, activeOffset;
 long nextBeat;
 MusicState resumeState;
 public event Action<long> Beat;
 public event Action TimelineReset;public int TimelineGeneration {get;private set;}
 public MusicState State { get; private set; } = MusicState.Waiting;
 public MusicTrackData Track => track;
 public double Bpm => activeBpm > 0 ? activeBpm : track ? track.Bpm : bpm;
 public double BeatDuration => 60.0 / Bpm;
 public double Offset => activeBpm > 0 ? activeOffset : track ? track.BeatOffsetSeconds : phaseOffsetSeconds;
 public double RepeatPlaybackUntil {get;set;}
 public double MusicTime => State == MusicState.Playing ? songStart + Math.Max(0, AudioSettings.dspTime - dspStart) : frozenTime;
 public long BeatIndex => BeatGrid.Index(MusicTime, Bpm, Offset);
 public double BeatPhase => BeatGrid.Phase(MusicTime, Bpm, Offset);
 public float Elapsed => (float)MusicTime;
 public float Pulse => State == MusicState.Playing && BeatIndex >= 0 ? (float)Math.Exp(-8 * BeatPhase) : 0;
 public bool IsPlaying => State == MusicState.Playing;
 public double CountdownRemaining => State == MusicState.Paused ? pausedRemaining : Math.Max(0, dspStart - AudioSettings.dspTime);
 public void Configure(PrototypeRun owner, float tempo, float offset) { bpm = tempo; phaseOffsetSeconds = offset; }
 public void SetTrack(MusicTrackData value) { track = value; }
 void Awake() { PrepareSource(); }
 void PrepareSource() {
  if (!source) source = GetComponent<AudioSource>();
  if (!source) source = gameObject.AddComponent<AudioSource>();
  source.playOnAwake = false; source.loop = RepeatPlaybackUntil>0; source.pitch = 1;
  source.spatialBlend = 0; source.dopplerLevel = 0;
 }
 // startSeconds is an API seam for future checkpoints; no course position is changed here.
 public void RestartFrom(double startSeconds, double countdownSeconds = 5) {
  if (double.IsNaN(startSeconds) || double.IsInfinity(startSeconds) || startSeconds < 0)
   throw new ArgumentOutOfRangeException(nameof(startSeconds));
  if (double.IsNaN(countdownSeconds) || double.IsInfinity(countdownSeconds) || countdownSeconds < 0)
   throw new ArgumentOutOfRangeException(nameof(countdownSeconds));
  Stop(MusicState.Restarting);
  if (track && !track.IsValid) throw new InvalidOperationException("BEATSPRINT: invalid music track BPM/offset.");
  activeBpm = track ? track.Bpm : bpm;
  activeOffset = track ? track.BeatOffsetSeconds : phaseOffsetSeconds;
  if (!(activeBpm > 0) || double.IsInfinity(activeBpm)) throw new InvalidOperationException("BEATSPRINT: BPM must be finite and positive.");
  source.clip = track ? track.Clip : null;
  if (source.clip && startSeconds >= source.clip.length && RepeatPlaybackUntil<=0) throw new ArgumentOutOfRangeException(nameof(startSeconds), "Seek must precede clip end.");
  songStart = frozenTime = startSeconds;
  nextBeat = BeatGrid.FirstAtOrAfter(startSeconds, Bpm, Offset);
  if (source.clip) source.clip.LoadAudioData();
  Schedule(countdownSeconds);
  TimelineGeneration++;TimelineReset?.Invoke();
 }
 // Death/fade holds the respawn point without playing or consuming the timeline.
 public void HoldAt(double seconds){if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<0)throw new ArgumentOutOfRangeException(nameof(seconds));PrepareSource();source.Stop();songStart=frozenTime=seconds;nextBeat=BeatGrid.FirstAtOrAfter(seconds,Bpm,Offset);State=MusicState.Restarting;TimelineGeneration++;TimelineReset?.Invoke();}
 double Preparation {
  get {
   AudioSettings.GetDSPBufferSize(out int size, out int count);
   return Math.Max(preparationSeconds, (double)size * count / Math.Max(1, AudioSettings.outputSampleRate));
  }
 }
 void Schedule(double delay) {
  dspStart = AudioSettings.dspTime + Math.Max(Preparation, delay);
  if (source.clip && (songStart < source.clip.length||RepeatPlaybackUntil>songStart)) {
   source.loop=RepeatPlaybackUntil>0;source.timeSamples = Math.Min(source.clip.samples - 1, (int)Math.Round((songStart%((double)source.clip.samples/source.clip.frequency)) * source.clip.frequency));
   source.PlayScheduled(dspStart);
  }
  State = MusicState.Countdown;
 }
 void Update() {
  if (State == MusicState.Countdown && AudioSettings.dspTime >= dspStart) State = MusicState.Playing;
  if (State != MusicState.Playing) return;
  if(RepeatPlaybackUntil>0&&MusicTime>=RepeatPlaybackUntil&&source.isPlaying)source.Stop();
  long current = BeatIndex;
  // Catch up missed frames, exactly once per index. Consumers receive the index,
  // so visuals can use the current phase instead of flashing once per delayed beat.
  while (nextBeat <= current && State == MusicState.Playing) { long index = nextBeat++; Beat?.Invoke(index); }
 }
 public void Pause() {
  if (State != MusicState.Playing && State != MusicState.Countdown) return;
  frozenTime = MusicTime; pausedRemaining = CountdownRemaining; resumeState = State;
  source.Stop(); State = MusicState.Paused;
 }
 public void Resume() {
  if (State != MusicState.Paused) return;
  songStart = frozenTime;
  Schedule(resumeState == MusicState.Countdown ? pausedRemaining : 0);
 }
 public void Stop(MusicState state = MusicState.Waiting) {
  PrepareSource(); source.Stop(); State = state; frozenTime = songStart = 0; nextBeat = 0;
 }
 public void ResetClock() { Stop(); }
 void OnDisable() { Stop(); }
}}
