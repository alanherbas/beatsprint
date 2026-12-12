using System;using System.Collections;using System.Threading;using System.Threading.Tasks;using UnityEngine;using UnityEngine.EventSystems;
namespace Beatsprint.Game {
// Persistent coroutine owns cleanup even if a menu/scene disappears during selection.
public static class NativeDialogService {
 public static bool IsOpen {get;private set;}static int blockThrough=-1;public static bool InputBlocked=>IsOpen||Time.frameCount<=blockThrough;
 public static string LastViewportReport {get;private set;}
 public static bool Open(LibraryDialogKind kind,Action<string> complete,Action<string> failure=null,string initial=null){if(IsOpen)return false;var flow=GameFlowController.Instance;if(!flow)throw new InvalidOperationException("File selection requires GameFlowController.");IsOpen=true;flow.StartCoroutine(Run(kind,complete,failure,initial));return true;}
 static IEnumerator Run(LibraryDialogKind kind,Action<string> complete,Action<string> failure,string initial){bool background=Application.runInBackground;Application.runInBackground=true;var focus=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;yield return null;yield return null;int width=Screen.width,height=Screen.height;var mode=Screen.fullScreenMode;var owner=LibraryDialogs.OwnerWindow();var dpi=LibraryDialogs.DpiContext(owner);var completion=new TaskCompletionSource<string>();var thread=new Thread(()=>{try{completion.SetResult(LibraryDialogs.Show(kind,owner,dpi,initial));}catch(Exception e){completion.SetException(e);}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();while(!completion.Task.IsCompleted)yield return null;
  // Respect the actual pre-dialog window, including manual resizing; never mutate preferences.
  int afterWidth=Screen.width,afterHeight=Screen.height;var afterMode=Screen.fullScreenMode;if(mode!=afterMode||mode==FullScreenMode.Windowed&&(afterWidth!=width||afterHeight!=height))Screen.SetResolution(width,height,mode);yield return null;yield return null;Canvas.ForceUpdateCanvases();LastViewportReport=$"{kind}: before={width}x{height}/{mode}; returned={afterWidth}x{afterHeight}/{afterMode}; restored={Screen.width}x{Screen.height}/{Screen.fullScreenMode}; owner={owner!=IntPtr.Zero}; dpi={LibraryDialogs.WindowDpi(owner)}";Application.runInBackground=background;IsOpen=false;blockThrough=Time.frameCount+1;if(focus&&EventSystem.current)EventSystem.current.SetSelectedGameObject(focus);
  if(completion.Task.IsFaulted){var error=completion.Task.Exception.GetBaseException();Debug.LogWarning("Windows selection: "+error.GetType().Name+" "+error.Message);failure?.Invoke("No se pudo abrir el selector de archivos. Inténtalo de nuevo.");}else complete?.Invoke(completion.Task.Result);
 }
}
}
