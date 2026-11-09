using System;
using UnityEngine;
namespace Beatsprint {
// Read-only tap of the existing music source. One FFT for the entire background.
[DefaultExecutionOrder(100)]
public sealed class SkyAudioSignal : MonoBehaviour {
 public BeatClock clock;
 public AudioSource musicSource;
 [Range(1,120)] public float fftBandSensitivity=45;
 [Range(1,30)] public float sampleGain=8;
 public readonly float[] Samples=new float[1024];
 public readonly float[] Bands=new float[8];
 readonly float[] spectrum=new float[1024];
 public float Rms {get; private set;}
 public int SampleReads {get; private set;}
 double nextRead,lastTime=-1;
 void Update() {
  if(!clock || !musicSource) return;
  double now=clock.MusicTime;
  if(clock.State==BeatClock.MusicState.Paused) return;
  if(!clock.IsPlaying) {
   if(now<=0) {Array.Clear(Samples,0,Samples.Length);Array.Clear(Bands,0,Bands.Length);Rms=0;nextRead=0;lastTime=-1;}
   return;
  }
  if(now<lastTime) nextRead=now;
  lastTime=now;
  if(now<nextRead) return;
  nextRead=now+1.0/30;
  musicSource.GetOutputData(Samples,0);
  musicSource.GetSpectrumData(spectrum,0,FFTWindow.BlackmanHarris);
  float sum=0;
  for(int i=0;i<Samples.Length;i++) sum+=Samples[i]*Samples[i];
  Rms=1-Mathf.Exp(-Mathf.Sqrt(sum/Samples.Length)*Mathf.Clamp(sampleGain,1,30));
  int start=1;
  for(int b=0;b<8;b++) {
   int end=1<<(b+2); float power=0;
   for(int i=start;i<end;i++) power+=spectrum[i]*spectrum[i];
   float value=1-Mathf.Exp(-Mathf.Sqrt(power/(end-start))*Mathf.Clamp(fftBandSensitivity,1,120));
   Bands[b]=Mathf.Lerp(Bands[b],value,value>Bands[b]?.8f:.3f);start=end;
  }
  SampleReads++;
 }
}
}
