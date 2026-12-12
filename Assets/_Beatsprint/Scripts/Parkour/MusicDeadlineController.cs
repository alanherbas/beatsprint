using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum MusicDeadlineState { Waiting,MusicPlaying,GracePeriod,Victory,GameOver }
// One arbiter, no independent timer. Song-relative DSP time is supplied by BeatClock.
[DefaultExecutionOrder(500)]
public sealed class MusicDeadlineController : MonoBehaviour {
 public ParkourSession session;
 public bool enableMusicDeadline=true,showMusicTimeRemaining=true,allowFinishDuringGracePeriod=true,fullRestartOnTimeout=true;
 [Range(0,30)]public float gracePeriodSeconds=5;
 public MusicDeadlineState State {get;private set;}
 public double musicDurationOverride;
 public double MusicDuration=>musicDurationOverride>0?musicDurationOverride:session&&session.song&&session.song.Clip?session.song.Clip.length:0;
 public double Limit=>MusicDuration+(allowFinishDuringGracePeriod?gracePeriodSeconds:0);
 public double RunTime=>session&&session.clock?session.clock.MusicTime-session.TutorialTimeCredit:0;
 public double Remaining=>State==MusicDeadlineState.GameOver?0:Math.Max(0,Limit-RunTime);
 public bool Enabled=>enabled&&enableMusicDeadline;
 public bool AllowsGameplay=>session&&session.clock&&MusicDuration>0&&State!=MusicDeadlineState.GameOver&&State!=MusicDeadlineState.Victory&&ArrivalIsValid(RunTime,Limit);
 double finish=double.PositiveInfinity,death=double.PositiveInfinity;string deathReason;bool started;
 public event Action<MusicDeadlineState> Changed;
 public static bool ArrivalIsValid(double songTime,double limit)=>!double.IsNaN(songTime)&&songTime<=limit+1e-7;
 void OnEnable(){if(session)session.Respawned+=ResetDeadline;}
 void OnDisable(){if(session)session.Respawned-=ResetDeadline;ClearRequests();}
 void Set(MusicDeadlineState value){if(State==value)return;State=value;Changed?.Invoke(value);}
 public void ResetDeadline(){started=false;ClearRequests();Set(MusicDeadlineState.Waiting);}
 void ClearRequests(){finish=death=double.PositiveInfinity;deathReason=null;}
 public void RequestFinish(double time){if(Enabled&&State!=MusicDeadlineState.GameOver&&State!=MusicDeadlineState.Victory)finish=Math.Min(finish,time-session.TutorialTimeCredit);}
 public void RequestDeath(string reason,double time){time-=session.TutorialTimeCredit;if(time<death){death=time;deathReason=reason;}}
 void LateUpdate(){
  if(!Enabled||!session||!session.isActiveAndEnabled||session.Attempts==0||!session.clock||session.Paused||State==MusicDeadlineState.GameOver||State==MusicDeadlineState.Victory)return;
  if(session.State==ParkourRunState.Countdown){ClearRequests();if(session.clock.State!=BeatClock.MusicState.Countdown&&!session.clock.IsPlaying)Lose("MUSIC PLAYBACK STOPPED");return;}
  if(session.State==ParkourRunState.Dying){ClearRequests();return;}
  if(session.State!=ParkourRunState.Active)return;
  if(MusicDuration<=0||double.IsInfinity(MusicDuration)){Lose("MUSIC SOURCE INVALID");return;}
  double now=RunTime;
  // Inclusive numerical boundary. Earlier registered arrival wins a same-frame timeout.
  if(!double.IsPositiveInfinity(finish)&&ArrivalIsValid(finish,Limit)&&finish<=death+1e-7){ClearRequests();Set(MusicDeadlineState.Victory);session.CommitVictory();return;}
  if(session.clock.State==BeatClock.MusicState.Countdown)return; // Resume preparation is not a manual Stop.
  if(!session.clock.IsPlaying){if(started)Lose("MUSIC PLAYBACK STOPPED");return;}started=true;
  if(!double.IsPositiveInfinity(death)&&ArrivalIsValid(death,Limit)){string reason=deathReason;ClearRequests();session.CommitDeath(reason);return;}
  ClearRequests();if(!ArrivalIsValid(now,Limit)){Lose("MUSIC TIME EXPIRED");return;}
  Set(now>=MusicDuration?MusicDeadlineState.GracePeriod:MusicDeadlineState.MusicPlaying);
 }
 void Lose(string reason){ClearRequests();Set(MusicDeadlineState.GameOver);session.CommitGameOver(reason);}
}
}
