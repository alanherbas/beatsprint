using UnityEngine;
namespace Beatsprint.Game {
// Session-only navigation. Does not alter profile schema or playlist playback order.
public sealed class MusicLibraryReturnState {public bool playlist;public string songId,playlistId,search;public LibrarySort sort;public float songScroll,playlistScroll,tracksScroll;}
public sealed partial class GameFlowController {
 [System.NonSerialized]public MusicLibraryReturnState MusicReturn;public bool ReturnToMusicRequested,ReturnToMainRequested;[System.NonSerialized]public MenuDestination? ResultsDestination;
 public void ReturnFromResults(){if(Current?.mode==GameMode.Legacy&&Current.level)SelectedLegacyIndex=Mathf.Clamp(Current.level.number-1,0,14);ReturnToMusicRequested=Current!=null&&Current.mode==GameMode.Free;ResultsDestination=Current==null||ReturnToMusicRequested?(MenuDestination?)null:Current.mode==GameMode.Legacy?MenuDestination.Legacy:Current.mode==GameMode.Tutorial?MenuDestination.Tutorial:MenuDestination.Practice;Home();}
 public void MainMenuExplicit(){ReturnToMusicRequested=false;ResultsDestination=null;ReturnToMainRequested=true;Home();}
}
public sealed partial class MainMenuUI {
 void RememberLibrary(){if(Page==null||!(Page.StartsWith("Free")||Page.StartsWith("Playlist")))return;CaptureListPosition();flow.MusicReturn=new MusicLibraryReturnState{playlist=libraryIsPlaylist,songId=selectedSong?.id,playlistId=selectedPlaylist?.id,search=librarySearch,sort=librarySort,songScroll=libraryScroll,playlistScroll=playlistScroll,tracksScroll=playlistItemsScroll};}
 bool RestorePlaybackReturn(){if(flow.ReturnToMainRequested){flow.ReturnToMainRequested=false;ShowMain();return true;}if(!flow.ReturnToMusicRequested){if(!flow.ResultsDestination.HasValue)return false;var destination=flow.ResultsDestination.Value;flow.ResultsDestination=null;Navigate(destination);return true;}flow.ReturnToMusicRequested=false;var state=flow.MusicReturn;if(state!=null){librarySearch=state.search??"";librarySort=state.sort;libraryScroll=state.songScroll;playlistScroll=state.playlistScroll;playlistItemsScroll=state.tracksScroll;var playlist=flow.Saves.Data.playlists.Find(p=>p.id==state.playlistId);var song=flow.Saves.Data.library.Find(s=>s.id==state.songId);if(state.playlist&&playlist!=null)ShowPlaylists(playlist);else ShowFree(song);}else{var playlist=flow.Saves.Data.playlists.Find(p=>p.id==flow.ActivePlaylistId);if(playlist!=null)ShowPlaylists(playlist);else ShowFree(flow.Saves.Data.library.Find(s=>s.id==flow.MusicReturn?.songId));}return true;}
}
}
