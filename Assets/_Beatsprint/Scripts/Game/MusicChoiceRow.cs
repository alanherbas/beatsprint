using System.Collections;using UnityEngine;using UnityEngine.UI;using TMPro;
namespace Beatsprint.Game {
// Decorates existing recycled rows. Only one new artwork decode per frame across the pool.
public sealed class MusicChoiceRow:MonoBehaviour {
 static int artworkFrame=-1;string identity;LocalSong song;TMP_Text previewText;Toggle check;Button main;RectTransform art;int revision;
 public static void Bind(RectTransform row,Button[] buttons,LocalSong value,bool selected,bool checkbox=true){var view=row.GetComponent<MusicChoiceRow>();if(!view)view=row.gameObject.AddComponent<MusicChoiceRow>();view.Apply(buttons,value,selected,checkbox);}
 void Apply(Button[] buttons,LocalSong value,bool selected,bool checkbox){song=value;main=buttons[0];if(buttons.Length>1)previewText=buttons[1].GetComponentInChildren<TMP_Text>();var title=main.GetComponentInChildren<TMP_Text>();title.rectTransform.anchoredPosition=new Vector2(checkbox?95:124,-3);title.rectTransform.sizeDelta=new Vector2(((RectTransform)main.transform).rect.width-170,75);title.fontSize=25;
  if(checkbox&&!check){var box=GameUI.Rect(main.transform,"Selection checkbox",((RectTransform)main.transform).rect.width-58,22,34,34);var background=box.gameObject.AddComponent<Image>();background.sprite=GameUI.RoundedSprite;background.color=Color.white;var outline=box.gameObject.AddComponent<Outline>();outline.effectColor=GameUI.Ink;outline.effectDistance=new Vector2(1,-1);check=box.gameObject.AddComponent<Toggle>();check.targetGraphic=background;var mark=GameUI.Rect(box,"Selected mark",6,6,22,22).gameObject.AddComponent<Image>();mark.sprite=CheckSprite;mark.color=GameUI.Cyan;check.graphic=mark;check.onValueChanged.AddListener(_=>main.onClick.Invoke());}if(check){check.interactable=main.interactable;check.SetIsOnWithoutNotify(selected);}
  if(identity==value?.id)return;identity=value?.id;revision++;if(art)Destroy(art.gameObject);art=GameUI.Rect(main.transform,"Song thumbnail",checkbox?12:44,7,68,68);var fallback=art.gameObject.AddComponent<MetroModeGlyph>();fallback.mode=3;fallback.color=GameUI.Cyan;fallback.raycastTarget=false;StartCoroutine(Artwork(value,revision));
 }
 IEnumerator Artwork(LocalSong value,int version){yield return null;while(artworkFrame==Time.frameCount)yield return null;if(version!=revision||value==null)yield break;artworkFrame=Time.frameCount;string path=DemoPackage.CoverFor(value);AlbumCoverImage.Draw(art,path??value.path,string.IsNullOrEmpty(path),0,0,68);}
 void Update(){if(previewText&&song!=null){bool playing=GameFlowController.Instance.ChoicePreviewSongId==song.id;previewText.text=playing?"Stop":"Play";}}
 static Sprite checkSprite;
 static Sprite CheckSprite {get{if(checkSprite)return checkSprite;var texture=new Texture2D(32,32,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};var pixels=new Color[1024];Vector2 a=new Vector2(6,16),b=new Vector2(13,9),c=new Vector2(26,25);for(int y=0;y<32;y++)for(int x=0;x<32;x++){var p=new Vector2(x,y);pixels[y*32+x]=new Color(1,1,1,Mathf.Min(Distance(p,a,b),Distance(p,b,c))<2.2f?1:0);}texture.SetPixels(pixels);texture.Apply(false,true);checkSprite=Sprite.Create(texture,new Rect(0,0,32,32),new Vector2(.5f,.5f));checkSprite.hideFlags=HideFlags.HideAndDontSave;return checkSprite;}}
 static float Distance(Vector2 p,Vector2 a,Vector2 b){Vector2 d=b-a;return (p-a-d*Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude)).magnitude;}
 public static string Label(LocalSong song)=>song==null?"Por localizar":"<b>"+Escape(song.title)+"</b>\n<size=19>"+Escape(song.artist)+" · "+(int)song.duration/60+":"+((int)song.duration%60).ToString("00")+" · "+song.bpm.ToString("0.#")+" BPM</size>";
 static string Escape(string text)=>(text??"").Replace("<","‹").Replace(">","›").Replace("\r"," ").Replace("\n"," ");
}
}
