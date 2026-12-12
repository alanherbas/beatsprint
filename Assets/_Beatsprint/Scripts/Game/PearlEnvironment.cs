using UnityEngine;using UnityEngine.Rendering;
namespace Beatsprint.Game {
public static class PearlEnvironment {
 static Cubemap studio;
 public static void Apply(){if(!studio){const int n=64;studio=new Cubemap(n,TextureFormat.RGBAHalf,true){name="Original Aero softbox reflections",hideFlags=HideFlags.DontSave};for(int face=0;face<6;face++){var pixels=new Color[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++){float u=(x+.5f)/n*2-1,v=(y+.5f)/n*2-1;Vector3 d=face==0?new Vector3(1,-v,-u):face==1?new Vector3(-1,-v,u):face==2?new Vector3(u,1,v):face==3?new Vector3(u,-1,-v):face==4?new Vector3(u,-v,1):new Vector3(-u,-v,-1);d.Normalize();Color c=Color.Lerp(new Color(.06f,.13f,.32f),new Color(.65f,.9f,1),Mathf.Clamp01(d.y*.5f+.5f));float box=Mathf.Pow(Mathf.Clamp01(Vector3.Dot(d,new Vector3(-.5f,.6f,.6f).normalized)),25)+Mathf.Pow(Mathf.Clamp01(Vector3.Dot(d,new Vector3(.8f,.3f,-.4f).normalized)),40);pixels[y*n+x]=c+Color.white*box*2.5f;}studio.SetPixels(pixels,(CubemapFace)face);}studio.Apply(true,true);}RenderSettings.defaultReflectionMode=DefaultReflectionMode.Custom;RenderSettings.customReflectionTexture=studio;RenderSettings.reflectionIntensity=.85f;}
}
}
