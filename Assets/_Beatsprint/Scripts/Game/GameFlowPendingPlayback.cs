using System.Collections;
namespace Beatsprint.Game {
public sealed partial class GameFlowController {
 int playbackRequest;string waitingSong;public bool WaitingForSongRhythm=>waitingSong!=null;public bool WaitingInResults=>waitingSong!=null&&Current!=null&&LastResult!=null;
 static bool PendingRhythm(LocalSong song)=>!song.manualBpm&&(song.analysisState=="Pending"||song.analysisState=="Deferred");
 public void CancelPendingPlayback(){if(waitingSong!=null&&Current?.song!=null&&ActivePlaylistId!=null){int index=System.Array.IndexOf(PlaylistOrder,Current.song.id);if(index>=0)PlaylistPosition=index;}playbackRequest++;waitingSong=null;}
 void LeaveCurrentForNextSong(){if(Current==null)return;var session=UnityEngine.Object.FindAnyObjectByType<Parkour.ParkourSession>();if(session){session.GetComponent<GameSessionBridge>()?.PrepareForNavigation();session.LeaveForNavigation();}ReleaseAudio();Current=null;}
 bool AwaitRhythmIfNeeded(LocalSong song){if(!PendingRhythm(song))return false;if(waitingSong==song.id)return true;CancelPendingPlayback();waitingSong=song.id;int request=playbackRequest;Status="Analizando ritmo…";Imports.RequestRhythm(song);StartCoroutine(WaitForSongRhythm(song.id,request));return true;}
 IEnumerator WaitForSongRhythm(string id,int request){yield return null;LocalSong song;while(request==playbackRequest){song=Saves.Data.library.Find(s=>s.id==id);if(song==null)yield break;if(!PendingRhythm(song))break;if(!Imports.Active||Imports.CancelRequested){waitingSong=null;Status="Ritmo pendiente. Puedes ajustarlo en Editar canción.";yield break;}yield return null;}
  if(request!=playbackRequest)yield break;waitingSong=null;song=Saves.Data.library.Find(s=>s.id==id);if(song==null)yield break;if(!song.manualBpm&&song.analysisState!="Ready"){Status="No se pudo confirmar el ritmo. Puedes ajustarlo en Editar canción.";yield break;}LeaveCurrentForNextSong();Free(song);
 }
}
}
