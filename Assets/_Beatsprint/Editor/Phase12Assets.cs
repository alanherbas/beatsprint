using System;using System.IO;using System.Linq;using Beatsprint.Game;using UnityEditor;using UnityEditor.Animations;using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase12Assets {
 const string Model="Assets/_Beatsprint/Art/BunnybotOriginal/Models/BunnybotOriginal.fbx";
 const string Folder="Assets/_Beatsprint/Art/BunnybotOriginal";
 [MenuItem("Beatsprint/Art/12 Import Original Bunnybot")]
 public static void Import(){
  Directory.CreateDirectory(Folder+"/Materials");Directory.CreateDirectory("Assets/_Beatsprint/Resources/Characters");AssetDatabase.Refresh();
  var importer=(ModelImporter)AssetImporter.GetAtPath(Model);if(!importer)throw new InvalidOperationException("Run Tools/Art/build_bunnybot_original.py first.");
  importer.animationType=ModelImporterAnimationType.Generic;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.importAnimation=true;importer.isReadable=false;importer.optimizeGameObjects=false;importer.importCameras=false;importer.importLights=false;importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
  importer.SaveAndReimport();var definitions=importer.defaultClipAnimations;
  foreach(var c in definitions){string name=c.takeName.Split('|').Last();c.name=name;c.loopTime=name=="Idle"||name=="Walk"||name=="Sprint"||name=="Air"||name=="Zipline"||name=="Slide"||name.StartsWith("WallRun");c.lockRootPositionXZ=true;c.lockRootHeightY=true;c.lockRootRotation=true;}
  importer.clipAnimations=definitions;importer.SaveAndReimport();
  var clips=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
  string controllerPath=Folder+"/BunnybotOriginal.controller";var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
  if(!controller)controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
  var machine=controller.layers[0].stateMachine;
  foreach(var clip in clips){var existing=machine.states.FirstOrDefault(s=>s.state.name==clip.name).state;var state=existing?existing:machine.AddState(clip.name);state.motion=clip;if(clip.name=="Idle")machine.defaultState=state;}
  var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model));instance.name="BunnybotOriginal";
  var anim=instance.GetComponent<Animator>();if(!anim)anim=instance.AddComponent<Animator>();anim.runtimeAnimatorController=controller;anim.applyRootMotion=false;anim.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
  var driver=instance.AddComponent<BunnybotPresentation>();driver.animator=anim;
  foreach(var r in instance.GetComponentsInChildren<Renderer>()){
   var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++){string name=mats[i].name;string path=Folder+"/Materials/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.name=name;AssetDatabase.CreateAsset(mat,path);}
    Color color=name.Contains("Pearl")?new Color(.91f,.96f,1):name.Contains("Cobalt")?new Color(.015f,.20f,.67f):name.Contains("Cyan")?new Color(.01f,.73f,1):new Color(.008f,.06f,.48f);
    mat.shader=Shader.Find("Beatsprint/Bunnybot Pearl");mat.SetColor("_BaseColor",color);mat.SetFloat("_Smoothness",name.Contains("Face")?.94f:.91f);mat.SetFloat("_Metallic",name.Contains("Cobalt")?.28f:.08f);mat.SetFloat("_GradientStrength",name.Contains("Pearl")?1:0);mat.SetColor("_RimColor",name.Contains("Pearl")?new Color(.015f,.33f,.94f):Color.Lerp(color,new Color(.04f,.6f,1),.22f));
    if(name.Contains("Cyan")){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color*.12f);}mats[i]=mat;
   }r.sharedMaterials=mats;
  }
  foreach(var t in instance.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
  PrefabUtility.SaveAsPrefabAsset(instance,"Assets/_Beatsprint/Resources/Characters/BunnybotOriginal.prefab");
  var renderer=instance.GetComponentInChildren<SkinnedMeshRenderer>();if(!renderer||renderer.bones.Length<30||clips.Length<14)throw new InvalidOperationException("Rig/clip import is incomplete.");
  Directory.CreateDirectory("TestResults/Phase12Reconstruction");File.WriteAllText("TestResults/Phase12Reconstruction/UnityModelImport.txt","bones="+renderer.bones.Length+" vertices="+renderer.sharedMesh.vertexCount+"\nclips="+string.Join(",",clips.Select(c=>c.name))+"\nbounds="+renderer.bounds+"\ncolliders="+instance.GetComponentsInChildren<Collider>().Length+"\nrootMotion="+anim.applyRootMotion);
  UnityEngine.Object.DestroyImmediate(instance);if(!Resources.Load<ArtPresentationSettings>("ArtPresentation"))AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ArtPresentationSettings>(),"Assets/_Beatsprint/Resources/ArtPresentation.asset");AssetDatabase.SaveAssets();
 }
}
}
