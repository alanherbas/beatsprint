using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
namespace Beatsprint.Game {
// Runtime uGUI hierarchy, using the project's scaler and native sprites only.
public sealed class TutorialLessonView : MonoBehaviour {
 Canvas canvas;RectTransform safe,layer,card,illustration,objective;CanvasGroup modal;TMP_Text title,body,keys,goal;Button understood,practice;Image goalBorder;
 Rect lastSafe;int width,height;float fit=1,confirmedUntil;string shownId;GameObject focusBefore;bool released;
 public bool Released=>released;
 public RectTransform Card=>card;public RectTransform Objective=>objective;public CanvasGroup Modal=>modal;public Button Understood=>understood;
 static readonly Color Navy=new Color(.025f,.075f,.15f,.90f);
 public void Build(Action close,Action rehearse){released=false;shownId=null;canvas=GameUI.Canvas("Tutorial lessons",245);safe=Stretch(canvas.transform,"Tutorial safe area");
  objective=GameUI.Rect(safe,"Current objective",-30,145,500,150);objective.anchorMin=objective.anchorMax=Vector2.one;objective.pivot=Vector2.one;objective.anchoredPosition=new Vector2(-30,-145);goalBorder=Round(objective,GameUI.Cyan);var inside=GameUI.Rect(objective,"Objective body",3,3,494,144);Round(inside,Navy);goal=GameUI.Text(inside,"",20,15,450,110,27,Color.white);goal.textWrappingMode=TextWrappingModes.Normal;objective.gameObject.SetActive(false);
  layer=Stretch(canvas.transform,"Tutorial modal");modal=layer.gameObject.AddComponent<CanvasGroup>();GameUI.Panel(layer,"Soft scene dim",new Color(.01f,.035f,.07f,.34f));var center=Stretch(layer,"Modal safe area");center.anchorMin=safe.anchorMin;center.anchorMax=safe.anchorMax;
  card=GameUI.Rect(center,"Floating lesson card",0,0,1000,620);card.anchorMin=card.anchorMax=card.pivot=new Vector2(.5f,.5f);card.anchoredPosition=Vector2.zero;Round(card,GameUI.Cyan).fillCenter=false;var shadow=card.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.3f);shadow.effectDistance=new Vector2(0,-12);var face=GameUI.Rect(card,"Lesson body",4,4,992,612);Round(face,Navy);
  title=GameUI.Text(face,"",330,44,610,100,38,Color.white);body=GameUI.Text(face,"",330,155,610,170,28,Color.white);keys=GameUI.Text(face,"",330,345,610,78,26,GameUI.Lime);GameUI.Text(face,"TAB o ESC · Cerrar",48,555,275,38,21,new Color(.72f,.9f,1));illustration=GameUI.Rect(face,"Illustration",35,170,260,240);
  understood=GameUI.Button(face,"Entendido",330,452,610,68,close,GameUI.Lime);practice=GameUI.Button(face,"Volver a practicar",330,536,610,52,rehearse,GameUI.Cyan);practice.gameObject.SetActive(false);layer.gameObject.SetActive(false);Layout();}
 static RectTransform Stretch(Transform parent,string name){var r=GameUI.Rect(parent,name,0,0,0,0);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
 static Image Round(RectTransform parent,Color color){var i=parent.gameObject.AddComponent<Image>();i.sprite=GameUI.RoundedSprite;i.type=Image.Type.Sliced;i.color=color;i.raycastTarget=false;return i;}
 public void Show(TutorialStep step,bool canPractice,int target=5){focusBefore=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;if(shownId!=step.id){shownId=step.id;title.text=step.title;body.text=step.text;keys.text=step.controls;foreach(Transform child in illustration){child.gameObject.SetActive(false);Destroy(child.gameObject);}TutorialDiagram.DrawCompact(illustration,step,target);}practice.gameObject.SetActive(canPractice);modal.alpha=0;modal.interactable=true;modal.blocksRaycasts=true;layer.gameObject.SetActive(true);objective.gameObject.SetActive(false);Layout();if(EventSystem.current)EventSystem.current.SetSelectedGameObject(understood.gameObject);}
 public void Animate(float amount){modal.alpha=amount;card.localScale=Vector3.one*fit*Mathf.Lerp(.96f,1,amount);card.anchoredPosition=new Vector2(0,Mathf.Lerp(-20,0,amount));}
 public void Closing(){modal.interactable=false;}
 public void Hide(){if(released||!layer)return;layer.gameObject.SetActive(false);if(focusBefore&&EventSystem.current)EventSystem.current.SetSelectedGameObject(focusBefore);else if(EventSystem.current)EventSystem.current.SetSelectedGameObject(null);}
 public void Goal(string text,bool completed){goal.text=text+"\n<size=20> TAB · Revisar explicación</size>";objective.gameObject.SetActive(true);if(completed)confirmedUntil=Time.unscaledTime+1.1f;}
 public void HideGoal(){if(!released&&objective)objective.gameObject.SetActive(false);}
 void Layout(){lastSafe=Screen.safeArea;width=Screen.width;height=Screen.height;if(width<=0||height<=0)return;safe.anchorMin=new Vector2(lastSafe.xMin/width,lastSafe.yMin/height);safe.anchorMax=new Vector2(lastSafe.xMax/width,lastSafe.yMax/height);safe.offsetMin=safe.offsetMax=Vector2.zero;var center=(RectTransform)card.parent;center.anchorMin=safe.anchorMin;center.anchorMax=safe.anchorMax;center.offsetMin=center.offsetMax=Vector2.zero;Canvas.ForceUpdateCanvases();fit=Mathf.Min(1,Mathf.Max(.1f,(center.rect.width-48)/1000),Mathf.Max(.1f,(center.rect.height-48)/620));card.localScale=Vector3.one*fit*Mathf.Lerp(.96f,1,modal?modal.alpha:1);}
 void Update(){if(released)return;if(width!=Screen.width||height!=Screen.height||lastSafe!=Screen.safeArea)Layout();if(goalBorder)goalBorder.color=Time.unscaledTime<confirmedUntil?GameUI.Lime:GameUI.Cyan;}
 public void Release(){if(released)return;released=true;if(canvas){canvas.gameObject.SetActive(false);Destroy(canvas.gameObject);}canvas=null;layer=null;objective=null;}
 void OnDestroy(){Release();}
}
}
