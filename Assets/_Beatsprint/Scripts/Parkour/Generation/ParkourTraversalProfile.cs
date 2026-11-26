using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
[Serializable]public sealed class ParkourTraversalProfile {
 public float runSpeed,sprintSpeed,acceleration,airControl,shortGravity,shortFlight,heldGravity,heldHeight,crouchSpeed,crouchHeight,standingHeight,radius,stepHeight,slopeLimit,ledgeReach,maximumLedgeHeight,handHeight,climbSeconds,slideSeconds,slideSpeed,landingMargin=.5f;
 public float HeldVelocity=>Mathf.Sqrt(2*heldGravity*heldHeight);
 public float ShortVelocity=>shortGravity*shortFlight*.5f;
 public float ShortHeight=>ShortVelocity*ShortVelocity/(2*shortGravity);
 public float HeldFlight=>2*HeldVelocity/heldGravity;
 public float ShortRange=>runSpeed*shortFlight;
 public float HeldRange=>runSpeed*HeldFlight;
 public static ParkourTraversalProfile From(ParkourSettings s)=>new ParkourTraversalProfile{runSpeed=s.runSpeed,sprintSpeed=s.sprintSpeed,acceleration=s.acceleration,airControl=s.airControl,shortGravity=s.shortJumpGravity,shortFlight=s.shortJumpFlightSeconds,heldGravity=s.gravity,heldHeight=s.jumpHeight,crouchSpeed=s.crouchSpeed,crouchHeight=s.crouchingHeight,standingHeight=s.standingHeight,radius=s.radius,stepHeight=s.stepOffset,slopeLimit=s.slopeLimit,ledgeReach=s.ledgeReach,maximumLedgeHeight=s.maximumLedgeHeight,handHeight=s.hangHandHeight,climbSeconds=s.climbDuration,slideSeconds=s.slideDuration,slideSpeed=s.slideSpeed};
 public float Flight(float rise,bool shortJump){float g=shortJump?shortGravity:heldGravity,v=shortJump?ShortVelocity:HeldVelocity;float discriminant=v*v-2*g*rise;return discriminant<=0?-1:(v+Mathf.Sqrt(discriminant))/g;}
 public void Validate(){if(runSpeed<=0||acceleration<=0||heldGravity<=0||shortGravity<=0||standingHeight<=2*radius||crouchHeight<=2*radius||heldHeight<=0||shortFlight<=0)throw new ArgumentException("Invalid real parkour traversal profile.");}
}
}
