using UnityEngine;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Parkour {
// Real walkable OBBs and a conservative recovery envelope, never one global height.
public sealed class FatalFallGuard:MonoBehaviour {
 [Min(.1f)]public float unsupportedSeconds=.65f;
 [Min(1)]public float minimumDownSpeed=5,verticalRecoveryMargin=2;
 ParkourSession session;ParkourGraphRecipe recipe;float unsupported,nextCheck;
 public void Bind(ParkourSession owner,ParkourGraphRecipe data){session=owner;recipe=data;}
 void LateUpdate(){
  if(!session||recipe==null||!session.ControlsAllowed){unsupported=0;return;}
  var motor=session.motor;
  if(motor.Grounded||motor.VerticalSpeed>-minimumDownSpeed||motor.State==ParkourMotionState.Climbing||motor.State==ParkourMotionState.LedgeHanging||motor.advanced&&(motor.advanced.IsZiplining||motor.advanced.IsWallRunning)){unsupported=0;return;}
  unsupported+=Time.deltaTime;if(unsupported<unsupportedSeconds||Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+.1f;
  if(!CanRecover(recipe,motor.transform.position,motor.Velocity,motor.settings.sprintSpeed,motor.settings.gravity,verticalRecoveryMargin,motor.settings.maximumFallSpeed))session.Die("Void");
 }
 public static bool CanRecover(ParkourGraphRecipe data,Vector3 feet,Vector3 velocity,float speed,float gravity,float margin=2,float terminalSpeed=25){
  if(data==null||data.solids==null)return true;gravity=Mathf.Max(.1f,gravity);
  foreach(var solid in data.solids){if(!solid.walkable)continue;var normal=solid.rotation*Vector3.up;if(normal.y<.45f)continue;
   Vector3 local=Quaternion.Inverse(solid.rotation)*(feet-solid.center),half=solid.size*.5f;
   Vector3 top=solid.center+solid.rotation*new Vector3(Mathf.Clamp(local.x,-half.x,half.x),half.y,Mathf.Clamp(local.z,-half.z,half.z));
   float drop=feet.y-top.y;if(drop< -margin)continue;
   float downward=Mathf.Max(0,-velocity.y),cap=Mathf.Max(1,terminalSpeed),ramp=Mathf.Max(0,(cap-downward)/gravity),rampDrop=downward*ramp+.5f*gravity*ramp*ramp;
   float seconds=drop<=0?.35f:drop>rampDrop?ramp+(drop-rampDrop)/cap:(-downward+Mathf.Sqrt(downward*downward+2*gravity*drop))/gravity;
   float reach=Mathf.Max(speed,new Vector2(velocity.x,velocity.z).magnitude)*Mathf.Max(.15f,seconds)+1.2f;
   if(Vector3.ProjectOnPlane(top-feet,Vector3.up).sqrMagnitude<=reach*reach)return true;
  }return false;
 }
}
}
