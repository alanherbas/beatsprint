using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;
namespace Beatsprint.Editor {
public static class ClosureBuild {
 public static void Visual(){ClosureQuality.Configure();var path="Assets/Settings/PC_RPAsset.asset";var asset=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(path);if(asset){asset.supportsHDR=true;var data=new SerializedObject(asset);data.FindProperty("m_AdditionalLightsRenderingMode").intValue=1;data.FindProperty("m_AdditionalLightsPerObjectLimit").intValue=8;data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(asset);AssetDatabase.SaveAssets();}Critical();}
 public static void Ui(){Critical();}
 public static void Hud(){Critical();}
 public static void Audio(){
  if(!UnityEngine.Resources.Load<Beatsprint.Game.ShellAudioProfile>("ShellAudio"))AssetDatabase.CreateAsset(UnityEngine.ScriptableObject.CreateInstance<Beatsprint.Game.ShellAudioProfile>(),"Assets/_Beatsprint/Resources/ShellAudio.asset");
  if(!UnityEngine.Resources.Load<Beatsprint.Game.LegacyRhythmProfile>("LegacyRhythm")){var profile=UnityEngine.ScriptableObject.CreateInstance<Beatsprint.Game.LegacyRhythmProfile>();profile.tracks=Enumerable.Range(1,15).Select(i=>new Beatsprint.Game.LegacyRhythmProfile.Entry{level=i}).ToArray();AssetDatabase.CreateAsset(profile,"Assets/_Beatsprint/Resources/LegacyRhythm.asset");}
  AssetDatabase.SaveAssets();Critical();
 }
 public static void Critical(){FinalPolishBuild.Configure();string folder="Builds/Release_20261212/Sub1_QA_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");Directory.CreateDirectory(folder);File.WriteAllText("TestResults/Closure20261212/LatestBuildPath.txt",folder);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=new[]{"BEATSPRINT_CLASS_DEMO"}});File.WriteAllText("TestResults/Closure20261212/Sub1Build.txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Closure critical build failed.");}
}
}
