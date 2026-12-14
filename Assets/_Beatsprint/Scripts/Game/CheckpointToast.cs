using UnityEngine;using UnityEngine.UI;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed class CheckpointToast:MonoBehaviour {
 ParkourSession session;CanvasGroup group;float age=10;
 public void Bind(ParkourSession value){session=value;var rect=GameUI.Rect(transform,"Checkpoint confirmation",0,0,470,64);rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-115);var image=rect.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.type=Image.Type.Sliced;image.material=PremiumUi.Glass;image.color=new Color(.03f,.25f,.5f,.82f);image.raycastTarget=false;var rim=rect.gameObject.AddComponent<Outline>();rim.effectColor=GameUI.Cyan;rim.effectDistance=new Vector2(1,-1);var label=GameUI.Text(rect,"CHECKPOINT ACTIVADO",18,10,434,44,25,Color.white);label.fontStyle=TMPro.FontStyles.Bold;label.alignment=TMPro.TextAlignmentOptions.Center;group=rect.gameObject.AddComponent<CanvasGroup>();group.alpha=0;group.blocksRaycasts=false;session.CheckpointActivated+=Activated;}
 void Activated(ParkourCheckpointSnapshot snapshot){age=0;}
 void Update(){if(!group)return;age+=Time.unscaledDeltaTime;group.alpha=Mathf.Min(Mathf.Clamp01(age/.15f),Mathf.Clamp01((2.2f-age)/.4f));}
 void OnDestroy(){if(session)session.CheckpointActivated-=Activated;}
}
}
