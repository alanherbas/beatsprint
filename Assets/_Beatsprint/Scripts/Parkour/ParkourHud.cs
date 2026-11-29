using TMPro;
using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourHud : MonoBehaviour {
 public ParkourSession session;public ParkourMotor motor;public ChaseZoneController chase;public ParkourProgress progress;public RhythmActionEvaluator rhythm;
 public TMP_Text stats,message,controls;public UnityEngine.UI.Image leadBar;
 float nextRefresh;
 void Start() {controls.text="WASD  mover / retroceder   RATON  camara   ESPACIO  salto libre\nSHIFT  sprint   CTRL / C  agacharse / slide   W / ESPACIO  subir borde\nS / CTRL  soltar borde   ESC  pausa   R  nueva partida al ganar";}
 void Update() {
  if(!session||!stats||!message) return;
  if(Time.unscaledTime<nextRefresh) return;nextRefresh=Time.unscaledTime+.08f;
  float lead=chase.Lead;bool danger=session.ControlsAllowed && session.settings.enableChaseZone && lead<session.settings.warningDistance;
  stats.text=$"BEATSPRINT 2.0 / PARKOUR\n{motor.State}   {motor.Speed:F1} m/s   RUTA {Mathf.Clamp01(progress.Distance/progress.route.Length):P0}\nBARRERA {chase.FrontierDirection} {lead:F1}m/{chase.SecondsOfLead:F1}s   CP {session.Checkpoint.index}   INT {session.Attempts}\nBPM {session.clock.Bpm:F0}   MUSICA {session.clock.MusicTime:F1}s   precision opcional {rhythm.LastError*1000:F0} ms";
  message.text=session.Paused?"PAUSA / ESC":session.State==ParkourRunState.Countdown?$"PREPARATE  {Mathf.CeilToInt((float)session.clock.CountdownRemaining)}":session.State==ParkourRunState.Dying?"REINTENTO / "+session.DeathReason:session.State==ParkourRunState.Finished?"PARKOUR COMPLETADO / R para volver a empezar":session.State==ParkourRunState.GameOver?"GAME OVER / R reinicio completo":danger?"LA BARRERA SE ACERCA":"";
  if(leadBar){leadBar.fillAmount=Mathf.Clamp01(lead/(session.settings.initialLeadDistance*2));leadBar.color=lead<session.settings.dangerDistance?new Color(1,.1f,.35f):danger?Color.yellow:Color.cyan;}
 }
}
}
