using System;using UnityEngine;
namespace Beatsprint.Game {
// Explicit Editor/QA diagnostic only. Original generated tick; never a second track.
public sealed class LegacyBeatProbe:MonoBehaviour {
 public BeatClock clock;public bool audible,logBeats;[Range(0,.3f)]public float gain=.08f;
 AudioSource source;AudioClip tick;long previous=long.MinValue;
 void OnEnable(){if(!Application.isEditor&&!Debug.isDebugBuild&&!Array.Exists(Environment.GetCommandLineArgs(),x=>x=="--bs-rhythm-probe")){enabled=false;return;}if(!clock)clock=FindAnyObjectByType<BeatClock>();}
 void Update(){if(!clock||!clock.IsPlaying)return;long beat=clock.BeatIndex;if(beat==previous)return;previous=beat;
  if(logBeats)Debug.Log($"Rhythm probe clip={clock.MusicTime:F6}s beat={beat} BPM={clock.Bpm:F3} offset={clock.Offset*1000:F2}ms");
  if(!audible)return;if(!source){source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;var pcm=new float[480];for(int i=0;i<pcm.Length;i++)pcm[i]=Mathf.Sin(i*2*Mathf.PI*1600/48000)*Mathf.Exp(-i/70f);tick=AudioClip.Create("Original QA metronome",pcm.Length,1,48000,false);tick.SetData(pcm,0);}source.PlayOneShot(tick,gain);
 }
 void OnDestroy(){if(source)Destroy(source);if(tick)Destroy(tick);}
}
}
