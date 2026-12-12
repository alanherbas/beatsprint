using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourSound { Jump,LandSoft,LandHard,Slide,LedgeGrab,Climb,Bounce,Perfect,Good,NovaCollect,Checkpoint,Death }
public enum ParkourAudioChannel { Gameplay,Rhythm,UI }
// Shared bounded voice budget, four gain layers including the existing music source.
public sealed class ParkourActionAudio : MonoBehaviour {
 public RhythmActionEvaluator evaluator;public ParkourSession session;public ParkourRhythmFeelSettings settings;public AudioSource musicSource;
 AudioSource[] voices;AudioClip[] clips;float[] voiceLevels;ParkourAudioChannel[] channels;
 readonly int[] lastFrame=new int[12];readonly double[] lastTime=new double[12];
 bool paused,capturedMusicGain;float originalMusicVolume;
 public float MusicPresentationGain {get;set;}=1;
 public int Played {get;private set;}public int Suppressed {get;private set;}public int CapacityRejected {get;private set;}
 public int Dropped=>Suppressed+CapacityRejected;
 public int VoiceCount=>voices==null?0:voices.Length;
 public int ActiveVoiceCount {get{int count=0;if(voices!=null)foreach(var voice in voices)if(voice.isPlaying)count++;return count;}}
 public ParkourSound LastCue {get;private set;}
 public event Action<ParkourSound> CuePlayed;
 void OnEnable(){if(evaluator)evaluator.Evaluated+=OnAction;if(session){session.Respawned+=ResetVoices;session.Died+=OnDeath;session.Finished+=ResetVoices;session.GameOver+=ResetVoices;session.CheckpointActivated+=OnCheckpoint;}}
 void OnDisable(){if(evaluator)evaluator.Evaluated-=OnAction;if(session){session.Respawned-=ResetVoices;session.Died-=OnDeath;session.Finished-=ResetVoices;session.GameOver-=ResetVoices;session.CheckpointActivated-=OnCheckpoint;}ResetVoices();if(capturedMusicGain&&musicSource)musicSource.volume=originalMusicVolume;}
 void Start(){
  if(!settings||!session||!evaluator){Debug.LogError("Parkour SFX missing bindings.",this);enabled=false;return;}
  if(musicSource){originalMusicVolume=musicSource.volume;capturedMusicGain=true;}
  voices=new AudioSource[Mathf.Clamp(settings.maximumSimultaneousSfx,1,8)];voiceLevels=new float[voices.Length];channels=new ParkourAudioChannel[voices.Length];
  for(int i=0;i<voices.Length;i++){var go=new GameObject("Pooled parkour SFX "+i);go.transform.SetParent(transform,false);var voice=go.AddComponent<AudioSource>();voice.playOnAwake=false;voice.spatialBlend=0;voice.dopplerLevel=0;voice.priority=128;voice.mute=false;voices[i]=voice;}
  clips=new[]{settings.jumpSfx,settings.landingSfx,settings.landHardSfx,settings.slideSfx,settings.ledgeGrabSfx,settings.climbSfx,settings.bounceSfx,settings.perfectSfx,settings.goodSfx,settings.novaCollectSfx,settings.checkpointSfx,settings.deathSfx};
  for(int i=0;i<clips.Length;i++)if(!clips[i])Debug.LogWarning("BEATSPRINT missing assigned parkour SFX: "+(ParkourSound)i+". Apply Phase05.1b audio setup.",this);
  ResetVoices();
 }
 void OnAction(ParkourRhythmResult action){
  if(!session.ControlsAllowed)return;ParkourSound cue;
  switch(action.action){
   case ParkourRhythmAction.Jump:cue=ParkourSound.Jump;break;
   case ParkourRhythmAction.Landing:cue=session.motor.LastLandingVerticalSpeed>=settings.hardLandingSfxSpeed?ParkourSound.LandHard:ParkourSound.LandSoft;break;
   case ParkourRhythmAction.Slide:cue=ParkourSound.Slide;break;
   case ParkourRhythmAction.LedgeGrab:cue=ParkourSound.LedgeGrab;break;
   case ParkourRhythmAction.ClimbComplete:cue=ParkourSound.Climb;break;
   case ParkourRhythmAction.Bounce:cue=ParkourSound.Bounce;break;
   default:return;
  }
  PlayCue(cue,Mathf.Clamp(action.magnitude*(cue==ParkourSound.Slide&&session.settings.enableSlopeSliding?Mathf.Lerp(.85f,1.15f,session.motor.Speed/session.settings.slideMaxSpeed):1),.5f,1.2f));
  if(action.grade==ParkourRhythmGrade.Perfect)PlayCue(ParkourSound.Perfect);
  else if(action.grade==ParkourRhythmGrade.Good)PlayCue(ParkourSound.Good);
 }
 static ParkourAudioChannel Channel(ParkourSound cue)=>cue==ParkourSound.Perfect||cue==ParkourSound.Good?ParkourAudioChannel.Rhythm:cue==ParkourSound.NovaCollect||cue==ParkourSound.Checkpoint?ParkourAudioChannel.UI:ParkourAudioChannel.Gameplay;
 float Gain(ParkourAudioChannel channel)=>Mathf.Clamp01(channel==ParkourAudioChannel.Rhythm?settings.rhythmFeedbackVolume:channel==ParkourAudioChannel.UI?settings.uiVolume:settings.sfxVolume);
 public bool PlayCue(ParkourSound cue,float strength=1){
  if(voices==null||clips==null||!settings||!session||session.Paused||(!session.ControlsAllowed&&cue!=ParkourSound.Death))return false;
  int key=(int)cue;if(key<0||key>=clips.Length||!clips[key])return false;
  double now=Time.unscaledTimeAsDouble;
  if(lastFrame[key]==Time.frameCount || now-lastTime[key]<Mathf.Max(0,settings.sameSoundCooldown)){Suppressed++;return false;}
  int slot=-1;for(int i=0;i<voices.Length;i++)if(!voices[i].isPlaying){slot=i;break;}
  if(slot<0&&cue==ParkourSound.Death){slot=0;voices[slot].Stop();}
  if(slot<0){CapacityRejected++;return false;}
  lastFrame[key]=Time.frameCount;lastTime[key]=now;channels[slot]=Channel(cue);voiceLevels[slot]=Mathf.Clamp(strength,.2f,1.2f);
  var voice=voices[slot];voice.clip=clips[key];voice.volume=Mathf.Clamp01(Gain(channels[slot])*voiceLevels[slot]);voice.pitch=1;voice.mute=false;
  voice.outputAudioMixerGroup=channels[slot]==ParkourAudioChannel.Rhythm?settings.rhythmGroup:channels[slot]==ParkourAudioChannel.UI?settings.uiGroup:settings.gameplayGroup;
  voice.Play();Played++;LastCue=cue;CuePlayed?.Invoke(cue);return true;
 }
 void OnDeath(){ResetVoices();PlayCue(ParkourSound.Death);}
 void OnCheckpoint(ParkourCheckpointSnapshot checkpoint){PlayCue(ParkourSound.Checkpoint);}
 public void ResetVoices(){if(voices!=null)foreach(var voice in voices)voice.Stop();for(int i=0;i<12;i++){lastFrame[i]=-1;lastTime[i]=-100;}paused=false;}
 void Update(){if(!settings||!session)return;
  if(musicSource){musicSource.volume=Mathf.Clamp01(settings.musicVolume)*Mathf.Clamp01(MusicPresentationGain);if(settings.musicGroup)musicSource.outputAudioMixerGroup=settings.musicGroup;}
  if(voices!=null)for(int i=0;i<voices.Length;i++)if(voices[i].isPlaying){bool sliding=clips!=null&&voices[i].clip==clips[(int)ParkourSound.Slide]&&session.settings.enableSlopeSliding;float response=sliding?session.motor.SlideFeedback:0;voices[i].volume=Mathf.Clamp01(Gain(channels[i])*voiceLevels[i]*(1+response*.12f));voices[i].pitch=1+response*.08f;}
  bool shouldPause=session.Paused||(!session.ControlsAllowed&&session.State==ParkourRunState.Countdown);
  if(shouldPause==paused)return;paused=shouldPause;if(voices!=null)foreach(var voice in voices){if(paused)voice.Pause();else voice.UnPause();}
 }
}
}
