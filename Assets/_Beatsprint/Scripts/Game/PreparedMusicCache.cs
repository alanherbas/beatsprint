using System;using System.IO;using System.Linq;using System.Globalization;using System.IO.Compression;using UnityEngine;
namespace Beatsprint.Game {
// Pure PCM/profile work, called by the existing worker. Never owns an AudioSource or Unity asset.
public static class PreparedMusicCache {
 static string ReadText(string path){if(!path.EndsWith(".gz",StringComparison.OrdinalIgnoreCase))return File.ReadAllText(path);using(var file=File.OpenRead(path))using(var zip=new GZipStream(file,CompressionMode.Decompress))using(var reader=new StreamReader(zip))return reader.ReadToEnd();}
 public static string Key(string hash,string title,float bpm,float offset)=>SaveService.Hash("expressive-v1-hop2048:"+hash+":"+title+":"+bpm.ToString("R",CultureInfo.InvariantCulture)+":"+offset.ToString("R",CultureInfo.InvariantCulture));
 public static MusicAnalysisResult Read(string pcm,string hash,string title,float bpm,float offset,string root,string shipped){
  string key=Key(hash,title,bpm,offset),directory=Path.Combine(root,"music-profiles-v1"),local=Path.Combine(directory,key+".json");
  string warning=null;
  foreach(string file in new[]{Path.Combine(shipped,key+".json.gz"),Path.Combine(shipped,key+".json"),local})if(File.Exists(file)){try{var profile=JsonUtility.FromJson<MusicAnalysisProfile>(ReadText(file));if(profile!=null&&profile.sourceIdentifier==hash&&Math.Abs(profile.bpm-bpm)<.0001&&Math.Abs(profile.beatOffsetSeconds-offset)<.00001&&profile.Validate(out _))return new MusicAnalysisResult{profile=profile,profileCacheHit=true,cacheWarning=warning};warning="Music profile cache rejected: integrity mismatch; regenerating.";}catch(Exception e)when(e is IOException||e is ArgumentException){warning="Music profile cache rejected: "+e.GetType().Name+"; regenerating.";}}
  MusicAnalysisResult result;using(var source=new WavePcmSource(pcm))result=MusicAnalysisService.Analyze(source,new MusicAnalysisParameters{analysisHopSize=2048},hash,title,bpm,offset);
  result.cacheWarning=warning;if(result.profile.status==MusicAnalysisStatus.Complete)result.profile=MusicDynamicsAnalysis.Enrich(result.profile,new ExpressiveAnalysisParameters());
  if(result.profile.status!=MusicAnalysisStatus.Complete)return result;Directory.CreateDirectory(directory);string temp=local+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(result.profile));if(File.Exists(local))File.Replace(temp,local,null);else File.Move(temp,local);
  foreach(var file in new DirectoryInfo(directory).GetFiles("*.json").OrderByDescending(f=>f.LastWriteTimeUtc).Skip(40))File.Delete(file.FullName);
  return result;
 }
}
}
