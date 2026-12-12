using System;using System.Collections;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator Phase10PresentationCases(){var o=flow.Saves.Data.options;var desktop=ScreenPresentation.DesktopSize;report.WriteLine($"DESKTOP physical={desktop.x}x{desktop.y}; old fullscreen policy requested saved window size 1920x1080");
  foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1600,900),new Vector2Int(1366,768),new Vector2Int(1280,720)}){o.width=size.x;o.height=size.y;o.fullscreen=false;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.4f);Need(Screen.width==size.x&&Screen.height==size.y,"window resolution "+size);BoundsCheck();yield return VisibleEdges("Window-"+size.x);
   o.fullscreen=true;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.5f);Need(Screen.width==desktop.x&&Screen.height==desktop.y,"borderless fills physical desktop from "+size);Need(o.width==size.x&&o.height==size.y,"fullscreen preserves window resolution preference");BoundsCheck();yield return VisibleEdges("Fullscreen-from-"+size.x);
   o.fullscreen=false;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.3f);Need(Screen.width==size.x&&Screen.height==size.y,"return to saved window size");
  }
  foreach(var size in new[]{new Vector2Int(1280,800),new Vector2Int(1600,1200),new Vector2Int(1680,720)}){o.width=size.x;o.height=size.y;o.fullscreen=false;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.3f);BoundsCheck();yield return VisibleEdges("Aspect-"+size.x+"x"+size.y);}
  o.width=1920;o.height=1080;flow.ApplyDisplay();yield return new WaitForSecondsRealtime(.3f);Need(!TutorialStep.FirstFlow()[4].text.Contains("FIRST FLOW"),"tutorial uses player-facing mode names");
 }
 IEnumerator VisibleEdges(string name){yield return new WaitForEndOfFrame();var image=ScreenCapture.CaptureScreenshotAsTexture();try{var top=image.GetPixel(image.width/2,image.height-3);var bottom=image.GetPixel(image.width/2,2);Need(top.maxColorComponent>.03f&&bottom.maxColorComponent>.03f,"render fills top and bottom without black bands: "+name);System.IO.File.WriteAllBytes(System.IO.Path.Combine(StandaloneVerification.Output,name+".png"),image.EncodeToPNG());report.WriteLine($"EDGE {name} actual={Screen.width}x{Screen.height} top={top} bottom={bottom}");}finally{Destroy(image);}var camera=Camera.main;if(camera){Need(camera.rect==new Rect(0,0,1,1),"camera viewport covers surface");Need(Math.Abs(camera.aspect-Screen.width/(double)Screen.height)<.002,"camera aspect follows actual window");}}
}
}
