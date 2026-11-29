using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public sealed class WallChainPracticeWindow : EditorWindow {
 float separation=3.6f,length=100;
 [MenuItem("Tools/Beatsprint/Phase 07.1/Wall Chain Practice")]
 static void Open()=>GetWindow<WallChainPracticeWindow>("Wall chains");
 void OnGUI(){EditorGUILayout.HelpBox("Runtime-only practice arena. Stop Play to restore the production level. Chase and deadline are disabled only in this fixture.",MessageType.Info);separation=EditorGUILayout.Slider("Wall centre separation",separation,3,4);length=EditorGUILayout.Slider("Wall length",length,30,150);var s=Object.FindAnyObjectByType<ParkourSession>();GUI.enabled=EditorApplication.isPlaying&&s&&s.motor&&s.motor.advanced&&s.deadline;
  if(GUILayout.Button("Prepare two-wall practice")){var previous=GameObject.Find("Phase071 runtime wall practice");if(previous)Object.DestroyImmediate(previous);var root=new GameObject("Phase071 runtime wall practice");var origin=new Vector3(1000,0,1000);
   var settings=Object.Instantiate(s.settings);settings.enableChaseZone=false;s.settings=s.motor.settings=s.chase.settings=s.view.settings=settings;s.deadline.enableMusicDeadline=false;if(s.Paused)s.SetPaused(false);s.RestartLevel();
   Box(root.transform,"Launch",origin+new Vector3(0,-.5f,2),new Vector3(8,1,8));Box(root.transform,"Landing",origin+new Vector3(0,-.5f,length+3),new Vector3(8,1,10));foreach(int side in new[]{-1,1})Box(root.transform,"Valid wall",origin+new Vector3(side*separation*.5f,15,length*.5f),new Vector3(.5f,30,length)).AddComponent<ParkourWallSurface>();
   Physics.SyncTransforms();s.motor.ResetTo(origin+new Vector3(-separation*.5f+.75f,.04f,2),Quaternion.identity);s.view.Snap(0);
  }GUI.enabled=true;EditorGUILayout.LabelField("Jump alongside a wall, then press Space on each new wall contact. Try 2, 3, 5 and 10 jumps; mouse remains free.",EditorStyles.wordWrappedLabel);
  if(s&&s.chase)EditorGUILayout.LabelField($"Chase diagnostic (current session): lead {s.chase.Lead:F1} m, speed {s.chase.CurrentSpeed:F2}, mean {s.chase.AverageSpeed:F2} m/s, estimated stationary catch {s.chase.EstimatedCatchSeconds:F1} s",EditorStyles.wordWrappedLabel);
 }
 static GameObject Box(Transform root,string name,Vector3 p,Vector3 size){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(root);g.transform.position=p;g.transform.localScale=size;return g;}
 void OnInspectorUpdate()=>Repaint();
}
}
