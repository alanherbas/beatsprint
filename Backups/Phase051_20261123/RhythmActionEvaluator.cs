using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourRhythmAction { Jump,Landing,Slide }
public sealed class RhythmActionEvaluator : MonoBehaviour {
 public ParkourMotor motor;public BeatClock clock;
 [SerializeField] ParkourRhythmAction lastAction;
 [SerializeField] double songSeconds,errorToBeat;
 [SerializeField,Range(0,1)] float precision;
 public int Samples {get;private set;}public double LastError=>errorToBeat;
 void OnEnable() {if(motor){motor.Jumped+=OnJump;motor.Landed+=OnLand;motor.SlideStarted+=OnSlide;}}
 void OnDisable() {if(motor){motor.Jumped-=OnJump;motor.Landed-=OnLand;motor.SlideStarted-=OnSlide;}}
 void OnJump()=>Record(ParkourRhythmAction.Jump);void OnLand(float speed)=>Record(ParkourRhythmAction.Landing);void OnSlide()=>Record(ParkourRhythmAction.Slide);
 public void Record(ParkourRhythmAction action) {
  if(!clock||!clock.IsPlaying) return;lastAction=action;songSeconds=clock.MusicTime;
  double relative=(songSeconds-clock.Offset)/clock.BeatDuration;errorToBeat=(relative-System.Math.Round(relative))*clock.BeatDuration;
  precision=Mathf.Clamp01(1-(float)(System.Math.Abs(errorToBeat)/(clock.BeatDuration*.5)));Samples++;
 }
}
}
