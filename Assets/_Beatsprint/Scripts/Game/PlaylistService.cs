using System;
using System.Linq;
using System.Collections.Generic;
namespace Beatsprint.Game {
public enum PlaylistPlaybackMode { Linear,Shuffle }
[Serializable] public sealed class MusicPlaylist {
 public string id,name;public long createdAt,updatedAt;public List<string> songIds=new List<string>();public PlaylistPlaybackMode playbackMode;
}
// Stable IDs, no duplicate membership, immediate transactional persistence, never deletes original audio.
public sealed class PlaylistService {
 readonly SaveService save;public PlaylistService(SaveService value){save=value;}
 public static void Sanitize(GameSave data){var ids=new HashSet<string>();data.playlists.RemoveAll(p=>p==null||string.IsNullOrEmpty(p.id)||!ids.Add(p.id));var songs=new HashSet<string>(data.library.Select(s=>s.id));foreach(var p in data.playlists){p.name=string.IsNullOrWhiteSpace(p.name)?"Playlist":p.name;p.songIds=(p.songIds??new List<string>()).Where(songs.Contains).Distinct().ToList();if(!Enum.IsDefined(typeof(PlaylistPlaybackMode),p.playbackMode))p.playbackMode=PlaylistPlaybackMode.Linear;}}
 bool Commit(Action change){if(save.ReadOnly)return false;var before=UnityEngine.JsonUtility.ToJson(save.Data);change();if(save.Save())return true;UnityEngine.JsonUtility.FromJsonOverwrite(before,save.Data);return false;}
 public MusicPlaylist Create(string name){name=Name(name);var p=new MusicPlaylist{id=Guid.NewGuid().ToString("N"),name=name,createdAt=DateTime.UtcNow.Ticks,updatedAt=DateTime.UtcNow.Ticks};return Commit(()=>save.Data.playlists.Add(p))?p:null;}
 static string Name(string name){name=(name??"").Trim();if(name.Length<1||name.Length>64||name.Any(char.IsControl))throw new ArgumentException("Escribe un nombre de 1 a 64 caracteres.");return name;}
 public bool Rename(MusicPlaylist p,string name){name=Name(name);return Edit(p,()=>p.name=name);}
 bool Edit(MusicPlaylist p,Action action){if(p==null||!save.Data.playlists.Contains(p))return false;return Commit(()=>{action();p.updatedAt=DateTime.UtcNow.Ticks;});}
 public bool Add(MusicPlaylist p,IEnumerable<string> ids){var valid=new HashSet<string>(save.Data.library.Select(s=>s.id));var add=ids.Where(valid.Contains).Distinct().ToArray();return Edit(p,()=>{foreach(var id in add)if(!p.songIds.Contains(id))p.songIds.Add(id);});}
 public bool Remove(MusicPlaylist p,string song)=>Edit(p,()=>p.songIds.Remove(song));
 public bool Move(MusicPlaylist p,string song,int delta){int i=p?.songIds.IndexOf(song)??-1;if(i<0||i+delta<0||i+delta>=p.songIds.Count)return false;return Edit(p,()=>{p.songIds.RemoveAt(i);p.songIds.Insert(i+delta,song);});}
 public bool MoveTo(MusicPlaylist p,string song,int destination){int from=p?.songIds.IndexOf(song)??-1;if(from<0||destination<0||destination>=p.songIds.Count)return false;return Edit(p,()=>{p.songIds.RemoveAt(from);p.songIds.Insert(destination,song);});}
 public bool Mode(MusicPlaylist p,PlaylistPlaybackMode mode)=>Edit(p,()=>p.playbackMode=mode);
 public bool Delete(MusicPlaylist p)=>Commit(()=>save.Data.playlists.Remove(p));
 public bool DeleteSong(LocalSong song)=>Commit(()=>{save.Data.library.Remove(song);foreach(var p in save.Data.playlists)p.songIds.Remove(song.id);});
 public string[] Order(MusicPlaylist p,int seed){var order=p.songIds.Where(id=>save.Data.library.Any(s=>s.id==id)).Distinct().ToArray();if(p.playbackMode==PlaylistPlaybackMode.Shuffle){var rng=new System.Random(seed);for(int i=order.Length-1;i>0;i--){int j=rng.Next(i+1);var t=order[i];order[i]=order[j];order[j]=t;}}return order;}
}
}
