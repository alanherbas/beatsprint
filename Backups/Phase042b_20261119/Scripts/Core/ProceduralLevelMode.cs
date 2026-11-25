using System;
using UnityEngine;
namespace Beatsprint {
[DefaultExecutionOrder(-150),DisallowMultipleComponent]
public sealed class ProceduralLevelMode : MonoBehaviour {
 public enum LevelMode { FixedPrototype, ProceduralPrototype }
 public LevelMode mode;
 public ProceduralLevelConfig config;
 public ProceduralRecipeAsset recipeAsset;
 [SerializeField] float actualDurationSeconds;
 public float ActualDurationSeconds=>actualDurationSeconds;
 public ProceduralMusicMode MusicMode=>config?config.musicMode:ProceduralMusicMode.BPMOnly;
 [SerializeField] RunnerMotor motor;
 [SerializeField] PrototypeRun run;
 [SerializeField] BeatClock clock;
 [SerializeField] FollowCamera follow;
 [SerializeField] TrackRoute fixedRoute,generatedRoute;
 [SerializeField] GameObject[] fixedObjects;
 [SerializeField] GameObject generatedRoot;
 [SerializeField] NovaPickup[] fixedNovas,generatedNovas;
 [SerializeField] VisualPose[] visualPoses;
 [Serializable] public struct VisualPose {
  public Transform target;
  public Vector3 fixedPosition,generatedPosition;
  public Quaternion fixedRotation,generatedRotation;
 }
 public TrackRoute GeneratedRoute=>generatedRoute;
 public GameObject GeneratedRoot=>generatedRoot;
 public void Configure(RunnerMotor p,PrototypeRun r,BeatClock b,FollowCamera f,TrackRoute oldRoute,
  TrackRoute newRoute,GameObject[] oldObjects,GameObject root,NovaPickup[] oldNovas,NovaPickup[] newNovas,VisualPose[] poses) {
  motor=p;run=r;clock=b;follow=f;fixedRoute=oldRoute;generatedRoute=newRoute;
  fixedObjects=oldObjects;generatedRoot=root;fixedNovas=oldNovas;generatedNovas=newNovas;visualPoses=poses;
 }
 void Awake() { Apply(); }
 void LateUpdate() { if(run && run.IsRunning) actualDurationSeconds=(float)clock.MusicTime; }
 public void Apply() {
  bool generated=mode==LevelMode.ProceduralPrototype && (!config || config.enabledGenerator);
  if(generated && (!generatedRoute || !recipeAsset)) throw new InvalidOperationException("Generate a validated procedural recipe before Play.");
  if(fixedObjects!=null) foreach(var go in fixedObjects) if(go) go.SetActive(!generated);
  if(generatedRoot) generatedRoot.SetActive(generated);
  if(visualPoses!=null) foreach(var pose in visualPoses) if(pose.target)
   pose.target.SetPositionAndRotation(generated?pose.generatedPosition:pose.fixedPosition,generated?pose.generatedRotation:pose.fixedRotation);
  var route=generated?generatedRoute:fixedRoute;
  if(!motor || !run || !clock || !follow || !route) throw new InvalidOperationException("Incomplete fixed/procedural scene bindings.");
  motor.SetCenterlineRhythmTiming(generated && recipeAsset.recipe.version>=7 && recipeAsset.recipe.centerlineTiming);
  motor.SetRoute(route);run.Configure(motor,clock,follow,generated?generatedNovas:fixedNovas,route.Length);
  if(generated && Application.isPlaying && clock.Track && clock.Track.Clip && Math.Abs(clock.Track.Clip.length-recipeAsset.recipe.duration)>.25)
   Debug.LogWarning($"BEATSPRINT: generated recipe lasts {recipeAsset.recipe.duration:F3}s; audio lasts {clock.Track.Clip.length:F3}s. Config target: {(config?config.trackDurationSeconds:recipeAsset.recipe.duration):F3}s. Changing config does not rebuild the scene: Generate level must succeed before the new duration is playable. Route endpoint controls victory.",this);
 }
 [ContextMenu("Preview Fixed Prototype")]
 public void PreviewFixed() { if(Application.isPlaying) return; mode=LevelMode.FixedPrototype;Apply(); }
 [ContextMenu("Preview Procedural Prototype")]
 public void PreviewProcedural() { if(Application.isPlaying) return; mode=LevelMode.ProceduralPrototype;Apply(); }
 }
}
