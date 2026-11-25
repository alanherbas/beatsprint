using TMPro;
using UnityEngine;
namespace Beatsprint.Parkour {
// One persistent judgement, never a popup queue. Scoring belongs to the evaluator.
public sealed class ParkourRhythmHud : MonoBehaviour {
 public RhythmActionEvaluator evaluator;public ParkourSession session;public ParkourRhythmFeelSettings settings;
 public TMP_Text total,last,judgement;public CanvasGroup judgementGroup;public RectTransform judgementRoot;public GameObject panel;
 float age=100;int shownScore=-1;
 public string LastJudgement {get;private set;}="";
 public float VisibleAlpha=>judgementGroup?judgementGroup.alpha:0;
 void OnEnable(){if(evaluator)evaluator.Evaluated+=OnAction;if(session){session.Died+=Clear;session.Respawned+=Clear;}}
 void OnDisable(){if(evaluator)evaluator.Evaluated-=OnAction;if(session){session.Died-=Clear;session.Respawned-=Clear;}Clear();}
 public void Clear(){age=100;shownScore=-1;LastJudgement="";if(last)last.text="FREE MOVEMENT / OPTIONAL RHYTHM";if(judgement)judgement.text="";if(judgementGroup)judgementGroup.alpha=0;}
 void Start(){if(!settings||!session||!evaluator||!total||!last||!judgement||!judgementGroup||!judgementRoot){Debug.LogError("Parkour rhythm HUD missing bindings.",this);enabled=false;return;}Clear();}
 void OnAction(ParkourRhythmResult result){
  if(result.grade==ParkourRhythmGrade.Free || !settings.enableStyleScore)return;
  LastJudgement=result.grade.ToString().ToUpperInvariant();int points=RhythmActionEvaluator.PointsFor(result.grade);
  judgement.SetText(LastJudgement+"  +"+points);last.text="LAST "+LastJudgement+" / +"+points;
  judgement.color=result.grade==ParkourRhythmGrade.Perfect?settings.perfectColor:settings.goodColor;age=0;
 }
 void Update(){
  if(!settings||!session||!evaluator||!total)return;
  if(panel && panel.activeSelf!=settings.showRhythmHud)panel.SetActive(settings.showRhythmHud);
  if(shownScore!=evaluator.StyleScore){shownScore=evaluator.StyleScore;total.SetText("STYLE  {0}",shownScore);}
  if(session.Paused||!session.ControlsAllowed)return;age+=Time.deltaTime;
  float duration=Mathf.Clamp(settings.judgementDuration,.35f,1.5f),t=Mathf.Clamp01(age/duration);
  judgementGroup.alpha=Mathf.Clamp01(age/.045f)*Mathf.Clamp01((1-t)/.35f);
  float pop=1+.12f*Mathf.Exp(-age*15)*Mathf.Sin(Mathf.Min(1,age/.12f)*Mathf.PI);
  judgementRoot.localScale=Vector3.one*pop;
 }
}
}
