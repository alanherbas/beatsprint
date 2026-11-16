using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
namespace Beatsprint.Editor {
// Captures authored local anchors BEFORE route geometry changes.
public sealed class ProceduralRouteVisuals {
 readonly TrackPlacement[] anchors;
 readonly int[] segment;
 readonly float[] fraction;
 readonly MeshFilter[] fascia;
 readonly Material[][] surfaces;
 readonly Material[] markings;
 public ProceduralRouteVisuals(GameObject[] roots,TrackRoute route) {
  anchors=roots.SelectMany(x=>x.GetComponentsInChildren<TrackPlacement>(true))
   .Where(x=>!x.GetComponent<Hazard>() && !x.GetComponent<NovaPickup>()).ToArray();
  segment=new int[anchors.Length];fraction=new float[anchors.Length];
  for(int i=0;i<anchors.Length;i++) {
   segment[i]=route.Curve.SegmentAt(anchors[i].Distance);
   fraction[i]=Mathf.Clamp01((float)((anchors[i].Distance-route.Curve.StartDistance(segment[i]))/route.Curve.Piece(segment[i]).Length));
  }
  var pieces=route.Segments;
  var candidates=roots.SelectMany(x=>x.GetComponentsInChildren<MeshFilter>(true)).Where(x=>x.name=="Aero ribbon fascia").ToArray();
  fascia=pieces.Select(p=>candidates.OrderBy(x=>(x.transform.position-p.transform.position).sqrMagnitude).FirstOrDefault()).ToArray();
  if(candidates.Length!=0 && fascia.Distinct().Count()!=pieces.Length) throw new InvalidOperationException("Cannot uniquely bind track fascia to segments.");
  surfaces=pieces.Select(p=>p.transform.Find("Surface").GetComponent<Renderer>().sharedMaterials).ToArray();
  markings=pieces.Select(p=>p.transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial).ToArray();
 }
 public void Apply(TrackRoute route,string prefix) {
  for(int i=0;i<anchors.Length;i++) {
   int s=segment[i];anchors[i].RebindDistance(route,(float)(route.Curve.StartDistance(s)+fraction[i]*route.Curve.Piece(s).Length));
  }
  var pieces=route.Segments;
  for(int i=0;i<pieces.Length;i++) {
   pieces[i].transform.Find("Surface").GetComponent<Renderer>().sharedMaterials=surfaces[i];
   pieces[i].transform.Find("Lane markings").GetComponent<Renderer>().sharedMaterial=markings[i];
   if(!fascia[i]) continue;
   var mesh=VisualGeometry.Fascia(pieces[i]);
   string path="Assets/_Beatsprint/Track/Meshes/"+prefix+"Fascia_"+i+".asset";
   AssetDatabase.CreateAsset(mesh,path);
   fascia[i].sharedMesh=mesh;
   fascia[i].transform.SetPositionAndRotation(pieces[i].transform.position,pieces[i].transform.rotation);
  }
 }
}
}
