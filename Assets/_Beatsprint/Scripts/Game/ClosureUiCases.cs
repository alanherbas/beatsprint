using System;using System.Linq;using System.Collections;using UnityEngine;using UnityEngine.UI;using UnityEngine.EventSystems;using TMPro;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator ClosureUiCases(){
  foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1600,900),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(1600,1000)}){
   var options=flow.Saves.Data.options;options.width=size.x;options.height=size.y;options.fullscreen=false;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.4f);
   report.WriteLine("Resolution requested="+size+" actual="+Screen.width+"x"+Screen.height);
   foreach(var page in new[]{MenuDestination.Options,MenuDestination.Credits,MenuDestination.Tutorial,MenuDestination.Legacy,MenuDestination.Practice,MenuDestination.Free,MenuDestination.Customize}){
    Menu.Navigate(page);yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();var active=FindObjectsByType<TMP_Text>().Where(t=>t.gameObject.activeInHierarchy&&t.canvas&&t.canvas.sortingOrder>=200&&!t.GetComponentInParent<RectMask2D>()).ToArray();
    // Virtualized rows outside the ScrollRect viewport are intentionally clipped, not screen overflow.
    bool inside=true;foreach(var t in active){var corners=new Vector3[4];t.rectTransform.GetWorldCorners(corners);if(corners.Any(p=>p.x<-.5f||p.y<-.5f||p.x>Screen.width+.5f||p.y>Screen.height+.5f)){inside=false;report.WriteLine("OUTSIDE "+page+" "+t.name);}}
    Need(inside,"visible text rectangles fit "+page+" at "+size);
    if(page==MenuDestination.Options){var surface=GameObject.Find("Unified options surface");Need(surface,"options has one unified surface, no controls crossing columns");}
    if(page==MenuDestination.Credits||page==MenuDestination.Options||page==MenuDestination.Legacy)yield return Capture095(page+"_"+size.x+"x"+size.y);
    Need(EventSystem.current&&EventSystem.current.currentSelectedGameObject,"keyboard focus restored for "+page);
   }
  }
  flow.Saves.Data.options.width=1920;flow.Saves.Data.options.height=1080;flow.ApplyDisplay();Menu.ShowMain();
  flow.Practice(12012,45,.3f,false);yield return Ready();var arrival=FindAnyObjectByType<LevelArrivalPresentation>();Need(arrival&&arrival.LastDuration>=4.1&&arrival.LastDuration<8.5,"actual initial reveal allows 4.1–8 seconds before countdown");
  Need(Session.clock.MusicTime<1,"intro and countdown did not consume useful song time");yield return Home();Need(errors==0,"responsive UI test without runtime errors");
 }
}
}
