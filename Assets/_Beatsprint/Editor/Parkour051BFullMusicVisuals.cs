using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Beatsprint.Parkour;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad] public static class Parkour051BFullMusicVisuals {
 const string Flag="Beatsprint.051B.FullVisuals";static ParkourSession session;static SkyAudioSignal signal;static ReactiveSkyController sky;static MusicFeatureProvider features;
 static readonly HashSet<long> beats=new HashSet<long>();static readonly HashSet<SkyVisualizerMode> modes=new HashSet<SkyVisualizerMode>();static readonly List<double> frames=new List<double>();
 static double deadline,lastFrame,lastSong,quiet,strong;static int quietCount,strongCount,errors;static string result;static Vector3 spawn;
 static Parkour051BFullMusicVisuals(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=()=>{if(SessionState.GetBool(Flag,false)){EditorApplication.QueuePlayerLoopUpdate();if(EditorApplication.isPlaying&&deadline>0&&EditorApplication.timeSinceStartup>deadline)Finish("FAIL full-song visuals timeout");}};}
 public static void Batch(){EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);AutomatedAudioSilence.EnableForBatch();SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){
   session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();session.captureMouse=false;session.input.enabled=false;session.chase.settings=UnityEngine.Object.Instantiate(session.settings);session.chase.settings.enableChaseZone=false;
   signal=UnityEngine.Object.FindAnyObjectByType<SkyAudioSignal>();sky=UnityEngine.Object.FindAnyObjectByType<ReactiveSkyController>();features=UnityEngine.Object.FindAnyObjectByType<MusicFeatureProvider>();spawn=session.motor.transform.position;
   result=null;errors=quietCount=strongCount=0;quiet=strong=lastSong=lastFrame=0;beats.Clear();modes.Clear();frames.Clear();Application.runInBackground=true;deadline=EditorApplication.timeSinceStartup+session.song.Clip.length+35;
   session.clock.Beat+=Beat;Application.logMessageReceived+=Log;var driver=session.motor.gameObject.AddComponent<Beatsprint.Tests.ParkourTestDriver>();driver.AfterUpdate=Tick;
  }else if(state==PlayModeStateChange.ExitingPlayMode){if(session)session.clock.Beat-=Beat;Application.logMessageReceived-=Log;}
  else if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Flag,false);EditorApplication.Exit(result!=null&&result.StartsWith("PASS")?0:1);}
 }
 static void Beat(long index){if(!beats.Add(index))Finish("FAIL duplicate beat in full-song visuals");}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
 static void Tick(){try{
  if(errors>0)throw new Exception("Runtime error.");if(!session.ControlsAllowed)return;
  double now=session.clock.MusicTime;if(now<lastSong)throw new Exception("Musical time restarted.");lastSong=now;
  if(session.Deaths!=0||session.State!=ParkourRunState.Active||Vector3.Distance(spawn,session.motor.transform.position)>.15f)throw new Exception("Idle fixture moved/died/finished.");
  if(lastFrame>0)frames.Add((EditorApplication.timeSinceStartup-lastFrame)*1000);lastFrame=EditorApplication.timeSinceStartup;modes.Add(sky.CurrentMode);
  if(now<session.song.Clip.length){float level=features.Current.visualIntensity;if(level<.25f){quiet+=signal.ExpressiveIntensity;quietCount++;}if(level>.65f){strong+=signal.ExpressiveIntensity;strongCount++;}}
  if(now<session.song.Clip.length+1)return;
  if(!features.UsingAnalysis||modes.Count!=6||sky.ModeChanges<20||quietCount==0||strongCount==0||strong/strongCount<quiet/quietCount+.2||session.clock.GetComponent<AudioSource>().isPlaying)throw new Exception("Full track mode/contrast/natural clip end coverage failed.");
  frames.Sort();Finish($"PASS full original freak_it.wav playback in fixed Parkour_Prototype, {now:F3}s observed; all6visualizer modes, {sky.ModeChanges} changes, {beats.Count} unique beats, {signal.SampleReads} sample reads; quiet/strong filtered means={quiet/quietCount:F4}/{strong/strongCount:F4} ({quietCount}/{strongCount} frame observations). Natural clip end continues silent logical clock; player remained stationary/active, no victory or errors. Chase/input disabled only on runtime test instance, no scene save, no route change. Editor frame median={frames[frames.Count/2]:F2}ms p95={frames[(int)(frames.Count*.95)]:F2}ms; not standalone benchmark. NOT certification of procedural3D gameplay contrast.");
 }catch(Exception e){Finish("FAIL "+e);}}
 static void Finish(string value){if(result!=null)return;result=value;Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/FullMusicVisuals.txt",value);Debug.Log(value);EditorApplication.ExitPlaymode();}
}
}
