using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 public AudioPipelineTimings LastImportTimings {get;private set;}
 int cancelImport;public bool LastTempoFromCache {get;private set;}public FolderImportReport LastFolderImport=>Imports?.Report;
 public string PlaylistNotice {get;private set;}="";public string ActivePlaylistId{get;private set;}public string[] PlaylistOrder{get;private set;}=Array.Empty<string>();public int PlaylistPosition{get;private set;}=-1;
 public void CancelLibraryWork(){if(!Busy&&Imports&&Imports.Active)Imports.Cancel();Interlocked.Exchange(ref cancelImport,1);}
 public void ImportSong(string path,string title,string artist,float bpm,float offset,int seed,LocalSong existing,Action<LocalSong> done,bool detect=false,string rhythmSource=null,TempoEstimate rhythmEstimate=null){if(Busy||Saves.ReadOnly)return;Interlocked.Exchange(ref cancelImport,0);StartCoroutine(ImportOne(path,title,artist,bpm,offset,seed,existing,done,detect,rhythmSource,rhythmEstimate));}
 IEnumerator ImportOne(string path,string title,string artist,float bpm,float offset,int seed,LocalSong existing,Action<LocalSong> done,bool detect,string rhythmSource=null,TempoEstimate rhythmEstimate=null){
  var importWatch=System.Diagnostics.Stopwatch.StartNew();Busy=true;LastTempoFromCache=false;var loaded=new LoadedLocalAudio();yield return AudioFileLoader.Load(path,Saves.DirectoryPath,loaded,value=>Status=value,true,()=>Volatile.Read(ref cancelImport)!=0);
  LastImportTimings=loaded.timings;if(loaded.error!=null){Busy=false;Status=loaded.error;yield break;}
  TempoEstimate estimate=null;bool cancelled=Volatile.Read(ref cancelImport)!=0;
  if(detect&&!cancelled){yield return AnalyzeTempo(loaded,false,null,value=>estimate=value);cancelled=Volatile.Read(ref cancelImport)!=0;LastImportTimings.bpmMs=LastTempoMilliseconds;}
  if(cancelled){Destroy(loaded.clip);Busy=false;Status="Importación cancelada. Tus canciones se conservan.";yield break;}
  LocalSong song=null;bool inserted=false;string previous=existing!=null?JsonUtility.ToJson(existing):null;
  try{LocalMusicLibrary.Validate(path,bpm,offset);var duplicate=Saves.Data.library.Find(x=>x.contentHash==loaded.hash);song=existing??duplicate;
   // A repeated folder/file import never resets the user's corrected BPM or metadata.
   if(existing!=null&&duplicate!=null&&duplicate.id!=existing.id){Status="Esta canción ya está en tu biblioteca. Localiza el archivo correcto para esta entrada.";song=null;}else if(existing==null&&duplicate!=null){Status="La canción ya está en tu biblioteca.";}
   else {song=song??new LocalSong{id=Guid.NewGuid().ToString("N"),path=Path.GetFullPath(path),title=string.IsNullOrWhiteSpace(title)?LocalSongMetadata.Read(path).title:title,artist=string.IsNullOrWhiteSpace(artist)?LocalSongMetadata.Read(path).artist:artist,contentHash=loaded.hash};if(existing!=null){if(song.path!=Path.GetFullPath(path)||song.contentHash!=loaded.hash){song.path=Path.GetFullPath(path);song.contentHash=loaded.hash;song.recipeHash="";}song.title=string.IsNullOrWhiteSpace(title)?LocalSongMetadata.Read(path).title:title;song.artist=string.IsNullOrWhiteSpace(artist)?LocalSongMetadata.Read(path).artist:artist;}
    if(detect){bool preserve=existing!=null&&existing.manualBpm;song.tempo=estimate;song.manualBpm=preserve;if(preserve)bpm=existing.bpm;else if(estimate!=null&&ValidTempo(estimate.bpm))bpm=estimate.bpm;if(!preserve)song.bpmSource="Automatic";}
    else {song.manualBpm=rhythmSource!=null?rhythmSource!="Automatic":existing==null||existing.manualBpm||existing.bpm!=bpm;song.bpmSource=rhythmSource??(song.manualBpm?(existing!=null&&existing.bpm==bpm?existing.bpmSource:"Manual"):"Automatic");}
    if(!detect&&rhythmEstimate!=null&&rhythmEstimate.sourceHash==loaded.hash)song.tempo=rhythmEstimate;
    if(song.bpm!=bpm||song.offset!=offset||song.seed!=seed)song.recipeHash="";song.bpm=bpm;song.offset=offset;song.seed=seed;song.duration=loaded.clip.length;song.sampleRate=loaded.clip.frequency;song.channels=loaded.clip.channels;
    if(song.importedAt==0)song.importedAt=DateTime.UtcNow.Ticks;
    if(!Saves.Data.library.Contains(song)){Saves.Data.library.Add(song);inserted=true;}if(!Saves.Save(()=>Volatile.Read(ref cancelImport)==0))throw new IOException("Save failed");NotifyLibraryChanged();Status=detect&&(estimate==null||estimate.confidence<.55)?"No estamos seguros del ritmo. Puedes ajustarlo en Editar canción.":"Canción guardada";
   }
  }catch(Exception e)when(e is IOException||e is ArgumentException||e is UnauthorizedAccessException){if(inserted&&song!=null)Saves.Data.library.Remove(song);if(existing!=null&&previous!=null)JsonUtility.FromJsonOverwrite(previous,existing);Status="No se pudo guardar esta canción. Revisa el archivo y sus permisos.";song=null;}
  finally{LastImportTimings.totalMs=importWatch.Elapsed.TotalMilliseconds;Destroy(loaded.clip);Busy=false;}
  if(song!=null)done?.Invoke(song);
 }
 static bool ValidTempo(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value)&&value>=30&&value<=400;
 public void Redetect(LocalSong song,Action<LocalSong> done){if(Busy||song==null)return;int owner=OpenRhythmEditor();DetectTempoForEdit(owner,song.path,song,result=>{CloseRhythmEditor(owner);if(result!=null)done?.Invoke(song);});}
 public void ImportFolder(string path,Action done){if(!Imports.EnqueueFolder(path,done))Status="No se pudo añadir esa carpeta. Revisa el acceso o espera a que termine la cancelación.";}
 public void PlayPlaylist(MusicPlaylist playlist){if(Busy||playlist==null)return;CancelPendingPlayback();PlaylistNotice="";ActivePlaylistId=playlist.id;PlaylistOrder=new PlaylistService(Saves).Order(playlist,unchecked((int)DateTime.UtcNow.Ticks));PlaylistPosition=-1;NextPlaylistSong();}
 public bool HasNextPlaylistSong=>PlaylistPosition+1<PlaylistOrder.Length;
 public void NextPlaylistSong(){if(Busy||WaitingForSongRhythm)return;while(HasNextPlaylistSong){PlaylistPosition++;var song=Saves.Data.library.Find(s=>s.id==PlaylistOrder[PlaylistPosition]);if(song==null||!File.Exists(song.path)){Status="Una canción ya no está disponible. Puedes localizarla en Biblioteca.";continue;}if(PendingRhythm(song)){AwaitRhythmIfNeeded(song);return;}if(Current!=null){var session=UnityEngine.Object.FindAnyObjectByType<Parkour.ParkourSession>();if(session){session.GetComponent<GameSessionBridge>()?.PrepareForNavigation();session.LeaveForNavigation();}ReleaseAudio();Current=null;}Free(song);return;}PlaylistNotice="No hay más canciones disponibles. Revisa los archivos en Canciones.";Status=PlaylistNotice;if(Current!=null)Home();}
 public void SetPlaylistNotice(string message){PlaylistNotice=message??"";}public void ClearPlaylistSession(){PlaylistNotice="";ActivePlaylistId=null;PlaylistOrder=Array.Empty<string>();PlaylistPosition=-1;}
}
}
