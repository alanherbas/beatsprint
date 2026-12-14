using System;
using System.IO;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 public double LastTempoMilliseconds {get;private set;}
 int editOwner,previewGeneration;AudioSource editSource;AudioClip editClip;string editPath;bool editPaused;CancellationTokenSource previewCancellation;
 public bool EditPreviewPlaying=>editSource&&editSource.isPlaying;
 public bool EditPreviewLoading {get;private set;}
 public PreviewTimings LastPreviewTimings {get;private set;}
 public int OpenRhythmEditor(){StopEditPreview();return ++editOwner;}
 public void CloseRhythmEditor(int owner){if(owner!=editOwner)return;Interlocked.Increment(ref editOwner);if(Busy)CancelLibraryWork();StopEditPreview();}
 public void StopEditPreview(){shellPreviewPreparing=false;ChoicePreviewSongId=null;focusPreviewWasPlaying=false;selectionPreviewVersion++;previewGeneration++;previewCancellation?.Cancel();previewCancellation?.Dispose();previewCancellation=null;EditPreviewLoading=false;if(editSource){editSource.Stop();editSource.clip=null;}if(editClip&&previewClipOwned)Destroy(editClip);editClip=null;previewClipOwned=true;editPath=null;editPaused=false;previewBpm=previewOffset=previewTimeBase=0;}
 public void StartEditPreview(int owner,string path,Action done,float startSeconds=0){if(owner!=editOwner)return;StopEditPreview();var song=Saves.Data.library.Find(s=>s.path==path);SetPreviewRhythm(song?.bpm??0,song?.offset??0,startSeconds);previewCancellation=new CancellationTokenSource();StartCoroutine(LoadEditPreview(owner,previewGeneration,path,startSeconds,previewCancellation.Token,done));}
 public void ToggleEditPreview(int owner,string path,Action done){if(owner!=editOwner)return;if(editClip&&editPath==path){if(editSource.isPlaying){editSource.Pause();editPaused=true;}else if(editPaused){editSource.UnPause();editPaused=false;}else editSource.Play();done?.Invoke();return;}StartEditPreview(owner,path,done);}
 IEnumerator LoadEditPreview(int owner,int generation,string path,float start,CancellationToken token,Action done){EditPreviewLoading=true;yield return QuietShell(generation);if(token.IsCancellationRequested||generation!=previewGeneration||owner!=editOwner)yield break;if(owner!=editOwner||generation!=previewGeneration)yield break;Status="Preparando canción…";var audio=new PreviewAudio();yield return PreviewAudioLoader.Load(path,Saves.DirectoryPath,start,audio,token);
  if(owner!=editOwner||generation!=previewGeneration||token.IsCancellationRequested){if(audio.clip)Destroy(audio.clip);yield break;}
  EditPreviewLoading=false;LastPreviewTimings=audio.timings;
  if(audio.clip){previewClipOwned=true;editClip=audio.clip;editPath=path;if(!editSource){var go=new GameObject("Song edit preview");go.transform.SetParent(transform,false);editSource=go.AddComponent<AudioSource>();editSource.playOnAwake=false;editSource.spatialBlend=0;editSource.dopplerLevel=0;}editSource.clip=editClip;editSource.pitch=1;editSource.loop=false;editSource.volume=0;if(audio.timings.nativeStreaming&&start>0)editSource.time=Mathf.Clamp(start,0,Mathf.Max(0,editClip.length-1));previewTimeBase=audio.timings.nativeStreaming?0:start;editSource.Play();if(!applicationFocused){editSource.Pause();editPaused=true;focusPreviewWasPlaying=true;}StartCoroutine(FadePreview(generation,true));Status="";}else Status=audio.error??"No se pudo abrir esta canción.";done?.Invoke();
 }
 bool focusPreviewWasPlaying;
 void OnApplicationFocus(bool focused){if(applicationFocused==focused)return;applicationFocused=focused;if(!focused){focusPreviewWasPlaying=EditPreviewPlaying;if(focusPreviewWasPlaying){editSource.Pause();editPaused=true;}StopShellAudio();}else if(focusPreviewWasPlaying&&editSource&&editClip){editSource.UnPause();editPaused=false;focusPreviewWasPlaying=false;}}

 void OnDisable(){StopEditPreview();StopShellAudio();}
 void PreviewSceneChanged(UnityEngine.SceneManagement.Scene before,UnityEngine.SceneManagement.Scene after){StopEditPreview();}
 void OnDestroy(){UnityEngine.SceneManagement.SceneManager.activeSceneChanged-=PreviewSceneChanged;StopEditPreview();StopShellAudio();ReleaseShellContent();if(Instance==this)Instance=null;}
 public void DetectTempoForEdit(int owner,string path,LocalSong existing,Action<TempoEstimate> done){if(owner!=editOwner||Busy)return;Interlocked.Exchange(ref cancelImport,0);StartCoroutine(DetectEdit(owner,path,existing,done));}
 IEnumerator DetectEdit(int owner,string path,LocalSong existing,Action<TempoEstimate> done){Busy=true;var audio=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Saves.DirectoryPath,audio,value=>Status=value,false);TempoEstimate estimate=null;
  if(audio.error==null&&owner==editOwner)yield return AnalyzeTempo(audio,true,()=>Volatile.Read(ref editOwner)!=owner,value=>estimate=value);
  bool stored=true;bool accepted=owner==editOwner&&Volatile.Read(ref cancelImport)==0&&estimate!=null;if(accepted&&existing!=null){var previous=existing.tempo;existing.tempo=estimate;if(!Saves.Save()){existing.tempo=previous;stored=false;}}
  if(audio.clip)Destroy(audio.clip);Busy=false;Status=audio.error??(accepted?(!stored?"No se pudo guardar el análisis. Tu BPM se conserva.":estimate.confidence<.55f?"Confianza baja. Puedes marcar o editar el ritmo.":"Ritmo detectado. Confirma si quieres aplicarlo."):"Análisis cancelado");if(owner==editOwner)done?.Invoke(accepted?estimate:null);
 }
 IEnumerator AnalyzeTempo(LoadedLocalAudio audio,bool force,Func<bool> abandoned,Action<TempoEstimate> done){
  var tempoWatch=System.Diagnostics.Stopwatch.StartNew();LastTempoFromCache=false;Status="Analizando ritmo…";string folder=Path.Combine(Saves.DirectoryPath,"tempo-cache"),cache=Path.Combine(folder,SaveService.Hash(audio.hash+OfflineTempoEstimator.Parameters)+".json");TempoEstimate estimate=null;
  if(!force&&File.Exists(cache)){try{estimate=JsonUtility.FromJson<TempoEstimate>(File.ReadAllText(cache));if(estimate==null||estimate.version!=OfflineTempoEstimator.Version||estimate.sourceHash!=audio.hash||!OfflineTempoEstimator.ValidEstimate(estimate))estimate=null;LastTempoFromCache=estimate!=null;}catch(Exception e)when(e is IOException||e is ArgumentException){estimate=null;}}
  if(estimate==null){string pcmPath=audio.pcmPath;var task=Task.Run(()=>{using(var pcm=new WavePcmSource(pcmPath))return OfflineTempoEstimator.Analyze(pcm,()=>Volatile.Read(ref cancelImport)!=0||(abandoned!=null&&abandoned()));});while(!task.IsCompleted)yield return null;
   if(task.IsFaulted){if(task.Exception.GetBaseException() is OperationCanceledException)Interlocked.Exchange(ref cancelImport,1);else{Status="No estamos seguros del ritmo. Puedes marcarlo manualmente.";Debug.LogWarning("Tempo estimation failed: "+task.Exception.GetBaseException().GetType().Name);}}
   else if(!task.IsCanceled&&Volatile.Read(ref cancelImport)==0&&(abandoned==null||!abandoned())){estimate=task.Result;estimate.sourceHash=audio.hash;try{Directory.CreateDirectory(folder);File.WriteAllText(cache,JsonUtility.ToJson(estimate));}catch(IOException){Status="Ritmo calculado; no se pudo guardar su caché.";}}
  }
  LastTempoMilliseconds=tempoWatch.Elapsed.TotalMilliseconds;done(estimate);
 }
 public bool ApplyConfirmedBpm(LocalSong song,float bpm,string source,TempoEstimate estimate=null){if(Saves.ReadOnly||song==null||!float.IsFinite(bpm)||bpm<30||bpm>300){Status="No se pudo aplicar el BPM. Revisa el valor y el guardado.";return false;}float old=song.bpm;bool manual=song.manualBpm;string previousSource=song.bpmSource,recipe=song.recipeHash;var previousEstimate=song.tempo;
  song.bpm=bpm;song.manualBpm=source!="Automatic";song.bpmSource=source;if(estimate!=null)song.tempo=estimate;if(Math.Abs(old-bpm)>.0001f)song.recipeHash="";if(Saves.Save()){NotifyLibraryChanged();Status="BPM aplicado y guardado.";return true;}Status="No se pudo guardar. Tu BPM anterior se conserva.";song.bpm=old;song.manualBpm=manual;song.bpmSource=previousSource;song.recipeHash=recipe;song.tempo=previousEstimate;return false;
 }
}
}