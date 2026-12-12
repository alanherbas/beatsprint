using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Beatsprint.Game {
public enum LibrarySort { Title,Artist,BPM,Imported }
public sealed class FolderImportReport {public int found,imported,duplicates,failed;public bool cancelled;public List<string> diagnostics=new List<string>();}
public static class LibraryOperations {
 public static LocalSong[] Query(GameSave data,string search,LibrarySort sort){search=(search??"").Trim();var query=data.library.Where(s=>search.Length==0||(s.title??"").IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0||(s.artist??"").IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0);switch(sort){case LibrarySort.Artist:query=query.OrderBy(s=>s.artist,StringComparer.CurrentCultureIgnoreCase).ThenBy(s=>s.title);break;case LibrarySort.BPM:query=query.OrderBy(s=>s.bpm);break;case LibrarySort.Imported:query=query.OrderByDescending(s=>s.importedAt);break;default:query=query.OrderBy(s=>s.title,StringComparer.CurrentCultureIgnoreCase);break;}return query.ToArray();}

 // Iterative bounded discovery, never follows junctions/symlinks. Errors reported without exposing local paths.
 public static string[] Discover(string root,FolderImportReport report,Func<bool> cancel=null){if(!Directory.Exists(root))throw new DirectoryNotFoundException("No encontramos esa carpeta.");var pending=new Stack<string>();var files=new List<string>();pending.Push(Path.GetFullPath(root));int visited=0;while(pending.Count>0&&visited++<10000&&files.Count<5000){if(cancel!=null&&cancel()){report.cancelled=true;break;}string path=pending.Pop();try{if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)continue;foreach(var file in Directory.EnumerateFiles(path).OrderBy(x=>x,StringComparer.OrdinalIgnoreCase))if(AudioFileLoader.Supported(file)&&(File.GetAttributes(file)&FileAttributes.ReparsePoint)==0){files.Add(file);if(files.Count>=5000)break;}foreach(var dir in Directory.EnumerateDirectories(path).OrderByDescending(x=>x,StringComparer.OrdinalIgnoreCase))if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)==0)pending.Push(dir);}catch(Exception e)when(e is IOException||e is UnauthorizedAccessException){report.failed++;report.diagnostics.Add("No se pudo leer una carpeta.");}}report.found=files.Count;if(pending.Count>0)report.diagnostics.Add("Se alcanzó el límite de 5000 archivos o 10000 carpetas.");return files.ToArray();}
}
}
