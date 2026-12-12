using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
namespace Beatsprint {
[Serializable] public sealed class TempoEstimate {
 public int version=OfflineTempoEstimator.Version;public float bpm,confidence,offsetSeconds,offsetConfidence;
 public float[] candidates=Array.Empty<float>(),candidateScores=Array.Empty<float>();public string status="InsufficientPulse",sourceHash="";
 public double milliseconds;public int excerpts;
 public float sectionAgreement,methodAgreement,periodicityStrength;
 public float[] sectionTempos=Array.Empty<float>(),autocorrelationTempos=Array.Empty<float>(),periodicityTempos=Array.Empty<float>();public string diagnostic="";
}
public static class OfflineTempoEstimator {
 public const int Version=2;public const string Parameters="6x24s-FFT-channelPower-bassFlux-robustLocalTempogram-FourierConsensus-30to300-v2";
 public static bool ValidEstimate(TempoEstimate t)=>t==null||(t.version>=1&&t.version<=Version&&float.IsFinite(t.bpm)&&t.bpm>=0&&t.bpm<=400&&float.IsFinite(t.confidence)&&t.confidence>=0&&t.confidence<=1&&float.IsFinite(t.offsetSeconds)&&Math.Abs(t.offsetSeconds)<=60&&float.IsFinite(t.offsetConfidence)&&t.offsetConfidence>=0&&t.offsetConfidence<=1&&t.candidates!=null&&t.candidates.Length<=16&&t.candidates.All(v=>float.IsFinite(v)&&v>=30&&v<=400)&&!double.IsNaN(t.milliseconds)&&!double.IsInfinity(t.milliseconds)&&t.milliseconds>=0&&(t.version<2||ValidEvidence(t)));
 static bool ValidEvidence(TempoEstimate t)=>t.candidateScores!=null&&t.candidateScores.Length==t.candidates.Length&&t.candidateScores.All(v=>float.IsFinite(v)&&v>=0&&v<=1)&&float.IsFinite(t.sectionAgreement)&&t.sectionAgreement>=0&&t.sectionAgreement<=1&&float.IsFinite(t.methodAgreement)&&t.methodAgreement>=0&&t.methodAgreement<=1&&t.sectionTempos!=null&&t.sectionTempos.Length<=6&&t.sectionTempos.All(v=>float.IsFinite(v)&&v>=30&&v<=300);
 sealed class Excerpt:IMusicPcmSource {readonly IMusicPcmSource source;readonly int start;public Excerpt(IMusicPcmSource s,int offset,int count){source=s;start=offset;SampleFrames=count;}public int SampleRate=>source.SampleRate;public int Channels=>source.Channels;public int SampleFrames{get;}public bool Read(float[] data,int frame,int count)=>frame>=0&&frame+count<=SampleFrames&&source.Read(data,start+frame,count);}
 public static TempoEstimate Analyze(IMusicPcmSource pcm,Func<bool> cancelled=null){
  if(pcm==null)throw new ArgumentNullException(nameof(pcm));if(pcm.SampleRate<1000||pcm.Channels<1||pcm.Channels>8||pcm.SampleFrames<1)throw new ArgumentException("Invalid PCM metadata");var watch=Stopwatch.StartNew();var answer=new TempoEstimate();double duration=(double)pcm.SampleFrames/pcm.SampleRate;if(duration<5)return answer;
  int fft=1024;while((double)fft/pcm.SampleRate<.02&&fft<8192)fft*=2;int hop=fft/4;double dt=(double)hop/pcm.SampleRate;int length=Math.Min(pcm.SampleFrames,24*pcm.SampleRate),parts=Math.Max(1,Math.Min(6,(int)Math.Ceiling(duration/24)));var windows=new List<TempoConsensus.Window>();
  for(int part=0;part<parts;part++){if(cancelled!=null&&cancelled())throw new OperationCanceledException();int start=parts==1?0:(int)((long)(pcm.SampleFrames-length)*part/(parts-1));var p=new MusicAnalysisParameters{windowSize=fft,fftSize=fft,analysisHopSize=hop};var profile=MusicAnalysisService.Analyze(new Excerpt(pcm,start,length),p,"tempo-excerpt","",120,0,x=>cancelled==null||!cancelled()).profile;if(profile.status!=MusicAnalysisStatus.Complete)continue;var f=profile.frames;var rms=f.Select(x=>x.rms).OrderBy(x=>x).ToArray();double reference=Math.Max(.001,rms[(int)((rms.Length-1)*.95)]);var flux=f.Select(x=>x.flux).OrderBy(x=>x).ToArray();if(rms[rms.Length/2]>reference*.8&&rms[(int)((rms.Length-1)*.9)]-rms[(int)((rms.Length-1)*.1)]<reference*.025&&flux[(int)((flux.Length-1)*.95)]<.03)continue;
   var bass=new double[f.Length];var broad=new double[f.Length];var mixed=new double[f.Length];for(int i=1;i<f.Length;i++){double low=Math.Sqrt(f[i].bass)*f[i].rms,old=Math.Sqrt(f[i-1].bass)*f[i-1].rms; bass[i]=Math.Max(0,low-old)/reference*4;broad[i]=f[i].flux*Math.Min(1,f[i].rms/reference)*.6+Math.Max(0,f[i].rms-f[i-1].rms)/reference*.3;mixed[i]=bass[i]+broad[i];}
   var w=new TempoConsensus.Window{bass=TempoConsensus.Whiten(bass,dt),broad=TempoConsensus.Whiten(broad,dt),mixed=TempoConsensus.Whiten(mixed,dt),start=(double)start/pcm.SampleRate+fft*.5/pcm.SampleRate,weight=Math.Max(.05,Math.Min(1,reference/.03))};if(w.mixed.Max()<.01)continue;windows.Add(w);
  }
  answer.excerpts=windows.Count;if(windows.Count>0)TempoConsensus.Select(windows,dt,answer,cancelled);answer.milliseconds=watch.Elapsed.TotalMilliseconds;return answer;
 }
}
}