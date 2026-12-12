using System;
using System.Linq;
using System.Collections.Generic;
namespace Beatsprint {
// A local autocorrelation tempogram plus Fourier periodicity; scores retain section/method disagreement.
internal static class TempoConsensus {
 internal sealed class Window {public double[] mixed,bass,broad;public double start,weight=1;public double[] scores;public double autocorrelationTempo,periodicityTempo,tempo;}
 const int Count=1081;const double First=30,Step=.25;
 static double Clip(double v)=>Math.Max(0,Math.Min(1,v));
 internal static bool Equivalent(double a,double b)=>Math.Abs(a/b-1)<.025||Math.Abs(a/b-2)<.05||Math.Abs(a/b-.5)<.0125;
 internal static void Select(List<Window> windows,double dt,TempoEstimate answer,Func<bool> cancelled){
  foreach(var w in windows){w.scores=new double[Count];double acBest=-1,periodBest=-1,best=-1;
   for(int k=0;k<Count;k++){if(k%64==0&&cancelled!=null&&cancelled())throw new OperationCanceledException();double bpm=First+k*Step,lag=60/bpm/dt;double ac=Correlation(w.mixed,lag)+.3*Correlation(w.mixed,2*lag)+.15*Correlation(w.mixed,3*lag),periodPower=Periodicity(w.mixed,bpm,dt);
    double score=.55*ac+.7*periodPower+.3*Correlation(w.bass,lag)+.25*Periodicity(w.bass,bpm,dt)+.1*Correlation(w.broad,lag)+.12*Periodicity(w.broad,bpm,dt);score*=bpm>=65&&bpm<=210?1:.96;w.scores[k]=score;
    if(ac>acBest){acBest=ac;w.autocorrelationTempo=bpm;}if(periodPower>periodBest){periodBest=periodPower;w.periodicityTempo=bpm;}if(score>best){best=score;w.tempo=bpm;}
   }
  }
  var aggregate=new double[Count];var local=new double[windows.Count];double weight=windows.Sum(w=>w.weight);
  for(int k=0;k<Count;k++){double mean=0,vote=0,bpm=First+k*Step;for(int j=0;j<windows.Count;j++){var w=windows[j];local[j]=w.scores[k];mean+=local[j]*w.weight;if(Equivalent(w.tempo,bpm))vote+=w.weight;}Array.Sort(local);double median=local[local.Length/2];aggregate[k]=(.65*mean/weight+.35*median)*(.72+.28*vote/weight);}
  var peaks=Enumerable.Range(1,Count-2).Where(k=>aggregate[k]>=aggregate[k-1]&&aggregate[k]>=aggregate[k+1]).OrderByDescending(k=>aggregate[k]).ThenBy(k=>k).ToList();if(peaks.Count==0||aggregate[peaks[0]]<.08)return;int bestIndex=peaks[0];double bestTempo=First+bestIndex*Step,bestScore=aggregate[bestIndex];
  // A faster/slower octave is an alternative, not a rule that unconditionally rewrites the winner.
  double refined=bestTempo,quality=-1;for(double bpm=bestTempo-.3;bpm<=bestTempo+.30001;bpm+=.01){double value=windows.Sum(w=>w.weight*Periodicity(w.mixed,bpm,dt))/weight;if(value>quality){quality=value;refined=bpm;}}
  answer.bpm=(float)Math.Round(quality>.1?refined:bestTempo,2);answer.sectionTempos=windows.Select(w=>(float)w.tempo).ToArray();answer.autocorrelationTempos=windows.Select(w=>(float)w.autocorrelationTempo).ToArray();answer.periodicityTempos=windows.Select(w=>(float)w.periodicityTempo).ToArray();
  double agreement=windows.Where(w=>Equivalent(w.tempo,bestTempo)).Sum(w=>w.weight)/weight;
  double method=windows.Sum(w=>w.weight*((Equivalent(w.autocorrelationTempo,bestTempo)?1:0)+(Equivalent(w.periodicityTempo,bestTempo)?1:0)))/(2*weight);
  double competitor=peaks.Where(k=>!Equivalent(First+k*Step,bestTempo)&&Math.Abs(First+k*Step-bestTempo)>3).Select(k=>aggregate[k]).DefaultIfEmpty(0).Max(),margin=Clip((bestScore-competitor)/Math.Max(.01,bestScore)*4);
  answer.sectionAgreement=(float)agreement;answer.methodAgreement=(float)method;answer.periodicityStrength=(float)Clip(quality);
  double confidence=.18*Clip(bestScore/1.5)+.42*agreement+.25*method+.15*margin;if(agreement<.7||method<.5)confidence=Math.Min(.49,confidence);if(competitor>bestScore*.94)confidence=Math.Min(.54,confidence);
  bool octaveAmbiguity=peaks.Any(k=>Math.Abs(First+k*Step-bestTempo)>3&&Equivalent(First+k*Step,bestTempo)&&aggregate[k]>bestScore*.94);if(octaveAmbiguity)confidence=Math.Min(.69,confidence);answer.confidence=(float)Math.Min(.95,Clip(confidence));
  var candidates=new List<float>{answer.bpm};foreach(float b in new[]{answer.bpm/2,answer.bpm*2})if(b>=30&&b<=400)candidates.Add(b);foreach(int k in peaks){float bpm=(float)(First+k*Step);if(candidates.All(b=>Math.Abs(b-bpm)/bpm>.025))candidates.Add(bpm);if(candidates.Count>=8)break;}answer.candidates=candidates.ToArray();answer.candidateScores=candidates.Select(b=>(float)Clip(aggregate[Math.Clamp((int)Math.Round((b-First)/Step),0,Count-1)]/Math.Max(.0001,bestScore))).ToArray();
  answer.status=answer.confidence>=.55f?"Estimated":"Uncertain";answer.diagnostic=$"Section agreement={agreement:F3}; ACF/Fourier agreement={method:F3}; competing peak ratio={competitor/Math.Max(.001,bestScore):F3}; octave ambiguity={octaveAmbiguity}. Confidence is heuristic, not a calibrated probability.";
  // Offset is only a window-resolution suggestion; no phase is applied to playback or Tap BPM.
  double re=0,im=0;foreach(var w in windows){double step=2*Math.PI*answer.bpm/60*dt;for(int i=0;i<w.mixed.Length;i++){double phase=2*Math.PI*answer.bpm/60*w.start+i*step;re+=w.mixed[i]*Math.Cos(phase);im+=w.mixed[i]*Math.Sin(phase);}}double period=60/answer.bpm,angle=Math.Atan2(im,re);answer.offsetSeconds=(float)(((angle/(2*Math.PI)*period)%period+period)%period);answer.offsetConfidence=Math.Min(.35f,answer.confidence*.4f);
 }
 internal static double[] Whiten(double[] raw,double dt){int radius=Math.Max(2,(int)(.35/dt));var sum=new double[raw.Length+1];for(int i=0;i<raw.Length;i++)sum[i+1]=sum[i]+raw[i];var e=new double[raw.Length];for(int i=0;i<e.Length;i++){int lo=Math.Max(0,i-radius),hi=Math.Min(e.Length,i+radius+1);e[i]=Math.Max(0,raw[i]-(sum[hi]-sum[lo])/(hi-lo)*.95);}var sorted=e.OrderBy(x=>x).ToArray();double reference=sorted[(int)((sorted.Length-1)*.99)];if(reference<.0001||reference-sorted[(int)(sorted.Length*.1)]<reference*.03)return e.Select(_=>0d).ToArray();for(int i=0;i<e.Length;i++)e[i]=Math.Min(1,e[i]/reference);return e;}
 static double Periodicity(double[] e,double bpm,double dt){double c=2*Math.Cos(2*Math.PI*bpm/60*dt),a=0,b=0,sum=0;foreach(double v in e){double x=v>=.03?v:0,q=x+c*a-b;b=a;a=q;sum+=x;}return sum>1e-9?Math.Sqrt(Math.Max(0,a*a+b*b-c*a*b))/sum:0;}
 static double Correlation(double[] e,double lag){int shift=(int)lag;double fraction=lag-shift;if(shift<1||shift+1>=e.Length)return 0;double a=0,b=0,c=0;for(int i=shift+1;i<e.Length;i++){double x=e[i],y=e[i-shift]*(1-fraction)+e[i-shift-1]*fraction;a+=x*y;b+=x*x;c+=y*y;}return b*c>1e-12?a/Math.Sqrt(b*c):0;}
}
}