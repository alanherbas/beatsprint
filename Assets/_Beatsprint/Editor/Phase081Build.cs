using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase081Build {
 public static void Baseline()=>Build("Baseline",true);
 public static void Development()=>Build("Development",true);
 public static void Release()=>Build("ReleaseTest",false);
 static void Build(string name,bool development){var oldException=PlayerSettings.GetStackTraceLogType(LogType.Exception);var oldError=PlayerSettings.GetStackTraceLogType(LogType.Error);try{Directory.CreateDirectory("TestResults/Phase081");PlayerSettings.SetStackTraceLogType(LogType.Exception,StackTraceLogType.Full);PlayerSettings.SetStackTraceLogType(LogType.Error,StackTraceLogType.Full);string folder="Builds/Phase081/"+name;if(File.Exists(folder+"/Beatsprint.exe")){string backup=folder+"_Previous_"+DateTime.UtcNow.Ticks;string basePath=Path.GetFullPath("Builds/Phase081")+Path.DirectorySeparatorChar;string from=Path.GetFullPath(folder),to=Path.GetFullPath(backup);if(!from.StartsWith(basePath,StringComparison.OrdinalIgnoreCase)||!to.StartsWith(basePath,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Build backup escaped workspace");Directory.Move(from,to);}var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=development?BuildOptions.Development|BuildOptions.AllowDebugging:BuildOptions.None});File.WriteAllText("TestResults/Phase081/Build_"+name+".txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings+" bytes="+result.summary.totalSize);Directory.CreateDirectory(folder+"/Licenses");File.Copy("Assets/_Beatsprint/ThirdParty/CSCore/LICENSE.txt",folder+"/Licenses/CSCore.txt",true);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Build failed");}finally{PlayerSettings.SetStackTraceLogType(LogType.Exception,oldException);PlayerSettings.SetStackTraceLogType(LogType.Error,oldError);}}
}
}
