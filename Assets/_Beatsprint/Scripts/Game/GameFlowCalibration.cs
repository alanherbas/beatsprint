using System;using System.Collections;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 public double CalibrationTime=>editSource&&editSource.clip?(double)editSource.timeSamples/editSource.clip.frequency:0;
 public float CalibrationDuration=>editSource&&editSource.clip?editSource.clip.length:0;
 public void CalibrationTempo(float bpm,float offset){SetPreviewRhythm(bpm,offset,0);}
 public void CalibrationSeek(float seconds){if(editSource&&editSource.clip)editSource.timeSamples=Mathf.Clamp((int)(seconds*editSource.clip.frequency),0,editSource.clip.samples-1);}
 public void CalibrationToggle(){if(!editSource||!editClip)return;if(editSource.isPlaying){editSource.Pause();editPaused=true;}else{editSource.UnPause();if(!editSource.isPlaying)editSource.Play();editPaused=false;}}
 public IEnumerator CalibrationLoad(string path,float bpm,float offset,Func<bool> cancel,Action ready){int owner=OpenRhythmEditor(),generation=previewGeneration;EditPreviewLoading=true;yield return QuietShell(generation);if(cancel()||generation!=previewGeneration)yield break;var loaded=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Saves.DirectoryPath,loaded,s=>Status=s,true,cancel);if(cancel()||owner!=editOwner||generation!=previewGeneration){if(loaded.clip)Destroy(loaded.clip);yield break;}EditPreviewLoading=false;if(!loaded.clip){Status=loaded.error;yield break;}editClip=loaded.clip;previewClipOwned=true;editPath=path;EnsurePreviewSource();editSource.clip=editClip;editSource.loop=false;editSource.volume=Saves.Data.options.music;SetPreviewRhythm(bpm,offset,0);editSource.Play();Status="";ready?.Invoke();}
}
}
