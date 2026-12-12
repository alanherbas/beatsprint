using UnityEngine;
using Beatsprint.Parkour;
namespace Beatsprint.Game {
// Gain envelope only: the original DSP source owns playback throughout reading.
public sealed class TutorialModalAudio : MonoBehaviour {
 [Range(.05f,1)] public float readingVolume=.30f;
 [Min(.02f)] public float fadeSeconds=.4f;
 ParkourSession session;ParkourActionAudio mix;AudioSource master;
 float startGain=1,targetGain=1,age;bool fading;
 public bool BackgroundPlaying=>false;
 public float BackgroundVolume=>0;
 public float CurrentGain=>mix?mix.MusicPresentationGain:1;
 public void Bind(ParkourSession value){session=value;mix=value.motor.GetComponent<ParkourActionAudio>();master=value.clock.GetComponent<AudioSource>();if(!mix||!master){Debug.LogError("Tutorial audio requires the existing music source and mix.",this);enabled=false;}}
 void FadeTo(float target){startGain=CurrentGain;targetGain=target;age=0;fading=true;}
 public void Begin(double unused,bool fromGameplay=true){if(!session||GameFlowController.Instance.Current?.mode!=GameMode.Tutorial)return;FadeTo(readingVolume);}
 public void End(bool resume){FadeTo(1);}
 void Update(){if(!fading||!mix)return;age+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(age/Mathf.Max(.02f,fadeSeconds));mix.MusicPresentationGain=Mathf.Lerp(startGain,targetGain,Mathf.SmoothStep(0,1,t));if(t>=1)fading=false;}
 public void Cancel(){fading=false;if(mix)mix.MusicPresentationGain=1;if(session&&session.TutorialReading)session.EndTutorialReading(false);}
 void OnDisable(){Cancel();}
}
}
