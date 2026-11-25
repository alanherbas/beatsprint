using System;
using System.IO;
using UnityEngine;
namespace Beatsprint.Editor {
public sealed class ClipAnalysisPcmSource : IMusicPcmSource,IDisposable {
 readonly AudioClip clip;readonly bool ownedLoad;
 public int SampleRate=>clip.frequency;public int Channels=>clip.channels;public int SampleFrames=>clip.samples;
 public ClipAnalysisPcmSource(AudioClip value) {
  clip=value?value:throw new ArgumentNullException(nameof(value));
  if(clip.loadType!=AudioClipLoadType.DecompressOnLoad) throw new InvalidOperationException("AudioClip.GetData requires Decompress On Load; streaming/compressed-memory clips cannot supply PCM.");
  ownedLoad=clip.loadState!=AudioDataLoadState.Loaded;
  if(ownedLoad && (!clip.LoadAudioData() || clip.loadState!=AudioDataLoadState.Loaded)) throw new InvalidOperationException("PCM could not load synchronously. Disable background loading or use a readable PCM WAV.");
 }
 public bool Read(float[] destination,int offsetFrames,int countFrames) {
  if(destination.Length!=countFrames*Channels || offsetFrames<0 || offsetFrames>SampleFrames-countFrames) return false;
  return clip.GetData(destination,offsetFrames);
 }
 public void Dispose() {if(ownedLoad && clip) clip.UnloadAudioData();}
}
// Original PCM WAV reader used for long clips or imports that cannot expose PCM.
// Reads only one requested window; never loads the complete song into managed RAM.
public sealed class WavAnalysisPcmSource : IMusicPcmSource,IDisposable {
 readonly BinaryReader reader;readonly long dataStart,dataBytes;readonly int bits,format,blockAlign;
 public int SampleRate {get;} public int Channels {get;} public int SampleFrames {get;}
 public WavAnalysisPcmSource(string path) {
  reader=new BinaryReader(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read));
  try {
   if(new string(reader.ReadChars(4))!="RIFF") throw new InvalidDataException("Only little-endian RIFF WAV is supported.");
   reader.ReadUInt32();if(new string(reader.ReadChars(4))!="WAVE") throw new InvalidDataException("Not a WAV file.");
   bool foundFormat=false,foundData=false;long dataOffset=0,dataLength=0;int rate=0,channels=0,align=0,encoding=0,depth=0;
   while(reader.BaseStream.Position+8<=reader.BaseStream.Length) {
    string id=new string(reader.ReadChars(4));uint length=reader.ReadUInt32();long start=reader.BaseStream.Position,next=start+length+(length&1);
    if(next>reader.BaseStream.Length+1) throw new InvalidDataException("Truncated WAV chunk.");
    if(id=="fmt ") {
     if(length<16) throw new InvalidDataException("Invalid WAV fmt chunk.");
     encoding=reader.ReadUInt16();channels=reader.ReadUInt16();rate=reader.ReadInt32();reader.ReadUInt32();align=reader.ReadUInt16();depth=reader.ReadUInt16();
     if(encoding==0xfffe && length>=40) {reader.BaseStream.Position=start+24;encoding=reader.ReadUInt16();}foundFormat=true;
    } else if(id=="data") {dataOffset=start;dataLength=length;foundData=true;}
    reader.BaseStream.Position=Math.Min(next,reader.BaseStream.Length);
   }
   if(!foundFormat || !foundData || (encoding!=1 && encoding!=3) || channels<1 || channels>8 || rate<1000 || (depth!=16 && depth!=24 && depth!=32) || encoding==3 && depth!=32 || align!=channels*(depth/8) || dataLength/align>int.MaxValue)
    throw new InvalidDataException("WAV must be PCM16/24/32 or IEEE float32, 1..8 channels.");
   SampleRate=rate;Channels=channels;blockAlign=align;format=encoding;bits=depth;dataStart=dataOffset;dataBytes=dataLength;SampleFrames=(int)(dataBytes/blockAlign);
  } catch {reader.Dispose();throw;}
 }
 public bool Read(float[] destination,int offsetFrames,int countFrames) {
  if(offsetFrames<0 || offsetFrames>SampleFrames-countFrames || destination.Length!=countFrames*Channels) return false;
  reader.BaseStream.Position=dataStart+(long)offsetFrames*blockAlign;
  for(int i=0;i<destination.Length;i++) {
   if(format==3) destination[i]=reader.ReadSingle();
   else if(bits==16) destination[i]=reader.ReadInt16()/32768f;
   else if(bits==32) destination[i]=(float)(reader.ReadInt32()/2147483648.0);
   else {int n=reader.ReadByte()|(reader.ReadByte()<<8)|(reader.ReadByte()<<16);if((n&0x800000)!=0) n|=unchecked((int)0xff000000);destination[i]=n/8388608f;}
  }
  return true;
 }
 public void Dispose()=>reader.Dispose();
}
}
