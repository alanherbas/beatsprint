using UnityEngine;
using UnityEngine.UI;
namespace Beatsprint.Game {
// Lightweight UI geometry, replaceable by final illustrations without changing lesson logic.
public static class TutorialDiagram {
 public static void DrawCompact(Transform parent,TutorialStep step,int novaCount=5){
  var action=step.action;Color light=new Color(.75f,.94f,1);
  if(action==TutorialAction.Novas){var star=GameUI.Rect(parent,"NOVAS",85,28,90,120);star.gameObject.AddComponent<TutorialNovaIcon>().color=new Color(1,.76f,.1f);GameUI.Text(parent,"NOVAS × "+novaCount,45,175,220,45,29,light);return;}
  if(action==TutorialAction.MoveCamera||action==TutorialAction.Sprint){string[] letters=action==TutorialAction.MoveCamera?new[]{"W","A","S","D"}:new[]{"SHIFT"};for(int i=0;i<letters.Length;i++){float x=letters.Length==1?30:i==0?90:25+(i-1)*65,y=i==0?38:103;var cap=GameUI.Rect(parent,"Key "+letters[i],x,y,letters.Length==1?200:58,58);var image=cap.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.type=Image.Type.Sliced;image.color=i==0?GameUI.Lime:GameUI.Cyan;image.raycastTarget=false;GameUI.Text(cap,letters[i],3,4,letters.Length==1?194:52,48,27).alignment=TMPro.TextAlignmentOptions.Center;}GameUI.Text(parent,action==TutorialAction.MoveCamera?"+ RATÓN":"+ WASD",40,185,220,40,26,light);return;}
  if(action==TutorialAction.Read){if(step.id=="rhythm"){for(int i=0;i<7;i++)Box(parent,"Music bar",28+i*29,145-(i%3+1)*28,18,(i%3+1)*28,i%2==0?GameUI.Pink:GameUI.Cyan);GameUI.Text(parent,"TU RITMO",35,175,220,42,28,light);}else{var c=GameUI.Rect(parent,"Clock",50,15,160,160);var image=c.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.color=GameUI.Cyan;image.raycastTarget=false;GameUI.Text(c,"+5",26,35,120,80,48).alignment=TMPro.TextAlignmentOptions.Center;GameUI.Text(parent,"SEGUNDOS",38,185,220,42,26,light);}return;}
  Box(parent,"Safe platform",15,195,230,17,GameUI.Cyan);
  if(action==TutorialAction.Slide){Box(parent,"Slide roof",35,65,195,20,GameUI.Pink);Box(parent,"Slide support",220,82,10,112,GameUI.Pink);Box(parent,"Crouched Bunnybot",80,148,80,40,GameUI.Lime);return;}
  if(action==TutorialAction.Checkpoint){Box(parent,"Checkpoint pole",70,25,12,170,GameUI.Cyan);Box(parent,"Checkpoint flag",82,25,120,60,GameUI.Lime);return;}
  if(action==TutorialAction.Climb||action==TutorialAction.WallRun||action==TutorialAction.WallJump){Box(parent,"Wall",185,15,20,180,GameUI.Pink);if(action==TutorialAction.WallJump)Box(parent,"Other wall",25,15,20,180,GameUI.Lime);BunnybotUiIcon.Draw(parent,115,90,62,GameUI.Cyan);for(int i=0;i<5;i++)Box(parent,"Upward motion",150-i*10,140-i*25,7,7,light);return;}
  if(action==TutorialAction.Zipline){var cable=GameUI.Rect(parent,"Electric cable",20,35,225,6);cable.localRotation=Quaternion.Euler(0,0,-15);cable.gameObject.AddComponent<Image>().color=GameUI.Lime;BunnybotUiIcon.Draw(parent,100,80,60,GameUI.Cyan);Box(parent,"Cable grip",125,67,5,35,GameUI.Lime);return;}
  if(action==TutorialAction.Chase){Box(parent,"Chase front",35,30,20,165,GameUI.Pink);BunnybotUiIcon.Draw(parent,140,110,65,GameUI.Cyan);for(int i=0;i<3;i++)Box(parent,"Forward",72+i*20,130,10,10,GameUI.Lime);return;}
  BunnybotUiIcon.Draw(parent,30,115,65,GameUI.Cyan);Box(parent,"Landing",185,150,60,15,GameUI.Pink);for(int i=0;i<8;i++){float t=i/7f;float arc=action==TutorialAction.ShortJump?55:100;Box(parent,"Jump arc",80+t*115,145-Mathf.Sin(t*Mathf.PI)*arc,8,8,GameUI.Lime);}if(action==TutorialAction.JumpPad)Box(parent,"Jump pad",30,180,70,12,GameUI.Lime);
 }
 static void Box(Transform parent,string name,float x,float y,float w,float h,Color color){var rect=GameUI.Rect(parent,name,x,y,w,h);var image=rect.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;}
 public static void Draw(Transform parent,TutorialAction action){
  if(action==TutorialAction.Novas){var rect=GameUI.Rect(parent,"NOVA illustration",300,750,90,110);rect.gameObject.AddComponent<TutorialNovaIcon>().color=new Color(1,.72f,.06f);GameUI.Text(parent,"NOVAS",440,775,390,60,36);return;}
  Box(parent,"Start surface",205,845,235,15,GameUI.Cyan);Box(parent,"Landing surface",600,825,235,15,GameUI.Pink);
  if(action==TutorialAction.WallJump||action==TutorialAction.WallRun){Box(parent,"Valid wall",215,740,15,105,GameUI.Lime);Box(parent,"Opposite wall",810,730,15,95,GameUI.Pink);}
  if(action==TutorialAction.Slide){Box(parent,"Low ceiling",330,780,230,16,GameUI.Pink);Box(parent,"Crouching Bunnybot",370,815,48,27,GameUI.Cyan);}
  else {Box(parent,"Bunnybot body",270,780,35,60,GameUI.Cyan);Box(parent,"Bunnybot left ear",270,758,10,25,GameUI.Pink);Box(parent,"Bunnybot right ear",295,758,10,25,GameUI.Pink);}
  if(action==TutorialAction.Zipline)Box(parent,"Electric cable",250,745,540,5,GameUI.Lime);
  for(int i=0;i<7;i++){float t=i/6f,y=action==TutorialAction.ShortJump||action==TutorialAction.HeldJump||action==TutorialAction.JumpPad?815-Mathf.Sin(t*Mathf.PI)*65:810;Box(parent,"Suggested motion",355+t*300,y,8,8,GameUI.Ink);}
 }
}
}
