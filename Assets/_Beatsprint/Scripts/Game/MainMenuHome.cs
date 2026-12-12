using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace Beatsprint.Game {
public sealed partial class MainMenuUI {
 MainModeSelection mainSelection=>flow.MenuSelection;readonly Button[] modeCards=new Button[4];
 static readonly MenuDestination[] HomeModes={MenuDestination.Tutorial,MenuDestination.Legacy,MenuDestination.Practice,MenuDestination.Free};
 public MenuDestination SelectedMode=>mainSelection.Selected;
 public void SelectMode(MenuDestination mode){mainSelection.Select(mode);for(int i=0;i<modeCards.Length;i++)if(modeCards[i])modeCards[i].image.color=HomeModes[i]==mainSelection.Selected?GameUI.Lime:Color.white;}
 public void PlaySelectedMode()=>mainSelection.Play(this);
 public void ShowMain(){flow.HasSeenTitle=true;Begin("BEATSPRINT","Main");page.Find("Text BEATSPRINT").GetComponent<TMP_Text>().color=Color.white;GameUI.Text(page,"PARKOUR · MÚSICA · FLOW",80,150,1000,55,25,Color.white);
  GameUI.Button(page,"Opciones",1360,60,250,65,()=>Navigate(MenuDestination.Options),new Color(.73f,.92f,1));GameUI.Button(page,"Salir",1650,60,160,65,ConfirmExit,GameUI.Pink);
  PremiumUi.Card(page,"Hero crystal",65,245,650,585,new Color(.05f,.22f,.62f,.46f));PremiumUi.Card(page,"Hero plinth",150,745,480,75,new Color(.06f,.28f,.8f,.8f));
  BunnybotPortrait.Create(page,90,200,610,605);GameUI.Text(page,(System.Array.Find(flow.content.appearances,a=>a.id==flow.Saves.Data.equipped)?.title??"BUNNYBOT ORIGINAL").ToUpperInvariant(),130,815,550,55,31,Color.white);GameUI.Text(page,"NOVAS  "+flow.Saves.Data.Wallet,130,865,520,40,25,Color.white);GameUI.Button(page,"Personalizar",130,925,500,65,()=>Navigate(MenuDestination.Customize),GameUI.Pink);
  GameUI.Text(page,"ENCUENTRA TU FLOW",930,205,900,65,35);string[] names={"Tutorial","Legacy","Práctica","Mi música"};string[] descriptions={"Tu primer salto empieza aquí.","Corre. Colecciona. Supérate.","Perfecciona tu próximo movimiento.","Toda tu música, nuevos caminos."};
  for(int i=0;i<4;i++){int n=i;var b=GameUI.Button(page,names[i],1000,290+i*140,740,115,()=>SelectMode(HomeModes[n]),new Color(.85f,.96f,1));var glyph=GameUI.Rect(b.transform,"Mode symbol",20,18,80,80).gameObject.AddComponent<MetroModeGlyph>();glyph.mode=i;glyph.color=GameUI.Ink;glyph.raycastTarget=false;var text=b.GetComponentInChildren<TMP_Text>();text.alignment=TextAlignmentOptions.MidlineLeft;text.rectTransform.anchoredPosition=new Vector2(120,-5);text.rectTransform.sizeDelta=new Vector2(600,105);text.text="<b><size=36>"+names[i]+"</size></b>\n<size=23>"+descriptions[i]+"</size>";modeCards[i]=b;var focus=b.gameObject.AddComponent<MenuModeFocus>();focus.menu=this;focus.mode=HomeModes[i];}
  SelectMode(mainSelection.Selected);var wheel=page.gameObject.AddComponent<MainMenuWheel>();wheel.menu=this;wheel.cards=modeCards;GameUI.Button(page,"JUGAR  →",950,890,850,95,PlaySelectedMode,GameUI.Lime).name="Button Jugar";GameUI.Button(page,"Créditos",80,1010,220,45,()=>Navigate(MenuDestination.Credits),new Color(.7f,.9f,1));
 } void ConfirmExit(){Begin("¿SALIR DE BEATSPRINT?","ExitConfirm");GameUI.Text(page,"Tu progreso guardado se conservará.",220,360,1480,100,38);GameUI.Button(page,"Salir",220,600,700,85,flow.Exit,GameUI.Pink);GameUI.Button(page,"Cancelar",1000,600,700,85,Back,GameUI.Cyan);}
}
public sealed class MenuModeFocus:MonoBehaviour,UnityEngine.EventSystems.ISelectHandler {
 public MainMenuUI menu;public MenuDestination mode;
 public void OnSelect(UnityEngine.EventSystems.BaseEventData data){if(menu)menu.SelectMode(mode);}
}
}
