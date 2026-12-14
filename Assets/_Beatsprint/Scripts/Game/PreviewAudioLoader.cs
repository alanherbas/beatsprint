using System;
using System.IO;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
namespace Beatsprint.Game {
[Serializable] public sealed class PreviewTimings {
 public double identityMs,cacheMs,readDecodeMs,clipMs,readyMs; public bool identityHit,pcmHit,fragmentHit,nativeStreaming; public int frames,channels,rate; public string error;
 // Preview deliberately never calls tempo, dynamics or generation.
 public double bpmMs,musicAwareMs,generationMs;
}
public sealed class PreviewAudio {public AudioClip clip;public string hash,error;public PreviewTimings timings=new PreviewTimings();}
// One bounded fragment, no catalogue preload and no analysis. Unity APIs stay on main thread.
public static class PreviewAudioLoader {
 const int Version=2;const float Seconds=32;
 [Serializable] sealed class Identity {public long length,ticks;public string hash;}
 sealed class Pcm {public float[] samples;public int frames,channels,rate;public string hash;public bool identityHit,pcmHit,fragmentHit,native;public double identityMs,cacheMs,readDecodeMs;}
 public static IEnumerator Load(string path,string root,float start,PreviewAudio result,CancellationToken token){
  var total=Stopwatch.StartNew();var task=Task.Run(()=>ReadFragment(path,root,start,token),token);
  while(!task.IsCompleted){if(token.IsCancellationRequested){Observe(task);yield break;}yield return null;}
  if(task.IsCanceled||token.IsCancellationRequested)yield break;
  if(task.IsFaulted){result.error="No se pudo abrir esta canción.";result.timings.error=task.Exception.GetBaseException().GetType().Name;yield break;}
  var data=task.Result;result.hash=data.hash;var t=result.timings;t.identityMs=data.identityMs;t.cacheMs=data.cacheMs;t.readDecodeMs=data.readDecodeMs;t.identityHit=data.identityHit;t.pcmHit=data.pcmHit;t.fragmentHit=data.fragmentHit;t.frames=data.frames;t.channels=data.channels;t.rate=data.rate;
  if(data.native){yield return Native(path,start,result,token);t.readyMs=total.Elapsed.TotalMilliseconds;yield break;}
  var watch=Stopwatch.StartNew();result.clip=AudioClip.Create("Song preview fragment",data.frames,data.channels,data.rate,false);if(!result.clip.SetData(data.samples,0)){UnityEngine.Object.Destroy(result.clip);result.clip=null;result.error="No se pudo preparar esta canción.";}t.clipMs=watch.Elapsed.TotalMilliseconds;t.readyMs=total.Elapsed.TotalMilliseconds;
 }
 static void Observe(Task task){task.ContinueWith(t=>{var observed=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}

 static Pcm ReadFragment(string path,string root,float start,CancellationToken token){
  token.ThrowIfCancellationRequested();var t=Stopwatch.StartNew();var info=new FileInfo(path);if(!info.Exists||!AudioFileLoader.Supported(path))throw new InvalidDataException("Unsupported or absent audio");string ext=info.Extension.ToLowerInvariant();string cache=Path.Combine(root,"preview-cache");Directory.CreateDirectory(cache);string identityFile=Path.Combine(cache,SaveService.Hash(info.FullName)+".identity.json");Identity identity=null;
  if(File.Exists(identityFile)){try{identity=JsonUtility.FromJson<Identity>(File.ReadAllText(identityFile));}catch(ArgumentException){identity=null;}catch(IOException){identity=null;}}
  bool hit=identity!=null&&identity.length==info.Length&&identity.ticks==info.LastWriteTimeUtc.Ticks&&!string.IsNullOrEmpty(identity.hash);
  if(!hit){identity=new Identity{length=info.Length,ticks=info.LastWriteTimeUtc.Ticks,hash=LocalMusicLibrary.FileHash(path)};token.ThrowIfCancellationRequested();Atomic(identityFile,JsonUtility.ToJson(identity));}
  double idMs=t.Elapsed.TotalMilliseconds;t.Restart();string pcm=ext==".wav"?path:Path.Combine(root,"audio-cache",identity.hash+".wav");bool pcmHit=File.Exists(pcm);int at=Math.Max(0,(int)start);string fragment=Path.Combine(cache,identity.hash+"-v"+Version+"-"+at+".wav");AudioCacheBudget.Preview(cache,identityFile,fragment);bool fragmentHit=File.Exists(fragment);double cacheMs=t.Elapsed.TotalMilliseconds;t.Restart();
  if(fragmentHit)pcm=fragment;else if(!pcmHit&&ext==".m4a"){WindowsAacDecoder.Decode(path,fragment,()=>token.IsCancellationRequested,null,at,20);pcm=fragment;}else if(!pcmHit&&ext==".flac"){DecodeFragment(path,fragment,at,token);pcm=fragment;}else if(!pcmHit)return new Pcm{native=true,hash=identity.hash,identityHit=hit,identityMs=idMs,cacheMs=cacheMs};
  using(var reader=new WavePcmSource(pcm)){int offset=fragmentHit||!pcmHit?0:Math.Min(at*reader.SampleRate,Math.Max(0,reader.SampleFrames-reader.SampleRate));int frames=Math.Min(reader.SampleFrames-offset,(int)(Seconds*reader.SampleRate));var samples=new float[frames*reader.Channels];token.ThrowIfCancellationRequested();if(!reader.Read(samples,offset,frames))throw new InvalidDataException("Invalid preview PCM");token.ThrowIfCancellationRequested();return new Pcm{samples=samples,frames=frames,channels=reader.Channels,rate=reader.SampleRate,hash=identity.hash,identityHit=hit,pcmHit=pcmHit,fragmentHit=fragmentHit,identityMs=idMs,cacheMs=cacheMs,readDecodeMs=t.Elapsed.TotalMilliseconds};}
 }
 static void Atomic(string path,string json){string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{File.WriteAllText(temp,json);if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}}
 static void DecodeFragment(string path,string destination,int start,CancellationToken token){string temp=destination+"."+Guid.NewGuid().ToString("N")+".tmp";try{using(var decoder=new CSCore.Codecs.FLAC.FlacFile(path)){var f=decoder.WaveFormat;long skip=(long)start*f.SampleRate*f.BlockAlign;byte[] block=new byte[4096*f.BlockAlign];while(skip>0){token.ThrowIfCancellationRequested();int n=decoder.Read(block,0,(int)Math.Min(skip,block.Length));if(n==0)break;skip-=n;}
    int target=(int)Math.Min((long)(Seconds*f.SampleRate*f.BlockAlign),decoder.Length-(long)start*f.SampleRate*f.BlockAlign);if(target<f.SampleRate*f.BlockAlign||f.Channels>2||f.SampleRate>192000)throw new InvalidDataException("Preview bounds");using(var writer=new BinaryWriter(File.Create(temp))){writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+target);writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((ushort)1);writer.Write((ushort)f.Channels);writer.Write(f.SampleRate);writer.Write(f.SampleRate*f.BlockAlign);writer.Write((ushort)f.BlockAlign);writer.Write((ushort)f.BitsPerSample);writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));writer.Write(target);int remaining=target;while(remaining>0){token.ThrowIfCancellationRequested();int n=decoder.Read(block,0,Math.Min(remaining,block.Length));if(n==0)throw new EndOfStreamException();writer.Write(block,0,n);remaining-=n;}}}token.ThrowIfCancellationRequested();if(File.Exists(destination))File.Delete(temp);else File.Move(temp,destination);}finally{if(File.Exists(temp))File.Delete(temp);}}
 static IEnumerator Native(string path,float start,PreviewAudio result,CancellationToken token){var watch=Stopwatch.StartNew();AudioType type=Path.GetExtension(path).Equals(".mp3",StringComparison.OrdinalIgnoreCase)?AudioType.MPEG:AudioType.OGGVORBIS;
  using(var request=UnityWebRequestMultimedia.GetAudioClip(new Uri(Path.GetFullPath(path)).AbsoluteUri,type)){request.timeout=45;var handler=(DownloadHandlerAudioClip)request.downloadHandler;handler.streamAudio=true;var op=request.SendWebRequest();while(!op.isDone){if(token.IsCancellationRequested){request.Abort();yield break;}yield return null;}if(token.IsCancellationRequested)yield break;if(request.result!=UnityWebRequest.Result.Success){result.error="No se pudo abrir esta canción.";yield break;}result.clip=DownloadHandlerAudioClip.GetContent(request);result.timings.nativeStreaming=true;result.timings.readDecodeMs=watch.Elapsed.TotalMilliseconds;if(result.clip){result.timings.frames=result.clip.samples;result.timings.channels=result.clip.channels;result.timings.rate=result.clip.frequency;}else result.error="No se pudo abrir esta canción.";}
 }
}
}
