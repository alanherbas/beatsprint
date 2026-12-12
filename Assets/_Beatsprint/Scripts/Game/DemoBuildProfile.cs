using UnityEngine;
namespace Beatsprint.Game {
// Distribution policy only; never changes the saved canonical progression.
public static class DemoBuildProfile {
 public static bool IsClassDemo {
  get {
#if BEATSPRINT_CLASS_DEMO
   return true;
#else
   return false;
#endif
  }
 }
 public static bool CanOffer(GameLevel level)=>!IsClassDemo||level.mode!=GameMode.Legacy||(level.number==1||DemoPackage.HasLegacy(level.number));
 public static string LevelTitle(GameLevel level)=>level.mode==GameMode.Tutorial&&level.continuousTutorial?"Tutorial":IsClassDemo&&level.mode==GameMode.Legacy&&DemoPackage.HasLegacy(level.number)?DemoPackage.Entry(level.number).title:IsClassDemo&&level.mode==GameMode.Legacy?"Legacy "+level.number.ToString("00"):level.title;
}
public sealed class MainModeSelection {
 public MenuDestination Selected {get;private set;}=MenuDestination.Tutorial;
 public void Select(MenuDestination mode){if(mode==MenuDestination.Tutorial||mode==MenuDestination.Legacy||mode==MenuDestination.Practice||mode==MenuDestination.Free)Selected=mode;}
 public void Play(MainMenuUI menu)=>menu.Navigate(Selected);
}
}
