using System;
using System.Linq;
namespace Beatsprint {
// User tap intervals only. This is not a playback clock and does not estimate musical offset.
public sealed class TapTempoEstimator {
 public double InactivitySeconds=3;public int TapCount {get;private set;}public int RejectedIntervals {get;private set;}
 public double Bpm {get;private set;}public double Confidence {get;private set;}public bool CanApply=>count>=3&&Bpm>=30&&Bpm<=300;
 readonly double[] intervals=new double[24];int count,index;double last=double.NaN;
 public void Reset(){TapCount=RejectedIntervals=count=index=0;last=double.NaN;Bpm=Confidence=0;}
 public bool Tap(double seconds){if(!double.IsFinite(seconds))return false;if(double.IsNaN(last)||seconds-last>InactivitySeconds){Reset();last=seconds;TapCount=1;return true;}double interval=seconds-last;if(interval<.12){RejectedIntervals++;return false;}
  if(count>=3){double median=Median();double ratio=interval/median;if(ratio<.7){RejectedIntervals++;return false;}if(ratio>1.7&&ratio<2.3){interval/=2;RejectedIntervals++;}else if(ratio>1.7){last=seconds;RejectedIntervals++;return false;}}
  if(interval<.2||interval>2){RejectedIntervals++;last=seconds;return false;}last=seconds;intervals[index]=interval;index=(index+1)%intervals.Length;count=Math.Min(count+1,intervals.Length);TapCount++;
  double center=Median(),sum=0,weight=0;for(int i=0;i<count;i++){double v=intervals[(index-count+i+intervals.Length)%intervals.Length];if(Math.Abs(v-center)>center*.2)continue;double w=.8+.2*(i+1)/count;sum+=v*w;weight+=w;}Bpm=weight>0?60/(sum/weight):0;double mad=intervals.Take(count).Select(v=>Math.Abs(v-center)).OrderBy(v=>v).ElementAt(count/2);Confidence=Math.Min(.95,count/10d)*Math.Exp(-mad/center*10);return true;
 }
 double Median()=>intervals.Take(count).OrderBy(v=>v).ElementAt(count/2);
}
}