using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class MusicAnalysisEditor {
 public const string Folder="Assets/_Beatsprint/MusicAnalysis";
 public static MusicAnalysisSettings DefaultSettings() {
  Directory.CreateDirectory(Folder);string path=Folder+"/AnalysisSettings.asset";
  var settings=AssetDatabase.LoadAssetAtPath<MusicAnalysisSettings>(path);
  if(!settings) {settings=ScriptableObject.CreateInstance<MusicAnalysisSettings>();AssetDatabase.CreateAsset(settings,path);AssetDatabase.SaveAssets();}return settings;
 }
 public static string SourceIdentifier(MusicTrackData track) {
  if(!track || !track.Clip) return "MissingAudio";
  string path=AssetDatabase.GetAssetPath(track.Clip);string hash;
  using(var stream=File.OpenRead(path)) using(var sha=SHA256.Create()) hash=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
  var importer=AssetImporter.GetAtPath(path) as AudioImporter;var clip=track.Clip;
  return AssetDatabase.AssetPathToGUID(path)+":"+hash+":"+clip.frequency+":"+clip.channels+":"+clip.samples+":"+(importer?JsonUtility.ToJson(importer.defaultSampleSettings)+":"+importer.forceToMono:"runtime");
 }
 public static MusicAnalysisProfileAsset SaveProfile(MusicAnalysisProfile p) {
  p.fingerprint=p.ContentHash();Directory.CreateDirectory(Folder);string path=Folder+"/Analysis_"+p.fingerprint.Substring(0,24)+".asset";
  var existing=AssetDatabase.LoadAssetAtPath<MusicAnalysisProfileAsset>(path);
  if(existing) {if(existing.profile.fingerprint!=p.fingerprint) throw new InvalidOperationException("Profile hash collision.");return existing;}
  if(File.Exists(path)) {
   Directory.CreateDirectory(Folder+"/Backups");AssetDatabase.ImportAsset(Folder+"/Backups",ImportAssetOptions.ForceSynchronousImport);
   string backup=Folder+"/Backups/Unreadable_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")+".asset.txt";
   string error=AssetDatabase.MoveAsset(path,backup);if(!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
  }
  var asset=ScriptableObject.CreateInstance<MusicAnalysisProfileAsset>();asset.profile=p;AssetDatabase.CreateAsset(asset,path);
  File.WriteAllText(Path.ChangeExtension(path,"json"),JsonUtility.ToJson(p,true));AssetDatabase.SaveAssets();AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  var loaded=AssetDatabase.LoadAssetAtPath<MusicAnalysisProfileAsset>(path);if(!loaded) throw new InvalidOperationException("Analysis profile cannot reload after import.");return loaded;
 }
 public static MusicAnalysisProfileAsset Analyze(MusicTrackData track,MusicAnalysisSettings settings,ProceduralLevelConfig config=null) {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Analyze outside Play Mode.");
  if(!track || !track.Clip) throw new InvalidOperationException("Assign an AudioClip in MusicTrackData before analysis.");
  settings=settings?settings:DefaultSettings();settings.parameters.Validate();
  string path=AssetDatabase.GetAssetPath(track.Clip),sourceId=SourceIdentifier(track);var clip=track.Clip;
  var importer=AssetImporter.GetAtPath(path) as AudioImporter;
  if((double)clip.samples/clip.frequency>settings.parameters.maximumClipSeconds) throw new InvalidOperationException("Clip exceeds the configured duration budget before PCM load.");
  long nativeBytes=(long)clip.samples*clip.channels*4;
  bool native=clip.loadType==AudioClipLoadType.DecompressOnLoad && (!importer || !importer.loadInBackground) && nativeBytes<=settings.parameters.maximumNativePcmMegabytes*1024L*1024;
  IMusicPcmSource source=null;
  try {
   if(native) source=new ClipAnalysisPcmSource(clip);
   else if(string.Equals(Path.GetExtension(path),".wav",StringComparison.OrdinalIgnoreCase)) source=new WavAnalysisPcmSource(path);
   else throw new InvalidOperationException("Unreadable/large compressed clip: use Decompress On Load within the memory budget, or supply an original PCM WAV. BPM-only fallback remains available.");
   var result=MusicAnalysisService.Analyze(source,settings.parameters,sourceId,track.Title,track.Bpm,track.BeatOffsetSeconds,
    progress=>Application.isBatchMode || !EditorUtility.DisplayCancelableProgressBar("Beatsprint — offline audio analysis",track.Title+" — PCM only, no playback",progress));
   result.profile.pcmReader=native?"AudioClip.GetData (per-channel power)":"Original PCM WAV blocks";
   if(sourceId!=SourceIdentifier(track)) throw new InvalidOperationException("Audio source/import changed during analysis.");
   var asset=SaveProfile(result.profile);
   if(config) {config.analysisFailureReason="";config.analysisProfile=asset;config.analysisSettings=settings;config.expectedAudioSourceIdentifier=sourceId;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();}
   Directory.CreateDirectory("TestResults");
   File.WriteAllText("TestResults/MusicAnalysisReal.txt",$"Status={result.profile.status}; profile={asset.profile.fingerprint}; PCM={result.profile.pcmReader}; duration={result.profile.duration:F6}s; sampleRate={source.SampleRate}; channels={source.Channels}; windows={result.profile.frames.Length}; onsets={result.profile.onsets.Length}; impacts={result.profile.impacts.Length}; sections={result.profile.sections.Length}; elapsed={result.elapsedMilliseconds:F3}ms; estimated managed buffers/features={result.estimatedWorkingBytes} bytes; observed managed heap delta={result.managedMemoryDelta} bytes; native PCM estimate={(native?nativeBytes:0)} bytes (clip load ownership restored on dispose). Original WAV SHA/import unchanged; no playback requested.\n");
   Debug.Log(File.ReadAllText("TestResults/MusicAnalysisReal.txt"));return asset;
  } catch(Exception e) {if(config) {config.analysisFailureReason=e.Message;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();}throw;} finally {(source as IDisposable)?.Dispose();EditorUtility.ClearProgressBar();}
 }
 public static void BindSource(ProceduralLevelConfig c,MusicTrackData track) {
  c.expectedAudioSourceIdentifier=SourceIdentifier(track);EditorUtility.SetDirty(c);
 }
}
}
