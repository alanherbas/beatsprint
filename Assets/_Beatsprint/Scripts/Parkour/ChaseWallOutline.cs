using UnityEngine;
using UnityEngine.Rendering;
namespace Beatsprint.Parkour {
// A readable border at the real frontier. Never controls progress, damage or collisions.
public sealed class ChaseWallOutline : MonoBehaviour {
 LineRenderer front,back;Material material;float alpha=-1;bool depth,configured;
 public bool Ready=>front&&back&&front.enabled&&back.enabled;
 public void Configure(float opacity,bool throughGeometry){
  if(!material){var shader=Resources.Load<Shader>("ChaseOutline");if(!shader)shader=Shader.Find("Beatsprint/ChaseOutline");if(!shader){Debug.LogError("BEATSPRINT: ChaseOutline shader missing.",this);enabled=false;return;}material=new Material(shader){name="Chase border (runtime)"};front=Face("Front border",.51f);back=Face("Back border",-.51f);}
  opacity=Mathf.Clamp01(opacity*4.5f);if(alpha!=opacity){alpha=opacity;material.SetColor("_BaseColor",new Color(1,.04f,.3f,opacity));}
  if(!configured||depth!=throughGeometry){configured=true;depth=throughGeometry;material.SetFloat("_ZTest",throughGeometry?(float)CompareFunction.Always:(float)CompareFunction.LessEqual);}
 }
 LineRenderer Face(string name,float z){var child=new GameObject(name);child.transform.SetParent(transform,false);var line=child.AddComponent<LineRenderer>();line.useWorldSpace=false;line.sharedMaterial=material;line.loop=true;line.positionCount=4;line.SetPositions(new[]{new Vector3(-.5f,-.5f,z),new Vector3(-.5f,.5f,z),new Vector3(.5f,.5f,z),new Vector3(.5f,-.5f,z)});line.widthMultiplier=.085f;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;line.allowOcclusionWhenDynamic=false;return line;}
 void OnDestroy(){if(material){if(Application.isPlaying)Destroy(material);else DestroyImmediate(material);}}
}
}
