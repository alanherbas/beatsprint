using System;
using UnityEngine;
using UnityEngine.EventSystems;
namespace Beatsprint.Game {
public sealed partial class MainMenuUI {
 sealed class NavigationFrame {public string page;public Action restore;}
 string restoreFocus;MusicPlaylist selectedPlaylist;bool libraryIsPlaylist;bool restoringNavigation;readonly System.Collections.Generic.Stack<NavigationFrame> history=new System.Collections.Generic.Stack<NavigationFrame>();int legacySelection;Action closePauseOptions;
 public void OpenAsPauseOptions(Action close){closePauseOptions=close;}
 Action LibraryReturn(bool playlist){float songOffset=libraryScroll;int songsPage=libraryPage,listsPage=playlistPage,tracksPage=playlistSongPage;string search=librarySearch;var sort=librarySort;var song=selectedSong;var list=selectedPlaylist;string focus=EventSystem.current&&EventSystem.current.currentSelectedGameObject?EventSystem.current.currentSelectedGameObject.name:null;
  return ()=>{libraryScroll=songOffset;libraryPage=songsPage;playlistPage=listsPage;playlistSongPage=tracksPage;librarySearch=search;librarySort=sort;restoreFocus=focus;var restoredList=list==null?null:flow.Saves.Data.playlists.Find(p=>p.id==list.id);var restoredSong=song==null?null:flow.Saves.Data.library.Find(s=>s.id==song.id);if(playlist&&restoredList!=null)ShowPlaylists(restoredList);else ShowFree(restoredSong);};
 }
 void ConfigureReturn(string state){if(restoringNavigation||state==Page)return;if(state=="Main"||state=="Title"){history.Clear();return;}if(history.Count>0&&history.Peek().page==state){history.Pop();return;}Action previous=CapturePageReturn();if(previous!=null)history.Push(new NavigationFrame{page=Page,restore=previous});}
 Action CapturePageReturn(){switch(Page){case "Free":return LibraryReturn(false);case "Playlists":return LibraryReturn(true);case "LibraryPackage":return PackagePage;case "LibraryPackageAudio":return ()=>PackageAudioPage(0);case "Options":return ShowOptions;case "Customize":return ()=>ShowCustomize(null);case "Legacy":int selected=legacySelection;return ()=>ShowLegacy(selected);case "Practice":return ShowPractice;case "Tutorial":return ShowTutorial;case "Credits":return ShowCredits;case "Title":case "Main":return ShowMain;default:return null;}}
 public void Back(){if(songRhythm&&songRhythm.TapOpen){songRhythm.CloseTap();return;}if(packageBusy)return;if(flow.Busy)flow.CancelLibraryWork();if(closePauseOptions!=null&&history.Count==0){var close=closePauseOptions;closePauseOptions=null;close();if(canvas)Destroy(canvas.gameObject);Destroy(gameObject);return;}var destination=history.Count>0?history.Pop().restore:null;restoringNavigation=true;try{if(destination!=null)destination();else ShowMain();}finally{restoringNavigation=false;}}
 void OnDisable(){RememberLibrary();if(songRhythm)songRhythm.Close();}
}
}
