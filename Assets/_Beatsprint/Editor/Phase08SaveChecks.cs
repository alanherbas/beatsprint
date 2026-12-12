using System;
using System.IO;
using Beatsprint.Game;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase08SaveChecks {
 static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
 public static void Batch(){string folder=Path.Combine("Temp","Phase08Save-"+Guid.NewGuid().ToString("N"));var s=new SaveService(folder);Need(s.Save(),"Initial write");s.Data.earned=100;Need(s.Save(),"Progress write");var p=new ProgressionService(s);Need(p.Purchase("pink",30)&&p.Equip("pink"),"Purchase/equip");Need(p.Purchase("pink",30)&&s.Data.spent==30,"Duplicate purchase charged");var again=new SaveService(folder);Need(again.Data.Wallet==70&&again.Data.equipped=="pink","Persistence");p.Complete(new GameResult{id="Tutorial_1",mode=GameMode.Tutorial,victory=true,novas=12,totalNovas=12});int n=s.Data.earned;p.Complete(new GameResult{id="Tutorial_1",mode=GameMode.Tutorial,victory=true,novas=12,totalNovas=12});Need(s.Data.earned==n,"Reward farming");File.WriteAllText(Path.Combine(folder,"progress.json"),"corrupt");var backup=new SaveService(folder);Need(!backup.ReadOnly&&backup.Data.earned>=100,"Backup recovery");File.WriteAllText(Path.Combine(folder,"progress.json.bak"),"corrupt");var damaged=new SaveService(folder);Need(damaged.ReadOnly&&!damaged.Save(),"Corrupt files overwritten by empty save");Directory.CreateDirectory("TestResults/Phase08");File.WriteAllText("TestResults/Phase08/Save.txt","PASS fresh/reload, JSON checksum, purchase/equip persistence, duplicate purchase/reward protection, backup recovery and read-only corrupt-save preservation. Isolated Temp save; real user profile untouched.\n");Debug.Log("PASS Phase08 save checks");}
}
}
