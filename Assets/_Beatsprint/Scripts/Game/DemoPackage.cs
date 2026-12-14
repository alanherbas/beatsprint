using System;
using System.IO;
using System.Collections;
using UnityEngine;
namespace Beatsprint.Game {
[Serializable] public sealed class PackagedAudioCue {public string path;public float bpm,offset;}
[Serializable] public sealed class PackagedShellAudio {public PackagedAudioCue menu,victory,defeat,intro;}
[Serializable] public sealed class PackagedSongArtwork {public string songId,contentHash,path;}
[Serializable] public sealed class DemoPackageManifest { public int calibrationRevision; public int version=1; public string packageId="class-095"; public LocalSong[] songs; public string legacyPath; public float legacyBpm=134;public PackagedLegacyEntry[] legacyLevels;public PackagedSongArtwork[] songArtwork;public PackagedShellAudio shellAudio; }
// External distribution data only. No private music or developer paths in assets.
public static partial class DemoPackage {
 public static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,".."));
 public static string ManifestPath {get {
#if UNITY_EDITOR
 string source=Path.Combine(Root,"Content","manifest.json");if(File.Exists(source))return source;
#endif
 return Path.Combine(Root,"DemoContent","manifest.json");}}
 public static DemoPackageManifest Manifest {get;private set;}
 public static MusicTrackData LegacyTrack {get;set;}
 public static bool Available=>Manifest!=null;
 public static void Discover(){Manifest=null;if((!Application.isEditor&&!DemoBuildProfile.IsClassDemo)||!File.Exists(ManifestPath))return;var m=JsonUtility.FromJson<DemoPackageManifest>(File.ReadAllText(ManifestPath));if(m==null||m.version<1||m.version>2||m.packageId!="class-095"||m.songs==null||m.songs.Length<1||m.songs.Length>256)throw new InvalidDataException("Invalid demo package manifest.");var ids=new System.Collections.Generic.HashSet<string>();foreach(var s in m.songs){Resolve(s.path);if(!LibraryPackageService.SafeId(s.id)||!ids.Add(s.id)||!float.IsFinite(s.bpm)||s.bpm<30||s.bpm>300)throw new InvalidDataException("Invalid demo song.");}if(m.songArtwork!=null)foreach(var image in m.songArtwork)Resolve(image.path);if(m.shellAudio!=null)foreach(var cue in new[]{m.shellAudio.menu,m.shellAudio.victory,m.shellAudio.defeat,m.shellAudio.intro})if(!string.IsNullOrEmpty(cue?.path))Resolve(cue.path);Resolve(m.legacyPath);ValidateLegacy(m);Manifest=m;}
 public static string Resolve(string relative){if(string.IsNullOrWhiteSpace(relative)||Path.IsPathRooted(relative))throw new InvalidDataException("Demo paths must be relative.");string full=Path.GetFullPath(Path.Combine(Root,relative));if(!full.StartsWith(Root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Demo path outside package.");if(!File.Exists(full))throw new FileNotFoundException("Falta una canción de la demo.");return full;}
 public static string CoverFor(LocalSong song){if(song==null||Manifest?.songArtwork==null)return null;foreach(var image in Manifest.songArtwork)if(image.songId==song.id||!string.IsNullOrEmpty(song.contentHash)&&image.contentHash==song.contentHash)return Resolve(image.path);return null;}
 public static void Seed(SaveService saves){if(!Available||saves.ReadOnly)return;string marker=Path.Combine(saves.DirectoryPath,"demo095-seeded");string before=JsonUtility.ToJson(saves.Data);bool first=!File.Exists(marker),changed=false;var seen=saves.Data.shippedSongIds;
  if(!first&&seen.Count==0){seen.AddRange(new[]{"demo095-1","demo095-2","demo095-3"});changed=true;}
  foreach(var entry in Manifest.songs){var old=saves.Data.library.Find(s=>s.id==entry.id||!string.IsNullOrEmpty(s.contentHash)&&s.contentHash==entry.contentHash);string path=Resolve(entry.path);
   if(old!=null){if((old.id==entry.id||old.id.StartsWith("demo095-")||!File.Exists(old.path))&&old.path!=path){old.path=path;changed=true;}if(old.shippedCalibration<Manifest.calibrationRevision){old.bpm=entry.bpm;old.offset=entry.offset;old.manualBpm=true;old.bpmSource="Author";old.shippedCalibration=Manifest.calibrationRevision;changed=true;}}else if(!seen.Contains(entry.id)){var song=JsonUtility.FromJson<LocalSong>(JsonUtility.ToJson(entry));song.path=path;song.manualBpm=true;song.bpmSource="Manual";song.analysisState="Ready";song.shippedCalibration=Manifest.calibrationRevision;saves.Data.library.Add(song);changed=true;}
   if(!seen.Contains(entry.id)){seen.Add(entry.id);changed=true;}
  }
  if(changed&&!saves.Save()){JsonUtility.FromJsonOverwrite(before,saves.Data);return;}if(first){try{Directory.CreateDirectory(saves.DirectoryPath);File.WriteAllText(marker,"1");}catch(IOException e){Debug.LogWarning("Factory seed marker: "+e.GetType().Name);}}
 }
}
public sealed partial class GameFlowController {
 bool loadingDemoLegacy;
 IEnumerator PrepareDemoLegacy(GameLevel level){loadingDemoLegacy=true;Busy=true;var loaded=new LoadedLocalAudio();yield return AudioFileLoader.Load(DemoPackage.Resolve(DemoPackage.Manifest.legacyPath),Saves.DirectoryPath,loaded,s=>Status=s);Busy=false;loadingDemoLegacy=false;if(!loaded.clip){Status=loaded.error??"No se pudo abrir esta canción.";yield break;}var track=ScriptableObject.CreateInstance<MusicTrackData>();track.Configure(loaded.clip,"Freak It","Kim Petras",DemoPackage.Manifest.legacyBpm,0);DemoPackage.LegacyTrack=track;Launch(level,true);}
}
}
