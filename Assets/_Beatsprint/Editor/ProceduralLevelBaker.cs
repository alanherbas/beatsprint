using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class ProceduralLevelBaker {
 public const string Source="Assets/_Beatsprint/Scenes/Prototype_01.unity",Output="Assets/_Beatsprint/Scenes/Procedural_Prototype.unity";
 const string ConfigPath="Assets/_Beatsprint/Procedural/ProceduralLevelConfig.asset";
 public static ProceduralLevelConfig Config() {
  Directory.CreateDirectory("Assets/_Beatsprint/Procedural");
  var c=AssetDatabase.LoadAssetAtPath<ProceduralLevelConfig>(ConfigPath);
  if(!c) {c=ScriptableObject.CreateInstance<ProceduralLevelConfig>();AssetDatabase.CreateAsset(c,ConfigPath);AssetDatabase.SaveAssets();}
  return c;
 }
 public static ProceduralMotionProfile Motion(RunnerMotor motor) {
  var so=new SerializedObject(motor);var cc=motor.GetComponent<CharacterController>();
  var pickup=motor.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<NovaPickup>(true)).FirstOrDefault();
  var sphere=pickup?pickup.GetComponent<SphereCollider>():null;
  if(!sphere) throw new InvalidOperationException("A spherical NOVA pickup template is required to measure collection reach.");
  return new ProceduralMotionProfile{novaPickupRadius=sphere.radius*Mathf.Min(sphere.transform.lossyScale.x,Mathf.Min(sphere.transform.lossyScale.y,sphere.transform.lossyScale.z)),normalJumpTiming=motor.NormalTiming.Copy(),speed=motor.RunningSpeed,laneChangeSeconds=so.FindProperty("laneChangeSeconds").floatValue,
   radius=cc.radius+cc.skinWidth,bodyHeight=cc.height,jumpHeight=so.FindProperty("jumpHeight").floatValue,
   minJumpHeight=so.FindProperty("minimumJumpHeight").floatValue,maxGravity=so.FindProperty("maximumJumpGravity").floatValue,
   maxFallSpeed=so.FindProperty("maximumFallSpeed").floatValue,minAirTime=so.FindProperty("minimumAirTime").floatValue,inputSubdivisions=motor.AutoJumpSubdivisions,subdivisions=motor.LandingSubdivisions};
 }
 public static string Hash(ProceduralRecipe recipe) {
  using(var hash=SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(recipe)))).Replace("-","").Substring(0,24);
 }
 static void RequireClean() {
  if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode first.");
  for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save pending scene edits first.");
 }
 public static void Generate(bool newSeed=false,bool configuredRandom=false,ProceduralRecipe restored=null,ProceduralLevelConfig overrideConfig=null) {
  RequireClean();var bakeTimer=System.Diagnostics.Stopwatch.StartNew();long managedBefore=GC.GetTotalMemory(false);var c=overrideConfig?overrideConfig:Config();if(!c.enabledGenerator) throw new InvalidOperationException("Generator disabled in config.");
  if(newSeed || (configuredRandom && c.useRandomSeed)) {c.seed=Guid.NewGuid().GetHashCode();EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();}
  string scratch="Assets/_Beatsprint/Scenes/Procedural_Work_"+Guid.NewGuid().ToString("N")+".unity";
  if(!AssetDatabase.CopyAsset(Source,scratch)) throw new IOException("Cannot prepare working scene.");
  var previous=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(scratch,OpenSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  try {
   var motor=ProceduralSceneGeometry.All<RunnerMotor>(scene).Single();
   var run=ProceduralSceneGeometry.All<PrototypeRun>(scene).Single();
   var clock=ProceduralSceneGeometry.All<BeatClock>(scene).Single();
   var follow=ProceduralSceneGeometry.All<FollowCamera>(scene).Single();
   var mode=ProceduralSceneGeometry.All<ProceduralLevelMode>(scene).SingleOrDefault();
   if(mode) {mode.PreviewFixed();if(mode.GeneratedRoot) UnityEngine.Object.DestroyImmediate(mode.GeneratedRoot);}
   var roots=scene.GetRootGameObjects();var original=motor.Route;
   if(!mode) mode=new GameObject("Level generation mode").AddComponent<ProceduralLevelMode>();
   if(Math.Abs(c.bpm-clock.Bpm)>.001 || Math.Abs(c.beatOffsetSeconds-clock.Offset)>.001) {
    c.bpm=(float)clock.Bpm;c.beatOffsetSeconds=(float)clock.Offset;EditorUtility.SetDirty(c);
    Debug.Log("Generation BPM/offset synchronized from MusicTrackData.");
   }
   if(restored==null) MusicAnalysisEditor.BindSource(c,clock.Track);
   var planTimer=System.Diagnostics.Stopwatch.StartNew();
   var profile=Motion(motor);var recipe=restored??ProceduralPlanner.Generate(c,profile,c.seed);
   planTimer.Stop();
   if(c.analysisProfile && recipe.challenges!=null) MusicalIntensitySetup.SaveDiagnostics(recipe,c.analysisProfile.profile);
   if(restored!=null && restored.version==1 && restored.witness.Any(a=>a.jump)) {
    var current=JsonUtility.FromJson<ProceduralRecipe>(JsonUtility.ToJson(restored));current.version=ProceduralRecipe.CurrentVersion;
    var actual=ProceduralValidator.Validate(current,profile,true);
    if(!actual.success) throw new InvalidOperationException("Legacy jump witness does not fit current physics: "+actual.message);
   }
   if(recipe.musicPlanning!=null && recipe.musicPlanning.requestedMode!=ProceduralMusicMode.BPMOnly && !recipe.musicPlanning.usedAnalysis) Debug.LogWarning("BEATSPRINT MusicAware fallback to BPMOnly: "+recipe.musicPlanning.fallbackReason);
   if(!MusicGameplayMapper.ValidateStored(recipe.musicPlanning,out string musicError)) throw new InvalidOperationException(musicError);
   var validation=ProceduralValidator.Validate(recipe,profile,true);
   if(!validation.success) throw new InvalidOperationException("Recipe rejected: "+validation.message);
   if(Math.Abs(recipe.speed-profile.speed)>.001 || Math.Abs(recipe.bpm-clock.Bpm)>.001 || Math.Abs(recipe.beatOffsetSeconds-clock.Offset)>.001)
    throw new InvalidOperationException("Stored recipe requires its original movement speed and music BPM/offset.");
   string hash=Hash(recipe),assetPath="Assets/_Beatsprint/Procedural/Recipe_"+hash+".asset";
   var asset=AssetDatabase.LoadAssetAtPath<ProceduralRecipeAsset>(assetPath);
   if(!asset) {asset=ScriptableObject.CreateInstance<ProceduralRecipeAsset>();asset.recipe=recipe;AssetDatabase.CreateAsset(asset,assetPath);}
   var oldHazards=ProceduralSceneGeometry.All<Hazard>(scene);var oldNovas=ProceduralSceneGeometry.All<NovaPickup>(scene);
   var low=oldHazards.OrderBy(x=>x.transform.localScale.y).First();var tall=oldHazards.OrderByDescending(x=>x.transform.localScale.y).First();
   var lowPrefab=ProceduralSceneGeometry.Template(low.gameObject,"Low hurdle");var tallPrefab=ProceduralSceneGeometry.Template(tall.gameObject,"Tall blocker");
   var novaPrefab=ProceduralSceneGeometry.Template(oldNovas[0].gameObject,"NOVA");
   var root=new GameObject("Generated Level");var route=new GameObject("Generated route").AddComponent<TrackRoute>();route.transform.SetParent(root.transform);
   var pieces=new TrackSegment[recipe.segments.Length];var pose=new Pose(original.Evaluate(0).Center,original.Evaluate(0).Rotation);
   for(int i=0;i<pieces.Length;i++) {
    var def=recipe.segments[i];var go=new GameObject("Segment "+i+" "+def.kind);go.transform.SetParent(route.transform);
    go.transform.SetPositionAndRotation(pose.position,pose.rotation);pieces[i]=go.AddComponent<TrackSegment>();
    pieces[i].Configure(def.kind,def.length,def.radius,def.width);pose=pieces[i].Exit;
   }
   route.Configure(pieces);
   var fascia=ProceduralSceneGeometry.All<MeshRenderer>(scene).Where(x=>x.name=="Aero ribbon fascia").ToArray();
   var fasciaMat=fascia.Length>0?fascia[0].sharedMaterial:original.Segments[0].transform.Find("Surface").GetComponent<Renderer>().sharedMaterial;
   ProceduralSceneGeometry.Surfaces(route,original,root.transform,fasciaMat,hash);
   for(int i=0;i<recipe.hazards.Length;i++) {
    var h=recipe.hazards[i];var go=(GameObject)PrefabUtility.InstantiatePrefab(h.height<1?lowPrefab:tallPrefab,scene);go.name="Hazard "+i;go.transform.SetParent(root.transform);
    go.transform.localScale=new Vector3(h.width,h.height,h.depth);ProceduralSceneGeometry.Place(go.transform,route,h.distance,h.lane,h.height/2);
   }
   var novas=new NovaPickup[recipe.novas.Length];
   for(int i=0;i<novas.Length;i++) {
    var n=recipe.novas[i];var go=(GameObject)PrefabUtility.InstantiatePrefab(novaPrefab,scene);go.name="NOVA "+i;go.transform.SetParent(root.transform);
    ProceduralSceneGeometry.Place(go.transform,route,n.distance,n.lane,n.height);novas[i]=go.GetComponent<NovaPickup>();novas[i].Configure(run);
   }
   ProceduralSceneGeometry.CopyEndpoint(roots,original,route,root.transform,run);
   var course=oldHazards[0].transform.parent.gameObject;
   var oldObjects=new[]{original.gameObject,course}.Concat(fascia.Select(x=>x.gameObject))
    .Concat(roots.SelectMany(r=>r.GetComponentsInChildren<FinishGate>(true)).Select(x=>x.gameObject)).Distinct().ToArray();
   var poses=ProceduralSceneGeometry.RemapDecoration(roots,original,route);
   mode.config=c;mode.recipeAsset=asset;mode.Configure(motor,run,clock,follow,original,route,oldObjects,root,oldNovas,novas,poses);
   if(c.expressiveSettings && recipe.musicPlanning!=null && recipe.musicPlanning.usedAnalysis && recipe.musicPlanning.requestedMode==ProceduralMusicMode.MusicAwareExpressive) MusicalIntensitySetup.BindVisuals(scene,c,clock);
   else foreach(var oldProvider in ProceduralSceneGeometry.All<MusicFeatureProvider>(scene)) oldProvider.enabled=false;
   // Cache both sets of renderers so palette transitions include the selected route.
   foreach(var visual in ProceduralSceneGeometry.All<VisualThemeController>(scene)) {
    var so=new SerializedObject(visual);var targets=so.FindProperty("targets");var all=ProceduralSceneGeometry.All<Renderer>(scene);targets.arraySize=all.Length;
    for(int i=0;i<all.Length;i++) targets.GetArrayElementAtIndex(i).objectReferenceValue=all[i];so.ApplyModifiedPropertiesWithoutUndo();
   }
   mode.PreviewProcedural();motor.ResetRunner();follow.Snap();Physics.SyncTransforms();
   ValidateBaked(mode,recipe);
   AssetDatabase.SaveAssets();
   string sourceBackup=Backup(Source),outputBackup=Backup(Output);
   // Publish only after planning, validation and complete scene construction succeeded.
   try {
    var loadedOutput=SceneManager.GetSceneByPath(Output);if(loadedOutput.isLoaded && loadedOutput!=scene) EditorSceneManager.CloseScene(loadedOutput,true);
    if(!EditorSceneManager.SaveScene(scene,Output,true)) throw new IOException("Cannot save procedural scene.");
    mode.PreviewFixed();motor.ResetRunner();follow.Snap();
    var loadedSource=SceneManager.GetSceneByPath(Source);if(loadedSource.isLoaded && loadedSource!=scene) EditorSceneManager.CloseScene(loadedSource,true);
    if(!EditorSceneManager.SaveScene(scene,Source,true)) throw new IOException("Cannot save fixed/procedural bindings.");
   } catch {
    Restore(sourceBackup,Source);Restore(outputBackup,Output);throw;
   }
   Directory.CreateDirectory("TestResults");File.WriteAllText("TestResults/ProceduralGeneration.txt",$"PASS version={recipe.version}; seed={recipe.seed}; hash={hash}; segments={pieces.Length}; turns={recipe.segments.Count(x=>x.kind!=TrackPieceKind.Straight)}; obstacles={recipe.hazards.Length}; NOVAS={novas.Length}; target={recipe.duration:F3}s; validated={validation.simulatedSeconds:F3}s; length={route.Length:F3}m\n{validation.message}\nPlanning={planTimer.Elapsed.TotalMilliseconds:F3}ms; editor bake so far={bakeTimer.Elapsed.TotalMilliseconds:F3}ms; observed managed heap delta={GC.GetTotalMemory(false)-managedBefore} bytes (not peak memory).\n");
   File.WriteAllText("Assets/_Beatsprint/Procedural/Recipe_"+hash+".json",JsonUtility.ToJson(recipe,true));
   AssetDatabase.SaveAssets();Debug.Log(File.ReadAllText("TestResults/ProceduralGeneration.txt"));
  } finally {
   if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
   EditorSceneManager.CloseScene(scene,true);AssetDatabase.DeleteAsset(scratch);AssetDatabase.Refresh();
  }
  if(!Application.isBatchMode) EditorSceneManager.OpenScene(Output);
 }
 static string Backup(string path) {
  if(!File.Exists(path)) return null;Directory.CreateDirectory("Assets/_Beatsprint/Scenes/Backups");
  string copy="Assets/_Beatsprint/Scenes/Backups/"+Path.GetFileNameWithoutExtension(path)+"_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")+".unity";
  if(!AssetDatabase.CopyAsset(path,copy)) throw new IOException("Could not back up "+path);
  return copy;
 }
 static void Restore(string backup,string target) {
  if(backup==null) {AssetDatabase.DeleteAsset(target);return;}
  var restored=EditorSceneManager.OpenScene(backup,OpenSceneMode.Additive);
  try {if(!EditorSceneManager.SaveScene(restored,target,true)) throw new IOException("Restore failed; original backup is at "+backup);}
  finally {EditorSceneManager.CloseScene(restored,true);}
 }
 public static void ValidateBaked(ProceduralLevelMode mode,ProceduralRecipe recipe) {
  var route=mode.GeneratedRoute;route.Rebuild();
  if(Math.Abs(route.Length-recipe.length)>.02) throw new InvalidOperationException("Baked length differs from recipe.");
  var finish=mode.GeneratedRoot.GetComponentsInChildren<FinishGate>(true).Single();var frame=route.Evaluate(route.Length);
  if(Mathf.Abs(Vector3.Dot(finish.transform.position-frame.Center,frame.Right))>.01) throw new InvalidOperationException("Finish not centred.");
  foreach(var banner in mode.GeneratedRoot.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Finish banner"))
   if(Mathf.Abs(Vector3.Dot(banner.position-frame.Center,frame.Right))>.01) throw new InvalidOperationException("Finish banner not centred.");
  if(mode.GeneratedRoot.GetComponentsInChildren<Hazard>(true).Length!=recipe.hazards.Length || mode.GeneratedRoot.GetComponentsInChildren<NovaPickup>(true).Length!=recipe.novas.Length)
   throw new InvalidOperationException("Baked counts differ from recipe.");
 }
 [MenuItem("Tools/Beatsprint/Phase 04.1/Select Generator Config")]
 public static void SelectConfig() {Selection.activeObject=Config();}
 [MenuItem("Tools/Beatsprint/Phase 04.1/Generate Using Config")]
 public static void GenerateConfigured() {Generate(false,true);}
 [MenuItem("Tools/Beatsprint/Phase 04.1/Rebuild Selected Saved Recipe")]
 public static void RebuildRecipe() {
  var asset=Selection.activeObject as ProceduralRecipeAsset;if(!asset) throw new InvalidOperationException("Select a saved Recipe asset first.");Generate(false,false,asset.recipe);
 }
}
}
