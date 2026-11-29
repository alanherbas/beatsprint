using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
[InitializeOnLoad]public sealed class MusicDeadlineHarnessWindow : EditorWindow {
 static ParkourSession fixture;static ParkourSettings original,temporary;
 static MusicDeadlineHarnessWindow(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.ExitingPlayMode)RestoreProduction();};}
 static void RestoreProduction(){if(fixture){fixture.Respawned-=RestoreProduction;if(original)fixture.settings=fixture.motor.settings=fixture.view.settings=fixture.chase.settings=original;}fixture=null;original=null;if(temporary){if(Application.isPlaying)Destroy(temporary);else DestroyImmediate(temporary);temporary=null;}}
 float beforeEnd=3;string status="Enter Play in Parkour_Procedural, then prepare the test.";
 [MenuItem("Tools/Beatsprint/Phase 07.1/Music Deadline Harness")]
 static void Open()=>GetWindow<MusicDeadlineHarnessWindow>("Deadline test");
 public static void Prepare(ParkourSession s,float secondsBeforeEnd){
  if(!Application.isPlaying||!s||!s.deadline||!s.song||!s.song.Clip)throw new System.InvalidOperationException("A playing Parkour_Procedural session with a valid song is required.");
  RestoreProduction();var production=s.settings;
  if(s.Paused)s.SetPaused(false);
  // Runtime clones only: do not change difficulty or authoring assets on disk.
  var settings=Object.Instantiate(s.settings);settings.enableChaseZone=false;s.settings=s.motor.settings=s.view.settings=s.chase.settings=settings;
  s.RestartLevel();float distance=s.progress.route.Length-7;var frame=s.progress.route.Evaluate(distance);
  Quaternion rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized);
  s.motor.ResetTo(frame.position+Vector3.up*.05f,rotation);s.progress.ResetAt(distance,s.motor.transform.position);s.view.Snap(rotation.eulerAngles.y);
  s.clock.RestartFrom(System.Math.Max(0,s.song.Clip.length-secondsBeforeEnd),settings.countdownSeconds);
  fixture=s;original=production;temporary=settings;s.Respawned+=RestoreProduction;
 }
 void OnGUI(){EditorGUILayout.HelpBox("Development test only. Production settings are not saved. Restart/respawn automatically restores the original Chase Zone; Stop Play also discards the fixture.",MessageType.Info);beforeEnd=EditorGUILayout.Slider("Seconds before song end",beforeEnd,.5f,15);
  var s=Object.FindAnyObjectByType<ParkourSession>();GUI.enabled=EditorApplication.isPlaying&&s;
  if(GUILayout.Button("Prepare: near EOF + before real finish + chase OFF")){try{Prepare(s,beforeEnd);status="Wait countdown, observe EOF/grace. Walk forward to win, or remain still for timeout.";}catch(System.Exception e){status=e.Message;Debug.LogException(e);}}
  if(GUILayout.Button("Pause / Resume")&&s)s.SetPaused(!s.Paused);
  if(GUILayout.Button("Restart From Beginning")&&s)s.RestartLevel();GUI.enabled=true;
  EditorGUILayout.LabelField(status,EditorStyles.wordWrappedLabel);if(s&&s.deadline)EditorGUILayout.LabelField($"{s.State} / {s.deadline.State} | song {s.clock.MusicTime:F3}s | remaining {s.deadline.Remaining:F3}s | CP {s.Checkpoint.index}",EditorStyles.wordWrappedLabel);
 }
 void OnInspectorUpdate()=>Repaint();
}
}
