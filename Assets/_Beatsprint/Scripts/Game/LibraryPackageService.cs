using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace Beatsprint.Game {
[Serializable] public sealed class LibraryPackageManifest {
 public int version=1;public string application="Beatsprint";public GameOptions options;public List<LocalSong> songs=new List<LocalSong>();public List<MusicPlaylist> playlists=new List<MusicPlaylist>();
}
public sealed class LibraryPackageReport {public int songs,playlists,duplicates,missingAudio;public string message;}
public static class LibraryPackageService {
 const long MaximumEntry=256L*1024*1024,MaximumTotal=2L*1024*1024*1024;
 public static void Export(SaveService save,string destination,IEnumerable<string> includedAudio){
  if(save.Data.library.Count>5000||save.Data.playlists.Count>1000)throw new InvalidDataException("La biblioteca supera el tamaño admitido por un solo paquete.");int entryCount=1;var recipes=new HashSet<string>();long totalBytes=0;var include=new HashSet<string>(includedAudio??Array.Empty<string>());if(File.Exists(destination))throw new IOException("Ya existe un paquete con ese nombre. Elige otro nombre.");
  var m=new LibraryPackageManifest{options=JsonUtility.FromJson<GameOptions>(JsonUtility.ToJson(save.Data.options))};var clone=JsonUtility.FromJson<GameSave>(JsonUtility.ToJson(save.Data));m.playlists=clone.playlists;
  string full=Path.GetFullPath(destination);Directory.CreateDirectory(Path.GetDirectoryName(full));string temp=full+".partial-"+Guid.NewGuid().ToString("N");
  try{using(var zip=ZipFile.Open(temp,ZipArchiveMode.Create)){
   foreach(var song in clone.library){var original=save.Data.library.Find(s=>s.id==song.id);song.path="";
    if(include.Contains(song.id)&&File.Exists(original.path)){if(new FileInfo(original.path).Length>MaximumEntry)throw new InvalidDataException("Una canción supera el límite de 256 MB del paquete.");if(LocalMusicLibrary.FileHash(original.path)!=song.contentHash)throw new InvalidDataException("Una canción cambió en el disco. Actualízala antes de exportar.");if(++entryCount>10001)throw new InvalidDataException("Demasiados archivos para un solo paquete.");totalBytes+=new FileInfo(original.path).Length;if(totalBytes>MaximumTotal)throw new InvalidDataException("El paquete supera 2 GB.");song.path="audio/"+song.id+Path.GetExtension(original.path).ToLowerInvariant();zip.CreateEntryFromFile(original.path,song.path,System.IO.Compression.CompressionLevel.NoCompression);}
    m.songs.Add(song);
    if(IsHash(song.recipeHash)){string recipe=Path.Combine(save.DirectoryPath,"recipes",song.recipeHash+".json");if(File.Exists(recipe)&&recipes.Add(song.recipeHash)){if(++entryCount>10001)throw new InvalidDataException("Demasiados archivos para un solo paquete.");totalBytes+=new FileInfo(recipe).Length;if(totalBytes>MaximumTotal)throw new InvalidDataException("El paquete supera 2 GB.");zip.CreateEntryFromFile(recipe,"recipes/"+song.recipeHash+".json");}}
   }
   string json=JsonUtility.ToJson(m,true);int manifestSize=System.Text.Encoding.UTF8.GetByteCount(json);if(manifestSize>8*1024*1024||totalBytes+manifestSize>MaximumTotal)throw new InvalidDataException("La biblioteca supera el tamaño de un paquete.");var entry=zip.CreateEntry("manifest.json");using(var writer=new StreamWriter(entry.Open()))writer.Write(json);
  }File.Move(temp,full);}finally{if(File.Exists(temp))File.Delete(temp);}
 }
 public static bool SafeId(string id)=>!string.IsNullOrEmpty(id)&&id.Length<=100&&id.All(c=>c>='a'&&c<='z'||c>='A'&&c<='Z'||c>='0'&&c<='9'||c=='-'||c=='_');
 static bool IsHash(string hash)=>hash!=null&&hash.Length==64&&hash.All(Uri.IsHexDigit);
 public static bool SafeEntry(string name){if(string.IsNullOrWhiteSpace(name)||name.Length>200||name.Contains('\\')||name.Contains(':')||name.StartsWith("/")||name.Split('/').Any(s=>s==".."||s=="."||s.Length==0))return false;return name=="manifest.json"||(name.StartsWith("audio/")&&name.Split('/').Length==2&&AudioFileLoader.Supported(name))||(name.StartsWith("recipes/")&&name.Split('/').Length==2&&IsHash(Path.GetFileNameWithoutExtension(name))&&name.EndsWith(".json",StringComparison.Ordinal));}
 public static LibraryPackageReport Import(SaveService save,string source,bool applyOptions=false){
  if(save.ReadOnly)throw new IOException("No se puede modificar el guardado de esta sesión.");var report=new LibraryPackageReport();
  string root=Path.Combine(save.DirectoryPath,"package-audio",Guid.NewGuid().ToString("N"));var written=new List<string>();string before=JsonUtility.ToJson(save.Data);
  try{using(var zip=ZipFile.OpenRead(source)){
   if(zip.Entries.Count>10001)throw new InvalidDataException("El paquete contiene demasiados archivos.");long total=0;var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
   foreach(var e in zip.Entries){if(!SafeEntry(e.FullName)||!names.Add(e.FullName)||e.Length>MaximumEntry||((e.ExternalAttributes>>16)&0xF000)==0xA000)throw new InvalidDataException("El paquete contiene rutas o archivos no válidos.");total=checked(total+e.Length);if(total>MaximumTotal)throw new InvalidDataException("El paquete supera 2 GB.");}
   var manifest=zip.GetEntry("manifest.json");if(manifest==null||manifest.Length>8*1024*1024)throw new InvalidDataException("Falta el manifiesto de biblioteca.");LibraryPackageManifest m;using(var reader=new StreamReader(manifest.Open()))m=JsonUtility.FromJson<LibraryPackageManifest>(reader.ReadToEnd());
   if(m==null||m.version!=1||m.application!="Beatsprint"||m.songs==null||m.playlists==null||m.songs.Count>5000||m.playlists.Count>1000)throw new InvalidDataException("No reconocemos esta versión de biblioteca.");
   var map=new Dictionary<string,string>();var ids=new HashSet<string>();
   foreach(var song in m.songs){if(song==null||!SafeId(song.id)||!ids.Add(song.id)||!IsHash(song.contentHash)||!float.IsFinite(song.bpm)||song.bpm<30||song.bpm>300||!float.IsFinite(song.offset)||Math.Abs(song.offset)>60||!float.IsFinite(song.duration)||song.duration<0||song.duration>900||!OfflineTempoEstimator.ValidEstimate(song.tempo)||string.IsNullOrWhiteSpace(song.title)||song.title.Length>256||(song.artist?.Length??0)>256||(!string.IsNullOrEmpty(song.path)&&(!SafeEntry(song.path)||!song.path.StartsWith("audio/"))))throw new InvalidDataException("Hay canciones con datos no válidos.");}
   foreach(var p in m.playlists)if(p==null||!SafeId(p.id)||p.name==null||p.name.Length<1||p.name.Length>64||p.name.Any(char.IsControl)||p.songIds==null||p.songIds.Count>5000)throw new InvalidDataException("Hay playlists con datos no válidos.");
   foreach(var song in m.songs){string old= song.id;var duplicate=save.Data.library.Find(s=>s.contentHash==song.contentHash);if(duplicate!=null){map[old]=duplicate.id;report.duplicates++;continue;}
    if(save.Data.library.Any(s=>s.id==song.id))song.id=Guid.NewGuid().ToString("N");map[old]=song.id;
    if(!string.IsNullOrEmpty(song.path)){var e=zip.GetEntry(song.path);if(e==null)throw new InvalidDataException("El paquete está incompleto.");string output=Contained(root,song.path);OwnedParents(save.DirectoryPath,output);Directory.CreateDirectory(Path.GetDirectoryName(output));CopyBounded(e,output);written.Add(output);if(LocalMusicLibrary.FileHash(output)!=song.contentHash)throw new InvalidDataException("Una canción no coincide con su identificación.");song.path=output;}
    else{song.path=Path.Combine(root,"missing",song.id+".missing");report.missingAudio++;}
    save.Data.library.Add(song);report.songs++;
    if(IsHash(song.recipeHash)){var recipe=zip.GetEntry("recipes/"+song.recipeHash+".json");if(recipe!=null){if(recipe.Length>8*1024*1024)throw new InvalidDataException("El recorrido supera el límite de tamaño.");using(var recipeReader=new StreamReader(recipe.Open()))LibraryRecipeSafety.Validate(recipeReader.ReadToEnd(),song.recipeHash);string target=Contained(Path.Combine(save.DirectoryPath,"recipes"),song.recipeHash+".json");if(!File.Exists(target)){OwnedParents(save.DirectoryPath,target);Directory.CreateDirectory(Path.GetDirectoryName(target));CopyBounded(recipe,target);written.Add(target);}}}
   }
   foreach(var p in m.playlists){p.songIds=p.songIds.Where(map.ContainsKey).Select(id=>map[id]).Distinct().ToList();var existing=save.Data.playlists.Find(x=>x.id==p.id);if(existing!=null&&existing.name==p.name&&existing.songIds.SequenceEqual(p.songIds)&&existing.playbackMode==p.playbackMode)continue;if(existing!=null)p.id=Guid.NewGuid().ToString("N");save.Data.playlists.Add(p);report.playlists++;}
   if(applyOptions&&m.options!=null){if(!float.IsFinite(m.options.music)||!float.IsFinite(m.options.sfx)||!float.IsFinite(m.options.sensitivity))throw new InvalidDataException("Opciones no válidas.");m.options.music=Math.Clamp(m.options.music,0,1);m.options.sfx=Math.Clamp(m.options.sfx,0,1);m.options.sensitivity=Math.Clamp(m.options.sensitivity,.01f,2);save.Data.options=m.options;}
   PlaylistService.Sanitize(save.Data);if(!save.Save())throw new IOException("No se pudo guardar la biblioteca importada.");
  }}catch{JsonUtility.FromJsonOverwrite(before,save.Data);foreach(string path in written)if(File.Exists(path))File.Delete(path);throw;}
  report.message=$"Canciones: {report.songs} · Playlists: {report.playlists} · Duplicadas: {report.duplicates} · Por localizar: {report.missingAudio}";return report;
 }
 static string Contained(string root,string relative){string fullRoot=Path.GetFullPath(root)+Path.DirectorySeparatorChar;string value=Path.GetFullPath(Path.Combine(root,relative));if(!value.StartsWith(fullRoot,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Ruta fuera de biblioteca.");return value;}
 static void OwnedParents(string root,string target){string boundary=Path.GetFullPath(root)+Path.DirectorySeparatorChar;if(!Path.GetFullPath(target).StartsWith(boundary,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Ruta fuera de biblioteca.");for(var dir=new DirectoryInfo(Path.GetDirectoryName(target));dir!=null&&dir.FullName.StartsWith(boundary,StringComparison.OrdinalIgnoreCase);dir=dir.Parent)if(dir.Exists&&(dir.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("La carpeta de importación contiene un enlace no permitido.");}
 static void CopyBounded(ZipArchiveEntry entry,string target){using(var input=entry.Open())using(var output=new FileStream(target,FileMode.CreateNew,FileAccess.Write)){var buffer=new byte[65536];long count=0;int n;while((n=input.Read(buffer,0,buffer.Length))>0){count+=n;if(count>entry.Length||count>MaximumEntry)throw new InvalidDataException("Archivo de paquete demasiado grande.");output.Write(buffer,0,n);}if(count!=entry.Length)throw new InvalidDataException("Archivo de paquete truncado.");}}
}
}
