using System;
using TMPro;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public sealed class ParkourNovaInventory : MonoBehaviour {
 public ParkourSession session;public ParkourGraphRoute graph;public ParkourActionAudio audioFeedback;public ParkourNovaPickup[] pickups;public TMP_Text display;
 bool[] taken,saved;int lastRequired=-1,lastBonus=-1;ParkourRunState lastState;
 public int RequiredCount {get;private set;}public int BonusCount {get;private set;}
 public int RequiredTotal {get;private set;}public int BonusTotal {get;private set;}
 public event Action<int> Collected;
 // Optional tutorial reservation; ordinary modes have no predicate.
 public Func<int,bool> CollectionAllowed {get;set;}
 public int[] ExportCollectedIds(){var ids=new System.Collections.Generic.List<int>();for(int i=0;i<taken.Length;i++)if(taken[i])ids.Add(i);return ids.ToArray();}
 public void RestoreCollectedIds(int[] ids){if(session.Checkpoint.index<=0)throw new InvalidOperationException("Persistent NOVAS require a restored checkpoint.");Array.Clear(saved,0,saved.Length);foreach(int id in ids){if(id<0||id>=saved.Length)throw new InvalidOperationException("Saved NOVAS do not match recipe.");saved[id]=true;}Restore();}
 void Awake(){if(!session||!graph||!graph.Ready||pickups==null||pickups.Length!=graph.Data.novas.Count){Debug.LogError("Procedural parkour NOVAS have missing/inconsistent scene bindings.",this);enabled=false;return;}taken=new bool[pickups.Length];saved=new bool[taken.Length];foreach(var coin in graph.Data.novas){if(coin.optional)BonusTotal++;else RequiredTotal++;}}
 void OnEnable(){if(session){session.Respawned+=Restore;session.CheckpointActivated+=Checkpoint;}}
 void OnDisable(){if(session){session.Respawned-=Restore;session.CheckpointActivated-=Checkpoint;}}
 void Checkpoint(ParkourCheckpointSnapshot cp){Array.Copy(taken,saved,taken.Length);}
 void Restore(){if(taken==null)return;if(session.Checkpoint.index==0)Array.Clear(saved,0,saved.Length);Array.Copy(saved,taken,taken.Length);RequiredCount=BonusCount=0;for(int i=0;i<taken.Length;i++){pickups[i].gameObject.SetActive(!taken[i]);if(taken[i]){if(graph.Data.novas[i].optional)BonusCount++;else RequiredCount++;}}}
 public void Collect(int id){if(!session.ControlsAllowed||id<0||id>=taken.Length||taken[id]||(CollectionAllowed!=null&&!CollectionAllowed(id)))return;taken[id]=true;pickups[id].gameObject.SetActive(false);if(graph.Data.novas[id].optional)BonusCount++;else RequiredCount++;if(audioFeedback)audioFeedback.PlayCue(ParkourSound.NovaCollect);Collected?.Invoke(id);}
 void LateUpdate(){if(!display)return;if(lastRequired==RequiredCount&&lastBonus==BonusCount&&lastState==session.State)return;lastRequired=RequiredCount;lastBonus=BonusCount;lastState=session.State;display.text=$"NOVAS {RequiredCount}/{RequiredTotal}   BONUS {BonusCount}/{BonusTotal}"+(session.State==ParkourRunState.Finished?(RequiredCount==RequiredTotal?"\nALL REQUIRED COLLECTED":"\nFINISH — replay to collect more"):"");}
}
}
