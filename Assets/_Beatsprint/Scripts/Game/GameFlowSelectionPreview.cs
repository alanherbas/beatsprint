using System.Collections;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 public string ChoicePreviewSongId {get;private set;}
 public void ToggleChoicePreview(LocalSong song){if(song==null||SongUnavailable(song))return;if(ChoicePreviewSongId==song.id){StopEditPreview();return;}ChoicePreviewSongId=song.id;RequestSelectionPreview(song.path,null,song.duration,song.bpm,song.offset,30,true,song.hasPreviewPoint?song.previewStartSeconds:-1); }
 public void StartLoadingPreview(LevelDestination destination){if(destination==null)return;if(editClip&&editSource&&editPath==destination.AudioPath){SetPreviewRhythm(destination.Bpm,destination.Offset,previewTimeBase);return;}if(Current?.track&&Current.track.Clip&&string.IsNullOrEmpty(destination.AudioPath)){RequestSelectionPreview(null,Current.track.Clip,Current.track.Clip.length,destination.Bpm,destination.Offset,30,true);return;}if(!string.IsNullOrEmpty(destination.AudioPath))RequestSelectionPreview(destination.AudioPath,null,destination.Duration,destination.Bpm,destination.Offset,30,true);}
 int selectionPreviewVersion;bool previewClipOwned=true;
 public void PreviewSelection(LocalSong song){if(song==null||SongUnavailable(song)){StopEditPreview();return;}RequestSelectionPreview(song.path,null,song.duration,song.bpm,song.offset);}
 static bool SongUnavailable(LocalSong song)=>!System.IO.File.Exists(song.path)||!song.manualBpm&&(song.analysisState=="Pending"||song.analysisState=="Deferred");
 public void PreviewSelection(MusicTrackData track){if(!track||!track.Clip){StopEditPreview();return;}RequestSelectionPreview(null,track.Clip,track.Clip.length,(float)track.Bpm,(float)track.BeatOffsetSeconds);}
 void RequestSelectionPreview(string path,AudioClip clip,float duration,float bpm,float offset,float window=0,bool repeat=false,float point=-1){int version=++selectionPreviewVersion;StartCoroutine(SelectionPreview(version,path,clip,duration,bpm,offset,window,repeat,point,repeat?ChoicePreviewSongId:null));}
 IEnumerator SelectionPreview(int version,string path,AudioClip clip,float duration,float bpm,float offset,float window,bool repeat,float point,string choice){
  var settings=ArtPresentationSettings.Current;yield return new WaitForSecondsRealtime(settings.previewDebounce);if(version!=selectionPreviewVersion)yield break;
  if(editSource&&editSource.isPlaying){float volume=editSource.volume;for(float t=0;t<settings.previewFade;t+=Time.unscaledDeltaTime){if(version!=selectionPreviewVersion)yield break;editSource.volume=volume*(1-t/settings.previewFade);yield return null;}}
  if(version!=selectionPreviewVersion)yield break;int owner=OpenRhythmEditor(),expectedGeneration=previewGeneration;
  float span=window>0?window:settings.previewSeconds;float start=Mathf.Clamp(point>=0?point:duration*settings.previewStartFraction,0,Mathf.Max(0,duration-span));
  if(clip){yield return QuietShell(expectedGeneration);if(owner!=editOwner||expectedGeneration!=previewGeneration)yield break;SetPreviewRhythm(bpm,offset,0);previewClipOwned=false;editClip=clip;EnsurePreviewSource();editSource.clip=clip;editSource.volume=0;editSource.time=start;editSource.Play();StartCoroutine(FadePreview(previewGeneration,true));}
  else {StartEditPreview(owner,path,null,start);SetPreviewRhythm(bpm,offset,start);}
  // StartEditPreview resets selectionPreview while releasing the preceding session.
  ChoicePreviewSongId=choice;int generation=previewGeneration;float elapsed=0;
  while(generation==previewGeneration&&(repeat||PreparingLevel||EditPreviewLoading||elapsed<span)){if(!EditPreviewLoading&&!editClip)break;if(!EditPreviewLoading&&!editPaused&&applicationFocused){elapsed+=Time.unscaledDeltaTime;if((repeat||PreparingLevel)&&editSource&&editClip&&(!editSource.isPlaying||previewTimeBase+editSource.time>=Mathf.Min(duration>0?duration:float.PositiveInfinity,start+span))){editSource.time=LastPreviewTimings.nativeStreaming?start:0;editSource.Play();}}yield return null;}
  if(generation!=previewGeneration)yield break;yield return FadePreview(generation,false);if(generation==previewGeneration)StopEditPreview();
 }
 void EnsurePreviewSource(){if(editSource)return;var go=new GameObject("Song edit preview");go.transform.SetParent(transform,false);editSource=go.AddComponent<AudioSource>();editSource.playOnAwake=false;editSource.spatialBlend=0;editSource.dopplerLevel=0;}
 IEnumerator FadePreview(int generation,bool entering){float initial=editSource?editSource.volume:0;float duration=ArtPresentationSettings.Current.previewFade;for(float t=0;t<duration;t+=Time.unscaledDeltaTime){if(generation!=previewGeneration||!editSource)yield break;editSource.volume=Mathf.Lerp(initial,entering?Saves.Data.options.music*(PreparingLevel?.45f:1):0,Mathf.SmoothStep(0,1,t/duration));yield return null;}if(generation==previewGeneration&&editSource)editSource.volume=entering?Saves.Data.options.music*(PreparingLevel?.45f:1):0;}
}
}
