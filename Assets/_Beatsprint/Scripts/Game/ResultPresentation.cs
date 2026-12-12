using UnityEngine;using UnityEngine.UI;
namespace Beatsprint.Game {
public static class ResultPresentation {
 static void Card(Transform parent,string label,string value,float x,float y,float width,Color accent){var root=PremiumUi.Card(parent,"Result "+label,x,y,width,150,new Color(.035f,.18f,.48f,.94f)).rectTransform;GameUI.Text(root,label,25,18,width-50,40,25,Color.white);GameUI.Text(root,value,25,65,width-50,65,46,GameUI.Cyan);}
 public static void Draw(Transform panel,GameResult result,bool victory,string reason,int best){GameUI.Decorate(panel);PremiumUi.Card(panel,"Result hero",70,255,440,480,new Color(.6f,.85f,1,.65f));BunnybotPortrait.Create(panel,95,240,400,490,victory?"Victory":"Defeat");GameUI.Text(panel,victory?"¡FLOW COMPLETO!":"VUELVE A INTENTARLO",570,110,1210,110,66);var context=GameFlowController.Instance.Current;string artwork=context?.mode==GameMode.Legacy?AlbumCoverImage.PackagedPath(context.level.number):DemoPackage.CoverFor(context?.song)??context?.song?.path;bool hasCover=AlbumCoverImage.Draw(panel,artwork,context?.mode!=GameMode.Legacy&&DemoPackage.CoverFor(context?.song)==null,1570,235,160);GameUI.Text(panel,result.title,575,240,hasCover?960:1160,95,37);
  GameUI.Text(panel,result.artist??context?.track?.Artist??"",575,337,750,45,28,GameUI.Ink);if(!string.IsNullOrEmpty(result.rank))GameUI.Text(panel,"RANGO "+result.rank,1340,350,205,60,36,GameUI.Ink);
  if(!victory)GameUI.Text(panel,reason=="MUSIC TIME EXPIRED"?"Se acabó el tiempo. Tu próximo intento empieza aquí.":"Respira, encuentra tu ritmo y vuelve a correr.",575,385,740,45,24);
  Card(panel,"NOVAS",result.novas+" / "+result.totalNovas,570,440,350,GameUI.Ink);Card(panel,"ESTILO",result.style.ToString(),950,440,350,GameUI.Ink);Card(panel,result.mastered?"MASTERED":"TIEMPO",result.mastered?"¡Todo reunido!":result.seconds.ToString("0.0")+" s",1330,440,400,GameUI.Ink);
  GameUI.Text(panel,"Intentos  "+result.attempts+"     ·     Muertes  "+result.deaths+"     ·     Mejor estilo  "+best,575,645,1150,60,26);if(result.reward>0)GameUI.Text(panel,"+ "+result.reward+" NOVAS",575,710,1150,50,30);
 }
}
}
