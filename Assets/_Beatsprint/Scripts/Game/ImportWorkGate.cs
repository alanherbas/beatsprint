using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
namespace Beatsprint.Game {
// Pure worker gate. No Unity object/API access from background threads.
public sealed class ImportWorkGate {
 public readonly CancellationToken Token;int paused;public volatile bool Throttled;
 public ImportWorkGate(CancellationToken token){Token=token;}
 public bool Paused=>Volatile.Read(ref paused)!=0;
 public void SetPaused(bool value)=>Volatile.Write(ref paused,value?1:0);
 public void Wait(){if(Throttled)Thread.Sleep(1);Token.ThrowIfCancellationRequested();while(Paused){Token.ThrowIfCancellationRequested();Thread.Sleep(10);}Token.ThrowIfCancellationRequested();}
 public string Hash(string path){using(var stream=File.OpenRead(path))using(var sha=SHA256.Create()){var bytes=new byte[65536];int n;while((n=stream.Read(bytes,0,bytes.Length))>0){Wait();sha.TransformBlock(bytes,0,n,bytes,0);}sha.TransformFinalBlock(Array.Empty<byte>(),0,0);return BitConverter.ToString(sha.Hash).Replace("-","");}}
}
public sealed class PausableMusicPcm:IMusicPcmSource,IDisposable {
 readonly WavePcmSource source;readonly ImportWorkGate gate;
 public PausableMusicPcm(string path,ImportWorkGate work){gate=work;source=new WavePcmSource(path);}
 public int SampleRate=>source.SampleRate;public int Channels=>source.Channels;public int SampleFrames=>source.SampleFrames;
 public bool Read(float[] buffer,int offset,int count){gate.Wait();return source.Read(buffer,offset,count);}
 public void Dispose()=>source.Dispose();
}
}
