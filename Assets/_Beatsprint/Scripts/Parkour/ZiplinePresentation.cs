using UnityEngine;
namespace Beatsprint.Parkour {
// All geometry is visual-only; the approved cable/anchors/trigger volumes stay intact.
public sealed class ZiplinePresentation:MonoBehaviour {
 Renderer[] visuals;MaterialPropertyBlock glow;
 public float cableWidth=.16f,endpointSize=.4f;public ParkourZipline cable;
 void Start(){if(!cable)cable=GetComponent<ParkourZipline>();if(!cable||!cable.startAnchor||!cable.endAnchor)return;var line=GetComponent<LineRenderer>();if(!line)return;line.widthMultiplier=cableWidth;line.startColor=line.endColor=new Color(.15f,.9f,1);Endpoint(cable.startAnchor.position,line.sharedMaterial,"Start hook");Endpoint(cable.endAnchor.position,line.sharedMaterial,cable.CanReturn?"Return hook":"Exit hook");Vector3 along=(cable.endAnchor.position-cable.startAnchor.position).normalized;Arrow(cable.startAnchor.position+along,along,line.sharedMaterial);if(cable.CanReturn)Arrow(cable.endAnchor.position-along,-along,line.sharedMaterial);}
 void LateUpdate(){if(visuals==null){visuals=GetComponentsInChildren<Renderer>();glow=new MaterialPropertyBlock();}float night=Shader.GetGlobalFloat("_BSNightAmount");foreach(var r in visuals){r.GetPropertyBlock(glow);glow.SetColor("_BaseColor",new Color(.04f,.8f,1));glow.SetColor("_EmissionColor",new Color(.04f,.8f,1)*(.7f+night*4));r.SetPropertyBlock(glow);}}
 void Arrow(Vector3 p,Vector3 direction,Material material){var go=new GameObject(cable.CanReturn?"Two-way boarding arrow":"One-way boarding arrow");go.transform.SetParent(transform);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=material;line.widthMultiplier=.12f;line.positionCount=3;var side=Vector3.Cross(direction,Vector3.up).normalized*.35f;line.SetPositions(new[]{p-direction*.45f+side,p+direction*.2f,p-direction*.45f-side});}
 void Endpoint(Vector3 position,Material material,string name){var hook=GameObject.CreatePrimitive(PrimitiveType.Sphere);hook.name=name;hook.transform.SetParent(transform);hook.transform.position=position;hook.transform.localScale=Vector3.one*endpointSize;var collider=hook.GetComponent<Collider>();collider.enabled=false;Destroy(collider);hook.GetComponent<Renderer>().sharedMaterial=material;
  var go=new GameObject(name+" ring");go.transform.SetParent(transform);var ring=go.AddComponent<LineRenderer>();ring.sharedMaterial=material;ring.widthMultiplier=.06f;ring.positionCount=33;ring.useWorldSpace=true;for(int i=0;i<33;i++){float a=i*Mathf.PI/16;ring.SetPosition(i,position+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*.6f);}}
}
}
