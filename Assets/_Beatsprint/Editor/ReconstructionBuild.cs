using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;
namespace Beatsprint.Editor {
public static class ReconstructionBuild {
 public static void Windows(){ReconstructionAssets.Import();Directory.CreateDirectory("Builds/Phase12/Reconstruction");var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName="Builds/Phase12/Reconstruction/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=new[]{"BEATSPRINT_CLASS_DEMO"}});File.WriteAllText("TestResults/Phase12Reconstruction/Build.txt",report.summary.result+" errors="+report.summary.totalErrors+" warnings="+report.summary.totalWarnings+" bytes="+report.summary.totalSize+" duration="+report.summary.totalTime);if(report.summary.result!=BuildResult.Succeeded||report.summary.totalErrors>0)throw new InvalidOperationException("Visual reconstruction build failed.");}
}
}
