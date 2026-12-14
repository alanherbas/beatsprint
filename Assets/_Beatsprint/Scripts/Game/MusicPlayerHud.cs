using UnityEngine;using UnityEngine.UI;using TMPro;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed class MusicPlayerHud:MonoBehaviour {
 CanvasGroup visibility,shadowVisibility;ParkourSession session;TMP_Text timing;Image progress,beat;
 public void Bind(Transform parent,ParkourSession value){session=value;var root=PremiumUi.Card(parent,"Music player",25,870,485,170,new Color(.018f,.07f,.23f,.88f)).rectTransform;transform.SetParent(root,false);visibility=root.gameObject.AddComponent<CanvasGroup>();visibility.alpha=0;visibility.blocksRaycasts=false;var shadow=parent.Find("Music player depth");if(shadow){shadowVisibility=shadow.gameObject.AddComponent<CanvasGroup>();shadowVisibility.alpha=0;shadowVisibility.blocksRaycasts=false;}
  var flow=GameFlowController.Instance;var d=flow.Current.destination;string path=d?.CoverPath??d?.AudioPath;
  bool cover=AlbumCoverImage.Draw(root,path,string.IsNullOrEmpty(d?.CoverPath),15,20,105);
  if(!cover){var glyph=GameUI.Rect(root,"Record symbol",20,25,95,95).gameObject.AddComponent<MetroModeGlyph>();glyph.mode=3;glyph.color=GameUI.Cyan;glyph.raycastTarget=false;}
  var title=GameUI.Text(root,d?.Title??session.song.Title,135,18,325,38,24,Color.white);title.fontStyle=FontStyles.Bold;title.overflowMode=TextOverflowModes.Ellipsis;title.textWrappingMode=TextWrappingModes.NoWrap;
  var artist=GameUI.Text(root,d?.Artist??session.song.Artist,135,58,325,30,18,GameUI.Cyan);artist.overflowMode=TextOverflowModes.Ellipsis;artist.textWrappingMode=TextWrappingModes.NoWrap;
  timing=GameUI.Text(root,"",135,94,325,30,19,Color.white);
  var rail=GameUI.Rect(root,"Song rail",20,143,440,5).gameObject.AddComponent<Image>();rail.color=new Color(1,1,1,.18f);rail.raycastTarget=false;
  progress=GameUI.Rect(rail.transform,"Real song progress",0,0,440,5).gameObject.AddComponent<Image>();progress.color=GameUI.Cyan;progress.raycastTarget=false;
  beat=GameUI.Rect(root,"Beat pearl",445,105,13,13).gameObject.AddComponent<Image>();beat.sprite=GameUI.RoundedSprite;beat.color=GameUI.Lime;beat.raycastTarget=false;
 }
 void Update(){if(!session||!timing)return;visibility.alpha=Mathf.MoveTowards(visibility.alpha,!session.InIntro&&session.State==ParkourRunState.Active?1:0,Time.unscaledDeltaTime*5);if(shadowVisibility)shadowVisibility.alpha=visibility.alpha;float duration=session.song&&session.song.Clip?session.song.Clip.length:0;float now=Mathf.Clamp((float)session.clock.MusicTime,0,duration);float remaining=Mathf.Max(0,duration-now);timing.text=$"{(int)now/60:00}:{(int)now%60:00}  /  −{Mathf.CeilToInt(remaining)/60:00}:{Mathf.CeilToInt(remaining)%60:00}";progress.rectTransform.sizeDelta=new Vector2(440*(duration>0?now/duration:0),5);var options=GameFlowController.Instance.Saves.Data.options;float pulse=options.reducedMotion||options.reducedFlashes?0:Mathf.Exp(-(float)session.clock.BeatPhase*6)*options.visualIntensity;beat.transform.localScale=Vector3.one*(1+pulse*.45f);}
}
}
