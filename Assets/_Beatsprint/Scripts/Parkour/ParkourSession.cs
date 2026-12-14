using System;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourRunState { Countdown,Active,Dying,Finished,GameOver,Leaving }
public enum ParkourRetryMusic { RestartSong,ResumeCheckpointTime }
[Serializable] public struct ParkourCheckpointSnapshot {
 public Vector3 position;public Quaternion rotation;public float routeDistance,leadDistance;public double songTime;public int index;public string label;
 public int routeSegment,clipSamples,clipFrequency;public bool hasRouteSegment;public double bpm,beatOffset;
 public double tutorialTimeCredit;
}
[DefaultExecutionOrder(-150)]
public sealed class ParkourSession : MonoBehaviour {
 public ParkourSettings settings;public ParkourMotor motor;public ParkourInput input;public BeatClock clock;public MusicTrackData song;
 public ParkourProgress progress;public ChaseZoneController chase;public ParkourOrbitCamera view;public Transform spawn;
 public ParkourRetryMusic retryMusic=ParkourRetryMusic.ResumeCheckpointTime;
 public bool KeepVictoryTransport {get;set;}
 public bool captureMouse=true;public bool InstructionOpen {get;set;}public Func<bool> CompletionGuard {get;set;}
 public MusicDeadlineController deadline;
 public ParkourRunState State {get;private set;}
 public bool Paused {get;private set;}
 // Tutorial reading keeps the sole DSP transport playing; only the run budget is held.
 public bool TutorialReading {get;private set;}
 double tutorialCredit,readingStarted,repeatBase;
 public double TutorialTimeCredit=>tutorialCredit+(TutorialReading&&clock?Math.Max(0,clock.MusicTime-readingStarted):0);
 public bool BeginTutorialReading(){if(TutorialReading||State!=ParkourRunState.Active||CompletionGuard==null||!clock)return false;readingStarted=clock.MusicTime;repeatBase=clock.RepeatPlaybackUntil-tutorialCredit;TutorialReading=true;Paused=true;motor.ClearRequests();if(motor.advanced)motor.advanced.ClearInputRequests();if(clock.State==BeatClock.MusicState.Paused)clock.Resume();CursorState();return true;}
 public void EndTutorialReading(bool resume){if(!TutorialReading)return;tutorialCredit=TutorialTimeCredit;TutorialReading=false;Paused=!resume;motor.ClearRequests();if(!resume)clock.Pause();CursorState();}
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
 public Func<System.Collections.IEnumerator> InitialPresentation;public bool InIntro {get;private set;}
 System.Collections.IEnumerator Start() {
  if(!settings||!motor||!input||!clock||!progress||!chase||!view||!spawn) {Debug.LogError("BEATSPRINT parkour session has missing bindings.",this);enabled=false;yield break;}
  ParkourFinishDetector.EnsureBound(this);Application.targetFrameRate=60;Checkpoint=new ParkourCheckpointSnapshot {position=spawn.position,rotation=spawn.rotation,routeDistance=0,leadDistance=settings.initialLeadDistance,index=0,label="Start"};if(InitialPresentation!=null){InIntro=true;InstructionOpen=true;motor.ResetTo(spawn.position,spawn.rotation);try{yield return InitialPresentation();}finally{InIntro=false;InstructionOpen=false;}}if(State!=ParkourRunState.Leaving)BeginAttempt();
 }
 void Update() {if(InIntro)return;
  if(TutorialReading&&repeatBase>0)clock.RepeatPlaybackUntil=repeatBase+TutorialTimeCredit;
  if(input.PausePressed && !InstructionOpen && State!=ParkourRunState.Finished&&State!=ParkourRunState.GameOver) SetPaused(!Paused);
  if(input.RestartPressed && !(KeepVictoryTransport&&State==ParkourRunState.Finished&&clock.IsPlaying) && (State==ParkourRunState.Finished||State==ParkourRunState.GameOver)) RestartLevel();
  if(Paused) return;
  if(State==ParkourRunState.Countdown && clock.IsPlaying) State=ParkourRunState.Active;
  if(State==ParkourRunState.Dying) {deathTimer-=Time.deltaTime;if(deathTimer<=0) BeginAttempt();}
  if(ControlsAllowed && motor.transform.position.y<settings.fallDeathY) Die("Void");
 }
 void CursorState() {Cursor.lockState=captureMouse && !Paused && State!=ParkourRunState.Finished&&State!=ParkourRunState.GameOver?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=Cursor.lockState!=CursorLockMode.Locked;}
 void OnDisable() {Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 public void SetPaused(bool paused) {
  if(TutorialReading)return; // The lesson owns pause until its closing animation completes.
  if(Paused==paused || State==ParkourRunState.Finished||State==ParkourRunState.GameOver) return;Paused=paused;motor.ClearRequests();if(motor.advanced)motor.advanced.ClearInputRequests();if(paused) clock.Pause();else clock.Resume();CursorState();
 }
 void BeginAttempt() {
  TutorialReading=false;tutorialCredit=Checkpoint.tutorialTimeCredit;if(repeatBase>0)clock.RepeatPlaybackUntil=repeatBase+tutorialCredit;
  Paused=false;Attempts++;State=ParkourRunState.Countdown;motor.ResetTo(Checkpoint.position,Checkpoint.rotation);progress.ResetAt(Checkpoint.routeDistance,Checkpoint.position,Checkpoint.hasRouteSegment?Checkpoint.routeSegment:-1);
  chase.ResetTo(Checkpoint.routeDistance-Checkpoint.leadDistance);view.Snap(Checkpoint.rotation.eulerAngles.y);
  double time=Checkpoint.songTime;
  clock.SetTrack(song);if(song) clock.Configure(null,(float)song.Bpm,(float)song.BeatOffsetSeconds);
  SilentTimelineFallback=song && song.Clip && time>=song.Clip.length-.001&&clock.RepeatPlaybackUntil<=time;
  if(SilentTimelineFallback) clock.SetTrack(null); // Preserve BPM/offset, continue logical time silently.
  clock.RestartFrom(Math.Max(0,time),settings.countdownSeconds);Respawned?.Invoke();CursorState();
 }
 public void DieAt(string reason,double songTime){if(State!=ParkourRunState.Active||Paused)return;if(deadline&&deadline.Enabled){deadline.RequestDeath(reason,songTime);return;}CommitDeath(reason);}
 public void Die(string reason) {
  if(!ControlsAllowed)return;if(deadline&&deadline.Enabled){deadline.RequestDeath(reason,clock.MusicTime);return;}CommitDeath(reason);
 }
 internal void CommitDeath(string reason){if(State!=ParkourRunState.Active)return;Deaths++;DeathReason=reason;State=ParkourRunState.Dying;deathTimer=.65f;motor.Lock(ParkourMotionState.Dead);clock.HoldAt(Checkpoint.songTime);Died?.Invoke();}
 internal void CommitGameOver(string reason){if(State!=ParkourRunState.Active&&State!=ParkourRunState.Countdown)return;DeathReason=reason;State=ParkourRunState.GameOver;Paused=false;motor.Lock(ParkourMotionState.Dead);clock.Stop(BeatClock.MusicState.Finished);CursorState();GameOver?.Invoke();}
 public bool Activate(ParkourCheckpoint checkpoint) {
  if(!ControlsAllowed || activated.Contains(checkpoint.index) || checkpoint.index<=Checkpoint.index || checkpoint.routeDistance<Checkpoint.routeDistance || !motor.CanOccupy(checkpoint.safeSpawn.position,settings.standingHeight)) return false;
  if(!Physics.Raycast(checkpoint.safeSpawn.position+Vector3.up*.2f,Vector3.down,out var hit,.7f,settings.environmentMask,QueryTriggerInteraction.Ignore) || hit.normal.y<.7f) return false;
  activated.Add(checkpoint.index);float lead=Mathf.Clamp(progress.Distance-chase.Distance,settings.dangerDistance+1,settings.checkpointLeadDistance);
  var graph=progress.route.graph;var authored=graph&&graph.Ready?graph.Data.checkpoints.Find(c=>c.index==checkpoint.index):null;int segment=authored!=null?authored.edge:progress.route.Evaluate(checkpoint.routeDistance).segment;
  Checkpoint=new ParkourCheckpointSnapshot {position=checkpoint.safeSpawn.position,rotation=checkpoint.safeSpawn.rotation,routeDistance=checkpoint.routeDistance,leadDistance=lead,songTime=clock.MusicTime,index=checkpoint.index,label=checkpoint.name,routeSegment=segment,hasRouteSegment=graph&&graph.Ready,bpm=clock.Bpm,beatOffset=clock.Offset,clipSamples=song&&song.Clip?song.Clip.samples:0,clipFrequency=song&&song.Clip?song.Clip.frequency:0,tutorialTimeCredit=TutorialTimeCredit};CheckpointActivated?.Invoke(Checkpoint);return true;
 }
 public ParkourFinishDetector finishDetector {get;internal set;}
 public void Win(){if(finishDetector){finishDetector.CheckCurrent();return;}if(!ControlsAllowed||progress.Distance<progress.route.Length-3)return;RegisterArrival(clock.MusicTime);}
 public bool RegisterArrival(double songTime){if(State!=ParkourRunState.Active||Paused||!clock||!clock.IsPlaying)return false;if(CompletionGuard!=null&&!CompletionGuard())return false;if(deadline&&deadline.Enabled){if(!MusicDeadlineController.ArrivalIsValid(songTime-TutorialTimeCredit,deadline.Limit)||deadline.State==MusicDeadlineState.GameOver||deadline.State==MusicDeadlineState.Victory)return false;deadline.RequestFinish(songTime);}else CommitVictory();return true;}
 internal void CommitVictory(){if(State!=ParkourRunState.Active)return;State=ParkourRunState.Finished;motor.Lock(ParkourMotionState.Grounded);if(!KeepVictoryTransport)clock.Stop(BeatClock.MusicState.Finished);CursorState();Finished?.Invoke();}
 public bool ResumeTutorial(ParkourCheckpointSnapshot snapshot,bool rehearsal=false){if((rehearsal?CompletionGuard==null||State!=ParkourRunState.Active:State!=ParkourRunState.Countdown||Attempts!=1)||snapshot.routeDistance<0||snapshot.routeDistance>=progress.route.Length||!motor.CanOccupy(snapshot.position,settings.standingHeight))return false;if(!Physics.Raycast(snapshot.position+Vector3.up*.2f,Vector3.down,out var hit,.7f,settings.environmentMask,QueryTriggerInteraction.Ignore)||hit.normal.y<.7f)return false;Checkpoint=snapshot;activated.Clear();activated.Add(snapshot.index);if(!rehearsal)Attempts--;BeginAttempt();return true;}
 public void RestartLevel() {activated.Clear();Checkpoint=new ParkourCheckpointSnapshot {position=spawn.position,rotation=spawn.rotation,routeDistance=0,leadDistance=settings.initialLeadDistance,index=0,label="Start"};BeginAttempt();}
 public void RetryCheckpoint() {if(State==ParkourRunState.GameOver&&deadline&&deadline.fullRestartOnTimeout)RestartLevel();else if(State==ParkourRunState.Dying) BeginAttempt();}
 // Quiesce producers before the clock/context are released. Scene unload is deferred in players.
 public void LeaveForNavigation(){if(State==ParkourRunState.Leaving)return;State=ParkourRunState.Leaving;Paused=false;if(deadline)deadline.enabled=false;enabled=false;motor.ClearRequests();motor.Lock(ParkourMotionState.Dead);motor.enabled=false;chase.enabled=false;view.enabled=false;clock.Stop(BeatClock.MusicState.Waiting);var audio=motor.GetComponent<ParkourActionAudio>();if(audio)audio.ResetVoices();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
}
}
