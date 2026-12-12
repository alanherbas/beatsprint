using UnityEngine;
using UnityEngine.UI;
using Beatsprint.Parkour;
namespace Beatsprint.Game {
// Pure presentation of existing topological positions; never writes progress/frontier.
public sealed class RouteProgressBar:MonoBehaviour {
 public ParkourSession session;public float PlayerFraction {get;private set;}public float FrontierFraction {get;private set;}
 RectTransform player,frontier,fill,consumed;const float Width=760;
 public void Bind(Transform canvas,ParkourSession owner){session=owner;var root=GameUI.Rect(canvas,"Route progress",640,10,Width,80);root.anchorMin=root.anchorMax=new Vector2(.5f,1);root.pivot=new Vector2(.5f,1);root.anchoredPosition=new Vector2(0,-10);transform.SetParent(root,false);var track=GameUI.Rect(root,"Track",0,42,Width,12);track.gameObject.AddComponent<Image>().color=new Color(.35f,.45f,.6f,.65f);
  fill=GameUI.Rect(root,"Progress fill",0,42,0,12);fill.gameObject.AddComponent<Image>().color=GameUI.Cyan;consumed=GameUI.Rect(root,"Consumed route",0,42,0,12);consumed.gameObject.AddComponent<Image>().color=new Color(1,.18f,.32f,.7f);
  frontier=GameUI.Rect(root,"Chase frontier marker",0,32,8,32);frontier.gameObject.AddComponent<Image>().color=new Color(1,.2f,.35f);player=BunnybotUiIcon.Draw(root,0,0,40,GameUI.Cyan);foreach(var image in root.GetComponentsInChildren<Image>())image.raycastTarget=false;
 }
 void Update(){if(!session||!session.progress||!session.progress.route)return;float length=Mathf.Max(.001f,session.progress.route.Length);PlayerFraction=Mathf.Clamp01(session.progress.Distance/length);FrontierFraction=Mathf.Clamp01(session.chase.Distance/length);fill.sizeDelta=new Vector2(Width*PlayerFraction,12);consumed.sizeDelta=new Vector2(Width*FrontierFraction,12);player.anchoredPosition=new Vector2(Width*PlayerFraction-20,0);frontier.anchoredPosition=new Vector2(Width*FrontierFraction-4,-32);bool enabled=session.settings.enableChaseZone;frontier.gameObject.SetActive(enabled);consumed.gameObject.SetActive(enabled);}
}
}
