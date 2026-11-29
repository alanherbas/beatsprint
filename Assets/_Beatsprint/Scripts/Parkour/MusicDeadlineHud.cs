using TMPro;
using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class MusicDeadlineHud : MonoBehaviour {
 public MusicDeadlineController deadline;public TMP_Text label;
 void LateUpdate(){if(!deadline||!label)return;var session=deadline.session;if(!deadline.Enabled){label.text="";return;}
  if(session.State==ParkourRunState.GameOver){label.text="GAME OVER — "+session.DeathReason+"\nR: RESTART FROM BEGINNING";label.color=new Color(1,.5f,.2f);return;}
  if(session.State!=ParkourRunState.Active||!deadline.showMusicTimeRemaining){label.text="";return;}
  double time=session.clock.MusicTime;bool grace=time>=deadline.MusicDuration;label.color=grace?new Color(1,.75f,.15f):Color.white;
  string context=session.motor.advanced?session.motor.advanced.Context:"";
  label.text=grace?$"MUSIC ENDED — FINISH IN {System.Math.Ceiling(deadline.Remaining):F0}\n{context}":$"MUSIC {System.Math.Max(0,deadline.MusicDuration-time):F1}s\n{context}";
 }
}
}
