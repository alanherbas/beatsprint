using System;
using System.IO;
using System.Collections;
using UnityEngine;
namespace Beatsprint.Game {
// A temporary, bar-aligned teaching loop. The imported clip/file is never modified.
public static class TutorialMusic {
 public static int LoopFrames(MusicTrackData track){double period=track.BeatDuration*track.BeatsPerBar;double seconds=(double)track.Clip.samples/track.Clip.frequency;long bars=Math.Max(1,(long)Math.Floor((seconds+.5/track.Clip.frequency)/period));return Math.Min(track.Clip.samples,(int)Math.Round(bars*period*track.Clip.frequency));}
 public static IEnumerator Prepare(LevelLaunchContext context,Action<string> status){var original=context.track;var source=original.Clip;source.LoadAudioData();while(source.loadState==AudioDataLoadState.Loading)yield return null;if(source.loadState!=AudioDataLoadState.Loaded)throw new InvalidDataException("No se pudo preparar la música del tutorial.");int frames=LoopFrames(original);var copy=AudioClip.Create("First Flow aligned loop",frames,source.channels,source.frequency,false);var samples=new float[4096*source.channels];for(int offset=0;offset<frames;offset+=4096){int count=Math.Min(4096,frames-offset);if(!source.GetData(samples,offset)){UnityEngine.Object.Destroy(copy);throw new InvalidDataException("La música de tutorial necesita datos PCM legibles.");}float[] block=count==4096?samples:new float[count*source.channels];if(count!=4096)Array.Copy(samples,block,block.Length);copy.SetData(block,offset);if(offset%32768==0){status("Preparando tutorial… "+Mathf.RoundToInt(100f*offset/frames)+"%");yield return null;}}
  var track=ScriptableObject.CreateInstance<MusicTrackData>();track.Configure(copy,original.Title,original.Artist,(float)original.Bpm,(float)original.BeatOffsetSeconds);context.track=track;context.ownsTrack=true;
 }
}
}
