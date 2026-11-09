using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint {
[DefaultExecutionOrder(-100)]
public sealed class PrototypeRun : MonoBehaviour {
 public enum RunState { Countdown, Running, Dying, Won }
 [SerializeField] RunnerMotor player;
 [SerializeField] BeatClock beat;
 [SerializeField] FollowCamera follow;
 [SerializeField] NovaPickup[] pickups;
 [SerializeField] float finishZ = 360;
 [SerializeField,Min(.25f)] float countdownSeconds = 3;
 public float CountdownDuration => countdownSeconds;
 public RunState State { get; private set; }
 public bool Paused { get; private set; }
 public BeatClock MusicClock => beat;
 public bool IsRunning => State == RunState.Running && !Paused && beat && beat.IsPlaying;
 public int Attempt { get; private set; }
 public int Deaths { get; private set; }
 public int Novas { get; private set; }
 public int TotalNovas => pickups == null ? 0 : pickups.Length;
 public float Timer { get; private set; }
 public float Progress => player ? Mathf.Clamp01((float)player.RouteDistance / (player.HasRoute?player.RouteLength:Mathf.Max(.01f,finishZ))) : 0;
 public float DeathFade => State == RunState.Dying ? Mathf.Clamp01(1 - Timer / .65f) : 0;
 public void Configure(RunnerMotor p, BeatClock b, FollowCamera c, NovaPickup[] n, float end) { player=p; beat=b; follow=c; pickups=n; finishZ=end; }
 void Start() {
  if (!player || !beat || !follow || pickups == null) { Debug.LogError("BEATSPRINT: incomplete run references.", this); enabled=false; return; }
  if(!player.ValidateTrack()) { enabled=false; return; }
  Application.targetFrameRate=60;
  if (!Application.isEditor) Screen.SetResolution(1920,1080,FullScreenMode.FullScreenWindow);
  FreshAttempt();
 }
 void Update() {
  var k=Keyboard.current;
  if(k != null && k.escapeKey.wasPressedThisFrame) SetPaused(!Paused);
  if(k != null && k.rKey.wasPressedThisFrame && State==RunState.Won) Restart();
  if(Paused) return;
  if(IsRunning && player.ReachedRouteEnd) Win();
  if(State==RunState.Countdown) { Timer=(float)beat.CountdownRemaining; if(beat.IsPlaying) State=RunState.Running; }
  else if(State==RunState.Dying) { Timer-=Time.deltaTime; if(Timer<=0) FreshAttempt(); }
 }
 void FreshAttempt() {
  Attempt++; Novas=0; Paused=false; Timer=countdownSeconds; State=RunState.Countdown;
  beat.RestartFrom(0,countdownSeconds); player.ResetRunner(); follow.Snap();
  foreach(var n in pickups) if(n) n.gameObject.SetActive(true);
 }
 public void Restart() { if(State==RunState.Won) FreshAttempt(); }
 public void Die() { if(!IsRunning) return; Deaths++; beat.Stop(BeatClock.MusicState.Restarting); State=RunState.Dying; Timer=.65f; player.ShowDeath(); }
 public void Collect() { if(IsRunning) Novas++; }
 public void Win() { if(IsRunning && (!player.HasRoute || player.ReachedRouteEnd)) { State=RunState.Won; if(player) player.CancelJumpRequests(); beat.Stop(BeatClock.MusicState.Finished); } }
 public void SetPaused(bool value) { if(Paused==value) return; Paused=value; if(!beat) return; if(value) { if(player) player.CancelJumpRequests(); beat.Pause(); } else beat.Resume(); }
}}
