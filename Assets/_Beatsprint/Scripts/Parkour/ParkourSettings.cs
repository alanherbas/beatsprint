using UnityEngine;
namespace Beatsprint.Parkour {
[CreateAssetMenu(menuName="Beatsprint/Parkour Settings")]
public sealed class ParkourSettings : ScriptableObject {
 [Header("Free movement — metres and seconds, independent of BPM")]
 [Min(.1f)] public float runSpeed=6,sprintSpeed=9,crouchSpeed=2.8f;
 [Min(1)] public float acceleration=42,deceleration=48;
 [Range(0,1)] public float airControl=.45f;
 [Min(1)] public float gravity=28,maximumFallSpeed=25;
 [Min(.1f)] public float jumpHeight=1.7f;
 [Range(0,.3f)] public float coyoteTime=.12f,jumpBuffer=.14f;
 [Range(.1f,1)] public float jumpReleaseMultiplier=.5f;
 [Header("Short tap profile — independent of music; held jump keeps Gravity/Jump Height")]
 [Range(.32f,.44f)] public float shortJumpFlightSeconds=.41f;
 [Range(.06f,.16f)] public float shortTapMaximumHold=.15f;
 [Range(32,55)] public float shortJumpGravity=40;
 [Range(1,20)] public float turnResponsiveness=12;
 [Header("Capsule — feet pivot")]
 [Min(.5f)] public float standingHeight=1.75f,crouchingHeight=.95f;
 [Min(.1f)] public float radius=.32f;
 [Range(0,.5f)] public float stepOffset=.25f;
 [Range(15,60)] public float slopeLimit=48;
 public LayerMask environmentMask=1;
 [Header("Slide")]
 [Min(.1f)] public float slideDuration=.65f,slideSpeed=8.5f,minimumSlideSpeed=4,slideDrag=4;
 [Header("Ledges — explicit ParkourClimbable surfaces only")]
 [Range(.2f,1.5f)] public float ledgeReach=.75f;
 [Min(.2f)] public float maximumLedgeHeight=2.4f,hangHandHeight=1.4f;
 [Min(.1f)] public float climbDuration=.6f;
 [Header("Run and retry")]
 [Min(.2f)] public float countdownSeconds=3;
 public float fallDeathY=-10;
 [Header("Camera")]
 [Range(.01f,1)] public float sensitivityX=.12f,sensitivityY=.1f;
 public bool invertY,enableAutoRecenter;
 [Range(-80,0)] public float minimumPitch=-25;
 [Range(10,85)] public float maximumPitch=70;
 [Range(0,1)] public float cameraFollowSmoothness=.08f,cameraRotationSmoothness=.04f;
 [Range(2,10)] public float cameraDistance=5;
 [Range(45,90)] public float cameraFov=65,sprintFov=71;
 [Range(0,5)] public float cameraTiltIntensity=1.3f;
 [Range(0,.3f)] public float landingCameraImpulse=.08f;
 [Header("Chase — slower than free running")]
 public bool enableChaseZone=true;
 [Min(0)] public float baseChaseSpeed=2.2f,chaseAcceleration=0;
 [Min(.1f)] public float chaseDifficultyMultiplier=1;
 [Min(1)] public float initialLeadDistance=18,checkpointLeadDistance=20;
 [Min(.1f)] public float warningDistance=9,dangerDistance=4;
 [Min(1)] public float chaseCorridorWidth=16,chaseVerticalReach=3;
 [Range(0,.4f)] public float visualOpacity=.14f;
 void OnValidate() {
  radius=Mathf.Clamp(radius,.15f,.6f);standingHeight=Mathf.Max(radius*2+.1f,standingHeight);
  crouchingHeight=Mathf.Clamp(crouchingHeight,radius*2+.05f,standingHeight);
  runSpeed=Mathf.Clamp(runSpeed,1,12);sprintSpeed=Mathf.Clamp(sprintSpeed,runSpeed,16);
  crouchSpeed=Mathf.Clamp(crouchSpeed,.5f,runSpeed);gravity=Mathf.Clamp(gravity,8,60);jumpHeight=Mathf.Clamp(jumpHeight,.4f,3);
  shortJumpFlightSeconds=Mathf.Clamp(shortJumpFlightSeconds,.32f,.44f);shortTapMaximumHold=Mathf.Clamp(shortTapMaximumHold,.06f,.16f);shortJumpGravity=Mathf.Clamp(shortJumpGravity,32,55);
  acceleration=Mathf.Clamp(acceleration,5,100);deceleration=Mathf.Clamp(deceleration,5,120);maximumFallSpeed=Mathf.Clamp(maximumFallSpeed,10,50);
  slideSpeed=Mathf.Clamp(slideSpeed,2,14);slideDuration=Mathf.Clamp(slideDuration,.2f,1.5f);minimumSlideSpeed=Mathf.Clamp(minimumSlideSpeed,1,sprintSpeed);slideDrag=Mathf.Clamp(slideDrag,1,15);climbDuration=Mathf.Clamp(climbDuration,.25f,1.5f);
  countdownSeconds=Mathf.Clamp(countdownSeconds,.2f,10);baseChaseSpeed=Mathf.Clamp(baseChaseSpeed,0,8);
  checkpointLeadDistance=Mathf.Max(dangerDistance+1,checkpointLeadDistance);initialLeadDistance=Mathf.Max(dangerDistance+1,initialLeadDistance);
 }
}
}
