using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 public double MenuStartupSeconds {get;private set;}=-1;double menuStartupEpoch;AudioSource shellSource;AudioClip shellClip;GameResult shellResult;
 public bool VictoryPresentationActive {get;set;}
 bool shellSuspended,shellPreviewPreparing,arrivalCue,arrivalEnding;float previewBpm,previewOffset,previewTimeBase;bool applicationFocused=true;
 public void BeginArrivalCue(){StopEditPreview();StopShellAudio();arrivalEnding=false;arrivalCue=true;}
 public void EndArrivalCue(float countdownSeconds=0){float tail=shellSource&&shellSource.clip?Mathf.Max(0,shellSource.clip.length-shellSource.time):0;if(shellSource&&shellSource.isPlaying&&tail+.1f<countdownSeconds){arrivalEnding=true;return;}arrivalCue=arrivalEnding=false;StopShellAudio();}
 double fallbackBeatEpoch;
 public double PresentationBeat {
  get {
   if(editSource&&editSource.isPlaying&&previewBpm>0)return (previewTimeBase+(double)editSource.timeSamples/editSource.clip.frequency-previewOffset)*previewBpm/60;
   var profile=ShellAudioProfile.Current;
   if(shellSource&&shellSource.isPlaying&&shellClip==profile.menu)return ((double)shellSource.timeSamples/shellClip.frequency-profile.menuOffsetSeconds)*profile.menuBpm/60;
   return (Time.unscaledTimeAsDouble-fallbackBeatEpoch)*ArtPresentationSettings.Current.menuBpm/60;
  }
 }
 System.Collections.IEnumerator QuietShell(int generation=-1){shellPreviewPreparing=true;try{while(shellSource&&shellSource.isPlaying&&shellSource.volume>.001f){if(generation>=0&&generation!=previewGeneration)yield break;yield return null;}}finally{if(generation<0||generation==previewGeneration)shellPreviewPreparing=false;}}
 void SetPreviewRhythm(float bpm,float offset,float timeBase){previewBpm=bpm;previewOffset=offset;previewTimeBase=timeBase;}
 void StopShellAudio(){if(shellSource)shellSource.Stop();shellClip=null;shellResult=null;shellSuspended=false;}
 void LateUpdate(){
  if(Saves==null)return;if(PreparingLevel&&editSource&&editSource.isPlaying)editSource.volume=Mathf.MoveTowards(editSource.volume,Saves.Data.options.music*.45f,Time.unscaledDeltaTime*2);
  var profile=ShellAudioProfile.Current;
  if(arrivalEnding&&(!shellSource||!shellSource.isPlaying))arrivalCue=arrivalEnding=false;
  bool game=SceneManager.GetActiveScene().name=="Beatsprint_Game";
  bool preview=MusicCalibrationScreen.Active||ChoicePreviewSongId!=null||shellPreviewPreparing||EditPreviewLoading||EditPreviewPlaying||editPaused;
  var result=game?LastResult:null;
  AudioClip wanted=!applicationFocused?null:arrivalCue?profile.intro:PreparingLevel||VictoryPresentationActive||game&&result==null?null:result!=null?(result.victory?profile.victory:profile.defeat):profile.menu;
  // Stop before gameplay can schedule its track; fade only within the shell.
  if(!wanted){StopShellAudio();return;}
  if(!shellSource){var child=new GameObject("Menu and results audio");child.transform.SetParent(transform,false);shellSource=child.AddComponent<AudioSource>();shellSource.playOnAwake=false;shellSource.spatialBlend=0;shellSource.dopplerLevel=0;}
  if(shellClip!=wanted||shellResult!=result){shellSource.Stop();shellClip=wanted;shellResult=result;shellSource.clip=wanted;shellSource.loop=!arrivalCue&&(result==null||(result.victory?profile.victoryLoop:profile.defeatLoop));shellSource.volume=0;shellSuspended=false;if(!preview)shellSource.Play();else shellSuspended=true;}
  float target=preview?0:Saves.Data.options.music*(arrivalCue?profile.introGain:result==null?Mathf.Clamp01(profile.menuGain*Mathf.Pow(10,profile.menuGainDb/20)):profile.resultGain);
  // Preview owns audibility exclusively; remember the menu cursor while suspended.
  if(preview){shellSource.volume=Mathf.MoveTowards(shellSource.volume,0,Time.unscaledDeltaTime/Mathf.Max(.1f,profile.fadeSeconds));if(shellSource.volume<=.001f){if(shellSource.isPlaying)shellSource.Pause();shellSuspended=true;}}
  else {if(shellSuspended){shellSource.UnPause();if(!shellSource.isPlaying)shellSource.Play();shellSuspended=false;}shellSource.volume=Mathf.MoveTowards(shellSource.volume,target,Time.unscaledDeltaTime/Mathf.Max(.1f,profile.fadeSeconds));if(wanted==profile.menu&&shellSource.isPlaying&&shellSource.volume>.001f&&MenuStartupSeconds<0)MenuStartupSeconds=Time.realtimeSinceStartupAsDouble-menuStartupEpoch;}
 }
}
}
