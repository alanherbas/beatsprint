using System;
using System.IO;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using UnityEngine;
namespace Beatsprint.Game {
// Deliberately limited: RIFF/WAVE PCM 16/24/32 or IEEE float32, mono/stereo.
public sealed class WavePcmSource : IMusicPcmSource,IDisposable {
 readonly FileStream file;readonly BinaryReader reader;readonly long start;readonly int bits,format,alignment;byte[] bytes;
 public int SampleRate {get;private set;}public int Channels {get;private set;}public int SampleFrames {get;private set;}
 public WavePcmSource(string path){file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);reader=new BinaryReader(file);try{
  if(new string(reader.ReadChars(4))!="RIFF")throw new InvalidDataException("Sólo WAV RIFF PCM es compatible.");reader.ReadUInt32();if(new string(reader.ReadChars(4))!="WAVE")throw new InvalidDataException("Archivo WAVE inválido.");long data=0;uint length=0;int encoding=0,depth=0,align=0;
  while(file.Position+8<=file.Length){string id=new string(reader.ReadChars(4));uint count=reader.ReadUInt32();long next=file.Position+count+(count&1);if(next>file.Length)throw new InvalidDataException("WAV truncado.");if(id=="fmt "){if(count<16)throw new InvalidDataException("Formato WAV incompleto.");encoding=reader.ReadUInt16();Channels=reader.ReadUInt16();SampleRate=reader.ReadInt32();reader.ReadUInt32();align=reader.ReadUInt16();depth=reader.ReadUInt16();}else if(id=="data"){data=file.Position;length=count;}file.Position=next;}
  if(data==0||length==0||Channels<1||Channels>2||SampleRate<8000||SampleRate>192000||(encoding!=1&&encoding!=3)||(encoding==3&&depth!=32)||(depth!=16&&depth!=24&&depth!=32)||align!=Channels*(depth/8)||length%align!=0)throw new InvalidDataException("WAV no compatible: usa PCM16/24/32 o float32 mono/estéreo.");
  start=data;bits=depth;format=encoding;alignment=align;if((long)length/align>int.MaxValue||(long)(length/align)*Channels*4>128L*1024*1024)throw new InvalidDataException("Decoded audio exceeds memory limit.");SampleFrames=(int)(length/align);double seconds=(double)SampleFrames/SampleRate;if(seconds<1||seconds>900||(long)SampleFrames*Channels*4>128L*1024*1024)throw new InvalidDataException("Límite: 1–900 s y 128 MB PCM decodificado.");
 }catch{Dispose();throw;}}
 public bool Read(float[] destination,int offsetFrames,int countFrames){if(offsetFrames<0||countFrames<0||offsetFrames+countFrames>SampleFrames||destination.Length<countFrames*Channels)return false;int count=checked(countFrames*alignment);if(bytes==null||bytes.Length<count)bytes=new byte[count];file.Position=start+(long)offsetFrames*alignment;int n=0;while(n<count){int got=file.Read(bytes,n,count-n);if(got==0)return false;n+=got;}int stride=bits/8;
  for(int i=0;i<countFrames*Channels;i++){int p=i*stride;float value;if(format==3)value=BitConverter.ToSingle(bytes,p);else if(bits==16)value=(short)(bytes[p]|bytes[p+1]<<8)/32768f;else if(bits==24){int v=bytes[p]|bytes[p+1]<<8|bytes[p+2]<<16;if((v&0x800000)!=0)v|=unchecked((int)0xff000000);value=v/8388608f;}else value=BitConverter.ToInt32(bytes,p)/2147483648f;if(float.IsNaN(value)||float.IsInfinity(value))return false;destination[i]=Mathf.Clamp(value,-1,1);}return true;
 }
 public void Dispose(){reader?.Dispose();file?.Dispose();}
 public AudioClip Decode(){var clip=AudioClip.Create("Local WAV",SampleFrames,Channels,SampleRate,false);var reusable=new float[4096*Channels];for(int offset=0;offset<SampleFrames;offset+=4096){int count=Math.Min(4096,SampleFrames-offset);var block=count==4096?reusable:new float[count*Channels];if(!Read(block,offset,count)||!clip.SetData(block,offset)){UnityEngine.Object.Destroy(clip);throw new InvalidDataException("No se pudo decodificar PCM.");}}return clip;}
}
public static class LocalMusicLibrary {
 public static string FileHash(string path){using(var stream=File.OpenRead(path))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");}
 public static void Validate(string path,float bpm,float offset){if(!File.Exists(path)||!AudioFileLoader.Supported(path))throw new InvalidDataException("Elige un archivo MP3, WAV, OGG, FLAC o M4A existente.");if(float.IsNaN(bpm)||float.IsInfinity(bpm)||bpm<30||bpm>300||float.IsNaN(offset)||float.IsInfinity(offset)||Math.Abs(offset)>60)throw new ArgumentException("BPM manual 30–300; offset entre -60 y 60 s.");if(Path.GetExtension(path).Equals(".wav",StringComparison.OrdinalIgnoreCase))using(var pcm=new WavePcmSource(path)){}}
 public static LocalSong Add(SaveService save,string path,string title,string artist,float bpm,float offset){Validate(path,bpm,offset);string hash=FileHash(path);var duplicate=save.Data.library.Find(x=>x.contentHash==hash);if(duplicate!=null)return duplicate;var metadata=LocalSongMetadata.Read(path);var song=new LocalSong{id=Guid.NewGuid().ToString("N"),path=Path.GetFullPath(path),title=string.IsNullOrWhiteSpace(title)?metadata.title:title,artist=string.IsNullOrWhiteSpace(artist)?metadata.artist:artist,bpm=bpm,offset=offset,seed=251106,contentHash=hash,importedAt=DateTime.UtcNow.Ticks};save.Data.library.Add(song);save.Save();return song;}
 public static void Repair(SaveService save,LocalSong song,string path){if(Path.GetExtension(path).Equals(".wav",StringComparison.OrdinalIgnoreCase))using(var pcm=new WavePcmSource(path)){}song.path=Path.GetFullPath(path);song.contentHash=FileHash(path);song.recipeHash="";save.Save();}
 public static string ChooseFile()=>LibraryDialogs.Audio();
}
}
