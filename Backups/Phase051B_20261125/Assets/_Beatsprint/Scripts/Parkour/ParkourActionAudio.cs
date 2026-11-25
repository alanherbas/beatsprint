using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Parkour {
// Small source pool instead of unbounded PlayOneShot voices. No mixer asset authoring.
public sealed class ParkourActionAudio : MonoBehaviour {
 public RhythmActionEvaluator evaluator;public ParkourSession session;public ParkourRhythmFeelSettings settings;public AudioSource musicSource;
 AudioSource[] voices;readonly List<AudioClip> generated=new List<AudioClip>();AudioClip jump,land,slide,bounce,perfect;
 bool paused;public int Played {get;private set;}public int Dropped {get;private set;}
 float originalMusicVolume;bool capturedMusicGain;
 public int VoiceCount=>voices==null?0:voices.Length;
 void OnEnable(){if(evaluator)evaluator.Evaluated+=OnAction;if(session){session.Respawned+=ResetVoices;session.Died+=ResetVoices;session.Finished+=ResetVoices;}}
 void OnDisable(){if(evaluator)evaluator.Evaluated-=OnAction;if(session){session.Respawned-=ResetVoices;session.Died-=ResetVoices;session.Finished-=ResetVoices;}ResetVoices();if(capturedMusicGain && musicSource)musicSource.volume=originalMusicVolume;}
 void Start(){
  if(!settings||!session||!evaluator){Debug.LogError("Parkour SFX missing bindings.",this);enabled=false;return;}
  if(musicSource){originalMusicVolume=musicSource.volume;capturedMusicGain=true;}
  voices=new AudioSource[Mathf.Clamp(settings.maximumSimultaneousSfx,1,8)];for(int i=0;i<voices.Length;i++){var go=new GameObject("Pooled parkour SFX "+i);go.transform.SetParent(transform,false);var source=go.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.dopplerLevel=0;source.priority=180;voices[i]=source;}
  jump=Slot(settings.jumpSfx,520,860,.09f);land=Slot(settings.landingSfx,180,95,.11f);slide=Slot(settings.slideSfx,290,160,.13f);bounce=Slot(settings.bounceSfx,400,1100,.13f);perfect=Slot(settings.perfectSfx,1050,1450,.07f);
 }
 AudioClip Slot(AudioClip supplied,float from,float to,float length){
  if(supplied||!settings.synthesizeMissingSfx)return supplied;const int rate=22050;int count=Mathf.CeilToInt(length*rate);var pcm=new float[count];double phase=0;
  for(int i=0;i<count;i++){float seconds=(float)i/rate,t=seconds/length;phase+=Mathf.Lerp(from,to,t)*System.Math.PI*2/rate;float fade=Mathf.Min(1,seconds/.005f)*Mathf.Min(1,(length-seconds)/.005f);pcm[i]=(float)System.Math.Sin(phase)*fade*(1-t)*(1-t)*.3f;}
  var clip=AudioClip.Create("Original parkour chirp "+from,count,1,rate,false);clip.SetData(pcm,0);generated.Add(clip);return clip;
 }
 void Play(AudioClip clip,float gain){if(!clip||voices==null)return;foreach(var voice in voices)if(!voice.isPlaying){voice.clip=clip;voice.volume=Mathf.Clamp01(gain);voice.pitch=1;voice.Play();Played++;return;}Dropped++;}
 void OnAction(ParkourRhythmResult action){
  if(!settings||!session||session.Paused||!session.ControlsAllowed)return;AudioClip clip=action.action==ParkourRhythmAction.Jump?jump:action.action==ParkourRhythmAction.Slide?slide:action.action==ParkourRhythmAction.Bounce?bounce:land;
  Play(clip,settings.sfxVolume*Mathf.Clamp(action.magnitude,.5f,1.2f));if(action.grade==ParkourRhythmGrade.Perfect)Play(perfect,settings.rhythmFeedbackVolume);
 }
 public void ResetVoices(){if(voices!=null)foreach(var voice in voices)voice.Stop();paused=false;}
 void Update(){if(!settings||!session)return;if(musicSource)musicSource.volume=Mathf.Clamp01(settings.musicVolume);
  bool shouldPause=session.Paused || (!session.ControlsAllowed && session.State==ParkourRunState.Countdown);
  if(shouldPause==paused)return;paused=shouldPause;if(voices!=null)foreach(var voice in voices){if(paused)voice.Pause();else voice.UnPause();}
 }
 void OnDestroy(){foreach(var clip in generated)if(clip)Destroy(clip);}
}
}
