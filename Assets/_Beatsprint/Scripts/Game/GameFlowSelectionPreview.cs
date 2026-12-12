using System.Collections;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 int selectionPreviewVersion;bool previewClipOwned=true;
 public void PreviewSelection(LocalSong song){if(song==null||SongUnavailable(song)){StopEditPreview();return;}RequestSelectionPreview(song.path,null,song.duration,song.bpm,song.offset);}
 static bool SongUnavailable(LocalSong song)=>!System.IO.File.Exists(song.path)||!song.manualBpm&&(song.analysisState=="Pending"||song.analysisState=="Deferred");
 public void PreviewSelection(MusicTrackData track){if(!track||!track.Clip){StopEditPreview();return;}RequestSelectionPreview(null,track.Clip,track.Clip.length,(float)track.Bpm,(float)track.BeatOffsetSeconds);}
 void RequestSelectionPreview(string path,AudioClip clip,float duration,float bpm,float offset){int version=++selectionPreviewVersion;StartCoroutine(SelectionPreview(version,path,clip,duration,bpm,offset));}
 IEnumerator SelectionPreview(int version,string path,AudioClip clip,float duration,float bpm,float offset){
  var settings=ArtPresentationSettings.Current;yield return new WaitForSecondsRealtime(settings.previewDebounce);if(version!=selectionPreviewVersion)yield break;
  if(editSource&&editSource.isPlaying){float volume=editSource.volume;for(float t=0;t<settings.previewFade;t+=Time.unscaledDeltaTime){if(version!=selectionPreviewVersion)yield break;editSource.volume=volume*(1-t/settings.previewFade);yield return null;}}
  if(version!=selectionPreviewVersion)yield break;int owner=OpenRhythmEditor();
  float start=Mathf.Clamp(duration*settings.previewStartFraction,0,Mathf.Max(0,duration-settings.previewSeconds));
  if(clip){yield return QuietShell();if(owner!=editOwner)yield break;SetPreviewRhythm(bpm,offset,0);previewClipOwned=false;editClip=clip;EnsurePreviewSource();editSource.clip=clip;editSource.volume=0;editSource.time=start;editSource.Play();StartCoroutine(FadePreview(previewGeneration,true));}
  else {StartEditPreview(owner,path,null,start);SetPreviewRhythm(bpm,offset,start);}
  // StartEditPreview resets selectionPreview while releasing the preceding session.
  int generation=previewGeneration;float elapsed=0;
  while(generation==previewGeneration&&(EditPreviewLoading||elapsed<settings.previewSeconds)){if(!EditPreviewLoading)elapsed+=Time.unscaledDeltaTime;yield return null;}
  if(generation!=previewGeneration)yield break;yield return FadePreview(generation,false);if(generation==previewGeneration)StopEditPreview();
 }
 void EnsurePreviewSource(){if(editSource)return;var go=new GameObject("Song edit preview");go.transform.SetParent(transform,false);editSource=go.AddComponent<AudioSource>();editSource.playOnAwake=false;editSource.spatialBlend=0;editSource.dopplerLevel=0;}
 IEnumerator FadePreview(int generation,bool entering){float initial=editSource?editSource.volume:0;float duration=ArtPresentationSettings.Current.previewFade;for(float t=0;t<duration;t+=Time.unscaledDeltaTime){if(generation!=previewGeneration||!editSource)yield break;editSource.volume=Mathf.Lerp(initial,entering?Saves.Data.options.music:0,Mathf.SmoothStep(0,1,t/duration));yield return null;}if(generation==previewGeneration&&editSource)editSource.volume=entering?Saves.Data.options.music:0;}
}
}
