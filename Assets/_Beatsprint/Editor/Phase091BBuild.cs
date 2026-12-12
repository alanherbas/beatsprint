using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase091BBuild {
 public static void Development()=>Build(true);
 public static void Release()=>Build(false);public static void DevelopmentQuick()=>Build(true,false);public static void ReleaseQuick()=>Build(false,false);
 static void Build(bool development,bool runChecks=true){if(runChecks)Phase091BChecks.Batch();string name=development?"Development":"ReleaseTest",folder="Builds/Phase091B/"+name;Directory.CreateDirectory("TestResults/Phase091");string[] settings={"ProjectSettings/ProjectSettings.asset","ProjectSettings/UnityConnectSettings.asset"};var bytes=settings.Select(File.ReadAllBytes).ToArray();
  try{if(Directory.Exists(folder)){string root=Path.GetFullPath("Builds/Phase091B")+Path.DirectorySeparatorChar;string from=Path.GetFullPath(folder),to=Path.GetFullPath(folder+"_Previous_"+DateTime.UtcNow.Ticks);if(!from.StartsWith(root,StringComparison.OrdinalIgnoreCase)||!to.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new IOException("Build backup escaped workspace.");Directory.Move(from,to);}PlayerSettings.SetStackTraceLogType(LogType.Exception,StackTraceLogType.Full);PlayerSettings.SetStackTraceLogType(LogType.Error,StackTraceLogType.Full);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=development?BuildOptions.Development|BuildOptions.AllowDebugging:BuildOptions.None});File.WriteAllText("TestResults/Phase091B/Build_"+name+".txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings+" bytes="+result.summary.totalSize+" duration="+result.summary.totalTime);Directory.CreateDirectory(folder+"/Licenses");File.Copy("Assets/_Beatsprint/ThirdParty/CSCore/LICENSE.txt",folder+"/Licenses/CSCore.txt");if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Phase091B build failed.");}
  finally{for(int i=0;i<settings.Length;i++)File.WriteAllBytes(settings[i],bytes[i]);}
 }
}
}
