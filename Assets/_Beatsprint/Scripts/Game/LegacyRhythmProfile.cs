using System;using UnityEngine;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Audio/Legacy rhythm calibration")]
public sealed class LegacyRhythmProfile:ScriptableObject {
 [Serializable]public sealed class Entry {
  [Range(1,15)]public int level=1;public bool enabled;
  [Range(30,300)]public float bpm=120;
  [Tooltip("Positive = first beat after the beginning of the clip. Negative = grid begins before clip.")]public float offsetMs;
  [Range(1,4)]public int diagnosticSubdivisions=1;
  public bool manuallyVerified;
 }
 public Entry[] tracks=Array.Empty<Entry>();
 static LegacyRhythmProfile cached;
 public static void Resolve(int number,float fallbackBpm,float fallbackOffset,out float bpm,out float offset){
  bpm=fallbackBpm;offset=fallbackOffset;if(!cached)cached=Resources.Load<LegacyRhythmProfile>("LegacyRhythm");if(!cached)return;
  var e=Array.Find(cached.tracks,x=>x!=null&&x.enabled&&x.level==number);
  if(e==null||!float.IsFinite(e.bpm)||e.bpm<30||e.bpm>300||!float.IsFinite(e.offsetMs)){RhythmCalibrationStore.Resolve(RhythmCalibrationStore.LegacyId(number),ref bpm,ref offset);return;}
  bpm=e.bpm;offset=e.offsetMs*.001f;RhythmCalibrationStore.Resolve(RhythmCalibrationStore.LegacyId(number),ref bpm,ref offset);
 }
}
}
