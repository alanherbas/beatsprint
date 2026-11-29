using System;
using System.IO;
using Beatsprint.Parkour;
using UnityEngine;
namespace Beatsprint.Editor {
public static class ChaseOutlineRenderChecks {
 public static void Verify(ParkourSession session){
  var root=session.chase.energyWall;var parts=root.GetComponentsInChildren<Transform>(true);var layers=new int[parts.Length];for(int i=0;i<parts.Length;i++){layers[i]=parts[i].gameObject.layer;parts[i].gameObject.layer=31;}
  var camera=session.view.lens;var position=camera.transform.position;var rotation=camera.transform.rotation;int mask=camera.cullingMask;var flags=camera.clearFlags;var background=camera.backgroundColor;var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;float aspect=camera.aspect;var rt=new RenderTexture(256,256,24);Texture2D pixels=null;GameObject blocker=null;Material opaque=null;
  try{
   if(!root.GetComponent<ChaseWallOutline>().Ready)throw new Exception("Chase border not ready");
   if(root.GetComponentsInChildren<Collider>().Length!=0)throw new Exception("Visual border added a physical collider");
   camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.targetTexture=rt;camera.aspect=1;
   blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="Temporary visual occluder test";blocker.layer=31;UnityEngine.Object.DestroyImmediate(blocker.GetComponent<Collider>());opaque=new Material(Shader.Find("Universal Render Pipeline/Unlit"));opaque.SetColor("_BaseColor",new Color(.2f,.2f,.2f,1));blocker.GetComponent<Renderer>().sharedMaterial=opaque;blocker.transform.rotation=root.rotation;blocker.transform.localScale=new Vector3(root.localScale.x*1.3f,root.localScale.y*1.3f,1);
   int front=0,back=0;Directory.CreateDirectory("TestResults/Phase071/ChaseVisibility");
   foreach(int side in new[]{-1,1}){
    camera.transform.position=root.position+root.forward*(20*side);camera.transform.rotation=Quaternion.LookRotation(root.position-camera.transform.position);blocker.transform.position=root.position+root.forward*(5*side);
    camera.Render();RenderTexture.active=rt;pixels=new Texture2D(256,256,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,256,256),0,0);pixels.Apply();int red=0;foreach(var pixel in pixels.GetPixels32())if(pixel.r>100&&pixel.g<80&&pixel.b>25)red++;
    File.WriteAllBytes("TestResults/Phase071/ChaseVisibility/"+(side<0?"Front":"Back")+"Occluded.png",pixels.EncodeToPNG());UnityEngine.Object.DestroyImmediate(pixels);pixels=null;if(side<0)front=red;else back=red;
   }
   if(front<50||back<50)throw new Exception($"Outline invisible behind opaque geometry: front={front}, back={back}");
   File.WriteAllText("TestResults/Phase071/ChaseVisibility/Render.txt",$"PASS real URP renders behind a deliberately opaque occluder: front={front}, back={back} coloured border pixels / 65536. Both sides readable; no collider created. This verifies the outline cue, not visibility outside the camera frustum.\n");
  }finally{
   camera.transform.SetPositionAndRotation(position,rotation);camera.cullingMask=mask;camera.clearFlags=flags;camera.backgroundColor=background;camera.targetTexture=oldTarget;camera.aspect=aspect;RenderTexture.active=oldActive;
   for(int i=0;i<parts.Length;i++)if(parts[i])parts[i].gameObject.layer=layers[i];if(pixels)UnityEngine.Object.DestroyImmediate(pixels);if(blocker)UnityEngine.Object.DestroyImmediate(blocker);if(opaque)UnityEngine.Object.DestroyImmediate(opaque);rt.Release();UnityEngine.Object.DestroyImmediate(rt);
  }
 }
}
}
