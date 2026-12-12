using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;
namespace Beatsprint.Editor {
public static class ClosureBuild {
 public static void Critical(){FinalPolishBuild.Configure();string folder="Builds/Release_20261212/Sub1_QA_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");Directory.CreateDirectory(folder);File.WriteAllText("TestResults/Closure20261212/LatestBuildPath.txt",folder);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=new[]{"BEATSPRINT_CLASS_DEMO"}});File.WriteAllText("TestResults/Closure20261212/Sub1Build.txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Closure critical build failed.");}
}
}
