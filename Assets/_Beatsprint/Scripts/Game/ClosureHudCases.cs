using System;using System.IO;using System.Linq;using System.Collections;using UnityEngine;using Beatsprint.Parkour;using TMPro;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator ClosureHudCases(){
  var store=new SaveService(Path.Combine(flow.Saves.DirectoryPath,"history-fixture"));var service=new ProgressionService(store);
  var old=store.Data.Record("Legacy_01");old.bestStyle=250;old.creditedNovas=5;old.completed=true;store.Data.earned=5;store.Save();
  var result=new GameResult{id="Legacy_01",mode=GameMode.Legacy,title="Original QA",artist="QA",victory=true,mastered=true,novas=8,totalNovas=8,deaths=0,attempts=1,seconds=60,style=400,rank="A+"};
  service.Complete(result);Need(store.Data.earned==8&&old.lastRun.mastered&&old.bestRank=="A+","history records canonical Mastered and credits only new NOVAS");
  service.Complete(result);Need(store.Data.earned==8&&old.attempts==1,"same result token cannot duplicate rewards or attempt history");
  var defeat=new GameResult{id="Legacy_01",mode=GameMode.Legacy,victory=false,deaths=2,attempts=3,novas=2,style=20};service.Complete(defeat);
  Need(old.lastRun.deaths==2&&!old.lastRun.victory&&old.bestStyle==400&&old.mastered&&old.bestNovas==8,"last defeat remains separate from best victory and Mastered");
  var loaded=new SaveService(store.DirectoryPath);var record=loaded.Data.Record("Legacy_01");Need(!loaded.ReadOnly&&record.lastRun.token==defeat.runToken&&record.totalDeaths==2&&record.attempts==4&&loaded.Data.earned==8,"additive schema3 history roundtrips without losing previous records");
  flow.Practice(12012,60,.3f,false);yield return Ready();var s=Session;s.SetPaused(true);yield return null;
  var scans=FindObjectsByType<CheckpointScanPresentation>();Need(scans.Length>0,"generated checkpoints use transverse scanner presentation");
  foreach(var scan in scans){var cp=scan.GetComponentInParent<ParkourCheckpoint>();Need(scan.Width>0&&scan.Width<=cp.GetComponent<BoxCollider>().size.x+.01f&&!scan.GetComponentInChildren<Collider>(),"scanner stays within existing activation width and adds no collider");}
  Need(FindAnyObjectByType<MusicPlayerHud>()&&FindObjectsByType<TMP_Text>().Any(t=>t.gameObject.name=="Text "+flow.Current.destination.Artist),"compact player displays actual destination artist");
  Need(FindObjectsByType<MetroModeGlyph>().Any(g=>g.name=="NOVAS icon"&&g.mode==1),"NOVAS counter has four-point star icon");
  s.SetPaused(false);while(!s.ControlsAllowed)yield return null;yield return null;yield return Capture095("Compact_Music_HUD");
  var checkpoint=FindObjectsByType<ParkourCheckpoint>().OrderBy(c=>c.index).First();Activate(s,checkpoint);yield return null;
  Need(checkpoint.GetComponentsInChildren<TMP_Text>().Any(t=>t.text=="CHECKPOINT ACTIVADO"),"real checkpoint activation confirms scanner visually");
  s.view.Snap(checkpoint.safeSpawn.eulerAngles.y);s.view.enabled=false;s.view.transform.position=checkpoint.safeSpawn.position+checkpoint.safeSpawn.rotation*new Vector3(2,2.6f,-5);s.view.transform.LookAt(checkpoint.safeSpawn.position+Vector3.up*.8f);yield return null;yield return Capture095("Checkpoint_Scanner");s.view.enabled=true;yield return Home();Need(errors==0,"HUD and history integration has no critical errors");
 }
}
}
