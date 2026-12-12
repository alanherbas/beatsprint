using Beatsprint.Parkour;
using UnityEngine;
namespace Beatsprint.Game {
// Presentation only: the CharacterController, PhysicsRoot and route are untouched.
public sealed class BunnybotPresentation : MonoBehaviour {
 public Animator animator;public ParkourMotor motor;
 [Range(.04f,.4f)]public float blendSeconds=.14f;
 [Range(0,8)]public float earElasticity=3;
 public string portraitPose="Idle";
 string playing;float landedUntil,wallJumpUntil;Transform[] ears;SkinnedMeshRenderer face;int blink=-1;ParkourMotionState previousState;
 public static BunnybotPresentation Install(ParkourSession session){
  var asset=Resources.Load<GameObject>("Characters/BunnybotOriginal");var bounce=session.motor.GetComponent<ParkourBouncyVisual>();
  if(!asset||!bounce||!bounce.visualRoot){Debug.LogError("Bunnybot original prefab or VisualRoot is missing; retaining the existing character.",session);return null;}
  bounce.articulatedCrouch=true;bounce.landingSquash=.12f;var root=bounce.visualRoot;var old=root.Find("BunnybotPlaceholder");if(old)old.gameObject.SetActive(false);
  var model=Instantiate(asset,root,false);model.name="BunnybotOriginal";BunnybotAppearance.Apply(model,GameFlowController.Instance.Saves.Data.equipped);var driver=model.GetComponent<BunnybotPresentation>();driver.motor=session.motor;model.AddComponent<BunnybotSprintTrails>().motor=session.motor;
  // The existing musical surface component must not animate the hidden placeholder.
  var feedback=session.motor.GetComponent<ParkourMusicFeedback>();if(!feedback)feedback=Object.FindAnyObjectByType<ParkourMusicFeedback>();
  if(feedback)feedback.RebindCharacter(model.transform,System.Array.Empty<Transform>());
  return driver;
 }
 void Awake(){if(!animator)animator=GetComponentInChildren<Animator>();if(animator){animator.applyRootMotion=false;var bones=GetComponentsInChildren<Transform>();ears=System.Array.FindAll(bones,t=>t.name=="Ear_L"||t.name=="Ear_R");}}
 void Start(){if(motor)motor.Landed+=Landed;face=GetComponentInChildren<SkinnedMeshRenderer>();if(face)blink=face.sharedMesh.GetBlendShapeIndex("Blink");Play(portraitPose);}
 void OnDestroy(){if(motor)motor.Landed-=Landed;}
 void Landed(float speed){landedUntil=Time.time+.16f;}
 public void Play(string state){if(!animator||playing==state)return;int hash=Animator.StringToHash(state);if(!animator.HasState(0,hash)){Debug.LogWarning("Missing Bunnybot pose: "+state,this);return;}animator.CrossFadeInFixedTime(hash,blendSeconds,0);playing=state;}
 void Update(){if(!animator||!motor)return;animator.speed=motor.session&&motor.session.Paused?0:1;if(animator.speed==0)return;
  if(previousState==ParkourMotionState.WallRunning&&motor.State==ParkourMotionState.Jumping)wallJumpUntil=Time.time+.25f;previousState=motor.State;
  if(motor.session.State==ParkourRunState.Finished){Play("Victory");return;}if(motor.session.State==ParkourRunState.GameOver||motor.State==ParkourMotionState.Dead){Play("Defeat");return;}
  switch(motor.State){
   case ParkourMotionState.Sliding:Play("Slide");break;case ParkourMotionState.Crouching:Play("Crouch");break;
   case ParkourMotionState.WallRunning:Play(motor.advanced&&motor.advanced.CameraRoll<0?"WallRunLeft":"WallRunRight");break;
   case ParkourMotionState.Ziplining:Play("Zipline");break;
   case ParkourMotionState.Climbing:case ParkourMotionState.LedgeHanging:Play("Climb");break;
   case ParkourMotionState.Jumping:Play(Time.time<wallJumpUntil?"WallJump":"Jump");break;
   case ParkourMotionState.Falling:Play("Air");break;
   default:Play(Time.time<landedUntil?"Land":motor.Speed>motor.settings.runSpeed+.6f?"Sprint":motor.Speed>.2f?"Walk":"Idle");break;
  }
 }
 void LateUpdate(){if(!animator||!animator.enabled||motor&&motor.session.Paused)return;if(ears==null)return;float t=Time.time;for(int i=0;i<ears.Length;i++)ears[i].localRotation*=Quaternion.Euler(Mathf.Sin(t*3.1f+i*.8f)*earElasticity,0,0);if(face&&blink>=0){float age=t%3.8f;face.SetBlendShapeWeight(blink,age<.16f?Mathf.Sin(age/.16f*Mathf.PI)*100:0);}}
}
}
