using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class MainMenuUI {
 void ShowDemoLegacy(int selected){Begin("LEGACY","Legacy");LegacyButtons=0;var levels=flow.content.catalog.legacy;for(int i=0;i<levels.Length;i++){int n=i;var level=levels[i];bool offered=DemoBuildProfile.CanOffer(level);bool unlockedTile=offered&&flow.Progression.Unlocked(level);var record=flow.Saves.Data.Record(level.id+(DemoPackage.HasLegacy(level.number)?"":".preview"));string label=level.number.ToString("00")+"\n"+(!offered?"Bloqueado · Próximamente":!unlockedTile?"Bloqueado":(record.mastered||record.previewMastered)?"MASTERED":"NOVAS "+record.bestNovas);var tile=GameUI.Button(page,label,70+i%3*335,190+i/3*142,310,120,()=>ShowLegacy(n),i==selected?GameUI.Lime:unlockedTile?Color.white:new Color(.75f,.82f,.88f));PremiumUi.StyleLevel(tile,i+1,!unlockedTile,i==selected,!offered);LegacyButtons++;}
  var item=levels[Mathf.Clamp(selected,0,levels.Length-1)];bool available=DemoBuildProfile.CanOffer(item);bool unlocked=flow.Progression.Unlocked(item);if(available&&unlocked)flow.PreviewLegacy(item);else flow.StopEditPreview();
  GameUI.Text(page,"Legacy "+item.number.ToString("00"),1160,210,650,65,44);
  if(!AlbumCoverImage.Draw(page,AlbumCoverImage.PackagedPath(item.number),false,1350,290,250))AlbumArtwork.Draw(page,1160,290,650,250);
  var track=DemoPackage.Entry(item.number);var title=GameUI.Text(page,available?(track?.title??"freak_it · Audio de desarrollo"):"Próximamente",1160,555,650,65,32);title.fontStyle=TMPro.FontStyles.Bold;
  GameUI.Text(page,available?(track?.artist??"Audio de desarrollo"):"",1160,625,650,42,26);
  PreviewNowPlaying.Create(page,1160,675,650);
  var recordDetail=flow.Saves.Data.Record(item.id+(DemoPackage.HasLegacy(item.number)?"":".preview"));
  string state=!available?"Próximamente":!unlocked?"Bloqueado · Completa el tutorial y el nivel anterior.":recordDetail.mastered||recordDetail.previewMastered?"MASTERED · NOVAS "+recordDetail.bestNovas:recordDetail.completed||recordDetail.previewCompleted?"Completado · Mejor estilo "+Mathf.Max(recordDetail.bestStyle,recordDetail.previewBestStyle):"Pendiente · Llega a la meta antes de que acabe la canción.";
  if(recordDetail.completed||recordDetail.previewCompleted){int total=recordDetail.bestTotalNovas>0?recordDetail.bestTotalNovas:recordDetail.lastRun?.totalNovas??0;state+="\n<b>Mejor:</b> NOVAS "+recordDetail.bestNovas+" / "+(total>0?total.ToString():"—")+" · STYLE "+Mathf.Max(recordDetail.bestStyle,recordDetail.previewBestStyle)+" · "+recordDetail.bestRank;if(recordDetail.lastRun!=null)state+="\nÚltima: "+(recordDetail.lastRun.victory?"Completado":"No completado")+" · STYLE "+recordDetail.lastRun.style;}GameUI.Text(page,state,1160,735,650,95,21);var play=GameUI.Button(page,available?"Jugar":"Próximamente",1160,850,650,80,()=>flow.Launch(item,true),available?GameUI.Cyan:Color.white);play.interactable=available&&unlocked;
 }
}
}
