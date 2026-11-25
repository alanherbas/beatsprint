using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class MusicAnalysisValidation {
 public sealed class Signal : IMusicPcmSource {
  public int SampleRate=>8000;public int Channels {get;}public int SampleFrames {get;}
  readonly Func<double,int,double> sample;public int largestRead;public bool fail;
  public Signal(double seconds,Func<double,int,double> function,int channels=1) {SampleFrames=(int)(seconds*SampleRate);sample=function;Channels=channels;}
  public bool Read(float[] destination,int offset,int count) {
   largestRead=Math.Max(largestRead,count);if(fail) return false;
   for(int i=0;i<count;i++) for(int c=0;c<Channels;c++) destination[i*Channels+c]=(float)sample((double)(offset+i)/SampleRate,c);return true;
  }
 }
 static void Check(bool b,string message) {if(!b) throw new Exception(message);}
 static MusicAnalysisParameters TestParameters()=>new MusicAnalysisParameters {windowSize=1024,fftSize=1024,analysisHopSize=256,energySmoothing=.12f,sectionMinimumDuration=2,sectionConfirmationSeconds=.4f,risingTrendThreshold=.015f};
 static double Tone(double t,double frequency)=>Math.Sin(2*Math.PI*frequency*t);
 public static MusicAnalysisProfile Alternating() => MusicAnalysisService.Analyze(new Signal(48,(t,c)=>(Math.Floor(t/8)%2==0?.07:.8)*Tone(t,100)),TestParameters(),"SyntheticAlternating","Alternating low/high",134,0).profile;
 public static void Synthetic() {
  Directory.CreateDirectory("TestResults");var report=new StringBuilder();
  try {
   var parameters=TestParameters();
   var silent=MusicAnalysisService.Analyze(new Signal(12,(t,c)=>0),parameters,"silence","silence",134,0).profile;
   Check(silent.status==MusicAnalysisStatus.Silent && silent.onsets.Length==0 && silent.impacts.Length==0 && silent.Validate(out _),"Silence produced invalid data/events");
   var tone=MusicAnalysisService.Analyze(new Signal(12,(t,c)=>.5*Tone(t,440)),parameters,"tone","tone",134,0).profile;
   Check(tone.Validate(out _) && tone.impacts.Length==0 && tone.sections.Length<=2 && tone.onsets.Length<=1,"Constant tone unstable or false drop/onsets");
   Check(Math.Abs(tone.frames.Average(f=>f.rms)-Math.Sqrt(.125))<.002,"RMS scale incorrect");
   var stereo=MusicAnalysisService.Analyze(new Signal(12,(t,c)=>(c==0?1:-1)*.5*Tone(t,440),2),parameters,"anti-phase","stereo",134,0).profile;
   Check(Math.Abs(stereo.frames.Average(f=>f.rms)-tone.frames.Average(f=>f.rms))<.001,"Stereo anti-phase cancellation");
   foreach(double hz in new[]{80.0,440,3200}) {
    var band=MusicAnalysisService.Analyze(new Signal(3,(t,c)=>.5*Tone(t,hz)),parameters,"band"+hz,"band",134,0).profile;
    double value=band.frames.Average(f=>hz<250?f.bass:hz<2500?f.mid:f.treble);Check(value>.95,"FFT band wrong at "+hz);
   }
   var up=MusicAnalysisService.Analyze(new Signal(24,(t,c)=>(.03+.8*t/24)*Tone(t,100)),parameters,"rise","rise",134,0).profile;
   var down=MusicAnalysisService.Analyze(new Signal(24,(t,c)=>(.83-.8*t/24)*Tone(t,100)),parameters,"fall","fall",134,0).profile;
   Check(up.sections.Any(s=>s.kind==MusicSectionKind.RisingEnergy),"Energy rise not detected");
   Check(down.frames.Skip(100).Average(f=>f.trend)<0 && !down.sections.Any(s=>s.kind==MusicSectionKind.RisingEnergy),"Energy fall contradicted by rise");
   var pulses=MusicAnalysisService.Analyze(new Signal(24,(t,c)=>t>=1 && t-Math.Floor(t)<.08?.9*Tone(t,100):0),parameters,"pulses","pulses",134,0).profile;
   Check(pulses.onsets.Length>=18 && pulses.onsets.Length<=26,"Transient count outside tolerance: "+pulses.onsets.Length);
   Check(pulses.onsets.All(o=>Math.Abs(o.time-Math.Round(o.time))<.13),"Onset localization error");
   var alternating=Alternating();Check(alternating.sections.Any(s=>s.kind==MusicSectionKind.LowEnergy) && alternating.sections.Any(s=>s.kind==MusicSectionKind.HighEnergy),"Alternating sections missing");
   Check(alternating.sections.All(s=>s.end-s.start>=parameters.sectionMinimumDuration-.01),"Section flicker/minimum duration");
   var repeated=Alternating();Check(JsonUtility.ToJson(alternating)==JsonUtility.ToJson(repeated),"Analysis nondeterminism");
   var restored=JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(alternating));Check(restored.Validate(out _),"Analysis serialization");
   var manual=restored.sections.ToList();manual.Add(new MusicSection {start=9,end=12,kind=MusicSectionKind.LowEnergy,confidence=1,origin=MusicSectionOrigin.Manual});restored.sections=manual.ToArray();restored.fingerprint=restored.ContentHash();
   Check(restored.SectionAt(10,out _)==MusicSectionKind.LowEnergy && restored.fingerprint!=alternating.fingerprint,"Manual override precedence/versioning");
   var shortClip=MusicAnalysisService.Analyze(new Signal(.05,(t,c)=>0),parameters,"short","short",90,0).profile;Check(shortClip.status==MusicAnalysisStatus.TooShort,"Short clip guard");
   try {MusicAnalysisService.Analyze(new Signal(2,(t,c)=>double.NaN),parameters,"nan","nan",134,0);throw new Exception("NaN accepted");} catch(InvalidOperationException) {}
   try {var broken=new Signal(2,(t,c)=>0){fail=true};MusicAnalysisService.Analyze(broken,parameters,"failed","failed",134,0);throw new Exception("Failed read accepted");} catch(InvalidOperationException) {}
   var longSignal=new Signal(120,(t,c)=>.2*Tone(t,440));var longResult=MusicAnalysisService.Analyze(longSignal,parameters,"long","long",134,0);
   Check(longSignal.largestRead==parameters.windowSize && longResult.estimatedWorkingBytes<10*1024*1024,"Unbounded PCM working memory");
   report.AppendLine($"PASS synthetic: silence; constant tone/RMS; stereo antiphase; bass/mid/treble; rising/falling envelopes; {pulses.onsets.Length} localized periodic transients; {alternating.sections.Length} stable alternating sections/{alternating.impacts.Length} impact candidates; deterministic analysis/JSON; manual precedence; short/NaN/failed reads; 120s block source, max read {longSignal.largestRead} frames, estimated buffers {longResult.estimatedWorkingBytes} bytes.");
   File.WriteAllText("TestResults/MusicAnalysisSynthetic.txt",report.ToString());Debug.Log(report.ToString());
  } catch(Exception e) {File.WriteAllText("TestResults/MusicAnalysisSynthetic.txt",report+"\nFAIL "+e);throw;}
 }
 public static MusicTrackData Track() {
  EditorSceneManager.OpenScene(ProceduralLevelBaker.Source);
  return UnityEngine.Object.FindAnyObjectByType<BeatClock>().Track;
 }
 public static void AnalyzeReal() {
  Synthetic();var config=ProceduralLevelBaker.Config();var track=Track();string before=MusicAnalysisEditor.SourceIdentifier(track);
  var settings=MusicAnalysisEditor.DefaultSettings();var first=MusicAnalysisEditor.Analyze(track,settings,config);string hash=first.profile.fingerprint;
  var second=MusicAnalysisEditor.Analyze(track,settings,config);
  Check(hash==second.profile.fingerprint && before==MusicAnalysisEditor.SourceIdentifier(track),"Real PCM analysis changed or source modified");
  Check(first.profile.status==MusicAnalysisStatus.Complete && first.profile.Validate(out _),"Real analysis failed");
  File.AppendAllText("TestResults/MusicAnalysisReal.txt","PASS repeated real PCM analysis fingerprint matches; source SHA/import unchanged.\n");
 }
}
}
