using System;using System.IO;using System.Collections.Generic;using UnityEngine;
namespace Beatsprint.Game {
[Serializable]public sealed class RhythmCalibrationValue {public string id;public float bpm,offsetMs,originalBpm,originalOffsetMs,multiplier=1;}
[Serializable]public sealed class RhythmCalibrationData {public int version=1;public List<RhythmCalibrationValue> songs=new List<RhythmCalibrationValue>();}
// Development overlay only. Shipped metadata and the user's song edits remain unchanged.
public static class RhythmCalibrationStore {
 static string warned;static RhythmCalibrationData data;static string root;
 public static bool Allowed=>Application.isEditor||Debug.isDebugBuild;
 public static string PathName=>Path.Combine(GameFlowController.Instance.Saves.DirectoryPath,"rhythm-calibration.json");
 public static string LegacyId(int number){var e=DemoPackage.Entry(number);return "legacy:"+number+":"+(e==null?"":Path.GetFileNameWithoutExtension(e.path));}
 public static string SongId(LocalSong song)=>"song:"+song.id+":"+song.contentHash;
 public static RhythmCalibrationData Load(){string path=PathName;if(data!=null&&root==path)return data;var loaded=File.Exists(path)?JsonUtility.FromJson<RhythmCalibrationData>(File.ReadAllText(path)):new RhythmCalibrationData();if(loaded==null||loaded.version!=1||loaded.songs==null)throw new InvalidDataException("Invalid calibration version.");foreach(var value in loaded.songs)Validate(value);data=loaded;root=path;return data;}
 public static void Validate(RhythmCalibrationValue value){if(value==null||string.IsNullOrWhiteSpace(value.id)||!float.IsFinite(value.bpm)||value.bpm<30||value.bpm>300||!float.IsFinite(value.offsetMs)||Mathf.Abs(value.offsetMs)>60000)throw new ArgumentException("BPM entre 30 y 300; offset entre -60000 y +60000 ms.");}
 public static RhythmCalibrationValue Find(string id){try{return Load().songs.Find(e=>e.id==id);}catch(Exception e)when(e is IOException||e is ArgumentException||e is UnauthorizedAccessException){if(warned!=PathName){warned=PathName;Debug.LogWarning("No se pudo leer la calibración local; se conserva el ritmo original. "+e.GetType().Name);}return null;}}
 public static void Resolve(string id,ref float bpm,ref float offset){if(!Allowed||!GameFlowController.Instance||GameFlowController.Instance.Saves==null)return;var value=Find(id);if(value==null)return;bpm=value.bpm;offset=value.offsetMs*.001f;}
 public static void Save(RhythmCalibrationValue value){Validate(value);var before=JsonUtility.ToJson(Load());var entries=data.songs;entries.RemoveAll(e=>e.id==value.id);entries.Add(value);try{string path=PathName,temp=path+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(data,true));if(File.Exists(path))File.Replace(temp,path,path+".previous");else File.Move(temp,path);}catch{data=JsonUtility.FromJson<RhythmCalibrationData>(before);throw;}}
 public static string Export(){string path=Path.Combine(Path.GetDirectoryName(PathName),"rhythm-calibration-export.json");File.WriteAllText(path,JsonUtility.ToJson(Load(),true));return path;}
}
}
