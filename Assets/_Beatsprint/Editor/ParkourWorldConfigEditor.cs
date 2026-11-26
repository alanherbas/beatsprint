using System;
using System.Linq;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
[CustomEditor(typeof(ParkourWorldConfig))]
public sealed class ParkourWorldConfigEditor : UnityEditor.Editor {
 string error;
 public override void OnInspectorGUI(){DrawDefaultInspector();EditorGUILayout.HelpBox("Free WASD parkour. Target duration is estimated traversal, independent of song playback. Generation is explicit; retries reuse the baked recipe.",MessageType.Info);
  using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode)){
   if(GUILayout.Button("Generate / regenerate SAME seed"))Run(()=>ParkourWorldBaker.Bake((ParkourWorldConfig)target));
   if(GUILayout.Button("Choose NEW seed and generate"))Run(()=>{var c=(ParkourWorldConfig)target;Undo.RecordObject(c,"New parkour seed");c.seed=unchecked((int)DateTime.UtcNow.Ticks);EditorUtility.SetDirty(c);ParkourWorldBaker.Bake(c);});
   if(GUILayout.Button("Open generated scene"))Run(()=>EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath));
  }
  if(!string.IsNullOrEmpty(error))EditorGUILayout.HelpBox(error,MessageType.Error);
  var graph=UnityEngine.Object.FindAnyObjectByType<ParkourGraphRoute>();if(!graph||!graph.Ready)return;var r=graph.Data;
  EditorGUILayout.LabelField("Baked recipe",r.fingerprint);EditorGUILayout.LabelField("Actual seed",r.seed.ToString());EditorGUILayout.LabelField("Music analysis",r.usedAnalysis?"MusicAware / immutable snapshot":"BPMOnly / "+r.fallbackReason);
  EditorGUILayout.LabelField("Modules / connections / NOVAS",$"{r.segments.Count} / {r.edges.Count} / {r.novas.Count}");EditorGUILayout.LabelField("Estimated duration",r.expectedDuration.ToString("F2")+" s");EditorGUILayout.HelpBox(r.validation.diagnostic,r.validation.Success?MessageType.Info:MessageType.Error);
  if(GUILayout.Button("Revalidate baked graph")){var validation=ParkourGraphValidator.Validate(r);error=validation.Success?null:validation.diagnostic;Debug.Log(validation.diagnostic);}
  if(GUILayout.Button("Select graph gizmos")){Selection.activeGameObject=UnityEngine.Object.FindAnyObjectByType<ParkourGraphWorld>().gameObject;SceneView.RepaintAll();}
  foreach(var group in r.segments.GroupBy(s=>r.musicalSections[Mathf.Clamp(s.musicalSection,0,r.musicalSections.Count-1)].section))EditorGUILayout.LabelField(group.Key.ToString(),$"{group.Count()} modules, {group.Sum(s=>s.jumps)} jumps, {group.Sum(s=>s.climbs)} climbs, {group.Sum(s=>s.slides)} tunnels");
 }
 void Run(Action action){try{error=null;action();}catch(Exception e){error=e.Message;Debug.LogException(e);}}
}
}


