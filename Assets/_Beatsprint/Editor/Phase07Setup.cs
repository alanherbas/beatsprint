using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using TMPro;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase07Setup {
 public const string AdvancedPath=ParkourGraphBootstrap.Root+"/AdvancedParkourSettings.asset";
 [MenuItem("Tools/Beatsprint/Phase 07/Configure and Generate Advanced Parkour")]
 public static void Build(){
  var config=ParkourGraphBootstrap.Config();var advanced=AssetDatabase.LoadAssetAtPath<AdvancedParkourSettings>(AdvancedPath);if(!advanced){advanced=ScriptableObject.CreateInstance<AdvancedParkourSettings>();AssetDatabase.CreateAsset(advanced,AdvancedPath);}config.advancedSettings=advanced;config.enableAdvancedParkour=config.enableMusicDeadline=true;
  var all=config.catalog.ToList();foreach(ParkourModuleKind kind in Enum.GetValues(typeof(ParkourModuleKind))){if(all.Any(d=>d&&d.kind==kind))continue;string path=ParkourGraphBootstrap.Root+"/Modules/"+kind+".asset";var d=AssetDatabase.LoadAssetAtPath<ParkourModuleDefinition>(path);if(!d){d=ScriptableObject.CreateInstance<ParkourModuleDefinition>();d.name=kind.ToString();d.kind=kind;d.identifier="parkour.v2."+kind;d.length=24;d.width=8;d.estimatedDifficulty=.8f;AssetDatabase.CreateAsset(d,path);}all.Add(d);}
  foreach(var d in all.Where(d=>(int)d.kind>=(int)ParkourModuleKind.WallRunLeft)){d.requiredCapabilities=ParkourCapabilities.Walk|((d.kind==ParkourModuleKind.ZiplineCrossing||d.kind==ParkourModuleKind.ZiplineOneWay||d.kind==ParkourModuleKind.ZiplineBidirectional)?ParkourCapabilities.Zipline:d.kind==ParkourModuleKind.JumpPadLaunch||d.kind==ParkourModuleKind.BounceChain||d.kind==ParkourModuleKind.AdvancedParkourCombination?ParkourCapabilities.JumpPad:ParkourCapabilities.Jump|ParkourCapabilities.WallRun);if(d.kind==ParkourModuleKind.WallJump||d.kind==ParkourModuleKind.WallToWall||d.kind==ParkourModuleKind.WallJumpChain)d.requiredCapabilities|=ParkourCapabilities.WallJump;if(d.kind==ParkourModuleKind.AdvancedParkourCombination)d.requiredCapabilities|=ParkourCapabilities.Crouch;EditorUtility.SetDirty(d);}
  config.catalog=all.ToArray();EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();ParkourWorldBaker.Bake(config);
 }
 public static void ConfigureScene(ParkourSession session,ParkourGraphRecipe r,ParkourWorldConfig config,Transform root){
  session.chase.pressure=r.phase071!=null?config.chasePressureSettings:null;var motor=session.motor;var advanced=motor.GetComponent<ParkourAdvancedTraversal>();if(!advanced)advanced=motor.gameObject.AddComponent<ParkourAdvancedTraversal>();advanced.motor=motor;advanced.settings=config.advancedSettings;advanced.enabled=r.advanced!=null&&r.advanced.links.Count>0;motor.advanced=advanced;
  var deadline=session.GetComponent<MusicDeadlineController>();if(!deadline)deadline=session.gameObject.AddComponent<MusicDeadlineController>();deadline.session=session;deadline.enableMusicDeadline=r.advanced!=null&&r.advanced.budget.enabled;deadline.gracePeriodSeconds=config.deadlineGraceSeconds;session.deadline=deadline;
  if(r.advanced!=null)foreach(var link in r.advanced.links){var edge=r.edges[link.edge];
   if(edge.action==ParkourTraversalAction.JumpPad){var go=new GameObject("Jump Pad M"+link.module);go.transform.SetParent(root);Vector3 f=Vector3.ProjectOnPlane(link.velocity,Vector3.up);go.transform.SetPositionAndRotation(link.launch,Quaternion.LookRotation(f.normalized));var trigger=go.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.center=Vector3.up;trigger.size=new Vector3(2.4f,2,1.5f);var pad=go.AddComponent<JumpPad>();pad.launchSpeed=pad.horizontalImpulse=f.magnitude;pad.verticalImpulse=link.velocity.y;
    var disc=GameObject.CreatePrimitive(PrimitiveType.Cylinder);disc.name="Pad visual only";disc.transform.SetParent(go.transform,false);disc.transform.localPosition=Vector3.up*.04f;disc.transform.localScale=new Vector3(1.8f,.04f,1.8f);UnityEngine.Object.DestroyImmediate(disc.GetComponent<Collider>());disc.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Visual/Materials/Lime Accent.mat");pad.visualRoot=disc.transform;
   }
   if(edge.action==ParkourTraversalAction.Zipline){var go=new GameObject("Zipline M"+link.module);go.transform.SetParent(root);go.transform.position=edge.points[0];var trigger=go.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.center=Vector3.up;trigger.size=new Vector3(3,3.5f,3);var zip=go.AddComponent<ParkourZipline>();zip.startAnchor=Anchor(go.transform,"Cable start",link.start+Vector3.up*1.5f);zip.endAnchor=Anchor(go.transform,"Cable end",link.end+Vector3.up*1.55f);zip.dismountZone=Anchor(go.transform,"Safe dismount",link.end+Vector3.up*.05f);zip.travelSpeed=r.advanced.capabilities.zipSpeed;zip.acceleration=r.advanced.capabilities.zipAcceleration;var spec=r.phase071?.transitions.Find(t=>t.edge==edge.id);if(spec!=null)zip.directionMode=spec.zipMode;if(zip.CanReturn){var end=new GameObject("Electric return endpoint");end.transform.SetParent(root);end.transform.position=link.end;var volume=end.AddComponent<BoxCollider>();volume.isTrigger=true;volume.center=Vector3.up;volume.size=new Vector3(3,3.5f,3);end.AddComponent<ZiplineEndpoint>().cable=zip;}
    var line=go.AddComponent<LineRenderer>();line.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Beatsprint/Visual/Materials/Luminous Edges.mat");line.useWorldSpace=true;line.positionCount=2;line.SetPositions(new[]{zip.startAnchor.position,zip.endAnchor.position});line.widthMultiplier=.055f;
   }
  }
  var hud=UnityEngine.Object.FindAnyObjectByType<ParkourHud>();var existing=hud.transform.Find("Music Deadline HUD");if(existing)UnityEngine.Object.DestroyImmediate(existing.gameObject);var labelGo=new GameObject("Music Deadline HUD",typeof(RectTransform));labelGo.transform.SetParent(hud.transform,false);var rect=(RectTransform)labelGo.transform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-95);rect.sizeDelta=new Vector2(650,100);var text=labelGo.AddComponent<TextMeshProUGUI>();text.font=TMP_Settings.defaultFontAsset;text.fontSize=25;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;var display=labelGo.AddComponent<MusicDeadlineHud>();display.deadline=deadline;display.label=text;
 }
 static Transform Anchor(Transform parent,string name,Vector3 world){var t=new GameObject(name).transform;t.SetParent(parent);t.position=world;return t;}
}
}
