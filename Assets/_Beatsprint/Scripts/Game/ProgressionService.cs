using System;
namespace Beatsprint.Game {
[Serializable]public sealed class GameResult {public string id,title,rank;public GameMode mode;public bool victory,provisional,mastered;public float seconds;public int deaths,attempts,novas,totalNovas,style,reward;}
public sealed class ProgressionService {
 readonly SaveService save;public ProgressionService(SaveService value){save=value;}
 public bool Unlocked(GameLevel level){if(level.mode==GameMode.Tutorial&&level.continuousTutorial)return true;if(level.mode==GameMode.Tutorial)return level.number<=1||save.Data.Record("Tutorial_"+(level.number-1)).completed;if(level.mode!=GameMode.Legacy)return true;if(!save.Data.Record("FirstFlow").completed&&!save.Data.Record("Tutorial_4").completed)return false;if(level.number==1)return true;var previous=save.Data.Record("Legacy_"+(level.number-1).ToString("00"));return previous.completed||!level.OfficialAudio&&save.Data.Record("Legacy_"+(level.number-1).ToString("00")+".preview").previewCompleted;}
 public string Requirement(GameLevel l)=>l.mode==GameMode.Tutorial?"Completa la lección anterior":"Completa el tutorial y el Legacy anterior (la prueba provisional desbloquea la siguiente prueba).";
 public void Complete(GameResult result){if(!result.victory)return;var r=save.Data.Record(result.id);if(result.provisional&&result.mode==GameMode.Legacy){r.previewCompleted=true;r.previewMastered|=result.mastered;r.previewBestStyle=Math.Max(r.previewBestStyle,result.style);r.bestNovas=Math.Max(r.bestNovas,result.novas);r.attempts+=Math.Max(1,result.attempts);if(r.bestSeconds<=0||result.seconds<r.bestSeconds)r.bestSeconds=result.seconds;result.reward=0;}else{
  r.completed=true;r.mastered|=result.mastered;r.bestStyle=Math.Max(r.bestStyle,result.style);r.bestNovas=Math.Max(r.bestNovas,result.novas);if(r.bestSeconds<=0||result.seconds<r.bestSeconds)r.bestSeconds=result.seconds;if(!string.IsNullOrEmpty(result.rank)&&(string.IsNullOrEmpty(r.bestRank)||RankOrder(result.rank)>RankOrder(r.bestRank)))r.bestRank=result.rank;
  if(result.mode==GameMode.Legacy||result.mode==GameMode.Tutorial){int reward=Math.Max(0,result.novas-r.creditedNovas);save.Data.earned+=reward;r.creditedNovas=Math.Max(r.creditedNovas,result.novas);result.reward=reward;}
 }save.Save();}
 public bool Purchase(string id,int price){if(save.ReadOnly)return false;if(save.Data.owned.Contains(id))return true;if(price<0||id=="acid"&&price==0||save.Data.Wallet<price)return false;save.Data.spent+=price;save.Data.owned.Add(id);if(save.Save())return true;save.Data.spent-=price;save.Data.owned.Remove(id);return false;}
 static int RankOrder(string rank)=>rank=="S"?4:rank=="A"?3:rank=="B"?2:rank=="C"?1:0;
 public bool Equip(string id){if(save.ReadOnly||!save.Data.owned.Contains(id))return false;string previous=save.Data.equipped;save.Data.equipped=id;if(save.Save())return true;save.Data.equipped=previous;return false;}
}
}
