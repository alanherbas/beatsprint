using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourRhythmAction { Jump,Landing,Slide,LedgeGrab,ClimbComplete,Bounce,WallRunStart }
public enum ParkourRhythmGrade { Free,Good,Perfect }
public struct ParkourRhythmResult {
 public ParkourRhythmAction action;public ParkourRhythmGrade grade;
 public double songTime,error;public long nearestBeat;public float magnitude;
}
public sealed class RhythmActionEvaluator : MonoBehaviour {
 public ParkourMotor motor;public BeatClock clock;
 public ParkourRhythmFeelSettings settings;
 [SerializeField] ParkourRhythmAction lastAction;
 [SerializeField] double songSeconds,errorToBeat;
 [SerializeField,Range(0,1)] float precision;
 public int Samples {get;private set;}public double LastError=>errorToBeat;
 public ParkourRhythmResult Last {get;private set;}public int StyleScore {get;private set;}
 public event Action<ParkourRhythmResult> Evaluated;
 ParkourMotionState previous;
 void OnEnable() {if(motor){previous=motor.State;motor.Jumped+=OnJump;motor.Landed+=OnLand;motor.SlideStarted+=OnSlide;motor.StateChanged+=OnState;if(motor.session){motor.session.Respawned+=ResetEvaluation;motor.session.Died+=ResetEvaluation;}}}
 void OnDisable() {if(motor){motor.Jumped-=OnJump;motor.Landed-=OnLand;motor.SlideStarted-=OnSlide;motor.StateChanged-=OnState;if(motor.session){motor.session.Respawned-=ResetEvaluation;motor.session.Died-=ResetEvaluation;}}}
 void OnState(ParkourMotionState state){if(state==ParkourMotionState.LedgeHanging)Record(ParkourRhythmAction.LedgeGrab);else if(previous==ParkourMotionState.Climbing && state==ParkourMotionState.Grounded)Record(ParkourRhythmAction.ClimbComplete);previous=state;}
 void OnJump()=>Record(ParkourRhythmAction.Jump);void OnLand(float speed)=>Record(ParkourRhythmAction.Landing,Mathf.Clamp(speed/9,.3f,1.3f));void OnSlide()=>Record(ParkourRhythmAction.Slide);
 public static ParkourRhythmResult EvaluateAt(ParkourRhythmAction action,double time,double bpm,double offset,double perfect=.05,double good=.12,float magnitude=1){
  if(bpm<=0 || double.IsNaN(bpm) || double.IsInfinity(bpm) || double.IsNaN(time) || double.IsInfinity(time) || double.IsNaN(offset) || double.IsInfinity(offset))throw new ArgumentOutOfRangeException(nameof(bpm));
  double duration=60/bpm;long beat=(long)Math.Round((time-offset)/duration,MidpointRounding.AwayFromZero);
  double error=time-(offset+beat*duration);double distance=Math.Abs(error);
  return new ParkourRhythmResult{action=action,songTime=time,nearestBeat=beat,error=error,magnitude=magnitude,grade=distance<=Math.Max(0,perfect)+1e-9?ParkourRhythmGrade.Perfect:distance<=Math.Max(perfect,good)+1e-9?ParkourRhythmGrade.Good:ParkourRhythmGrade.Free};
 }
 public void ResetEvaluation(){Last=default;Samples=StyleScore=0;songSeconds=errorToBeat=0;precision=0;previous=motor?motor.State:ParkourMotionState.Respawning;}
 // Bounce/WallRun are integration seams only: no new movement ability is introduced.
 public void Record(ParkourRhythmAction action,float magnitude=1) {
  if(!clock||!clock.IsPlaying || (motor && motor.session && !motor.session.ControlsAllowed)) return;lastAction=action;songSeconds=clock.MusicTime;
  Last=EvaluateAt(action,songSeconds,clock.Bpm,clock.Offset,settings?settings.EffectivePerfectWindow:.05,settings?settings.goodWindow:.12,magnitude);errorToBeat=Last.error;
  precision=Mathf.Clamp01(1-(float)(System.Math.Abs(errorToBeat)/(clock.BeatDuration*.5)));Samples++;
  if(settings && settings.enableStyleScore)StyleScore+=PointsFor(Last.grade);
  Evaluated?.Invoke(Last);
 }
 public static int PointsFor(ParkourRhythmGrade grade)=>grade==ParkourRhythmGrade.Perfect?100:grade==ParkourRhythmGrade.Good?50:0;
}
}
