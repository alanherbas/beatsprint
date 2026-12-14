using UnityEngine;
namespace Beatsprint.Game {
// Value snapshot resolved before opening the loading UI. It never points at the
// previous run or reads mutable selection state while asynchronous work completes.
public sealed class LevelDestination {
 public string LevelId {get;}public string SongId {get;}public GameMode Mode {get;}
 public string Title {get;}public string Artist {get;}public string AudioPath {get;}public string CoverPath {get;}
 public float Duration {get;}public float Bpm {get;}public float Offset {get;}
 public LevelDestination(string levelId,string songId,GameMode mode,string title,string artist,string audioPath,string coverPath,float duration,float bpm,float offset){LevelId=levelId;SongId=songId;Mode=mode;Title=title??"Beatsprint";Artist=artist??"";AudioPath=audioPath;CoverPath=coverPath;Duration=duration;Bpm=bpm;Offset=offset;}
 public static LevelDestination From(LevelLaunchContext c){var entry=c.mode==GameMode.Legacy&&c.level?DemoPackage.Entry(c.level.number):null;if(entry!=null)return ForLegacy(c.level,entry);var song=c.song;float actualBpm=song?.bpm??(c.track?(float)c.track.Bpm:134),actualOffset=song?.offset??(c.track?(float)c.track.BeatOffsetSeconds:0);if(song!=null)RhythmCalibrationStore.Resolve(RhythmCalibrationStore.SongId(song),ref actualBpm,ref actualOffset);return new LevelDestination(c.key,song?.id,c.mode,song?.title??(c.track?c.track.Title:"Práctica"),song?.artist??(c.track?c.track.Artist:""),song?.path,DemoPackage.CoverFor(song),song?.duration??c.duration,actualBpm,actualOffset);}
 public static LevelDestination ForLegacy(GameLevel level,PackagedLegacyEntry entry){LegacyRhythmProfile.Resolve(level.number,entry.bpm,entry.offset,out float bpm,out float offset);return new LevelDestination(level.id,level.id,GameMode.Legacy,entry.title,entry.artist,DemoPackage.Resolve(entry.path),string.IsNullOrEmpty(entry.coverPath)?null:AlbumCoverImage.PackagedPath(level.number),entry.duration,bpm,offset);}
 public bool Matches(LevelDestination other)=>other!=null&&LevelId==other.LevelId&&SongId==other.SongId&&Mode==other.Mode&&Title==other.Title&&Artist==other.Artist&&AudioPath==other.AudioPath&&CoverPath==other.CoverPath&&Duration==other.Duration&&Bpm==other.Bpm&&Offset==other.Offset;
}
public sealed partial class GameFlowController {
 public LevelDestination PreparingDestination {get;private set;}
 void ResolveDestination(){var resolved=LevelDestination.From(Current);if(!resolved.Matches(PreparingDestination))PreparingDestination=resolved;Current.destination=PreparingDestination;}
}
}
