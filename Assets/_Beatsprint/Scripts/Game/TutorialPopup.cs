using System;
using System.Linq;
using System.Collections.Generic;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint.Game {
// Existing component and lesson IDs retained; presentation is scoped to Tutorial only.
public sealed class TutorialPopup : MonoBehaviour {
 public TutorialStep[] steps=TutorialStep.FirstFlow();
 [HideInInspector] public bool pauseForExplanations=true;
 [Min(.05f)] public float stableGroundSeconds=.18f;
 [Min(0)] public float safeLeadMargin=3;
 [Min(0)] public float transitionSeconds=.28f;
 [Min(.1f)] public float supportRecoverySeconds=.25f;
 [Range(0,8)] public float pendingChaseGraceSeconds=5;
 [Min(1)] public int novaGoal=5;
 public bool completionSound=true;
 enum Presentation { Closed,Opening,Reading,Closing }
 Presentation phase;ParkourSession session;ParkourMotor motor;RhythmActionEvaluator rhythm;GameFlowController flow;ParkourNovaInventory novas;TutorialLessonView lessonView;TutorialModalAudio listening;
 readonly HashSet<string> learnedRun=new HashSet<string>(),seenRun=new HashSet<string>(),finishNotified=new HashSet<string>();
 readonly HashSet<int> novaBefore=new HashSet<int>(),novaEarned=new HashSet<int>(),novaReserved=new HashSet<int>();
 bool novaStarted;
 readonly HashSet<string> protectedLessons=new HashSet<string>();
 float supportStable,pendingGrace;Vector3 previousFeet;
 public string ExplanationBlock {get;private set;}
 public bool ProtectPendingLesson=>pending!=null&&pendingGrace>0&&!seenRun.Contains(pending.id);
 bool RequiredPending=>pending!=null&&!seenRun.Contains(pending.id);
 TutorialStep active,pending;Vector3 origin;Quaternion cameraOrigin;ParkourMotionState previous;
 bool ownsPause,pendingManual,pendingPractice,leaving,didMove,didLook,jumpArmed,rehearsing,practiceAfterClose,cuePending;
 int lastDeaths,lastProgress=-1;string lastGoal;float animation,stable,confirmationUntil,closingAlpha=1;
 public bool IsOpen=>phase!=Presentation.Closed;
 public bool CanRepeat=>active!=null||pending!=null;
 public string ActiveStep=>active?.id;
 public string PendingStep=>pending?.id;
 public string Context=>active?.controls??"";
 public int LearnedCount=>learnedRun.Count; public bool ChaseWasIntroduced=>seenRun.Contains("chase");
 public TutorialLessonView View=>lessonView;
 public TutorialModalAudio Listening=>listening;
 public int GoalTarget=>active==null?0:active.action==TutorialAction.Novas?Mathf.Min(novaGoal,Mathf.Max(1,novas.RequiredTotal+novas.BonusTotal)):active.action==TutorialAction.MoveCamera?2:1;
 public int GoalProgress=>active==null?0:Learned(active)?GoalTarget:active.action==TutorialAction.Novas?Mathf.Min(GoalTarget,novaEarned.Count):active.action==TutorialAction.MoveCamera?(didMove?1:0)+(didLook?1:0):0;
 void ReserveNovas(){novaReserved.Clear();var intro=steps.First(s=>s.action==TutorialAction.Novas);foreach(var coin in novas.graph.Data.novas.Where(n=>!n.airborne&&novas.graph.Data.edges[n.edge].module>=intro.module&&novas.graph.Data.edges[n.edge].module<intro.module+4).Take(novaGoal))novaReserved.Add(coin.id);novas.CollectionAllowed=id=>novaStarted||novaReserved.Count==0||!novaReserved.Contains(id);}
 void StartNovaGoal(){if(novaStarted)return;novaStarted=true;novaBefore.Clear();novaEarned.Clear();foreach(int id in novas.ExportCollectedIds())novaBefore.Add(id);}
 void NovaCollected(int id){if(novaStarted&&!novaBefore.Contains(id))novaEarned.Add(id);}
 public void Bind(ParkourSession value){session=value;flow=GameFlowController.Instance;if(flow.Current?.mode!=GameMode.Tutorial){enabled=false;return;}motor=session.motor;session.chase.EducationalHold=()=>ProtectPendingLesson;previousFeet=motor.transform.position;previous=motor.State;lastDeaths=session.Deaths;if(flow.Current.tutorialStartStage>0)foreach(var id in flow.Saves.Data.tutorialLearned){learnedRun.Add(id);seenRun.Add(id);}novas=UnityEngine.Object.FindAnyObjectByType<ParkourNovaInventory>();novaStarted=learnedRun.Contains("novas");novas.Collected+=NovaCollected;ReserveNovas();lessonView=gameObject.AddComponent<TutorialLessonView>();lessonView.Build(Close,Practice);listening=gameObject.AddComponent<TutorialModalAudio>();listening.Bind(session);motor.Jumped+=Jumped;motor.Landed+=Landed;motor.SlideStarted+=Slide;motor.StateChanged+=Motion;rhythm=motor.GetComponent<RhythmActionEvaluator>();if(rhythm)rhythm.Evaluated+=Rhythm;session.CheckpointActivated+=Checkpoint;session.Respawned+=Respawn;session.CompletionGuard=BeforeFinish;}
 bool Learned(TutorialStep step)=>learnedRun.Contains(step.id);
 public bool StageLearned(int index)=>steps.Where(s=>s.stage<=index).All(Learned);
 int Module=>flow.Current.recipe.edges[Mathf.Clamp(session.progress.Frame.segment,0,flow.Current.recipe.edges.Count-1)].module;
 bool GoalActive=>active!=null&&!Learned(active)&&seenRun.Contains(active.id)&&!IsOpen&&session.ControlsAllowed;
 bool HasStableSupport(){
  if(!motor||!motor.Body||!session)return false;
  Vector3 p=motor.transform.position;float radius=motor.Body.radius*.65f;int supported=0;
  for(int i=0;i<5;i++){
   Vector3 offset=i==0?Vector3.zero:i==1?Vector3.right*radius:i==2?Vector3.left*radius:i==3?Vector3.forward*radius:Vector3.back*radius;
   bool hit=Physics.Raycast(p+offset+Vector3.up*.3f,Vector3.down,out var ground,.55f,session.settings.environmentMask,QueryTriggerInteraction.Ignore)&&ground.normal.y>=Mathf.Cos(Mathf.Min(40,session.settings.slopeLimit)*Mathf.Deg2Rad)&&Mathf.Abs(ground.point.y-p.y)<=Mathf.Min(.12f,motor.Body.skinWidth+.055f);
   if(i==0&&!hit)return false;if(hit)supported++;
  }return supported>=3;
 }
 bool Block(string why){ExplanationBlock=why;return false;}
 public bool SafeToExplain(bool manual=false){
  if(!session||session.State!=ParkourRunState.Active||(!session.ControlsAllowed&&!session.Paused))return Block("session");
  var state=motor.State;
  if(state!=ParkourMotionState.Grounded&&state!=ParkourMotionState.Running&&state!=ParkourMotionState.Falling)return Block("manoeuvre");
  if(motor.VerticalSpeed>.1f||!HasStableSupport())return Block("support");
  if((!motor.Grounded||state==ParkourMotionState.Falling)&&supportStable<supportRecoverySeconds)return Block("settling");
  if(session.input.JumpPressed||session.input.CrouchHeld||motor.JumpBufferRemaining>0)return Block("input");
  // Warning distance is not a ground test. A lesson may pause ahead of the frontier, never behind it.
  if(session.settings.enableChaseZone&&session.chase.Lead<=.02f)return Block("consumed frontier");
  if(!RequiredPending&&!manual&&session.deadline.Enabled&&session.deadline.Remaining<8)return Block("deadline margin");
  ExplanationBlock=null;return true;
 }
 void Queue(TutorialStep step,bool manual,bool practice){if(step==null||IsOpen||leaving)return;if(pending!=step){pending=step;pendingManual=manual;pendingPractice=practice;pendingGrace=!seenRun.Contains(step.id)&&protectedLessons.Add(step.id)?pendingChaseGraceSeconds:0;}else{pendingManual|=manual;pendingPractice|=practice;}}
 public void Open(TutorialStep step,bool practice=false){if(!session||leaving||flow.Current?.mode!=GameMode.Tutorial)return;Queue(step,true,practice);if(session.Paused&&SafeToExplain(true))Present();}
 public void RepeatExplanation(){Open(active!=null&&!Learned(active)?active:pending??active??steps.FirstOrDefault(s=>!Learned(s)));}
 bool BeforeFinish(){var missing=steps.FirstOrDefault(s=>!Learned(s));if(missing==null)return true;if(finishNotified.Add(missing.id))Queue(missing,true,true);return false;}
 void LateUpdate(){if(leaving||!session||flow.Current?.mode!=GameMode.Tutorial)return;var keyboard=Keyboard.current;if(IsOpen){if(phase!=Presentation.Closing&&keyboard!=null&&(keyboard.tabKey.wasPressedThisFrame||keyboard.enterKey.wasPressedThisFrame||keyboard.escapeKey.wasPressedThisFrame))Close();Animate();return;}
  if(session.InstructionOpen)return;supportStable=HasStableSupport()&&Mathf.Abs(motor.transform.position.y-previousFeet.y)<.015f?supportStable+Time.unscaledDeltaTime:0;previousFeet=motor.transform.position;if(pending!=null&&session.ControlsAllowed)pendingGrace=Mathf.Max(0,pendingGrace-Time.unscaledDeltaTime);bool safe=SafeToExplain(true);stable=safe?stable+Time.unscaledDeltaTime:0;
  if(keyboard!=null&&keyboard.tabKey.wasPressedThisFrame)RepeatExplanation();
  if(pending!=null){if(SafeToExplain(pendingManual)&&(stable>=stableGroundSeconds||session.Paused))Present();else lessonView.Goal("Busca suelo seguro para la explicación",false);return;}
  if(!session.ControlsAllowed){if(session.Paused||session.State!=ParkourRunState.Active){lessonView.HideGoal();lastProgress=-1;lastGoal=null;}return;}
  if(cuePending){cuePending=false;var audio=motor.GetComponent<ParkourActionAudio>();if(completionSound&&audio)audio.PlayCue(ParkourSound.Good,.35f);}
  if(GoalActive){didMove|=Vector3.Distance(origin,motor.transform.position)>2;didLook|=Quaternion.Angle(cameraOrigin,session.view.transform.rotation)>12;if(active.action==TutorialAction.MoveCamera&&didMove&&didLook)Complete();else if(active.action==TutorialAction.Sprint&&motor.Grounded&&session.input.Sprint&&motor.Speed>session.settings.runSpeed+.5f)Complete();else if(active.action==TutorialAction.Novas&&GoalProgress>=GoalTarget)Complete();else if(active.action==TutorialAction.Chase&&session.settings.enableChaseZone&&didMove)Complete();}
  UpdateGoal();if(active!=null&&!Learned(active))return;if(Time.unscaledTime<confirmationUntil)return;var next=steps.FirstOrDefault(s=>!Learned(s));if(next==null||Module<Mathf.Max(0,next.module-1))return;if(seenRun.Contains(next.id)){SetActive(next);UpdateGoal();}else Queue(next,false,false);
 }
 void SetActive(TutorialStep step){if(active==step)return;active=step;origin=motor.transform.position;cameraOrigin=session.view.transform.rotation;didMove=didLook=jumpArmed=false;lastProgress=-1;lastGoal=null;}
 void Present(){if(pending==null||IsOpen)return;var step=pending;bool practice=pendingPractice||Module>step.module+2&&!Learned(step);pending=null;pendingManual=pendingPractice=false;SetActive(step);seenRun.Add(step.id);ownsPause=!session.Paused;session.InstructionOpen=true;if(!session.BeginTutorialReading()){session.InstructionOpen=false;return;}if(step.action==TutorialAction.Chase)GetComponent<TutorialProgress>().PrepareChase();listening.Begin(session.clock.MusicTime,ownsPause);phase=Presentation.Opening;animation=0;lessonView.Show(step,practice,GoalTarget);}
 float Duration=>flow.Saves.Data.options.reducedMotion?0:Mathf.Max(0,transitionSeconds);
 void Animate(){if(phase==Presentation.Reading)return;animation+=Time.unscaledDeltaTime;float t=Duration<=0?1:Mathf.Clamp01(animation/Duration);float eased=Mathf.SmoothStep(0,1,t);lessonView.Animate(phase==Presentation.Opening?eased:closingAlpha*(1-eased));if(t<1)return;if(phase==Presentation.Opening){phase=Presentation.Reading;return;}FinishClose();}
 public void Close(){if(!IsOpen||phase==Presentation.Closing)return;closingAlpha=lessonView.Modal.alpha;phase=Presentation.Closing;animation=0;lessonView.Closing();}
 void FinishClose(){phase=Presentation.Closed;lessonView.Hide();session.InstructionOpen=false;bool resume=ownsPause&&session.State==ParkourRunState.Active;session.EndTutorialReading(resume);listening.End(resume);if(active?.action==TutorialAction.Novas)StartNovaGoal();ownsPause=false;lastProgress=-1;lastGoal=null;if(active?.action==TutorialAction.Read)Complete();UpdateGoal();if(practiceAfterClose){practiceAfterClose=false;Rehearse();}}
 void UpdateGoal(){if(active==null||IsOpen||session.Paused)return;int progress=GoalProgress;bool done=Learned(active);bool finish=done&&steps.All(Learned)&&Time.unscaledTime>=confirmationUntil;string key=finish?"finish":active.id+(done?":done":"");if(progress==lastProgress&&lastGoal==key)return;lastProgress=progress;lastGoal=key;string text=finish?"Alcanza la meta":done?"¡Bien! Objetivo completado":TutorialStep.Objective(active);if(!done&&GoalTarget>1)text+=$" · {progress}/{GoalTarget}";lessonView.Goal(text,done&&!finish);}
 void Complete(){if(active==null||Learned(active))return;learnedRun.Add(active.id);confirmationUntil=Time.unscaledTime+1;cuePending=true;if(!flow.Saves.Data.tutorialLearned.Contains(active.id))flow.Saves.Data.tutorialLearned.Add(active.id);flow.Saves.Save();lastProgress=-1;UpdateGoal();}
 void Jumped(){if(GoalActive)jumpArmed=true;}
 void Landed(float impact){if(!GoalActive||!jumpArmed)return;jumpArmed=false;if(active.action==TutorialAction.ShortJump&&motor.IsShortJump)Complete();else if(active.action==TutorialAction.HeldJump&&!motor.IsShortJump&&motor.LastFlightSeconds>.45)Complete();}
 void Slide(){if(GoalActive&&active.action==TutorialAction.Slide)Complete();}
 void Motion(ParkourMotionState state){if(GoalActive){if(active.action==TutorialAction.Climb&&previous==ParkourMotionState.Climbing&&state==ParkourMotionState.Grounded)Complete();if(active.action==TutorialAction.WallRun&&state==ParkourMotionState.WallRunning)Complete();if(active.action==TutorialAction.WallJump&&previous==ParkourMotionState.WallRunning&&state==ParkourMotionState.Jumping)Complete();if(active.action==TutorialAction.Zipline&&state==ParkourMotionState.Ziplining)Complete();}previous=state;}
 void Rhythm(ParkourRhythmResult result){if(GoalActive&&active.action==TutorialAction.JumpPad&&result.action==ParkourRhythmAction.Bounce)Complete();}
 void Checkpoint(ParkourCheckpointSnapshot checkpoint){if(GoalActive&&active.action==TutorialAction.Checkpoint&&checkpoint.index>0)Complete();}
 void Practice(){if(!IsOpen)return;practiceAfterClose=true;Close();}
 void Rehearse(){flow.Current.tutorialAssisted=true;var cp=flow.Current.recipe.checkpoints.LastOrDefault(c=>c.module<active.module);rehearsing=true;if(cp==null){flow.Retry();flow.Current.tutorialAssisted=true;rehearsing=false;return;}var snapshot=new ParkourCheckpointSnapshot{position=cp.position,rotation=cp.rotation,routeDistance=cp.progress,index=cp.index,leadDistance=35,songTime=flow.Current.recipe.segments[cp.module].expectedStart,label="Tutorial / práctica"};session.ResumeTutorial(snapshot,true);rehearsing=false;}
 void Respawn(){bool fullRestart=session.Attempts>1&&session.Checkpoint.index==0&&session.Deaths==lastDeaths&&!rehearsing;CancelPresentation(false);if(fullRestart){learnedRun.Clear();seenRun.Clear();finishNotified.Clear();active=null;novaStarted=false;novaBefore.Clear();novaEarned.Clear();ReserveNovas();}protectedLessons.Clear();supportStable=pendingGrace=0;previousFeet=motor.transform.position;lastDeaths=session.Deaths;origin=motor.transform.position;cameraOrigin=session.view.transform.rotation;didMove=didLook=jumpArmed=false;previous=motor.State;lastProgress=-1;lastGoal=null;confirmationUntil=0;}
 public void CancelPresentation(bool navigation=true){if(navigation&&leaving)return;leaving|=navigation;phase=Presentation.Closed;pending=null;pendingManual=pendingPractice=ownsPause=practiceAfterClose=false;stable=supportStable=pendingGrace=0;lastProgress=-1;lastGoal=null;if(listening)listening.Cancel();if(lessonView){if(navigation)lessonView.Release();else{lessonView.Hide();lessonView.HideGoal();}}if(session)session.InstructionOpen=false;}
 void OnEnable(){leaving=false;if(lessonView&&lessonView.Released&&session&&flow.Current?.mode==GameMode.Tutorial)lessonView.Build(Close,Practice);}
 void OnDisable(){CancelPresentation();}
 void OnDestroy(){if(novas){novas.Collected-=NovaCollected;novas.CollectionAllowed=null;}if(motor){motor.Jumped-=Jumped;motor.Landed-=Landed;motor.SlideStarted-=Slide;motor.StateChanged-=Motion;}if(rhythm)rhythm.Evaluated-=Rhythm;if(session){session.chase.EducationalHold=null;session.CheckpointActivated-=Checkpoint;session.Respawned-=Respawn;session.CompletionGuard=null;}}
}
}
