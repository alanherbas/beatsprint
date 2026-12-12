using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase12Build {
 [MenuItem("Beatsprint/Build/12 Windows review")]
 public static void Windows(){Phase12Assets.Import();string folder="Builds/Phase12/WindowsReview";Directory.CreateDirectory(folder);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=new[]{"BEATSPRINT_CLASS_DEMO"}});Directory.CreateDirectory("TestResults/Phase12");File.WriteAllText("TestResults/Phase12/Build.txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings+" bytes="+result.summary.totalSize+" duration="+result.summary.totalTime);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Phase12 Windows build failed.");Directory.CreateDirectory(folder+"/Licenses");File.Copy("Assets/_Beatsprint/ThirdParty/CSCore/LICENSE.txt",folder+"/Licenses/CSCore.txt",true);}
}
}
