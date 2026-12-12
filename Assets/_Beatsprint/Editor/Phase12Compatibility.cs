using System;using System.IO;using Beatsprint.Game;using UnityEditor;using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase12Compatibility {
 [Serializable]sealed class Envelope {public int schema=1;public string payload,checksum;}
 public static void Verify(){
  const string payload="{\"schema\":3,\"playlists\":[],\"tutorialLearned\":[],\"tutorialStage\":3,\"tutorialCollectedIds\":[],\"levels\":[{\"id\":\"FirstFlow\",\"completed\":true}],\"library\":[],\"owned\":[\"bunnybot\",\"bubblegum\"],\"equipped\":\"bubblegum\",\"earned\":60,\"spent\":30,\"options\":{\"music\":0.4,\"sfx\":0.5,\"sensitivity\":0.12,\"uiScale\":1,\"contextHints\":true,\"reducedMotion\":false,\"fullscreen\":false,\"width\":1366,\"height\":768,\"quality\":2,\"language\":\"es\"}}";
  string folder="TestResults/Phase12/EditorCompatibility/profile";Directory.CreateDirectory(folder);File.WriteAllText(folder+"/progress.json",JsonUtility.ToJson(new Envelope{payload=payload,checksum=SaveService.Hash(payload)}));
  var saves=new SaveService(folder);if(saves.ReadOnly||saves.Data.Wallet!=30||saves.Data.equipped!="bubblegum"||saves.Data.tutorialStage!=3||!saves.Data.Record("FirstFlow").completed||Mathf.Abs(saves.Data.options.music-.4f)>.001f||Mathf.Abs(saves.Data.options.visualIntensity-.75f)>.001f)throw new InvalidOperationException("Existing schema3 compatibility failed. intensity="+saves.Data.options.visualIntensity);
  if(!saves.Save()||new SaveService(folder).Data.equipped!="bubblegum")throw new InvalidOperationException("Existing cosmetic ownership must survive new presentation.");
  var prefab=Resources.Load<GameObject>("Characters/BunnybotOriginal");var surface=prefab?prefab.GetComponentInChildren<SkinnedMeshRenderer>():null;if(!surface||surface.sharedMesh.GetBlendShapeIndex("Blink")<0)throw new InvalidOperationException("The facial Blink channel is not addressable by the presentation driver.");
  File.WriteAllText("TestResults/Phase12/EditorCompatibility/Report.txt","PASS old schema3 without art fields loads intensity=.75; tutorial completed, wallet=30, equipped=bubblegum and music=.4 preserved; save/reload succeeds.\nPASS actual imported facial channel Blink index="+surface.sharedMesh.GetBlendShapeIndex("Blink")+".\nEditor import and compatibility checks only; no claim of Editor Play Mode.");
 }
}
}
