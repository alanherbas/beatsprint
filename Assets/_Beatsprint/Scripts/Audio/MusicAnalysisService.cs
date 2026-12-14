using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
namespace Beatsprint {
// Off-line sample reader contract. Offsets/counts are frames PER CHANNEL;
// destination floats are interleaved. Implementations must not wrap EOF.
public interface IMusicPcmSource {
 int SampleRate {get;} int Channels {get;} int SampleFrames {get;}
 bool Read(float[] destination,int offsetFrames,int countFrames);
}
public sealed class MusicAnalysisResult {
 public bool profileCacheHit;public string cacheWarning;public MusicAnalysisProfile profile;
 public double elapsedMilliseconds;
 public long estimatedWorkingBytes,managedMemoryDelta;
}
public static class MusicAnalysisService {
 public static MusicAnalysisResult Analyze(IMusicPcmSource source,MusicAnalysisParameters p,string sourceId,string name,double bpm,double offset,Func<float,bool> progress=null) {
  if(source==null) throw new ArgumentNullException(nameof(source));p.Validate();
  if(source.SampleRate<1000 || source.Channels<1 || source.Channels>8 || source.SampleFrames<1 || double.IsNaN(bpm)||double.IsInfinity(bpm)||bpm<=0 || double.IsNaN(offset)||double.IsInfinity(offset)) throw new ArgumentException("Invalid PCM metadata/BPM/offset.");
  var watch=Stopwatch.StartNew();long before=GC.GetTotalMemory(false);
  double duration=(double)source.SampleFrames/source.SampleRate;
  var profile=new MusicAnalysisProfile {sourceIdentifier=sourceId,sourceName=name,duration=(float)duration,sampleRate=source.SampleRate,channels=source.Channels,sampleFrames=source.SampleFrames,bpm=(float)bpm,beatOffsetSeconds=(float)offset,analysisIntervalSeconds=(float)p.analysisHopSize/source.SampleRate,parametersJson=JsonUtility.ToJson(p)};
  if(duration>p.maximumClipSeconds) throw new ArgumentException("Clip exceeds configured analysis duration budget.");
  if(duration<p.minimumClipSeconds || source.SampleFrames<p.windowSize) {profile.status=MusicAnalysisStatus.TooShort;profile.diagnostic="Clip shorter than minimum duration/window.";return new MusicAnalysisResult {profile=profile};}
  int windows=1+(source.SampleFrames-p.windowSize)/p.analysisHopSize;
  if(windows>p.maximumWindows) throw new ArgumentException("Analysis exceeds configured window budget; increase Hop Size or shorten the clip.");
  var frames=new MusicFeatureFrame[windows];var pcm=new float[p.windowSize*source.Channels];
  var real=new double[p.fftSize];var imaginary=new double[p.fftSize];var power=new double[p.fftSize/2+1];var previous=new double[power.Length];var hann=new double[p.windowSize];
  for(int i=0;i<hann.Length;i++) hann[i]=.5-.5*Math.Cos(2*Math.PI*i/(hann.Length-1));
  for(int w=0;w<windows;w++) {
   if(w%32==0 && progress!=null && !progress((float)w/windows)) throw new OperationCanceledException("Audio analysis cancelled.");
   int start=w*p.analysisHopSize;
   if(!source.Read(pcm,start,p.windowSize)) throw new InvalidOperationException("PCM read failed at frame "+start+"; no analysis was published.");
   double square=0;foreach(float sample in pcm) {if(float.IsNaN(sample)||float.IsInfinity(sample)) throw new InvalidOperationException("PCM contains NaN/Infinity.");square+=(double)sample*sample;}
   Array.Clear(power,0,power.Length);
   for(int channel=0;channel<source.Channels;channel++) {
    Array.Clear(real,0,real.Length);Array.Clear(imaginary,0,imaginary.Length);
    double mean=0;for(int i=0;i<p.windowSize;i++) mean+=pcm[i*source.Channels+channel];mean/=p.windowSize;
    for(int i=0;i<p.windowSize;i++) real[i]=(pcm[i*source.Channels+channel]-mean)*hann[i];
    Fft(real,imaginary);
    for(int k=1;k<power.Length;k++) power[k]+=(real[k]*real[k]+imaginary[k]*imaginary[k])/source.Channels;
   }
   double bass=0,mid=0,treble=0,positive=0,magnitudeSum=0;
   for(int k=1;k<power.Length;k++) {
    double frequency=(double)k*source.SampleRate/p.fftSize;
    if(frequency<p.bassUpperHz) bass+=power[k];else if(frequency<p.midUpperHz) mid+=power[k];else treble+=power[k];
    double magnitude=Math.Sqrt(power[k]);positive+=Math.Max(0,magnitude-previous[k]);magnitudeSum+=magnitude;previous[k]=magnitude;
   }
   double total=bass+mid+treble;
   frames[w]=new MusicFeatureFrame {time=(float)((start+p.windowSize*.5)/source.SampleRate),rms=(float)Math.Sqrt(square/pcm.Length),
    bass=total>1e-12?(float)(bass/total):0,mid=total>1e-12?(float)(mid/total):0,treble=total>1e-12?(float)(treble/total):0,
    flux=w>0 && magnitudeSum>1e-9?(float)(positive/magnitudeSum):0};
  }
  var sorted=new float[windows];for(int i=0;i<windows;i++) sorted[i]=frames[i].rms;Array.Sort(sorted);
  double reference=sorted[(int)((windows-1)*.95)];
  profile.frames=frames;
  if(sorted[windows-1]<p.silenceRms) {
   profile.status=MusicAnalysisStatus.Silent;profile.diagnostic="Silent clip: no usable musical energy.";
   profile.sections=new[]{new MusicSection {start=0,end=profile.duration,kind=MusicSectionKind.LowEnergy,confidence=1}};
  } else {
   reference=Math.Max(reference,p.silenceRms);
   double alpha=1-Math.Exp(-profile.analysisIntervalSeconds/p.energySmoothing),smooth=frames[0].rms/reference;
   double sum=0;int history=Math.Max(1,(int)Math.Round(p.contextSeconds/profile.analysisIntervalSeconds));
   int trend=Math.Max(1,(int)Math.Round(p.trendSeconds/profile.analysisIntervalSeconds));
   for(int i=0;i<frames.Length;i++) {
    smooth+=alpha*(Math.Min(1,frames[i].rms/reference)-smooth);frames[i].energy=(float)Math.Max(0,Math.Min(1,smooth));
    sum+=frames[i].energy;if(i>=history) sum-=frames[i-history].energy;
    frames[i].contextEnergy=(float)(sum/Math.Min(i+1,history));
    frames[i].trend=i>=trend?(frames[i].energy-frames[i-trend].energy)/(trend*profile.analysisIntervalSeconds):0;
   }
   DetectEvents(profile,p,reference);MusicSectionDetection.Classify(profile,p);
   profile.status=MusicAnalysisStatus.Complete;profile.diagnostic="Offline RMS, channel-power FFT, adaptive spectral-flux onsets and heuristic sections.";
  }
  profile.fingerprint=profile.ContentHash();watch.Stop();
  progress?.Invoke(1);
  return new MusicAnalysisResult {profile=profile,elapsedMilliseconds=watch.Elapsed.TotalMilliseconds,managedMemoryDelta=GC.GetTotalMemory(false)-before,
   estimatedWorkingBytes=(long)pcm.Length*4+(real.Length+imaginary.Length+power.Length+previous.Length+hann.Length)*8L+windows*(9*4+4L)};
 }
 static void DetectEvents(MusicAnalysisProfile profile,MusicAnalysisParameters p,double reference) {
  var frames=profile.frames;var onsets=new List<MusicOnset>();var impacts=new List<MusicImpact>();
  int size=Math.Max(4,(int)Math.Ceiling(1/profile.analysisIntervalSeconds));var history=new double[size];double sum=0,square=0;
  double lastOnset=-1e10,lastImpact=-1e10;
  for(int i=1;i<frames.Length;i++) {
   double novelty=frames[i].flux+Math.Max(0,(frames[i].rms-frames[i-1].rms)/reference);
   int count=Math.Min(i-1,size);double mean=count>0?sum/count:0,std=count>0?Math.Sqrt(Math.Max(0,square/count-mean*mean)):0;
   double threshold=Math.Max(p.onsetMinimumStrength,mean+p.onsetSensitivity*(std+.01));
   if(novelty>threshold && frames[i].time-lastOnset>=p.onsetMinimumSeparation) {
    onsets.Add(new MusicOnset {time=frames[i].time,strength=(float)Math.Min(10,novelty)});lastOnset=frames[i].time;
    int past=Math.Max(0,i-(int)Math.Round(1/profile.analysisIntervalSeconds));
    double contrast=frames[i].rms/reference-frames[past].contextEnergy;
    if(frames[i].time>=p.trendSeconds && contrast>p.impactContrast && frames[i].rms/reference>.65 && frames[i].time-lastImpact>=p.impactCooldown) {
     impacts.Add(new MusicImpact {time=frames[i].time,duration=Math.Min(p.impactDuration,profile.duration-frames[i].time),confidence=(float)Math.Min(1,contrast*.7+Math.Min(1,novelty)*.2+frames[i].bass*.1)});lastImpact=frames[i].time;
    }
   }
   int index=(i-1)%size;double old=history[index];sum+=novelty-old;square+=novelty*novelty-old*old;history[index]=novelty;
  }
  profile.onsets=onsets.ToArray();profile.impacts=impacts.ToArray();
 }
 // Iterative radix-2 Cooley-Tukey; buffers are reused for all channels/windows.
 static void Fft(double[] real,double[] imaginary) {
  int n=real.Length;
  for(int i=1,j=0;i<n;i++) {int bit=n>>1;for(; (j&bit)!=0;bit>>=1) j^=bit;j^=bit;if(i<j) {(real[i],real[j])=(real[j],real[i]);}}
  for(int length=2;length<=n;length<<=1) {
   double angle=-2*Math.PI/length,wr0=Math.Cos(angle),wi0=Math.Sin(angle);
   for(int start=0;start<n;start+=length) {
    double wr=1,wi=0;
    for(int j=0;j<length/2;j++) {int a=start+j,b=a+length/2;double tr=wr*real[b]-wi*imaginary[b],ti=wr*imaginary[b]+wi*real[b];real[b]=real[a]-tr;imaginary[b]=imaginary[a]-ti;real[a]+=tr;imaginary[a]+=ti;double next=wr*wr0-wi*wi0;wi=wr*wi0+wi*wr0;wr=next;}
   }
  }
 }
}
}
