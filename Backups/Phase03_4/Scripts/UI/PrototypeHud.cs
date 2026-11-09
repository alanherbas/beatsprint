using UnityEngine;
using TMPro;
namespace Beatsprint {
public sealed class PrototypeHud : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 [SerializeField] BeatClock beat;
 [SerializeField] TMP_Text stats,message;
 [SerializeField] UnityEngine.UI.Image pulse,fade;
 [SerializeField] UnityEngine.UI.Button restart;
 public void Configure(PrototypeRun r,BeatClock b,TMP_Text s,TMP_Text m,UnityEngine.UI.Image p,UnityEngine.UI.Image f,UnityEngine.UI.Button button) { run=r; beat=b; stats=s; message=m; pulse=p; fade=f; restart=button; }
 void Start() { if(restart && run) restart.onClick.AddListener(run.Restart); }
 void Update() {
  if(!run || !stats || !message) return;
  stats.text=$"BEATSPRINT  /  PHASE 01\nNOVAS {run.Novas:00}/{run.TotalNovas:00}     ATTEMPT #{run.Attempt}     DEATHS {run.Deaths}\nCOURSE {run.Progress:P0}";
  message.text=run.Paused?"PAUSED\nESC to resume":run.State==PrototypeRun.RunState.Countdown?$"READY?\n{Mathf.CeilToInt(run.Timer)}":run.State==PrototypeRun.RunState.Won?$"SPRINT COMPLETE!\n{run.Novas}/{run.TotalNovas} NOVAS":run.State==PrototypeRun.RunState.Dying?"POP!  TRY AGAIN":"";
  if(restart) restart.gameObject.SetActive(run.State==PrototypeRun.RunState.Won && !run.Paused);
  if(pulse && beat) pulse.color=Color.Lerp(new Color(.08f,.18f,.4f),Color.cyan,run.IsRunning?beat.Pulse:0);
  if(fade) fade.color=new Color(1,.1f,.5f,run.DeathFade*.85f);
 }
}}
