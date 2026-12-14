using System;using System.IO;using System.Threading;using System.Collections;using System.Collections.Generic;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 readonly List<AudioClip> ownedShellClips=new List<AudioClip>();int shellContentGeneration;LoadedLocalAudio shellLoad;
 public bool ShellContentReady {get;private set;}
 IEnumerator LoadShellPackage(){
  var files=DemoPackage.Manifest?.shellAudio;if(files==null){ShellContentReady=true;yield break;}int generation=shellContentGeneration;var profile=ShellAudioProfile.Current;
  var cues=new[]{files.menu,files.intro,files.victory,files.defeat};
  for(int i=0;i<cues.Length;i++){var cue=cues[i];if(string.IsNullOrEmpty(cue?.path))continue;string path=DemoPackage.Resolve(cue.path);shellLoad=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Path.Combine(Saves.DirectoryPath,"shell-content"),shellLoad,_=>{},true,()=>Volatile.Read(ref shellContentGeneration)!=generation);
   if(generation!=shellContentGeneration){if(shellLoad.clip)Destroy(shellLoad.clip);yield break;}
   if(!shellLoad.clip){Debug.LogWarning("Presentation cue could not load ("+i+"): "+shellLoad.error);continue;}
   var clip=shellLoad.clip;ownedShellClips.Add(clip);if(i==1)profile.intro=clip;else if(i==2)profile.victory=clip;else if(i==3)profile.defeat=clip;else {profile.menu=clip;profile.menuBpm=cue.bpm>=30?cue.bpm:ArtPresentationSettings.Current.menuBpm;profile.menuOffsetSeconds=cue.offset;}
   shellLoad=null;yield return null;
  }
  ShellContentReady=true;
 }
 void ReleaseShellContent(){Interlocked.Increment(ref shellContentGeneration);if(shellLoad?.clip)Destroy(shellLoad.clip);shellLoad=null;foreach(var clip in ownedShellClips)if(clip)Destroy(clip);ownedShellClips.Clear();}
}
}
