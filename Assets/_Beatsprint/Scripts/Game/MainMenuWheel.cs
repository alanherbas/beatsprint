using UnityEngine;using UnityEngine.UI;using UnityEngine.InputSystem;using UnityEngine.EventSystems;
namespace Beatsprint.Game {
// The view changes; MainModeSelection remains the sole navigation action owner.
public sealed class MainMenuWheel:MonoBehaviour {
 public MainMenuUI menu;public Button[] cards;int prior=-1;float playPulse;Button[] drawOrder;static readonly System.Comparison<Button> DepthOrder=(a,b)=>Mathf.Abs(((RectTransform)b.transform).anchoredPosition.y+440).CompareTo(Mathf.Abs(((RectTransform)a.transform).anchoredPosition.y+440));
 static readonly MenuDestination[] Modes={MenuDestination.Tutorial,MenuDestination.Legacy,MenuDestination.Practice,MenuDestination.Free};
 void Update(){if(!menu||menu.Page!="Main"||MusicCalibrationScreen.Active)return;int selected=System.Array.IndexOf(Modes,menu.SelectedMode);
  if(Mouse.current!=null&&Mathf.Abs(Mouse.current.scroll.ReadValue().y)>.1f&&!NativeDialogService.InputBlocked){int next=(selected+(Mouse.current.scroll.ReadValue().y<0?1:3))%4;menu.SelectMode(Modes[next]);if(EventSystem.current)EventSystem.current.SetSelectedGameObject(cards[next].gameObject);selected=next;}
  if(prior!=selected){prior=selected;playPulse=1;}playPulse=Mathf.MoveTowards(playPulse,0,Time.unscaledDeltaTime*3);var play=transform.Find("Button Jugar");bool reduced=GameFlowController.Instance&&GameFlowController.Instance.Saves.Data.options.reducedMotion;if(play)play.localScale=Vector3.one*(1+(reduced?0:playPulse*.035f));
  for(int i=0;i<cards.Length;i++){if(!cards[i])continue;int delta=(i-selected+4)%4;if(delta>2)delta-=4;var r=(RectTransform)cards[i].transform;float x=910+Mathf.Abs(delta)*90,y=440+delta*150;Vector2 desired=new Vector2(x,-y);r.anchoredPosition=Vector2.Lerp(r.anchoredPosition,desired,1-Mathf.Exp(-Time.unscaledDeltaTime*13));cards[i].image.color=i==selected?new Color(.08f,.27f,.85f):new Color(.86f,.96f,1,.94f);var text=cards[i].GetComponentInChildren<TMPro.TMP_Text>();if(text)text.color=i==selected?Color.white:GameUI.Ink;var glyph=cards[i].GetComponentInChildren<MetroModeGlyph>();if(glyph)glyph.color=i==selected?Color.white:GameUI.Ink;}if(drawOrder==null)drawOrder=(Button[])cards.Clone();System.Array.Sort(drawOrder,DepthOrder);int first=int.MaxValue;foreach(var card in cards)first=Mathf.Min(first,card.transform.GetSiblingIndex());for(int n=0;n<drawOrder.Length;n++)drawOrder[n].transform.SetSiblingIndex(first+n);cards[selected].transform.SetSiblingIndex(first+cards.Length-1);if(play)play.SetAsLastSibling();
 }
}
}
