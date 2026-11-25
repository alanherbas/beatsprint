using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class MusicalIntensityProbeHook {
 static MusicalIntensityPlayProbe probe;
 static MusicalIntensityProbeHook() {
  EditorApplication.update+=()=>{if(EditorApplication.isPlaying) probe?.Sample();};
  EditorApplication.playModeStateChanged+=state=>{
   if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("Beatsprint.IntensityProbe",false)) {
    probe=new MusicalIntensityPlayProbe();
   }
   if(state==PlayModeStateChange.ExitingPlayMode && probe!=null) {probe.Write();probe=null;}
   if(state==PlayModeStateChange.EnteredEditMode) SessionState.SetBool("Beatsprint.IntensityProbe",false);
  };
 }
}
public sealed class MusicalIntensityPlayProbe {
 MusicFeatureProvider provider;SkyAudioSignal signal;ReactiveSkyController sky;PrototypeRun run;
 RunnerMotor motor;ProceduralLevelMode mode;
 int low,high,saturated,total;double lowRms,highRms,lowPulse,highPulse,lowWave,highWave;
 bool capturedLow,capturedHigh;
 bool identityChecked,identityMatches;
 double nextSample,lastTime=-1;
 public MusicalIntensityPlayProbe() {provider=UnityEngine.Object.FindAnyObjectByType<MusicFeatureProvider>();signal=UnityEngine.Object.FindAnyObjectByType<SkyAudioSignal>();sky=UnityEngine.Object.FindAnyObjectByType<ReactiveSkyController>();run=UnityEngine.Object.FindAnyObjectByType<PrototypeRun>();motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();}
 public void Sample() {
  if(!provider || !provider.UsingAnalysis || !signal || !sky || !run || !run.IsRunning || run.Paused) return;
  if(!identityChecked) {var mode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();identityMatches=mode && mode.recipeAsset.recipe.musicPlanning.analysisFingerprint==provider.ProfileFingerprint;identityChecked=true;}
  double now=provider.clock.MusicTime;if(now<lastTime) nextSample=0;lastTime=now;if(now<nextSample) return;nextSample=now+1.0/30;
  float intensity=provider.Current.visualIntensity;
  if(intensity<.3f) {low++;lowRms+=signal.Rms;lowPulse+=sky.Pulse;lowWave+=signal.VisualResponseScale;}
  if(intensity>.65f) {high++;highRms+=signal.Rms;highPulse+=sky.Pulse;highWave+=signal.VisualResponseScale;}
  foreach(float band in signal.Bands) {if(band>.98f) saturated++;total++;}
  bool captureSafe=motor && !motor.IsJumping && mode && !mode.recipeAsset.recipe.witness.Any(a=>a.jump && a.songTime>now-.05 && a.songTime<now+.2);
  if(captureSafe && provider.clock.MusicTime>10 && ((!capturedLow && intensity<.22f) || (!capturedHigh && intensity>.7f))) {
   string name=intensity<.22f?"low":"high";
   // PNG readback is synchronous and can exceed Time.maximumDeltaTime. Freeze
   // the real run/audio together so this observer cannot create timing drift.
   run.SetPaused(true);
   try {VisualPlayValidation.Preview();File.Copy("TestResults/Visual/00-preview.png","TestResults/Visual/Intensity-"+name+".png",true);}
   finally {run.SetPaused(false);}
   if(name=="low") capturedLow=true;else capturedHigh=true;
  }
 }
 public void Write() {
  Directory.CreateDirectory("TestResults/Intensity");
  bool pass=identityMatches && low>20 && high>20 && highWave/Math.Max(1,high)>lowWave/Math.Max(1,low)*1.5 && capturedLow && capturedHigh;
  string report=$"{(pass?"PASS":"FAIL")} real Play expressive visual sampling: quiet frames={low}, high frames={high}; RMS quiet/high={lowRms/Math.Max(1,low):F3}/{highRms/Math.Max(1,high):F3}; pulse quiet/high={lowPulse/Math.Max(1,low):F3}/{highPulse/Math.Max(1,high):F3}; wave scale quiet/high={lowWave/Math.Max(1,low):F3}/{highWave/Math.Max(1,high):F3}; saturated band samples={100.0*saturated/Math.Max(1,total):F2}%; low/high screenshots captured={capturedLow}/{capturedHigh}. Not a human perception or comfort assessment.";
  File.WriteAllText("TestResults/Intensity/VisualPlay.txt",report);
  File.AppendAllText("TestResults/Intensity/VisualPlay.txt",$" Shared immutable recipe/profile identity={identityMatches}.");
  if(!pass) Debug.LogError(report);else Debug.Log(report);
 }
}
}
