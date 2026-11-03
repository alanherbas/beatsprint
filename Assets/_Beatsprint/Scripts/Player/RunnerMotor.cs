using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint {
[RequireComponent(typeof(CharacterController))]
public sealed class RunnerMotor : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 [SerializeField] Transform visual;
 [SerializeField] GameObject feedback;
 [SerializeField, Min(.1f)] float trotSpeed=6, sprintSpeed=10;
 [SerializeField, Min(1)] float laneWidth=3;
 [SerializeField, Range(.12f,.2f)] float laneChangeSeconds=.16f;
 [SerializeField, Min(.1f)] float jumpHeight=1.8f;
 [SerializeField] float gravity=-25;
 CharacterController controller;
 int lane;
 float laneTime=1, laneStart, verticalSpeed, feedbackTime;
 public void Configure(PrototypeRun owner,Transform model,GameObject flash) { run=owner; visual=model; feedback=flash; }
 void Awake() { controller=GetComponent<CharacterController>(); }
 void OnValidate() { gravity=-Mathf.Max(1,Mathf.Abs(gravity)); sprintSpeed=Mathf.Max(trotSpeed,sprintSpeed); }
 public void ResetRunner() {
  if(!controller) controller=GetComponent<CharacterController>();
  controller.enabled=false; transform.position=new Vector3(0,.05f,0); controller.enabled=true;
  lane=0; laneTime=1; laneStart=0; verticalSpeed=0; feedbackTime=0;
  if(visual) { visual.gameObject.SetActive(true); visual.localRotation=Quaternion.identity; }
  if(feedback) feedback.SetActive(false);
 }
 public void ShowDeath() {
  if(visual) visual.gameObject.SetActive(false);
  feedbackTime=.65f;
  if(feedback) { feedback.SetActive(true); feedback.transform.localScale=Vector3.one*1.8f; }
 }
 void Update() {
  if(!run || run.Paused) return;
  if(feedbackTime>0) { feedbackTime-=Time.deltaTime; if(feedback) { feedback.transform.localScale+=Vector3.one*(Time.deltaTime*4); if(feedbackTime<=0) feedback.SetActive(false); } }
  if(!run.IsRunning) return;
  var k=Keyboard.current; float dt=Time.deltaTime;
  if(k!=null && laneTime>=1) {
   int direction=(k.dKey.wasPressedThisFrame?1:0)-(k.aKey.wasPressedThisFrame?1:0);
   int next=Mathf.Clamp(lane+direction,-1,1);
   if(next!=lane) { laneStart=transform.position.x; lane=next; laneTime=0; }
  }
  laneTime=Mathf.Min(1,laneTime+dt/laneChangeSeconds);
  float x=Mathf.Lerp(laneStart,lane*laneWidth,Mathf.SmoothStep(0,1,laneTime));
  if(controller.isGrounded) { verticalSpeed=-2; if(k!=null && k.spaceKey.wasPressedThisFrame) verticalSpeed=Mathf.Sqrt(-2*gravity*jumpHeight); }
  verticalSpeed+=gravity*dt;
  float speed=k!=null && k.wKey.isPressed?sprintSpeed:trotSpeed;
  controller.Move(new Vector3(x-transform.position.x,verticalSpeed*dt,speed*dt));
  if(k!=null && k.sKey.wasPressedThisFrame && run.IsRunning) { feedbackTime=.12f; if(feedback) { feedback.SetActive(true); feedback.transform.localScale=Vector3.one*.8f; } }
  if(visual) visual.localRotation=Quaternion.Euler(Mathf.Sin(Time.time*speed*2)*3,0,0);
  if(transform.position.y<-4) run.Die();
 }
 void OnControllerColliderHit(ControllerColliderHit hit) { if(run && hit.collider.GetComponent<Hazard>()) run.Die(); }
}}
