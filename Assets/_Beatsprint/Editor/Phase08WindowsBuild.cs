using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase08WindowsBuild {
 public static void Batch(){Directory.CreateDirectory("TestResults/Phase08");if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){File.WriteAllText("TestResults/Phase08/WindowsBuild.txt","NOT RUN: Windows build support is not installed.");return;}var options=new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName="Builds/Phase08/Beatsprint.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development};var report=BuildPipeline.BuildPlayer(options);var s=report.summary;File.WriteAllText("TestResults/Phase08/WindowsBuild.txt",$"{s.result}; errors={s.totalErrors}; warnings={s.totalWarnings}; duration={s.totalTime}; bytes={s.totalSize}. Build only; not an interactive player or FPS benchmark.");if(s.result!=BuildResult.Succeeded)throw new InvalidOperationException("Windows build failed.");}
}
}
