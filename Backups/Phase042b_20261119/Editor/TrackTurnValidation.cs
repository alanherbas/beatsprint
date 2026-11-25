using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class TrackTurnValidation {
 [MenuItem("Tools/Beatsprint/Phase 03.1/Validate Track Scene")]
 public static void ValidateSavedScene() {
  var previous=SceneManager.GetActiveScene();
  var scene=SceneManager.GetSceneByPath(TrackTurnSetup.ScenePath);
  bool opened=!scene.isLoaded;
  if(opened) scene=EditorSceneManager.OpenScene(TrackTurnSetup.ScenePath,OpenSceneMode.Additive);
  try {
   var roots=scene.GetRootGameObjects();
   var route=roots.SelectMany(r=>r.GetComponentsInChildren<RunnerMotor>(true)).Single().Route;
   route.Rebuild();
   var motor=roots.SelectMany(r=>r.GetComponentsInChildren<RunnerMotor>(true)).Single();
   Require(motor.Route==route,"Player route reference missing");
   Require(roots.SelectMany(r=>r.GetComponentsInChildren<PrototypeRun>(true)).Count()==1,"Duplicate run manager");
   Require(roots.SelectMany(r=>r.GetComponentsInChildren<BeatClock>(true)).Count()==1,"Duplicate music clock");
   Require(route.Curve.Count==5,"Demo must have five pieces");
   var hazards=roots.SelectMany(r=>r.GetComponentsInChildren<Hazard>(true)).Where(h=>h.gameObject.activeInHierarchy).ToArray();
   foreach(var h in hazards) {
    var anchor=h.GetComponent<TrackPlacement>();
    Require(anchor && h.GetComponent<Collider>().enabled,"Hazard lost placement/collider");
    Require(route.Curve.Piece(route.Curve.SegmentAt(anchor.Distance)).Kind==TrackPieceKind.Straight,"Hazard inside turn");
   }
   int missing=0;
   foreach(var root in roots) foreach(var t in root.GetComponentsInChildren<Transform>(true))
    missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
   Require(missing==0,"Missing scripts");
   Physics.SyncTransforms();
   int probes=0;
   for(float s=0;s<=route.Length;s+=.5f) foreach(int lane in new[]{-1,0,1}) {
    var frame=route.Evaluate(s);
    var hits=Physics.RaycastAll(frame.At(lane*route.LaneSpacing,4),Vector3.down,8,~0,QueryTriggerInteraction.Ignore);
    Require(hits.Any(h=>h.collider.GetComponentInParent<TrackSegment>()),"Gap under lane at distance "+s+" / "+lane);
    probes++;
   }
   string result="PASS: Editor scene references, one manager/clock, five joined pieces, hazard colliders outside turns, no missing scripts; "+probes+" actual Physics raycasts confirm floor under three lanes.";
   Directory.CreateDirectory("TestResults"); File.WriteAllText("TestResults/TrackTurnsValidation.result",result); Debug.Log(result);
  } finally {
   if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   if(opened) EditorSceneManager.CloseScene(scene,true);
  }
 }
 static void Require(bool value,string message) { if(!value) throw new InvalidOperationException("BEATSPRINT validation: "+message); }
}}

