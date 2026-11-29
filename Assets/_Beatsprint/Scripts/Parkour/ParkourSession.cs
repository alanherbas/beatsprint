using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourRunState { Countdown,Active,Dying,Finished,GameOver }
public enum ParkourRetryMusic { RestartSong,ResumeCheckpointTime }
[Serializable] public struct ParkourCheckpointSnapshot {
 public Vector3 position;public Quaternion rotation;public float routeDistance,leadDistance;public double songTime;public int index;public string label;
}
[DefaultExecutionOrder(-150)]
public sealed class ParkourSession : MonoBehaviour {
 public ParkourSettings settings;public ParkourMotor motor;public ParkourInput input;public BeatClock clock;public MusicTrackData song;
 public ParkourProgress progress;public ChaseZoneController chase;public ParkourOrbitCamera view;public Transform spawn;
 public ParkourRetryMusic retryMusic=ParkourRetryMusic.ResumeCheckpointTime;
 public bool captureMouse=true;
 public MusicDeadlineController deadline;
 public ParkourRunState State {get;private set;}
 public bool Paused {get;private set;}
 public int Attempts {get;private set;} public int Deaths {get;private set;}
 public string DeathReason {get;private set;}
 public ParkourCheckpointSnapshot Checkpoint {get;private set;}
 public bool ControlsAllowed=>State==ParkourRunState.Active && !Paused && clock && clock.IsPlaying&&(!deadline||!deadline.Enabled||deadline.AllowsGameplay);
 public bool SilentTimelineFallback {get;private set;}
 public event Action Died,Respawned,Finished;
 public event Action GameOver;
 public event Action<ParkourCheckpointSnapshot> CheckpointActivated;
 readonly HashSet<int> activated=new HashSet<int>();
 float deathTimer;
 double graceRetryFloor;
 void Start() {
  if(!settings||!motor||!input||!clock||!progress||!chase||!view||!spawn) {Debug.LogError("BEATSPRINT parkour session has missing bindings.",this);enabled=false;return;}
  Application.targetFrameRate=60;Checkpoint=new ParkourCheckpointSnapshot {position=spawn.position,rotation=spawn.rotation,routeDistance=0,leadDistance=settings.initialLeadDistance,index=0,label="Start"};BeginAttempt();
 }
 void Update() {
  if(input.PausePressed && State!=ParkourRunState.Finished&&State!=ParkourRunState.GameOver) SetPaused(!Paused);
  if(input.RestartPressed && (State==ParkourRunState.Finished||State==ParkourRunState.GameOver)) RestartLevel();
  if(Paused) return;
  if(State==ParkourRunState.Countdown && clock.IsPlaying) State=ParkourRunState.Active;
  if(State==ParkourRunState.Dying) {deathTimer-=Time.deltaTime;if(deathTimer<=0) BeginAttempt();}
  if(ControlsAllowed && motor.transform.position.y<settings.fallDeathY) Die("Void");
 }
 void CursorState() {Cursor.lockState=captureMouse && !Paused && State!=ParkourRunState.Finished&&State!=ParkourRunState.GameOver?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=Cursor.lockState!=CursorLockMode.Locked;}
 void OnDisable() {Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 public void SetPaused(bool paused) {
  if(Paused==paused || State==ParkourRunState.Finished||State==ParkourRunState.GameOver) return;Paused=paused;motor.ClearRequests();if(motor.advanced)motor.advanced.ClearInputRequests();if(paused) clock.Pause();else clock.Resume();CursorState();
 }
 void BeginAttempt() {
  Paused=false;Attempts++;State=ParkourRunState.Countdown;motor.ResetTo(Checkpoint.position,Checkpoint.rotation);progress.ResetAt(Checkpoint.routeDistance,Checkpoint.position);
  chase.ResetTo(Checkpoint.routeDistance-Checkpoint.leadDistance);view.Snap(Checkpoint.rotation.eulerAngles.y);
  double time=(deadline&&deadline.Enabled)||retryMusic==ParkourRetryMusic.ResumeCheckpointTime?Checkpoint.songTime:0;
  if(deadline&&deadline.Enabled)time=Math.Max(time,graceRetryFloor);
  clock.SetTrack(song);if(song) clock.Configure(null,(float)song.Bpm,(float)song.BeatOffsetSeconds);
  SilentTimelineFallback=song && song.Clip && time>=song.Clip.length-.001;
  if(SilentTimelineFallback) clock.SetTrack(null); // Preserve BPM/offset, continue logical time silently.
  clock.RestartFrom(Math.Max(0,time),settings.countdownSeconds);Respawned?.Invoke();CursorState();
 }
 public void Die(string reason) {
  if(!ControlsAllowed)return;if(deadline&&deadline.Enabled){deadline.RequestDeath(reason,clock.MusicTime);return;}CommitDeath(reason);
 }
 internal void CommitDeath(string reason){if(State!=ParkourRunState.Active)return;if(deadline&&deadline.Enabled&&clock.MusicTime>=deadline.MusicDuration)graceRetryFloor=Math.Max(graceRetryFloor,clock.MusicTime);Deaths++;DeathReason=reason;State=ParkourRunState.Dying;deathTimer=.65f;motor.Lock(ParkourMotionState.Dead);clock.Stop(BeatClock.MusicState.Restarting);Died?.Invoke();}
 internal void CommitGameOver(string reason){if(State!=ParkourRunState.Active&&State!=ParkourRunState.Countdown)return;DeathReason=reason;State=ParkourRunState.GameOver;Paused=false;motor.Lock(ParkourMotionState.Dead);clock.Stop(BeatClock.MusicState.Finished);CursorState();GameOver?.Invoke();}
 public bool Activate(ParkourCheckpoint checkpoint) {
  if(!ControlsAllowed || activated.Contains(checkpoint.index) || checkpoint.index<=Checkpoint.index || checkpoint.routeDistance<Checkpoint.routeDistance || !motor.CanOccupy(checkpoint.safeSpawn.position,settings.standingHeight)) return false;
  if(!Physics.Raycast(checkpoint.safeSpawn.position+Vector3.up*.2f,Vector3.down,out var hit,.7f,settings.environmentMask,QueryTriggerInteraction.Ignore) || hit.normal.y<.7f) return false;
  activated.Add(checkpoint.index);float lead=Mathf.Clamp(progress.Distance-chase.Distance,settings.dangerDistance+1,settings.checkpointLeadDistance);
  Checkpoint=new ParkourCheckpointSnapshot {position=checkpoint.safeSpawn.position,rotation=checkpoint.safeSpawn.rotation,routeDistance=checkpoint.routeDistance,leadDistance=lead,songTime=clock.MusicTime,index=checkpoint.index,label=checkpoint.name};CheckpointActivated?.Invoke(Checkpoint);return true;
 }
 public void Win() {if(!ControlsAllowed || progress.Distance<progress.route.Length-3)return;if(deadline&&deadline.Enabled){deadline.RequestFinish(clock.MusicTime);return;}CommitVictory();}
 internal void CommitVictory(){if(State!=ParkourRunState.Active)return;State=ParkourRunState.Finished;motor.Lock(ParkourMotionState.Grounded);clock.Stop(BeatClock.MusicState.Finished);CursorState();Finished?.Invoke();}
 public void RestartLevel() {graceRetryFloor=0;activated.Clear();Checkpoint=new ParkourCheckpointSnapshot {position=spawn.position,rotation=spawn.rotation,routeDistance=0,leadDistance=settings.initialLeadDistance,index=0,label="Start"};BeginAttempt();}
 public void RetryCheckpoint() {if(State==ParkourRunState.GameOver&&deadline&&deadline.fullRestartOnTimeout)RestartLevel();else if(State==ParkourRunState.Dying) BeginAttempt();}
}
}
