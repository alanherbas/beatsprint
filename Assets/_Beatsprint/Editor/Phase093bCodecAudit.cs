using System;using System.IO;using System.Threading.Tasks;using UnityEngine;using Beatsprint.Game;
namespace Beatsprint.Editor {
public static class Phase093bCodecAudit {
 public static void Run(){string path=Path.GetFullPath("Backups/Phase093bTools/Fixtures/pulse.m4a"),folder=Path.GetFullPath("Backups/Phase093bTools/CodecProbe");Directory.CreateDirectory(folder);string result=Task.Run(()=>{try{using(var d=new CSCore.MediaFoundation.MediaFoundationDecoder(path)){var f=d.WaveFormat;string text=$"channels={f.Channels} rate={f.SampleRate} bits={f.BitsPerSample} encoding={f.WaveFormatTag} length={d.Length}\n";try{WindowsAacDecoder.Decode(path,Path.Combine(folder,"probe.wav"),null,null);using(var pcm=new WavePcmSource(Path.Combine(folder,"probe.wav")))text+=$"PASS decoder frames={pcm.SampleFrames} rate={pcm.SampleRate} channels={pcm.Channels}\n";}catch(Exception e){text+=e.ToString();}return text;}}catch(Exception e){return e.ToString();}}).GetAwaiter().GetResult();File.WriteAllText("TestResults/Phase093b/CodecProbe.txt",result);}
}
}
