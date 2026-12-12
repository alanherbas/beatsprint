using UnityEngine;using UnityEngine.UI;
namespace Beatsprint.Game {
// A local, disposable portrait studio. No AudioListener or gameplay components.
public sealed class BunnybotPortrait:MonoBehaviour {
 Camera lens;RenderTexture texture;GameObject studio;float phase;
 public static void Create(Transform parent,float x,float y,float width,float height,string pose="Idle",string appearance=null){var prefab=Resources.Load<GameObject>("Characters/BunnybotOriginal");if(!prefab){BunnybotUiIcon.Draw(parent,x,y,Mathf.Min(width,height),GameUI.Cyan);return;}var root=GameUI.Rect(parent,"Bunnybot original portrait",x,y,width,height);var portrait=root.gameObject.AddComponent<BunnybotPortrait>();portrait.Build(prefab,pose,appearance);}
 void Build(GameObject prefab,string pose,string appearance){PearlEnvironment.Apply();
  studio=new GameObject("Bunnybot portrait studio");studio.transform.position=new Vector3(10000,10000,10000);
  var model=Instantiate(prefab,studio.transform,false);BunnybotAppearance.Apply(model,appearance??GameFlowController.Instance?.Saves.Data.equipped);model.GetComponent<BunnybotPresentation>().portraitPose=pose;foreach(var t in model.GetComponentsInChildren<Transform>())t.gameObject.layer=31;
  model.transform.localRotation=Quaternion.Euler(0,-12,0);
  var go=new GameObject("Portrait camera",typeof(Camera));go.transform.SetParent(studio.transform,false);lens=go.GetComponent<Camera>();go.transform.localPosition=new Vector3(0,1.12f,4);go.transform.localRotation=Quaternion.Euler(0,180,0);lens.orthographic=true;lens.orthographicSize=1.18f;lens.nearClipPlane=.1f;lens.farClipPlane=8;lens.cullingMask=1<<31;lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Color.clear;lens.allowHDR=false;lens.allowMSAA=false;
  texture=new RenderTexture(512,640,16,RenderTextureFormat.ARGB32){name="Bunnybot portrait"};texture.Create();lens.targetTexture=texture;
  var bounds=((RectTransform)transform).sizeDelta;float height=Mathf.Min(bounds.y,bounds.x/.8f),width=height*.8f;var viewport=GameUI.Rect(transform,"Portrait viewport",(bounds.x-width)*.5f,(bounds.y-height)*.5f,width,height);var image=viewport.gameObject.AddComponent<RawImage>();image.texture=texture;image.raycastTarget=false;
  var lamp=new GameObject("Portrait soft light",typeof(Light));lamp.transform.SetParent(studio.transform,false);lamp.transform.localPosition=new Vector3(-2,3,3);lamp.transform.LookAt(studio.transform.position+Vector3.up);var light=lamp.GetComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.color=new Color(.84f,.94f,1);light.cullingMask=1<<31;light.shadows=LightShadows.None;
 }
 void OnDisable(){if(lens)lens.enabled=false;}
 void OnDestroy(){if(lens)lens.targetTexture=null;if(texture){texture.Release();Destroy(texture);}if(studio)Destroy(studio);}
}
}
