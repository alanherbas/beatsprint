using System;
using System.IO;
using System.Collections;
using UnityEngine;
namespace Beatsprint.Game {
[Serializable] public sealed class DemoPackageManifest { public int version=1; public string packageId="class-095"; public LocalSong[] songs; public string legacyPath; public float legacyBpm=134;public PackagedLegacyEntry[] legacyLevels; }
// External distribution data only. No private music or developer paths in assets.
public static partial class DemoPackage {
 public static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,".."));
 public static string ManifestPath=>Path.Combine(Root,"DemoContent","manifest.json");
 public static DemoPackageManifest Manifest {get;private set;}
 public static MusicTrackData LegacyTrack {get;set;}
 public static bool Available=>Manifest!=null;
 public static void Discover(){Manifest=null;if(!DemoBuildProfile.IsClassDemo||!File.Exists(ManifestPath))return;var m=JsonUtility.FromJson<DemoPackageManifest>(File.ReadAllText(ManifestPath));if(m==null||m.version!=1||m.packageId!="class-095"||m.songs==null||m.songs.Length!=3)throw new InvalidDataException("Invalid demo package manifest.");foreach(var s in m.songs){Resolve(s.path);if(string.IsNullOrEmpty(s.id)||!float.IsFinite(s.bpm)||s.bpm<30||s.bpm>300)throw new InvalidDataException("Invalid demo song.");}Resolve(m.legacyPath);ValidateLegacy(m);Manifest=m;}
 public static string Resolve(string relative){if(string.IsNullOrWhiteSpace(relative)||Path.IsPathRooted(relative))throw new InvalidDataException("Demo paths must be relative.");string full=Path.GetFullPath(Path.Combine(Root,relative));if(!full.StartsWith(Root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Demo path outside package.");if(!File.Exists(full))throw new FileNotFoundException("Falta una canción de la demo.");return full;}
 public static void Seed(SaveService saves){if(!Available||saves.ReadOnly)return;string marker=Path.Combine(saves.DirectoryPath,"demo095-seeded");bool first=!File.Exists(marker),changed=false;foreach(var entry in Manifest.songs){var old=saves.Data.library.Find(s=>s.id==entry.id);string path=Resolve(entry.path);if(old!=null){if(!File.Exists(old.path)){old.path=path;changed=true;}continue;}if(!first)continue;var song=JsonUtility.FromJson<LocalSong>(JsonUtility.ToJson(entry));song.path=path;song.manualBpm=true;song.bpmSource="Manual";song.analysisState="Ready";saves.Data.library.Add(song);changed=true;}if((!changed||saves.Save())&&first){Directory.CreateDirectory(saves.DirectoryPath);File.WriteAllText(marker,"1");}}
}
public sealed partial class GameFlowController {
 bool loadingDemoLegacy;
 IEnumerator PrepareDemoLegacy(GameLevel level){loadingDemoLegacy=true;Busy=true;var loaded=new LoadedLocalAudio();yield return AudioFileLoader.Load(DemoPackage.Resolve(DemoPackage.Manifest.legacyPath),Saves.DirectoryPath,loaded,s=>Status=s);Busy=false;loadingDemoLegacy=false;if(!loaded.clip){Status=loaded.error??"No se pudo abrir esta canción.";yield break;}var track=ScriptableObject.CreateInstance<MusicTrackData>();track.Configure(loaded.clip,"Freak It","Kim Petras",DemoPackage.Manifest.legacyBpm,0);DemoPackage.LegacyTrack=track;Launch(level,true);}
}
}
