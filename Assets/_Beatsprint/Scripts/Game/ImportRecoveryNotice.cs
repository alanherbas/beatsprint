using System;using System.IO;using UnityEngine;
namespace Beatsprint.Game {
public static class ImportRecoveryNotice {
 public static string Marker(string save)=>Path.Combine(save,"import-session.pending");
 public static bool Recover(string save){string path=Marker(save);if(!File.Exists(path))return false;End(save);return true;}
 public static void Begin(string save){try{Directory.CreateDirectory(save);File.WriteAllText(Marker(save),DateTime.UtcNow.ToString("O"));}catch(Exception e)when(e is IOException||e is UnauthorizedAccessException){Debug.LogWarning("Import recovery marker: "+e.GetType().Name);}}
 public static void End(string save){try{string path=Marker(save);if(File.Exists(path))File.Delete(path);}catch(Exception e)when(e is IOException||e is UnauthorizedAccessException){Debug.LogWarning("Import recovery marker: "+e.GetType().Name);}}
}
}
