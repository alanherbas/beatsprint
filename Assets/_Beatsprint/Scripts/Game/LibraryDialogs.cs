using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
namespace Beatsprint.Game {
public enum LibraryDialogKind { Audio,Folder,OpenZip,SaveZip }
// Raw Windows calls stay on an STA thread. Unity APIs never run there.
public static class LibraryDialogs {
 public static string Audio()=>Blocking(LibraryDialogKind.Audio,null);
 public static string Zip(bool save)=>Blocking(save?LibraryDialogKind.SaveZip:LibraryDialogKind.OpenZip,null);
 public static string Folder(string initialDirectory=null)=>Blocking(LibraryDialogKind.Folder,initialDirectory);
 static string Blocking(LibraryDialogKind kind,string initial){string result=null;Exception error=null;IntPtr owner=IntPtr.Zero,dpi=DpiContext(OwnerWindow());var thread=new Thread(()=>{try{result=Show(kind,owner,dpi,initial);}catch(Exception e){error=e;}});thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();if(error!=null)throw new IOException("No se pudo abrir el selector de archivos.",error);return result;}
 public static string Show(LibraryDialogKind kind,IntPtr owner,IntPtr dpi,string initial=null){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  int initialized=CoInitializeEx(IntPtr.Zero,2);if(initialized<0)Marshal.ThrowExceptionForHR(initialized);IntPtr oldDpi=IntPtr.Zero;try{try{if(dpi!=IntPtr.Zero)oldDpi=SetThreadDpiAwarenessContext(dpi);}catch(EntryPointNotFoundException){}
   if(kind==LibraryDialogKind.Folder)return Browse(owner,initial);bool save=kind==LibraryDialogKind.SaveZip,audio=kind==LibraryDialogKind.Audio;var file=new FileDialog{owner=owner,filter=audio?"Archivos de audio compatibles\0*.mp3;*.wav;*.ogg;*.flac;*.m4a\0Todos los archivos\0*.*\0":"Biblioteca Beatsprint (*.zip)\0*.zip\0Todos los archivos\0*.*\0",file=new string('\0',32768),maxFile=32768,title=audio?"Elegir música":save?"Exportar biblioteca":"Importar biblioteca",directory=initial,extension=audio?null:"zip",flags=0x800|8|(save?2:0x1000)};file.size=Marshal.SizeOf(file);bool ok=save?GetSaveFileName(file):GetOpenFileName(file);if(!ok){int error=CommDlgExtendedError();if(error!=0)throw new IOException("Windows file dialog error "+error);return null;}return file.file;
  }finally{if(oldDpi!=IntPtr.Zero)SetThreadDpiAwarenessContext(oldDpi);CoUninitialize();}
#else
  return null;
#endif
 }
 public static IntPtr OwnerWindow(){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  using(var process=System.Diagnostics.Process.GetCurrentProcess()){IntPtr result=process.MainWindowHandle;if(result!=IntPtr.Zero)return result;int id=process.Id;EnumWindows((window,data)=>{GetWindowThreadProcessId(window,out uint pid);if(pid!=(uint)id)return true;var name=new System.Text.StringBuilder(256);GetClassName(window,name,name.Capacity);if(name.ToString()=="UnityWndClass"){result=window;return false;}return true;},IntPtr.Zero);return result;}
#else
  return IntPtr.Zero;
#endif
 }
 public static IntPtr DpiContext(IntPtr window){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  try{return window!=IntPtr.Zero?GetWindowDpiAwarenessContext(window):GetThreadDpiAwarenessContext();}catch(EntryPointNotFoundException){return IntPtr.Zero;}
#else
  return IntPtr.Zero;
#endif
 }
 public static uint WindowDpi(IntPtr window){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  try{return GetDpiForWindow(window);}catch(EntryPointNotFoundException){return 96;}
#else
  return 96;
#endif
 }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
 static string Browse(IntPtr owner,string initial){if(string.IsNullOrEmpty(initial))initial=Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);IntPtr display=Marshal.AllocHGlobal(260*2),result=IntPtr.Zero;try{BrowseCallback callback=(window,message,p1,p2)=>{if(message==1&&Directory.Exists(initial))SendMessage(window,1127,new IntPtr(1),initial);return 0;};var browse=new BrowseInfo{owner=owner,title="Elige una carpeta de música",flags=0x51,display=display,callback=Marshal.GetFunctionPointerForDelegate(callback)};result=SHBrowseForFolder(ref browse);GC.KeepAlive(callback);if(result==IntPtr.Zero)return null;var path=new System.Text.StringBuilder(32768);if(!SHGetPathFromIDList(result,path))throw new IOException("No se pudo leer la carpeta elegida.");return path.ToString();}finally{if(result!=IntPtr.Zero)Marshal.FreeCoTaskMem(result);Marshal.FreeHGlobal(display);}}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]sealed class FileDialog {public int size;public IntPtr owner,instance;public string filter,custom;public int maxCustom,index;public string file;public int maxFile;public string fileTitle;public int maxTitle;public string directory,title;public int flags;public short offset,ext;public string extension;public IntPtr data,hook;public string template;public IntPtr reserved;public int reservedSize,flagsEx;}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct BrowseInfo {public IntPtr owner,root,display;public string title;public uint flags;public IntPtr callback,data;public int image;}
 delegate bool EnumCallback(IntPtr window,IntPtr data);
 [DllImport("user32.dll")]static extern bool EnumWindows(EnumCallback callback,IntPtr data);
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr window,System.Text.StringBuilder name,int count);
 [DllImport("user32.dll")]static extern IntPtr GetWindowDpiAwarenessContext(IntPtr window);
 [DllImport("user32.dll")]static extern IntPtr GetThreadDpiAwarenessContext();
 [DllImport("user32.dll")]static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);
 [DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr window);
 [DllImport("comdlg32.dll",CharSet=CharSet.Unicode)]static extern bool GetOpenFileName([In,Out]FileDialog file);
 [DllImport("comdlg32.dll",CharSet=CharSet.Unicode)]static extern bool GetSaveFileName([In,Out]FileDialog file);
 [DllImport("comdlg32.dll")]static extern int CommDlgExtendedError();
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate int BrowseCallback(IntPtr window,uint message,IntPtr p1,IntPtr p2);
 [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="SendMessageW")]static extern IntPtr SendMessage(IntPtr window,uint message,IntPtr parameter,string value);
 [DllImport("ole32.dll")]static extern int CoInitializeEx(IntPtr reserved,uint mode);[DllImport("ole32.dll")]static extern void CoUninitialize();
 [DllImport("shell32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SHBrowseForFolder(ref BrowseInfo info);
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,EntryPoint="SHGetPathFromIDListW")]static extern bool SHGetPathFromIDList(IntPtr item,System.Text.StringBuilder path);
#endif
}
}