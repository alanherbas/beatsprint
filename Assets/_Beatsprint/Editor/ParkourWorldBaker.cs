using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Beatsprint.Editor {
public static class ParkourWorldBaker {
 public const string ScenePath="Assets/_Beatsprint/Scenes/Parkour_Procedural.unity";
 const string Generated="Generated parkour graph v1",Reference="Fixed parkour reference (disabled)";
 static T One<T>()where T:UnityEngine.Object=>ParkourPrototypeBuilder.All<T>().Single();
 static Material Mat(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Visual/Materials/"+name+".mat");
 static void Backup(string path){if(!File.Exists(path))return;string dest="Backups/Phase06_Editor/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")+"/"+Path.GetFileName(path);Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(path,dest);}
 [MenuItem("Tools/Beatsprint/Phase 06/Generate Parkour Procedural — Same Seed")]
 public static void Build(){Bake(ParkourGraphBootstrap.Config());}
 [MenuItem("Tools/Beatsprint/Phase 06/Generate Parkour Procedural — New Seed")]
 public static void NewSeed(){var c=ParkourGraphBootstrap.Config();c.seed=unchecked((int)DateTime.UtcNow.Ticks);EditorUtility.SetDirty(c);Bake(c);}
 public static void Bake(ParkourWorldConfig config,string destinationScene=ScenePath,ParkourGraphRecipe providedRecipe=null){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play before generation.");
  for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before generation.");
  string configAssetPath=AssetDatabase.GetAssetPath(config);if(string.IsNullOrEmpty(configAssetPath))throw new InvalidOperationException("Save the world configuration as an asset before baking.");
  var sourceSettings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);
  int seed=config.useRandomSeed?unchecked((int)DateTime.UtcNow.Ticks):config.seed;
  var timer=System.Diagnostics.Stopwatch.StartNew();var recipe=providedRecipe??ParkourGraphPlanner.Generate(config,sourceSettings,seed);if(recipe.fingerprint!=recipe.ContentHash()||!ParkourGraphValidator.Validate(recipe).Success)throw new InvalidOperationException("Cannot bake an invalid or altered recipe.");if(recipe.phase071?.pressure==null)Phase061Polish.CheckChase(recipe);
  Directory.CreateDirectory(ParkourGraphBootstrap.Root+"/Recipes");AssetDatabase.Refresh();
  string recipePath=ParkourGraphBootstrap.Root+"/Recipes/Parkour_v"+recipe.algorithmVersion+"_"+seed+"_"+recipe.fingerprint.Substring(0,16)+".asset";
  var asset=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(recipePath);
  if(asset&&(asset.recipe==null||asset.recipe.fingerprint!=recipe.fingerprint||asset.recipe.ContentHash()!=recipe.fingerprint))throw new InvalidOperationException("Existing immutable recipe was altered: "+recipePath+". Preserve it and generate a new recipe/version explicitly.");
  if(!asset){asset=ScriptableObject.CreateInstance<ParkourGraphRecipeAsset>();asset.recipe=recipe;AssetDatabase.CreateAsset(asset,recipePath);File.WriteAllText(Path.ChangeExtension(recipePath,"json"),JsonUtility.ToJson(recipe,true));}
  if(!File.Exists(destinationScene)){Backup(ParkourPrototypeBuilder.ScenePath);if(!AssetDatabase.CopyAsset(ParkourPrototypeBuilder.ScenePath,destinationScene))throw new IOException("Could not copy protected source scene.");}
  else Backup(destinationScene);
  AssetDatabase.SaveAssets();var scene=EditorSceneManager.OpenScene(destinationScene);asset=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(recipePath);config=AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(configAssetPath);sourceSettings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);
  var session=One<ParkourSession>();var motor=session.motor;var route=session.progress.route;
  var reference=scene.GetRootGameObjects().FirstOrDefault(g=>g.name==Reference);
  if(!reference){reference=new GameObject(Reference);foreach(var go in scene.GetRootGameObjects()){
   if(go==reference)continue;
   bool oldGeometry=go.GetComponent<BoxCollider>()||go.GetComponent<TextMeshPro>()||go.name=="Parkour rhythm surface accents";
   if(oldGeometry){go.transform.SetParent(reference.transform,true);}
  }reference.SetActive(false);}
  var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name==Generated);if(old)UnityEngine.Object.DestroyImmediate(old);
  var root=new GameObject(Generated);var graph=route.GetComponent<ParkourGraphRoute>();if(!graph)graph=route.gameObject.AddComponent<ParkourGraphRoute>();graph.recipeAsset=asset;graph.Prepare();route.graph=graph;route.Rebuild();
  string settingsPath=ParkourGraphBootstrap.Root+"/"+(destinationScene==ScenePath?"ParkourProceduralSettings":Path.GetFileNameWithoutExtension(destinationScene)+"Settings")+".asset";var settings=AssetDatabase.LoadAssetAtPath<ParkourSettings>(settingsPath);
  if(!settings){settings=UnityEngine.Object.Instantiate(sourceSettings);AssetDatabase.CreateAsset(settings,settingsPath);}
  // Physics capabilities are copied from the real controller, never retuned by generation.
  EditorUtility.CopySerialized(sourceSettings,settings);settings.name="ParkourProceduralSettings";
  settings.enableSlopeSliding=true;
  settings.baseChaseSpeed=recipe.chaseSpeed;settings.initialLeadDistance=recipe.initialLead;settings.checkpointLeadDistance=recipe.checkpointLead;settings.enableChaseZone=recipe.enableChase;settings.chaseDifficultyMultiplier=Phase071Validation.DifficultyMultiplier(recipe);settings.countdownSeconds=3;
  settings.fallDeathY=recipe.solids.Min(s=>s.center.y-s.size.y*.5f)-12;
  session.settings=settings;motor.settings=settings;session.chase.settings=settings;session.view.settings=settings;session.song=config.track;session.clock.SetTrack(config.track);session.captureMouse=true;
  session.spawn.SetPositionAndRotation(recipe.nodes[0].position+Vector3.up*.05f,Quaternion.identity);motor.transform.SetPositionAndRotation(session.spawn.position,session.spawn.rotation);
  var world=root.AddComponent<ParkourGraphWorld>();world.graph=graph;world.session=session;
  var floors=new System.Collections.Generic.List<Renderer>();var rims=new System.Collections.Generic.List<LineRenderer>();
  foreach(var solid in recipe.solids){
   var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=$"M{solid.module:00} {solid.label}";go.transform.SetParent(root.transform);go.transform.SetPositionAndRotation(solid.center,solid.rotation);go.transform.localScale=solid.size;
   var renderer=go.GetComponent<Renderer>();renderer.sharedMaterial=Mat(solid.roof?"Pop Pink":solid.climbable?"Lime Accent":"Track Satin");floors.Add(renderer);if(solid.climbable)go.AddComponent<ParkourClimbable>();
   if(recipe.advanced!=null&&recipe.advanced.wallSolids.Contains(solid.id)){go.AddComponent<ParkourWallSurface>();renderer.sharedMaterial=Mat("Lime Accent");}
   if(!solid.walkable)continue;
   var rimGo=new GameObject("Visible platform rim");rimGo.transform.SetParent(root.transform);var line=rimGo.AddComponent<LineRenderer>();line.sharedMaterial=Mat("Luminous Edges");line.widthMultiplier=.07f;line.loop=true;line.useWorldSpace=true;line.positionCount=4;
   Vector3 half=solid.size*.5f;line.SetPositions(new[]{solid.center+solid.rotation*new Vector3(-half.x,half.y+.015f,-half.z),solid.center+solid.rotation*new Vector3(half.x,half.y+.015f,-half.z),solid.center+solid.rotation*new Vector3(half.x,half.y+.015f,half.z),solid.center+solid.rotation*new Vector3(-half.x,half.y+.015f,half.z)});rims.Add(line);
  }
  if(!session.chase.energyWall||session.chase.energyWall.IsChildOf(reference.transform)){
   var wall=reference.GetComponentsInChildren<Renderer>(true).First(r=>r.name=="Chase energy wall").gameObject;wall.transform.SetParent(null,true);wall.SetActive(true);session.chase.energyWall=wall.transform;
  }
  var second=GameObject.CreatePrimitive(PrimitiveType.Cube);second.name="Branch chase frontier — visual only";second.transform.SetParent(root.transform);UnityEngine.Object.DestroyImmediate(second.GetComponent<Collider>());second.GetComponent<Renderer>().sharedMaterial=session.chase.energyWall.GetComponent<Renderer>().sharedMaterial;second.SetActive(false);graph.branchEnergyWall=second.transform;
  foreach(var cp in recipe.checkpoints){var go=new GameObject("Checkpoint "+cp.index);go.transform.SetParent(root.transform);go.transform.SetPositionAndRotation(cp.position+Vector3.up,cp.rotation);var box=go.AddComponent<BoxCollider>();box.isTrigger=true;box.size=new Vector3(5,2,1.5f);var safe=new GameObject("Safe feet pose").transform;safe.SetParent(go.transform);safe.SetPositionAndRotation(cp.position,cp.rotation);var component=go.AddComponent<ParkourCheckpoint>();component.session=session;component.index=cp.index;component.safeSpawn=safe;component.routeDistance=cp.progress;}
  var last=recipe.segments.Last();Vector3 forward=Vector3.ProjectOnPlane(last.exitRotation*Vector3.forward,Vector3.up).normalized;Vector3 end=last.exitPosition-forward*1.2f;
  var finish=new GameObject("Generated arrival trigger");finish.transform.SetParent(root.transform);finish.transform.SetPositionAndRotation(end+Vector3.up,last.exitRotation);var goalBox=finish.AddComponent<BoxCollider>();goalBox.isTrigger=true;goalBox.size=new Vector3(last.definition.width,3,1.2f);var trigger=finish.AddComponent<ParkourTrigger>();trigger.session=session;trigger.kind=ParkourTriggerKind.Finish;if(!ParkourFinishVolume.TryCreate(recipe,out var arrival,out var arrivalError))throw new InvalidOperationException(arrivalError);finish.transform.SetPositionAndRotation(arrival.WorldCenter,arrival.rotation);goalBox.size=arrival.size;ParkourFinishPresentation.Build(root.transform,arrival,Mat("Lime Accent"));
  var label=new GameObject("FINISH");label.transform.SetParent(root.transform);label.transform.SetPositionAndRotation(end+Vector3.up*3.5f,last.exitRotation);var text=label.AddComponent<TextMeshPro>();text.font=TMP_Settings.defaultFontAsset;text.text="FINISH";text.fontSize=4;text.alignment=TextAlignmentOptions.Center;
  var inventory=root.AddComponent<ParkourNovaInventory>();inventory.session=session;inventory.graph=graph;inventory.audioFeedback=One<ParkourActionAudio>();var pickups=new System.Collections.Generic.List<ParkourNovaPickup>();
  foreach(var coin in recipe.novas){var go=new GameObject(coin.optional?"Bonus NOVA "+coin.id:"NOVA "+coin.id);go.transform.SetParent(root.transform);go.transform.position=coin.position;var sphere=go.AddComponent<SphereCollider>();sphere.isTrigger=true;sphere.radius=.55f;var pickup=go.AddComponent<ParkourNovaPickup>();pickup.id=coin.id;pickup.inventory=inventory;pickups.Add(pickup);
   ParkourNovaVisualAuthor.Configure(pickup,coin,session);
  }inventory.pickups=pickups.ToArray();
  var canvas=One<ParkourHud>().GetComponent<Canvas>();var oldCount=canvas.transform.Find("Procedural NOVA counts");if(oldCount)UnityEngine.Object.DestroyImmediate(oldCount.gameObject);var countGo=new GameObject("Procedural NOVA counts",typeof(RectTransform));countGo.transform.SetParent(canvas.transform,false);var rect=(RectTransform)countGo.transform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-18);rect.sizeDelta=new Vector2(600,75);var count=countGo.AddComponent<TextMeshProUGUI>();count.font=TMP_Settings.defaultFontAsset;count.fontSize=24;count.alignment=TextAlignmentOptions.Center;count.raycastTarget=false;inventory.display=count;
  // Existing feedback and theme controllers continue to own their presentation responsibilities.
  Phase07Setup.ConfigureScene(session,recipe,config,root.transform);
  var feel=One<ParkourMusicFeedback>();feel.surfaces=floors.ToArray();feel.edges=rims.ToArray();
  var provider=One<MusicFeatureProvider>();provider.immutableProfileJson=recipe.analysisSnapshot;provider.fallbackProfile=recipe.usedAnalysis?config.analysisProfile:null;
  var theme=One<VisualThemeController>();var serialized=new SerializedObject(theme);var targets=serialized.FindProperty("targets");var renderers=ParkourPrototypeBuilder.All<Renderer>().Where(r=>r.gameObject.activeInHierarchy).ToArray();targets.arraySize=renderers.Length;for(int i=0;i<renderers.Length;i++)targets.GetArrayElementAtIndex(i).objectReferenceValue=renderers[i];serialized.ApplyModifiedPropertiesWithoutUndo();
  var env=theme.transform;var anchor=env.Find("Procedural scenery anchor");if(!anchor){anchor=new GameObject("Procedural scenery anchor").transform;anchor.SetParent(env,false);var follow=anchor.gameObject.AddComponent<ParkourSceneryAnchor>();follow.player=motor.transform;follow.session=session;var stations=env.Cast<Transform>().Where(t=>t.name=="Background station").ToArray();for(int i=0;i<stations.Length;i++){stations[i].SetParent(anchor,false);stations[i].localPosition=new Vector3(i%2==0?-24:24,18,18+i*22);stations[i].localRotation=Quaternion.LookRotation(-stations[i].localPosition.normalized);}foreach(var child in env.Cast<Transform>().ToArray())if(child!=anchor&&child.GetComponentInChildren<BeatReactiveVisual>()&&child.GetComponentInChildren<Renderer>())child.SetParent(anchor,true);}
  session.view.Snap(0);EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();
  Directory.CreateDirectory("TestResults/Phase06");File.WriteAllText("TestResults/Phase06/BakedScene.txt",$"PASS baked {destinationScene}\nseed={seed}, hash={recipe.fingerprint}\nmodules={recipe.segments.Count}, NOVAS={recipe.novas.Count}, checkpoints={recipe.checkpoints.Count}\nExpected traversal={recipe.expectedDuration:F3}s; clip={config.track.Clip.length:F3}s; analysis={recipe.usedAnalysis}\n{recipe.validation.diagnostic}\nGeneration and baking={timer.Elapsed.TotalSeconds:F3}s\n");
  Debug.Log("PASS Parkour_Procedural baked: "+recipe.fingerprint);
 }
}
}

