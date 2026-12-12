using System;
using System.IO;
using System.Text;
using Beatsprint.Game;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase08MediaChecks {
 static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
 public static void Batch(){string folder="Temp/Phase08Media-"+Guid.NewGuid().ToString("N");Directory.CreateDirectory(folder);int cases=0;foreach(int channels in new[]{1,2})foreach(int kind in new[]{16,24,32,33}){int bits=kind==33?32:kind;string path=Path.Combine(folder,channels+"-"+kind+".wav");Write(path,bits,channels,kind==33);using(var pcm=new WavePcmSource(path)){var output=new float[10*channels];Need(pcm.Read(output,100,10),"PCM read failed");for(int i=0;i<output.Length;i++)Need(Math.Abs(output[i]-(i%channels==0?.5f:-.5f))<.0001,"Wrong channel/sample conversion");Need(!pcm.Read(output,pcm.SampleFrames-2,10),"Invalid read accepted");var clip=pcm.Decode();var tail=new float[channels*2];Need(clip.GetData(tail,pcm.SampleFrames-2)&&Math.Abs(tail[0]-.5)<.0001,"Decode tail wrapped/incorrect");UnityEngine.Object.DestroyImmediate(clip);}cases++;}
 string bad=Path.Combine(folder,"truncated.wav");File.WriteAllText(bad,"RIFF");bool rejected=false;try{using(var p=new WavePcmSource(bad)){}}catch(EndOfStreamException){rejected=true;}catch(InvalidDataException){rejected=true;}Need(rejected,"Truncated audio accepted");
 string nan=Path.Combine(folder,"nan.wav");Write(nan,32,1,true);using(var stream=new FileStream(nan,FileMode.Open,FileAccess.Write)){stream.Position=44;byte[] bytes=BitConverter.GetBytes(float.NaN);stream.Write(bytes,0,bytes.Length);}using(var pcm=new WavePcmSource(nan))Need(!pcm.Read(new float[10],0,10),"NaN accepted");
 Directory.CreateDirectory("TestResults/Phase08");File.WriteAllText("TestResults/Phase08/Media.txt",$"PASS {cases} PCM/float format-channel cases: bounded read, signed conversion, channel interleaving, decoded tail; malformed/truncated WAV and NaN rejected. Original synthetic samples only, no speaker playback.\n");}
 static void Write(string path,int bits,int channels,bool floating){int size=8000*channels*(bits/8);using(var w=new BinaryWriter(File.Create(path))){w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+size);w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((ushort)(floating?3:1));w.Write((ushort)channels);w.Write(8000);w.Write(8000*channels*(bits/8));w.Write((ushort)(channels*(bits/8)));w.Write((ushort)bits);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(size);for(int i=0;i<8000*channels;i++){int sign=i%channels==0?1:-1;if(floating)w.Write(sign*.5f);else if(bits==16)w.Write((short)(sign*16384));else if(bits==32)w.Write(sign*1073741824);else{int value=sign*4194304;w.Write((byte)value);w.Write((byte)(value>>8));w.Write((byte)(value>>16));}}}}
}
}
