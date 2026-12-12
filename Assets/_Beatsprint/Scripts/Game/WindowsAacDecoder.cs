using System;using System.IO;using System.Text;using System.Runtime.InteropServices;
namespace Beatsprint.Game {
// Uses the already redistributed CSCore (Ms-PL) wrapper and Windows' inbox AAC decoder.
// No codec installer, subprocess, internet request or audio-device playback.
public static class WindowsAacDecoder {
 public static bool Available {
  get {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
   return true;
#else
   return false;
#endif
  }
 }
 public static void Decode(string path,string destination,Func<bool> cancel,Func<bool> pause,int startSeconds=0,int maximumSeconds=900){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  int initialized=CoInitializeEx(IntPtr.Zero,0);string temporary=destination+"."+Guid.NewGuid().ToString("N")+".tmp";bool started=false;
  try{if(initialized<0&&initialized!=unchecked((int)0x80010106))Marshal.ThrowExceptionForHR(initialized);
   Marshal.ThrowExceptionForHR(MFStartup(0x00020070,0));started=true;IntPtr pointer;Marshal.ThrowExceptionForHR(MFCreateSourceReaderFromURL(path,IntPtr.Zero,out pointer));
   using(var decoder=new CSCore.MediaFoundation.MFSourceReader(pointer)){
    const int Audio=-3;decoder.SetStreamSelection(-2,false);decoder.SetStreamSelection(Audio,true);
    using(var output=CSCore.MediaFoundation.MFMediaType.CreateEmpty()){output.MajorType=CSCore.AudioSubTypes.MediaTypeAudio;output.SubType=CSCore.AudioSubTypes.Pcm;decoder.SetCurrentMediaType(Audio,output);}
    using(var format=decoder.GetCurrentMediaType(Audio)){
    int rate=format.SampleRate,channels=format.Channels,bits=format.BitsPerSample,blockAlign=channels*2,bytesPerSecond=rate*blockAlign;
    if(rate<8000||rate>192000||channels<1||channels>2||bits!=16)throw new InvalidDataException("Unsupported AAC PCM output.");
    long skipped=0,skip=(long)startSeconds*bytesPerSecond,total=0;byte[] block=new byte[4096*blockAlign];
    using(var writer=new BinaryWriter(File.Create(temporary))){Header(writer,0,channels,rate);int empty=0;
     while(true){int stream;long timestamp;CSCore.MediaFoundation.MFSourceReaderFlags flags;using(var sample=decoder.ReadSample(Audio,0,out stream,out flags,out timestamp)){if((flags&CSCore.MediaFoundation.MFSourceReaderFlags.Error)!=0)throw new InvalidDataException("AAC source error.");if((flags&CSCore.MediaFoundation.MFSourceReaderFlags.EndOfStream)!=0)break;if((flags&CSCore.MediaFoundation.MFSourceReaderFlags.CurrentMediaTypeChanged)!=0){using(var changed=decoder.GetCurrentMediaType(Audio)){if(total>0&&(changed.SampleRate!=rate||changed.Channels!=channels||changed.BitsPerSample!=bits))throw new InvalidDataException("Changing AAC output format is unsupported.");if(total==0){rate=changed.SampleRate;channels=changed.Channels;bits=changed.BitsPerSample;if(rate<8000||rate>192000||channels<1||channels>2||bits!=16)throw new InvalidDataException("Unsupported negotiated AAC format.");blockAlign=channels*2;bytesPerSecond=rate*blockAlign;skip=(long)startSeconds*bytesPerSecond;}}}if(sample==null){if(++empty>32)throw new InvalidDataException("AAC stream has no samples.");continue;}empty=0;int n;using(var buffer=sample.ConvertToContiguousBuffer())using(var locked=buffer.Lock()){n=locked.CurrentLength;if(n<0||n>1024*1024)throw new InvalidDataException("Invalid AAC sample size.");if(block.Length<n)block=new byte[n];Marshal.Copy(locked.Buffer,block,0,n);}while(pause?.Invoke()==true&&cancel?.Invoke()!=true)System.Threading.Thread.Sleep(10);if(cancel?.Invoke()==true)throw new OperationCanceledException();
      if(skipped<skip){long amount=Math.Min(n,skip-skipped);skipped+=amount;n-=(int)amount;if(n==0)continue;Buffer.BlockCopy(block,(int)amount,block,0,n);}
      long limit=(long)maximumSeconds*bytesPerSecond;if(startSeconds>0||maximumSeconds<900)n=(int)Math.Min(n,Math.Max(0,limit-total));
      if(total+n>128L*1024*1024||total+n>900L*bytesPerSecond)throw new InvalidDataException("AAC exceeds supported limits.");
      writer.Write(block,0,n);total+=n;if(total>=limit)break;}
     }
     if(total<bytesPerSecond)throw new InvalidDataException("Incomplete AAC stream.");writer.BaseStream.Position=0;Header(writer,checked((int)total),channels,rate);
    }
   }}if(cancel?.Invoke()==true)throw new OperationCanceledException();File.Move(temporary,destination);
  }finally{if(File.Exists(temporary))File.Delete(temporary);if(started)MFShutdown();if(initialized>=0)CoUninitialize();}
#else
  throw new PlatformNotSupportedException("AAC decoder requires Windows Media Foundation.");
#endif
 }
 static void Header(BinaryWriter w,int bytes,int channels,int rate){w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+bytes);w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((ushort)1);w.Write((ushort)channels);w.Write(rate);w.Write(rate*channels*2);w.Write((ushort)(channels*2));w.Write((ushort)16);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(bytes);}
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
 [DllImport("mfplat.dll")]static extern int MFStartup(int version,int flags);
 [DllImport("mfplat.dll")]static extern int MFShutdown();
 [DllImport("mfreadwrite.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int MFCreateSourceReaderFromURL(string url,IntPtr attributes,out IntPtr reader);
 [DllImport("ole32.dll")]static extern int CoInitializeEx(IntPtr pointer,uint mode);
 [DllImport("ole32.dll")]static extern void CoUninitialize();
#endif
}
}
