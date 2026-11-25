using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Beatsprint.Editor {
[InitializeOnLoad]
public static class ReactiveSkyValidation {
 const string Flag="Beatsprint.ReactiveSkyTest";
 static ReactiveSkyController sky;
 static BeatClock clock;
 static Camera camera;
 static bool[] seen;
 static int frame,frames,stage,events,baseline,errors;
 static float maxRms,maxBand,minRms,pausePulse,maxBandSpread;
 static double start,deadline,pauseTime,pauseWall;
 static float[] pauseWeights;
 static int meshes, pendingMode=-1, captureFrame;
 static ReactiveSkyValidation() {EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Tick;}
 [MenuItem("Tools/Beatsprint/Phase 03.3/Test Six Modes and Audio")]
 public static void Begin() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Save scene first.");
  EditorSceneManager.OpenScene(VisualSystemSetup.ScenePath);
  Directory.CreateDirectory("TestResults/ReactiveSky");File.WriteAllText("TestResults/ReactiveSky.txt","RUNNING");
  SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();
 }
 public static void Batch() {SessionState.SetBool(Flag+"batch",true);Begin();}
 static void Changed(PlayModeStateChange state) {
  if(!SessionState.GetBool(Flag,false)) return;
  if(state==PlayModeStateChange.EnteredPlayMode) {
   sky=UnityEngine.Object.FindAnyObjectByType<ReactiveSkyController>();clock=sky.clock;camera=Camera.main;
   UnityEngine.Object.FindAnyObjectByType<PrototypeRun>().enabled=false;
   UnityEngine.Object.FindAnyObjectByType<RunnerMotor>().enabled=false;
   UnityEngine.Object.FindAnyObjectByType<FollowCamera>().enabled=false;
   Application.runInBackground=true;seen=new bool[6];pauseWeights=new float[6];
   stage=frames=events=errors=0;frame=-1;pendingMode=-1;maxRms=maxBand=maxBandSpread=0;minRms=1;
   deadline=EditorApplication.timeSinceStartup+90;start=EditorApplication.timeSinceStartup;
   Application.logMessageReceived+=Log;
  }
  if(state==PlayModeStateChange.EnteredEditMode) {
   SessionState.SetBool(Flag,false);Application.logMessageReceived-=Log;
   if(SessionState.GetBool(Flag+"batch",false)) {SessionState.SetBool(Flag+"batch",false);EditorApplication.Exit(File.ReadAllText("TestResults/ReactiveSky.txt").StartsWith("PASS")?0:1);}
  }
 }
 static void Log(string message,string stack,LogType type) {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert) errors++;}
 static void Beat(long index) {events++;}
 static void Check(bool condition,string message) {if(!condition) throw new InvalidOperationException(message);}
 static void Tick() {
  if(!SessionState.GetBool(Flag,false) || !EditorApplication.isPlaying || !sky || stage==99) return;
  EditorApplication.QueuePlayerLoopUpdate();
  try {
   Check(EditorApplication.timeSinceStartup<deadline,"Timeout");
   if(frame==Time.frameCount) return;frame=Time.frameCount;frames++;
   if(stage==0) {
    if(EditorApplication.timeSinceStartup-start<1) return;
    Check(sky.panels.Select(p=>p.mode).Distinct().Count()==6,"Missing modes");
    Check(sky.GetComponentsInChildren<Collider>().Length==0,"Background collider");
    meshes=sky.panels.Select(p=>p.GetComponent<MeshFilter>().sharedMesh).Distinct().Count();
    Check(meshes==sky.panels.Length,"Panel mesh pooling invalid");
    sky.visualizerChangeInterval=4;sky.transitionBeats=1;sky.enableModeCycling=true;
    baseline=sky.ReceivedBeats;clock.Beat+=Beat;clock.RestartFrom(0,.3);stage=1;return;
   }
   if(stage==1) {
    Check(Mathf.Abs(sky.Weights.Sum()-1)<.001f,"Crossfade blanked the background");
    if(!clock.IsPlaying) return;
    if(clock.MusicTime>1 && sky.supportingVisualizerOpacity>0) {
     var active=sky.panels.Where(p=>p.GetComponent<MeshRenderer>().enabled).ToArray();
     Check(active.Length>10 && active.Select(p=>p.mode).Distinct().Count()>=3,"Supporting visualizer layers are not visible together");
    }
    maxRms=Mathf.Max(maxRms,sky.signal.Rms);minRms=Mathf.Min(minRms,sky.signal.Rms);
    for(int i=0;i<8;i++) maxBand=Mathf.Max(maxBand,sky.signal.Bands[i]);
    maxBandSpread=Mathf.Max(maxBandSpread,sky.signal.Bands.Max()-sky.signal.Bands.Min());
    int mode=(int)sky.CurrentMode;
    if(pendingMode>=0 && Time.frameCount>=captureFrame) {
     var panel=sky.panels.First(p=>(int)p.mode==pendingMode);
     Check(panel.GetComponent<MeshFilter>().sharedMesh.vertices.Any(v=>v.sqrMagnitude>1),"Visible panel geometry empty");
     Capture("TestResults/ReactiveSky/"+pendingMode+"-"+(SkyVisualizerMode)pendingMode+".png");seen[pendingMode]=true;pendingMode=-1;
    }
    if(pendingMode<0 && !seen[mode] && sky.Weights[mode]>.99f && clock.MusicTime>1) {
     var panel=sky.panels.First(p=>(int)p.mode==mode);
     camera.transform.SetPositionAndRotation(panel.transform.position-panel.transform.forward*25+Vector3.up*2,Quaternion.LookRotation(panel.transform.forward,Vector3.up));
     pendingMode=mode;captureFrame=Time.frameCount+3;
    }
    if(!seen.All(v=>v)) return;
    Check(maxRms>.001f && maxRms-minRms>.001f,"No varying real audio RMS detected");
    Check(maxBand>.001f,"No FFT signal detected");
    Check(maxBandSpread>.05f,"FFT bands saturated or indistinguishable");
    Check(sky.ReceivedBeats-baseline==events,"Duplicate/missing beat subscription");
    clock.Pause();pauseTime=clock.MusicTime;pauseWall=EditorApplication.timeSinceStartup;pausePulse=sky.Pulse;
    Array.Copy(sky.Weights,pauseWeights,6);stage=2;return;
   }
   if(stage==2) {
    Check(clock.MusicTime==pauseTime && sky.Pulse==pausePulse,"Paused pulse advanced");
    for(int i=0;i<6;i++) Check(sky.Weights[i]==pauseWeights[i],"Paused blend advanced");
    if(EditorApplication.timeSinceStartup-pauseWall<.5) return;
    clock.Resume();stage=3;return;
   }
   if(stage==3) {
    if(!clock.IsPlaying || clock.MusicTime<pauseTime+1) return;
    sky.enabled=false;sky.enabled=true;baseline=sky.ReceivedBeats;events=0;
    clock.RestartFrom(0,.3);stage=4;return;
   }
   if(stage==4) {
    if(!clock.IsPlaying || clock.MusicTime<1) return;
    Check(sky.CurrentMode==sky.initialMode,"Restart did not reset mode");
    Check(sky.ReceivedBeats-baseline==events,"Re-enable duplicated beats");
    Check(sky.panels.Select(p=>p.GetComponent<MeshFilter>().sharedMesh).Distinct().Count()==meshes,"Mesh count changed");
    var backdrop=sky.GetComponent<ReactiveSkyBackdrop>();
    if(backdrop) Check(backdrop.AppliedTime>.5f && sky.theme.RuntimeSky.GetFloat("_BackdropStrength")>.1f,"Reactive skybox not driven");
    Check(errors==0,"Runtime errors");
    File.WriteAllText("TestResults/ReactiveSky.txt","PASS: six modes rendered, real source RMS/FFT varied, five automatic crossfades conserved weight, pause froze pulse/palette weights, resume and restart passed, single subscription after disable/re-enable, stable "+meshes+" meshes. Frames="+frames+"; max RMS="+maxRms+"; min RMS="+minRms+"; max FFT band="+maxBand+"; sample reads="+sky.signal.SampleReads+". Six 1920x1080 close-up captures. Test-only interval=4 beats; saved scene remains 16.\n");
    Finish();
   }
  } catch(Exception e) {File.WriteAllText("TestResults/ReactiveSky.txt","FAIL: "+e);Finish();}
 }
 static void Finish() {stage=99;if(clock) clock.Beat-=Beat;EditorApplication.ExitPlaymode();}
 static void Capture(string path) {
  var rt=new RenderTexture(1920,1080,24);rt.Create();var old=RenderTexture.active;float aspect=camera.aspect;
  var tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);
  try {camera.aspect=16f/9;RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest {destination=rt});RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());}
  finally {camera.aspect=aspect;RenderTexture.active=old;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(tex);}
 }
}
}
