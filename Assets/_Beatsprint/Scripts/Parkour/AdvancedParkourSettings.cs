using UnityEngine;
namespace Beatsprint.Parkour {
[CreateAssetMenu(menuName="Beatsprint/Parkour/Advanced Settings")]
public sealed class AdvancedParkourSettings : ScriptableObject {
 [Header("Phase 07.1 — contact-based chains")]
 public bool enableAlternatingWallChains=true;
 [Range(0,.25f)]public float wallContactGrace=.12f;
 [Range(0,.25f)]public float wallJumpBuffer=.12f;
 [Range(0,.4f)]public float wallDetectionAssistance=.12f;
 [Header("Explicit walls only")]
 [Range(3,10)]public float minimumWallSpeed=4,wallRunSpeed=7;
 [Range(.3f,2)]public float wallRunDuration=1.2f;
 [Range(0,.4f)]public float wallGravityInfluence=.08f;
 [Range(.3f,1.2f)]public float wallReach=.85f;
 [Range(.15f,.8f)]public float wallReattachCooldown=.28f;
 [Range(1,3)]public int maximumWallsPerFlight=2;
 [Range(3,8)]public float wallJumpAwayImpulse=5;
 [Range(5,12)]public float wallJumpVerticalImpulse=8;
 [Range(3,9)]public float wallJumpForwardSpeed=6;
 [Header("Pads")]
 [Range(5,15)]public float padVerticalImpulse=12;
 [Range(4,12)]public float padHorizontalImpulse=8;
 [Range(.2f,2)]public float padCooldown=.6f;
 [Header("Zipline")]
 [Range(4,14)]public float ziplineSpeed=10;
 [Range(5,40)]public float ziplineAcceleration=24;
 [Range(.5f,2)]public float ziplineAttachReach=1.5f;
 [Range(.3f,2)]public float ziplineCooldown=.7f;
}
}
