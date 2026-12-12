using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Game {
// Window preferences are independent of the desktop-sized borderless surface.
public sealed class ScreenPresentation : MonoBehaviour {
 int width,height;Camera lastCamera;bool refit;
 public static Vector2Int DesktopSize {
  get {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
   var info=new MonitorInfo{size=Marshal.SizeOf<MonitorInfo>()};
   if(GetMonitorInfo(MonitorFromWindow(LibraryDialogs.OwnerWindow(),2),ref info))return new Vector2Int(info.monitor.right-info.monitor.left,info.monitor.bottom-info.monitor.top);
#endif
   return new Vector2Int(Display.main.systemWidth,Display.main.systemHeight);
  }
 }
 public static void Apply(GameOptions options){var desktop=DesktopSize;int w=options.fullscreen&&desktop.x>0?desktop.x:Mathf.Clamp(options.width,640,7680);int h=options.fullscreen&&desktop.y>0?desktop.y:Mathf.Clamp(options.height,480,4320);Screen.SetResolution(w,h,options.fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);QualitySettings.SetQualityLevel(Mathf.Clamp(options.quality,0,QualitySettings.names.Length-1));}
 void OnEnable(){SceneManager.sceneLoaded+=SceneLoaded;refit=true;}
 void OnDisable(){SceneManager.sceneLoaded-=SceneLoaded;}
 void SceneLoaded(Scene scene,LoadSceneMode mode){refit=true;}
 void OnApplicationFocus(bool focused){if(!focused||NativeDialogService.IsOpen||Screen.fullScreenMode!=FullScreenMode.FullScreenWindow)return;var desktop=DesktopSize;if(desktop.x>0&&desktop.y>0&&(Screen.width!=desktop.x||Screen.height!=desktop.y))Screen.SetResolution(desktop.x,desktop.y,FullScreenMode.FullScreenWindow);refit=true;}
 void LateUpdate(){var camera=Camera.main;if(!refit&&width==Screen.width&&height==Screen.height&&lastCamera==camera)return;width=Screen.width;height=Screen.height;lastCamera=camera;refit=false;if(camera&&!camera.targetTexture){camera.rect=new Rect(0,0,1,1);camera.ResetAspect();}Canvas.ForceUpdateCanvases();}
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
 [StructLayout(LayoutKind.Sequential)]struct NativeRect {public int left,top,right,bottom;}
 [StructLayout(LayoutKind.Sequential)]struct MonitorInfo {public int size;public NativeRect monitor,work;public uint flags;}
 [DllImport("user32.dll")]static extern IntPtr MonitorFromWindow(IntPtr window,uint flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool GetMonitorInfo(IntPtr monitor,ref MonitorInfo info);
#endif
}
}
