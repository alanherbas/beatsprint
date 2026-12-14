using TMPro;using UnityEngine;using UnityEngine.UI;using UnityEngine.EventSystems;using UnityEngine.InputSystem;
namespace Beatsprint.Game {
public sealed class LevelLoadingPresentation:MonoBehaviour {
 static readonly string[] Tips=new[]{"Mantén Espacio para llegar más lejos.","Recoge todas las NOVAS para buscar Mastered.","La barrera avanza: corre y aprovecha tus pausas.","Puedes mirar atrás sin dejar de moverte.","El ritmo da estilo. Tú decides cuándo saltar."};GameFlowController flow;Canvas canvas;TMP_Text label,tip;RectTransform orbit;Button cancel;float age;GameObject previousFocus;
 void Awake(){flow=GetComponent<GameFlowController>();}
 void Update(){if(!flow||!flow.PreparingLevel){Close();return;}if(!canvas)Build();age+=Time.unscaledDeltaTime;if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)flow.CancelPreparation();
  if(label)label.text=flow.Status;if(tip)tip.text=Tips[(int)(age/4)%5];if(orbit)orbit.localRotation=Quaternion.Euler(0,0,-age*55);if(cancel)cancel.interactable=flow.CanCancelPreparation;
 }
 void Build(){age=0;canvas=GameUI.Canvas("Preparing your flow",280);var panel=GameUI.Panel(canvas.transform,"Loading",GameUI.Paper);GameUI.Decorate(panel.transform);PremiumUi.Heading(GameUI.Text(panel.transform,"BEATSPRINT",120,90,1600,100,65));PremiumUi.Card(panel.transform,"Loading song glass",90,280,1710,450,new Color(.83f,.94f,1,.88f));var context=flow.PreparingDestination;if(!AlbumCoverImage.Draw(panel.transform,context?.CoverPath??context?.AudioPath,string.IsNullOrEmpty(context?.CoverPath),1370,335,280))AlbumArtwork.Draw(panel.transform,1330,355,350,280);
  GameUI.Text(panel.transform,context?.Title??"Tu próximo recorrido",125,340,1120,150,48);GameUI.Text(panel.transform,context?.Artist??"",130,510,1100,70,29);
  label=GameUI.Text(panel.transform,"Preparando canción…",130,650,1500,70,32);tip=GameUI.Text(panel.transform,"Tu música marca el camino.",130,775,1500,70,27);
  orbit=GameUI.Rect(panel.transform,"Loading orbit",1650,650,75,75);var image=orbit.gameObject.AddComponent<Image>();image.sprite=GameUI.RoundedSprite;image.color=GameUI.Cyan;image.raycastTarget=false;
  cancel=GameUI.Button(panel.transform,"Cancelar",130,900,430,70,flow.CancelPreparation,GameUI.Pink);if(EventSystem.current){previousFocus=EventSystem.current.currentSelectedGameObject;EventSystem.current.SetSelectedGameObject(cancel.gameObject);}
 }
 void Close(){if(!canvas)return;if(EventSystem.current&&EventSystem.current.currentSelectedGameObject&&EventSystem.current.currentSelectedGameObject.transform.IsChildOf(canvas.transform))EventSystem.current.SetSelectedGameObject(previousFocus&&previousFocus.activeInHierarchy?previousFocus:null);Destroy(canvas.gameObject);canvas=null;previousFocus=null;}
 void OnDestroy(){Close();}
}
public sealed partial class GameFlowController {
 public bool PreparingLevel {get;private set;}public bool CanCancelPreparation {get;private set;}
 bool preparationCancelled;
 public void CancelPreparation(){if(CanCancelPreparation){preparationCancelled=true;Status="Cancelando…";}}
 bool AbandonPreparation(){if(!preparationCancelled)return false;StopEditPreview();ReleaseAudio();Current=null;Busy=PreparingLevel=CanCancelPreparation=false;Status="Preparación cancelada";return true;}
 public void CompleteLevelPresentation(){PreparingLevel=CanCancelPreparation=false;}
}
}
