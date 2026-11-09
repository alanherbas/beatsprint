using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Unity.Profiling;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class VisualPlayValidation {
 const string Flag="Beatsprint.VisualRegression";
 static VisualThemeController visuals;
 static BeatReactiveVisual pulse;
 static BeatClock clock;
 static PrototypeRun run;
 static RunnerMotor motor;
 static Camera camera;
 static Material edge;
 static int frames,events,baseReceived,materialCount,errors;
 static bool[] captured=new bool[4];
 static bool colorChanged,scaleChanged;
 static float peakPulse,minPulse,peakEmission,minEmission;
 static Color previousColor,initialColor;
 static double lastMusic,deadline;
 static List<double> frameMs=new List<double>(),cpuMs=new List<double>();
 static int width,height;static long maxDraws,maxTriangles;
 static ProfilerRecorder cpu,draws,triangles;
 static string failure;
 static Transform[] decorations; static Vector3[] restScales;
 static bool oldBackground;
 static readonly float[] Tempos={90,134,180};
 static int tempo,tempoEvents,tempoBaseline;
 static MusicTrackData testTrack;
 static bool reenabled;
 static double pauseWall=-1;
 static float frozenPulse;
 static VisualPalette frozenPalette;
 static VisualPlayValidation() {
  if(File.Exists("Temp/BeatsprintVisualArm.request")) {
   File.Delete("Temp/BeatsprintVisualArm.request");SessionState.SetString(Flag,"regression");
   Directory.CreateDirectory("TestResults/Visual");File.WriteAllText("TestResults/VisualPlay.txt","RUNNING");
  }
  EditorApplication.playModeStateChanged+=ModeChanged;EditorApplication.update+=Watch;
 }
 public static void BeginBatch() {
  VisualSystemSetup.ApplyBatch();
  var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  foreach(var set in VisualSystemSetup.Components<VisualDecorationSet>(scene)) set.Apply();
  UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
  UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
  SessionState.SetBool(Flag+"batch",true);Begin();
 }
 [MenuItem("Tools/Beatsprint/Phase 03.2/Run Visual and Gameplay Tests")]
 public static void Begin() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first.");
  SessionState.SetString(Flag,"regression");
  Directory.CreateDirectory("TestResults/Visual");
  File.WriteAllText("TestResults/VisualPlay.txt","RUNNING");
  TrackTurnPlayValidation.Begin();
 }
 static void Watch() {
  if(string.IsNullOrEmpty(SessionState.GetString(Flag,"")) || !EditorApplication.isPlaying) return;
  EditorApplication.QueuePlayerLoopUpdate();
  if(deadline>0 && EditorApplication.timeSinceStartup>deadline) Fail("Play timeout; frames="+frames);
 }
 static void ModeChanged(PlayModeStateChange state) {
  string mode=SessionState.GetString(Flag,"");if(mode=="") return;
  if(state==PlayModeStateChange.EnteredPlayMode) EditorApplication.delayCall+=()=>{
   if(!EditorApplication.isPlaying) return;
   try {
    visuals=UnityEngine.Object.FindAnyObjectByType<VisualThemeController>();clock=UnityEngine.Object.FindAnyObjectByType<BeatClock>();
    run=UnityEngine.Object.FindAnyObjectByType<PrototypeRun>();motor=UnityEngine.Object.FindAnyObjectByType<RunnerMotor>();
    camera=Camera.main;pulse=visuals.GetComponent<BeatReactiveVisual>();
    edge=motor.Route.Segments[0].transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial;
    materialCount=visuals.RuntimeMaterialCount;
    decorations=visuals.GetComponentsInChildren<BeatReactiveVisual>(true).Where(p=>p!=pulse).Select(p=>p.transform).ToArray();
    restScales=decorations.Select(t=>t.localScale).ToArray();
    frames=events=errors=0;baseReceived=pulse.ReceivedBeats;
    minPulse=1;peakPulse=0;minEmission=float.MaxValue;peakEmission=0;
    colorChanged=scaleChanged=false;captured=new bool[4];failure=null;
    previousColor=initialColor=visuals.Current.primary;lastMusic=clock.MusicTime;
    frameMs=new List<double>();cpuMs=new List<double>();maxDraws=maxTriangles=0;
    oldBackground=Application.runInBackground;Application.runInBackground=true;
    clock.Beat+=OnBeat;Application.logMessageReceived+=OnLog;
    cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);
    draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count",1);
    triangles=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count",1);
    var probe=visuals.gameObject.AddComponent<Beatsprint.Tests.VisualPlayProbe>();
    if(mode=="tempo") probe.Tick=TickTempo;
    else {
     // Keep input before gameplay; measure camera after its LateUpdate, including slow capture frames.
     motor.GetComponent<Beatsprint.Tests.TrackTurnPlayDriver>().Tick=null;
     probe.Tick=()=>{TrackTurnPlayValidation.TickRuntime();TickRegression();};
    }
    deadline=EditorApplication.timeSinceStartup+(mode=="tempo"?35:100);
    if(mode=="tempo") {
     run.enabled=false;motor.enabled=false;tempo=0;pauseWall=-1;
     visuals.GetComponent<PaletteTransitionController>().AutomaticTransitions=false;
     StartTempo();
    }
   } catch(Exception e) {Fail(e.ToString());}
  };
  else if(state==PlayModeStateChange.ExitingPlayMode) {
   if(clock) clock.Beat-=OnBeat;
   Application.logMessageReceived-=OnLog;Application.runInBackground=oldBackground;
   cpu.Dispose();draws.Dispose();triangles.Dispose();
   if(testTrack) UnityEngine.Object.Destroy(testTrack);
   if(mode=="regression") {
    try {
     Check(frames>500,"Not enough actual Play frames");
     Check(events==pulse.ReceivedBeats-baseReceived,"Duplicate/lost beat subscriptions");
     Check(captured.All(c=>c),"Missing route screenshots");
     Check(peakPulse>.8f && minPulse<.1f && peakEmission>minEmission+.2f,"Emission did not react");
     Check(colorChanged,"Palette sequence did not transition");
     Check(scaleChanged,"Visible decorations did not pulse in scale");
     Check(errors==0,"Runtime errors");
     var sorted=frameMs.OrderBy(x=>x).ToArray();
     string perf=sorted.Length==0?"No frame samples":
      "Frames="+frames+"; GameView="+width+"x"+height+"; median interval="+sorted[sorted.Length/2].ToString("F2")+" ms; p95="+sorted[(int)((sorted.Length-1)*.95)].ToString("F2")+" ms; mean CPU Main Thread="+(cpuMs.Count>0?cpuMs.Average().ToString("F2"):"unavailable")+" ms; max draws="+maxDraws+"; max triangles="+maxTriangles+". Editor measurements, not a 1080p standalone benchmark.";
     File.WriteAllText("TestResults/VisualPerformance.txt",perf);
     if(failure==null) File.WriteAllText("TestResults/VisualPlay.txt","PASS: live Play frames with rendered Aero Pop scene; 134 BPM event count="+events+" exactly matched pulse subscriptions; bounded pulse/emission changed; smooth palette sequence and decorative scale pulses; fixed runtime material pool="+materialCount+" across death/retry; four 1920x1080 scene captures; no runtime errors.\n"+perf);
    } catch(Exception e) {failure=e.Message;File.WriteAllText("TestResults/VisualPlay.txt","FAIL: "+failure);}
   }
  } else if(state==PlayModeStateChange.EnteredEditMode) {
   deadline=0;
   if(mode=="regression") {
    bool passed=File.Exists("TestResults/TrackTurnsPlay.txt") && File.ReadAllText("TestResults/TrackTurnsPlay.txt").StartsWith("PASS") && File.ReadAllText("TestResults/VisualPlay.txt").StartsWith("PASS");
    if(passed) {
     SessionState.SetString(Flag,"tempo");EditorApplication.delayCall+=()=>EditorApplication.EnterPlaymode();return;
    }
   }
   SessionState.SetString(Flag,"");
   if(SessionState.GetBool(Flag+"batch",false)) {
    SessionState.SetBool(Flag+"batch",false);
    bool ok=File.ReadAllText("TestResults/VisualPlay.txt").StartsWith("PASS") && File.Exists("TestResults/VisualTempo.txt") && !File.ReadAllText("TestResults/VisualTempo.txt").Contains("FAIL");
    EditorApplication.Exit(ok?0:1);
   }
  }
 }
 static void OnLog(string condition,string trace,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void OnBeat(long beat) {events++;tempoEvents++;}
 static void Check(bool value,string message) {if(!value) throw new InvalidOperationException(message);}
 static void Fail(string message) {
  if(failure!=null) return;failure=message;
  File.WriteAllText(SessionState.GetString(Flag,"")=="tempo"?"TestResults/VisualTempo.txt":"TestResults/VisualPlay.txt","FAIL: "+message);
  EditorApplication.ExitPlaymode();
 }
 static void TickRegression() {
  if(failure!=null) return;
  try {
   frames++;width=camera.pixelWidth;height=camera.pixelHeight;
   for(int i=0;i<decorations.Length;i++) if(decorations[i].gameObject.activeInHierarchy && Vector3.Distance(decorations[i].localScale,restScales[i])>.02f) scaleChanged=true;
   if(frames>120 && Time.unscaledDeltaTime>0) {
    frameMs.Add(Time.unscaledDeltaTime*1000);
    if(cpu.Valid && cpu.LastValue>0) cpuMs.Add(cpu.LastValue/1000000.0);
    if(draws.Valid) maxDraws=Math.Max(maxDraws,draws.LastValue);
    if(triangles.Valid) maxTriangles=Math.Max(maxTriangles,triangles.LastValue);
   }
   Check(visuals.RuntimeMaterialCount==materialCount,"Runtime material pool grew");
   if(clock.State==BeatClock.MusicState.Playing) {
    peakPulse=Mathf.Max(peakPulse,pulse.Pulse);minPulse=Mathf.Min(minPulse,pulse.Pulse);
    float e=edge.GetColor("_EmissionColor").maxColorComponent;
    peakEmission=Mathf.Max(peakEmission,e);minEmission=Mathf.Min(minEmission,e);
    if(clock.MusicTime>=lastMusic && lastMusic>0)
     Check(Vector4.Distance(visuals.Current.primary,previousColor)<2*Time.unscaledDeltaTime+.025f,"Palette jumped abruptly");
    colorChanged|=Vector4.Distance(visuals.Current.primary,initialColor)>.1f;
    if(run.Attempt==2) {
     double s=motor.RouteDistance;
     int shot=s>310?3:s>267?2:s>124?1:s>15?0:-1;
     if(shot>=0 && !captured[shot]) {Capture("TestResults/Visual/"+new[]{"01-straight","02-right-turn","03-left-turn","04-palette"}[shot]+".png");captured[shot]=true;}
    }
   }
   previousColor=visuals.Current.primary;lastMusic=clock.MusicTime;
  } catch(Exception e) {Fail(e.ToString());}
 }
 static void StartTempo() {
  clock.Stop();
  var nextTrack=UnityEngine.Object.Instantiate(clock.Track);
  if(testTrack) UnityEngine.Object.Destroy(testTrack);
  testTrack=nextTrack;
  testTrack.name="Temporary visual tempo test";testTrack.SetClip(null);
  var so=new SerializedObject(testTrack);so.FindProperty("bpm").floatValue=Tempos[tempo];so.ApplyModifiedPropertiesWithoutUndo();
  clock.SetTrack(testTrack);tempoEvents=0;tempoBaseline=pulse.ReceivedBeats;reenabled=false;
  clock.RestartFrom(0,.3);
  if(tempo==0) visuals.TransitionTo(AssetDatabase.LoadAssetAtPath<VisualThemeData>(VisualSystemSetup.Root+"/Themes/Citrus Pop - Lime Yellow.asset"));
  if(tempo==0) File.WriteAllText("TestResults/VisualTempo.txt","RUNNING isolated visual tempo tests (silent temporary track clones).\n");
 }
 static void TickTempo() {
  if(failure!=null) return;
  try {
   frames++;
   if(pauseWall>=0) {
    Check(clock.MusicTime==lastMusic && Mathf.Abs(pulse.Pulse-frozenPulse)<.0001,"Paused visual clock advanced");
    Check(Vector4.Distance(visuals.Current.primary,frozenPalette.primary)<.0001,"Palette advanced while paused");
    if(EditorApplication.timeSinceStartup-pauseWall<.35) return;
    clock.Resume();pauseWall=-2;return;
   }
   if(!clock.IsPlaying) return;
   if(tempo==0 && pauseWall==-1 && clock.MusicTime>clock.BeatDuration*3+.05) {
    clock.Pause();lastMusic=clock.MusicTime;frozenPulse=pulse.Pulse;frozenPalette=visuals.Current;pauseWall=EditorApplication.timeSinceStartup;return;
   }
   if(!reenabled && clock.MusicTime>clock.BeatDuration*4+.12) {
    pulse.enabled=false;pulse.enabled=true;reenabled=true;
   }
   Check(pulse.Pulse>=0 && pulse.Pulse<=1,"Unbounded pulse");
   if(clock.MusicTime<8*clock.BeatDuration+.1) return;
   Check(tempoEvents==9 && pulse.ReceivedBeats-tempoBaseline==tempoEvents,"Beat count/re-enable failed at "+Tempos[tempo]);
   File.AppendAllText("TestResults/VisualTempo.txt","PASS "+Tempos[tempo]+" BPM: nine beats (indices 0..8), single subscription after disable/re-enable; bounded envelope.\n");
   tempo++;
   if(tempo<Tempos.Length) StartTempo();
   else {
    Check(errors==0,"Runtime errors during tempo tests");
    File.AppendAllText("TestResults/VisualTempo.txt","PASS: 90/134/180 BPM; pause freezes pulse/palette; temporary test clips only, saved music asset untouched.");
    EditorApplication.ExitPlaymode();
   }
  } catch(Exception e) {Fail(e.ToString());}
 }
 public static void Preview() {camera=Camera.main;Directory.CreateDirectory("TestResults/Visual");Capture("TestResults/Visual/00-preview.png");}
 public static void Capture(string path) {
  if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null) throw new InvalidOperationException("No graphics device for visual capture.");
  var rt=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32);rt.Create();
  var previous=RenderTexture.active;float aspect=camera.aspect;
  var tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);
  try {
   camera.aspect=16f/9;
   RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest {destination=rt});
   RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply();
   File.WriteAllBytes(path,tex.EncodeToPNG());
  } finally {camera.aspect=aspect;RenderTexture.active=previous;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(tex);}
 }
}}
