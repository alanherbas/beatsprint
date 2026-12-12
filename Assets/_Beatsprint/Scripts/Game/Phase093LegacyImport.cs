using System;using System.IO;using System.Linq;using System.Collections;using System.Threading;using System.Threading.Tasks;using UnityEngine;
namespace Beatsprint.Game {
// Snapshot of the 09.2c sequential import path, only instantiated by --bs-phase093-benchmark.
public sealed class Phase093LegacyImport:MonoBehaviour {
 [NonSerialized]public SaveService Saves;public bool Busy;public string Status;int cancelImport;public bool LastTempoFromCache;public double LastTempoMilliseconds;[NonSerialized]public AudioPipelineTimings LastImportTimings;[NonSerialized]public FolderImportReport LastFolderImport; public void ImportSong(string path,string title,string artist,float bpm,float offset,int seed,LocalSong existing,Action<LocalSong> done,bool detect=false,string rhythmSource=null,TempoEstimate rhythmEstimate=null){if(Busy||Saves.ReadOnly)return;Interlocked.Exchange(ref cancelImport,0);StartCoroutine(ImportOne(path,title,artist,bpm,offset,seed,existing,done,detect,rhythmSource,rhythmEstimate));}
 IEnumerator ImportOne(string path,string title,string artist,float bpm,float offset,int seed,LocalSong existing,Action<LocalSong> done,bool detect,string rhythmSource=null,TempoEstimate rhythmEstimate=null){
  var importWatch=System.Diagnostics.Stopwatch.StartNew();Busy=true;LastTempoFromCache=false;var loaded=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Saves.DirectoryPath,loaded,value=>Status=value);
  LastImportTimings=loaded.timings;if(loaded.error!=null){Busy=false;Status=loaded.error;yield break;}
  TempoEstimate estimate=null;bool cancelled=Volatile.Read(ref cancelImport)!=0;
  if(detect&&!cancelled){yield return AnalyzeTempo(loaded,false,null,value=>estimate=value);cancelled=Volatile.Read(ref cancelImport)!=0;LastImportTimings.bpmMs=LastTempoMilliseconds;}
  if(cancelled){Destroy(loaded.clip);Busy=false;Status="Importación cancelada. Tus canciones se conservan.";yield break;}
  LocalSong song=null;
  try{LocalMusicLibrary.Validate(path,bpm,offset);var duplicate=Saves.Data.library.Find(x=>x.contentHash==loaded.hash);song=existing??duplicate;
   // A repeated folder/file import never resets the user's corrected BPM or metadata.
   if(existing!=null&&duplicate!=null&&duplicate.id!=existing.id){Status="Esta canción ya está en tu biblioteca. Localiza el archivo correcto para esta entrada.";song=null;}else if(existing==null&&duplicate!=null){Status="La canción ya está en tu biblioteca.";}
   else {song=song??LocalMusicLibrary.Add(Saves,path,title,artist,bpm,offset);if(existing!=null){if(song.path!=Path.GetFullPath(path)||song.contentHash!=loaded.hash)LocalMusicLibrary.Repair(Saves,song,path);song.title=string.IsNullOrWhiteSpace(title)?LocalSongMetadata.Read(path).title:title;song.artist=string.IsNullOrWhiteSpace(artist)?LocalSongMetadata.Read(path).artist:artist;}
    if(detect){bool preserve=existing!=null&&existing.manualBpm;song.tempo=estimate;song.manualBpm=preserve;if(preserve)bpm=existing.bpm;else if(estimate!=null&&ValidTempo(estimate.bpm))bpm=estimate.bpm;if(!preserve)song.bpmSource="Automatic";}
    else {song.manualBpm=rhythmSource!=null?rhythmSource!="Automatic":existing==null||existing.manualBpm||existing.bpm!=bpm;song.bpmSource=rhythmSource??(song.manualBpm?(existing!=null&&existing.bpm==bpm?existing.bpmSource:"Manual"):"Automatic");}
    if(!detect&&rhythmEstimate!=null&&rhythmEstimate.sourceHash==loaded.hash)song.tempo=rhythmEstimate;
    if(song.bpm!=bpm||song.offset!=offset||song.seed!=seed)song.recipeHash="";song.bpm=bpm;song.offset=offset;song.seed=seed;song.duration=loaded.clip.length;song.sampleRate=loaded.clip.frequency;song.channels=loaded.clip.channels;
    if(song.importedAt==0)song.importedAt=DateTime.UtcNow.Ticks;
    if(!Saves.Save())throw new IOException("Save failed");Status=detect&&(estimate==null||estimate.confidence<.55)?"No estamos seguros del ritmo. Puedes ajustarlo en Editar canción.":"Canción guardada";
   }
  }catch(Exception e)when(e is IOException||e is ArgumentException||e is UnauthorizedAccessException){Status="No se pudo guardar esta canción. Revisa el archivo y sus permisos.";song=null;}
  finally{LastImportTimings.totalMs=importWatch.Elapsed.TotalMilliseconds;Destroy(loaded.clip);Busy=false;}
  if(song!=null)done?.Invoke(song);
 }
 static bool ValidTempo(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value)&&value>=30&&value<=400;
 public void ImportFolder(string path,Action done){if(Busy||Saves.ReadOnly)return;Interlocked.Exchange(ref cancelImport,0);StartCoroutine(ImportDirectory(path,done));}
 IEnumerator ImportDirectory(string path,Action done){Busy=true;Status="Buscando canciones…";LastFolderImport=new FolderImportReport();var scan=Task.Run(()=>LibraryOperations.Discover(path,LastFolderImport,()=>Volatile.Read(ref cancelImport)!=0));while(!scan.IsCompleted)yield return null;if(scan.IsFaulted){Busy=false;Status="No se pudo abrir esa carpeta.";yield break;}
  foreach(var file in scan.Result){if(Volatile.Read(ref cancelImport)!=0){LastFolderImport.cancelled=true;break;}int before=Saves.Data.library.Count;bool ok=false;yield return ImportOne(file,"","",134,0,251106,null,song=>ok=true,true);if(ok){if(Saves.Data.library.Count>before)LastFolderImport.imported++;else LastFolderImport.duplicates++;}else LastFolderImport.failed++;Busy=true;Status=$"Importadas: {LastFolderImport.imported} / {LastFolderImport.found}";yield return null;}
  Busy=false;Status=(LastFolderImport.cancelled?"Importación cancelada. ":"")+$"Encontradas: {LastFolderImport.found} · Añadidas: {LastFolderImport.imported} · Duplicadas: {LastFolderImport.duplicates} · Fallidas: {LastFolderImport.failed}";done?.Invoke();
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

}}
