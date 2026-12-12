using UnityEngine;
namespace Beatsprint.Parkour {
// All geometry is visual-only; the approved cable/anchors/trigger volumes stay intact.
public sealed class ZiplinePresentation:MonoBehaviour {
 public float cableWidth=.13f,endpointSize=.4f;public ParkourZipline cable;
 void Start(){if(!cable)cable=GetComponent<ParkourZipline>();if(!cable||!cable.startAnchor||!cable.endAnchor)return;var line=GetComponent<LineRenderer>();if(!line)return;line.widthMultiplier=cableWidth;line.startColor=line.endColor=new Color(.15f,.9f,1);Endpoint(cable.startAnchor.position,line.sharedMaterial,"Start hook");Endpoint(cable.endAnchor.position,line.sharedMaterial,cable.CanReturn?"Return hook":"Exit hook");}
 void Endpoint(Vector3 position,Material material,string name){var hook=GameObject.CreatePrimitive(PrimitiveType.Sphere);hook.name=name;hook.transform.SetParent(transform);hook.transform.position=position;hook.transform.localScale=Vector3.one*endpointSize;var collider=hook.GetComponent<Collider>();collider.enabled=false;Destroy(collider);hook.GetComponent<Renderer>().sharedMaterial=material;
  var go=new GameObject(name+" ring");go.transform.SetParent(transform);var ring=go.AddComponent<LineRenderer>();ring.sharedMaterial=material;ring.widthMultiplier=.06f;ring.positionCount=33;ring.useWorldSpace=true;for(int i=0;i<33;i++){float a=i*Mathf.PI/16;ring.SetPosition(i,position+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*.6f);}}
}
}
