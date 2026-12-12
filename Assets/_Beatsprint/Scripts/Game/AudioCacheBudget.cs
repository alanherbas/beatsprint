using System;using System.IO;using System.Linq;
namespace Beatsprint.Game {
public static class AudioCacheBudget {
 static readonly object sync=new object();static DateTime lastPreview;
 // Soft disk quota: active/pinned files and readers are never forcibly evicted.
 public static void Preview(string root,string identity,string fragment){lock(sync){if((DateTime.UtcNow-lastPreview).TotalSeconds<30)return;lastPreview=DateTime.UtcNow;if((File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0)return;long bytes=0;foreach(var file in new DirectoryInfo(root).GetFiles().OrderByDescending(f=>f.LastWriteTimeUtc)){bytes+=file.Length;if(bytes<=256L*1024*1024||file.FullName.Equals(identity,StringComparison.OrdinalIgnoreCase)||file.FullName.Equals(fragment,StringComparison.OrdinalIgnoreCase)||file.Name.EndsWith(".tmp"))continue;try{file.Delete();}catch(IOException){/* Reader owns this cache; reconsider after next interval. */}catch(UnauthorizedAccessException){/* Cache quota remains soft on externally protected files. */}}}}
}
}
