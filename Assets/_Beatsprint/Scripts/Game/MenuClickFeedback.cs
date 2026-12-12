using UnityEngine;
namespace Beatsprint.Game {
// A single UI voice on the existing flow object; original synthesized click, no music transport.
public sealed class MenuClickFeedback:MonoBehaviour {
 AudioSource source;AudioClip clip;double next;
 void Awake(){source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.priority=192;const int rate=22050,n=1102;var pcm=new float[n];for(int i=0;i<n;i++){float t=(float)i/rate,envelope=Mathf.Sin(Mathf.PI*i/(n-1));pcm[i]=Mathf.Sin(2*Mathf.PI*(740*t+1400*t*t))*envelope*envelope*.10f;}clip=AudioClip.Create("Original Metro UI click",n,1,rate,false);clip.SetData(pcm,0);source.clip=clip;}
 public static void Play(bool press){var flow=GameFlowController.Instance;if(!flow)return;var voice=flow.GetComponent<MenuClickFeedback>();if(!voice)voice=flow.gameObject.AddComponent<MenuClickFeedback>();if(Time.unscaledTimeAsDouble<voice.next)return;voice.next=Time.unscaledTimeAsDouble+.07;voice.source.Stop();voice.source.volume=flow.Saves.Data.options.sfx*(press?.65f:.20f);voice.source.pitch=press?1:1.15f;voice.source.Play();}
 void OnDestroy(){if(clip)Destroy(clip);}
}
}
