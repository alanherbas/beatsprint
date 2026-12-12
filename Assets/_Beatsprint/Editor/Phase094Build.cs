using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase094Build {
 [MenuItem("Beatsprint/Build/09.4 Demo QA Windows")]public static void Demo()=>Build(true);
 [MenuItem("Beatsprint/Build/09.4 Normal QA Windows")]public static void Normal()=>Build(false);
 public static void Both(){Build(true);Build(false);}
 static void Build(bool demo){string profile=demo?"DemoTest":"NormalQA",folder="Builds/Phase094/"+profile;Directory.CreateDirectory("TestResults/Phase094");string[] settings={"ProjectSettings/ProjectSettings.asset","ProjectSettings/EditorBuildSettings.asset","ProjectSettings/UnityConnectSettings.asset"};var bytes=settings.Select(File.ReadAllBytes).ToArray();try{
  if(Directory.Exists(folder)){string root=Path.GetFullPath("Builds/Phase094")+Path.DirectorySeparatorChar;string from=Path.GetFullPath(folder),to=Path.GetFullPath(folder+"_Previous_"+DateTime.UtcNow.Ticks);if(!from.StartsWith(root,StringComparison.OrdinalIgnoreCase)||!to.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new IOException("Build backup outside workspace.");Directory.Move(from,to);}
  PlayerSettings.SetStackTraceLogType(LogType.Exception,StackTraceLogType.Full);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=demo?new[]{"BEATSPRINT_CLASS_DEMO"}:Array.Empty<string>()});File.WriteAllText("TestResults/Phase094/Build_"+profile+".txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings+" bytes="+result.summary.totalSize+" duration="+result.summary.totalTime);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("09.4 build failed.");Directory.CreateDirectory(folder+"/Licenses");File.Copy("Assets/_Beatsprint/ThirdParty/CSCore/LICENSE.txt",folder+"/Licenses/CSCore.txt");
 }finally{for(int i=0;i<settings.Length;i++)File.WriteAllBytes(settings[i],bytes[i]);}}
}
}
