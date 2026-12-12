using UnityEngine;using UnityEngine.UI;using TMPro;
namespace Beatsprint.Game {
public static class PremiumUi {
 static Material glass;
 public static Material Glass {get {if(!glass){var shader=Resources.Load<Shader>("PremiumGlass");if(shader)glass=new Material(shader){name="Shared Beatsprint polished UI",hideFlags=HideFlags.HideAndDontSave};}return glass;}}
 public static Image Card(Transform parent,string name,float x,float y,float width,float height,Color tint){var shadow=GameUI.Rect(parent,name+" depth",x,y+8,width,height).gameObject.AddComponent<Image>();shadow.sprite=GameUI.RoundedSprite;shadow.type=Image.Type.Sliced;shadow.color=new Color(.01f,.06f,.24f,.22f);shadow.raycastTarget=false;var rect=GameUI.Rect(parent,name,x,y,width,height);var image=rect.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.type=Image.Type.Sliced;image.color=tint;image.material=Glass;image.raycastTarget=false;return image;}
 public static void Rule(Transform parent,float x,float y,float width,Color color){var image=GameUI.Rect(parent,"Accent rail",x,y,width,4).gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;}
 public static void Heading(TMP_Text text){text.fontStyle=FontStyles.Bold|FontStyles.Italic;text.characterSpacing=1;}
 public static void StyleLevel(Button button,int number,bool locked,bool selected,bool pending=false){button.image.color=selected?new Color(.15f,.4f,.95f):locked?new Color(.64f,.79f,.91f):new Color(.78f,.96f,1);var text=button.GetComponentInChildren<TMP_Text>();if(text){int split=text.text.IndexOf('\n');if(split>=0)text.text=text.text.Substring(split+1);if(locked)text.text=pending?"Próximamente":"Bloqueado";text.enableAutoSizing=true;text.fontSizeMax=20;text.fontSizeMin=16;text.fontSize=20;text.color=selected?Color.white:GameUI.Ink;text.rectTransform.anchoredPosition=new Vector2(18,-76);text.rectTransform.sizeDelta=new Vector2(275,35);text.alignment=TextAlignmentOptions.MidlineLeft;}var n=GameUI.Text(button.transform,number.ToString("00"),18,8,200,65,48,selected?Color.white:GameUI.Ink);Heading(n);Rule(button.transform,20,69,268,locked?new Color(.4f,.6f,.75f):GameUI.Cyan);var glyph=GameUI.Rect(button.transform,"Level symbol",233,17,48,48).gameObject.AddComponent<MetroModeGlyph>();glyph.mode=locked?4:1;glyph.color=selected?Color.white:GameUI.Cyan;glyph.raycastTarget=false;}
 public static void PageStructure(Transform p,string state){
  if(state=="Main"||state=="Title")return;
  Rule(p,75,155,1760,new Color(.1f,.35f,.9f,.45f));
  if(state=="Free"||state=="Playlists"){Card(p,"Library glass",45,225,670,725,new Color(.80f,.94f,1,.84f));Card(p,"Player glass",765,195,1070,755,new Color(.94f,.98f,1,.85f));}
  else if(state=="Legacy"){Card(p,"Record detail",1120,185,720,745,new Color(.9f,.97f,1,.85f));}
  else if(state=="Options"){Card(p,"Unified options surface",110,295,1690,470,new Color(.85f,.95f,1,.87f));}
  else if(state=="Credits"){Card(p,"Credits authors",110,225,800,685,new Color(.85f,.95f,1,.87f));Card(p,"Credits resources",1005,225,800,685,new Color(.9f,.94f,1,.85f));}
  else if(state=="Practice"){Card(p,"Practice controls",100,275,800,520,new Color(.88f,.97f,1,.86f));Card(p,"Practice hero",985,245,810,555,new Color(.7f,.88f,1,.67f));}
  else if(state=="Tutorial"){for(int i=0;i<3;i++)Card(p,"Tutorial chapter "+i,80+i*590,300,550,435,new Color(.87f,.96f,1,.88f));}
  else Card(p,"Content glass",90,225,1730,700,new Color(.85f,.95f,1,.65f));
 }
}
public sealed class PremiumPageEntrance:MonoBehaviour {
 CanvasGroup group;float age;Vector3 scale;
 void Awake(){group=GetComponent<CanvasGroup>();scale=transform.localScale;}
 void Update(){var flow=GameFlowController.Instance;float duration=flow&&flow.Saves.Data.options.reducedMotion?0:.32f;age+=Time.unscaledDeltaTime;float t=duration<=0?1:Mathf.Clamp01(age/duration);float ease=1-Mathf.Pow(1-t,3);group.alpha=ease;transform.localScale=scale*Mathf.Lerp(.975f,1,ease);if(t>=1)enabled=false;}
}
}
