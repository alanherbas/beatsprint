using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
// A small, fixed-command local bridge, matching the project's existing Editor automation convention.
[InitializeOnLoad]
public static class VisualSystemAutomation {
 const string Request="Temp/BeatsprintVisual.request";
 static double nextStatus;
 static VisualSystemAutomation() {EditorApplication.update+=Tick;}
 static void Tick() {
  if(EditorApplication.timeSinceStartup>nextStatus) {
   nextStatus=EditorApplication.timeSinceStartup+3;
   Directory.CreateDirectory("TestResults");
   File.WriteAllText("TestResults/VisualEditorStatus.txt","Ready v2; playing="+EditorApplication.isPlaying+"; dirty="+EditorSceneManager.GetActiveScene().isDirty+"; frame="+Time.frameCount);
  }
  if(!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
  string command=File.ReadAllText(Request).Trim();File.Delete(Request);
  try {
   switch(command) {
    case "refresh":AssetDatabase.Refresh();break;
    case "setup":VisualSystemSetup.ApplyBatch();break;
    case "validate":VisualSystemValidation.ValidateCurrent();break;
    case "track-test":TrackTurnPlayValidation.Begin();break;
    case "visual-test":VisualPlayValidation.Begin();break;
    case "preview":VisualPlayValidation.Preview();break;
    default:throw new InvalidOperationException("Unknown visual automation command: "+command);
   }
   File.WriteAllText("TestResults/VisualCommand.txt","PASS: "+command);
  } catch(Exception e) {Debug.LogException(e);File.WriteAllText("TestResults/VisualCommand.txt","FAIL: "+e);}
 }
}}
