using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase101bBuild {
 [MenuItem("Beatsprint/Build/10.1b Demo Windows")]public static void Demo()=>Build(true);
 [MenuItem("Beatsprint/Build/10.1b QA Windows")]public static void Normal()=>Build(false);
 public static void Corrections()=>Build(false);
 static void Build(bool demo){string profile=demo?"QA_Baseline":"QA_Corrections",folder="Builds/Phase101b/"+profile;Directory.CreateDirectory("TestResults/Phase101b");string[] settings={"ProjectSettings/ProjectSettings.asset","ProjectSettings/EditorBuildSettings.asset","ProjectSettings/UnityConnectSettings.asset"};var bytes=settings.Select(File.ReadAllBytes).ToArray();try{
  if(Directory.Exists(folder)){string root=Path.GetFullPath("Builds/Phase101b")+Path.DirectorySeparatorChar;string from=Path.GetFullPath(folder),to=Path.GetFullPath(folder+"_Previous_"+DateTime.UtcNow.Ticks);if(!from.StartsWith(root,StringComparison.OrdinalIgnoreCase)||!to.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new IOException("Build backup outside workspace.");Directory.Move(from,to);}
  PlayerSettings.resizableWindow=true;PlayerSettings.SetStackTraceLogType(LogType.Exception,StackTraceLogType.Full);var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.StandaloneWindows64,locationPathName=folder+"/Beatsprint.exe",options=BuildOptions.None,extraScriptingDefines=new[]{"BEATSPRINT_CLASS_DEMO"}});File.WriteAllText("TestResults/Phase101b/Build_"+profile+".txt",result.summary.result+" errors="+result.summary.totalErrors+" warnings="+result.summary.totalWarnings+" bytes="+result.summary.totalSize+" duration="+result.summary.totalTime);if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Phase10 build failed.");Directory.CreateDirectory(folder+"/Licenses");File.Copy("Assets/_Beatsprint/ThirdParty/CSCore/LICENSE.txt",folder+"/Licenses/CSCore.txt");
 }finally{for(int i=0;i<settings.Length;i++)File.WriteAllBytes(settings[i],bytes[i]);}}
}
}
