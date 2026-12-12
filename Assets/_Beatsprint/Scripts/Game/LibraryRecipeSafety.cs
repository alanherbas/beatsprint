using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour.Generation;
using UnityEngine;
namespace Beatsprint.Game {
public static class LibraryRecipeSafety {
 [Serializable]sealed class Cache {public string source="",json="";}
 public static void Validate(string text,string fingerprint){
  var cache=JsonUtility.FromJson<Cache>(text);if(cache==null||string.IsNullOrEmpty(cache.source)||string.IsNullOrEmpty(cache.json))throw Invalid();var r=JsonUtility.FromJson<ParkourGraphRecipe>(cache.json);
  if(r==null||r.fingerprint!=fingerprint||r.algorithmVersion<1||r.algorithmVersion>ParkourGraphRecipe.CurrentVersion||r.motion==null||r.nodes==null||r.edges==null||r.solids==null||r.novas==null||r.segments==null||r.checkpoints==null||r.musicalSections==null||r.completionWitness==null||r.masteredWitness==null||r.nodes.Count>1024||r.edges.Count>1024||r.solids.Count>2048||r.novas.Count>5000||r.segments.Count<2||r.segments.Count>64||r.completionWitness.Count>20000||r.masteredWitness.Count>20000||!float.IsFinite(r.expectedDuration)||r.expectedDuration<1||r.expectedDuration>1800||r.fingerprint!=r.ContentHash())throw Invalid();
  for(int i=0;i<r.nodes.Count;i++)if(r.nodes[i]==null||r.nodes[i].id!=i||!Point(r.nodes[i].position))throw Invalid();
  for(int i=0;i<r.edges.Count;i++){var e=r.edges[i];if(e==null||e.id!=i||e.module<0||e.module>=r.segments.Count||e.from<0||e.to<0||e.from>=r.nodes.Count||e.to>=r.nodes.Count||e.points==null||e.points.Length!=2||!e.points.All(Point)||Vector3.Distance(e.points[0],e.points[1])>100||!float.IsFinite(e.flightSeconds)||e.flightSeconds<0||e.flightSeconds>10)throw Invalid();}
  for(int i=0;i<r.solids.Count;i++){var s=r.solids[i];if(s==null||s.id!=i||!Point(s.center)||!Point(s.size)||s.module<0||s.module>=r.segments.Count)throw Invalid();}
  foreach(var s in r.segments)if(s==null||s.definition==null||s.entry<0||s.exit<0||s.entry>=r.nodes.Count||s.exit>=r.nodes.Count||s.edges==null||s.edges.Any(e=>e<0||e>=r.edges.Count)||!float.IsFinite(s.expectedDuration)||s.expectedDuration<=0||s.expectedDuration>120)throw Invalid();
  foreach(var n in r.novas)if(n==null||n.edge<0||n.edge>=r.edges.Count||!Point(n.feet)||!Point(n.position))throw Invalid();
  foreach(var c in r.checkpoints)if(c==null||c.edge<0||c.edge>=r.edges.Count||c.module<0||c.module>=r.segments.Count||!Point(c.position))throw Invalid();
  foreach(var w in r.completionWitness.Concat(r.masteredWitness))if(w==null||w.edge<0||w.edge>=r.edges.Count||!Point(w.feet))throw Invalid();
  if(r.algorithmVersion>=2){if(r.advanced==null||r.advanced.links==null||r.advanced.capabilities==null||r.advanced.budget==null||r.advanced.wallSolids==null||r.advanced.wallSolids.Any(i=>i<0||i>=r.solids.Count))throw Invalid();foreach(var l in r.advanced.links)if(l==null||l.edge<0||l.edge>=r.edges.Count||l.module<0||l.module>=r.segments.Count||!Point(l.start)||!Point(l.end))throw Invalid();}
  if(r.algorithmVersion>=3){if(r.phase071==null||r.phase071.transitions==null)throw Invalid();foreach(var t in r.phase071.transitions)if(t==null||t.edge<0||t.edge>=r.edges.Count||!r.advanced.links.Any(l=>l.edge==t.edge))throw Invalid();}
  if(!ParkourGraphValidator.Validate(r).Success)throw Invalid();
 }
 static bool Point(Vector3 v)=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)&&v.sqrMagnitude<1e10;
 static InvalidDataException Invalid()=>new InvalidDataException("El paquete contiene un recorrido inválido o demasiado grande.");
}
}
