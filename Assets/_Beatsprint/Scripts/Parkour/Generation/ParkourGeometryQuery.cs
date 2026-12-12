using System;using System.Collections.Generic;using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Broad phase only: the existing exact capsule/top tests remain the narrow phase.
// Scoped to validation, so mutable construction/rollback can never reuse stale occupancy.
public sealed class ParkourGeometryQuery:IDisposable {
 [ThreadStatic]static ParkourGeometryQuery current;
 readonly ParkourGeometryQuery previous;readonly ParkourGraphRecipe recipe;
 readonly Dictionary<Vector3Int,List<ParkourSolid>> cells=new Dictionary<Vector3Int,List<ParkourSolid>>();
 readonly Dictionary<ParkourSolid,Bounds> bounds=new Dictionary<ParkourSolid,Bounds>();
 public ParkourGeometryQuery(ParkourGraphRecipe value){previous=current;recipe=value;foreach(var solid in recipe.solids){var b=ParkourGraphGeometry.Bounds(solid);bounds.Add(solid,b);Vector3Int lo=Cell(b.min),hi=Cell(b.max);for(int x=lo.x;x<=hi.x;x++)for(int y=lo.y;y<=hi.y;y++)for(int z=lo.z;z<=hi.z;z++){var key=new Vector3Int(x,y,z);if(!cells.TryGetValue(key,out var list)){list=new List<ParkourSolid>();cells.Add(key,list);}list.Add(solid);}}current=this;}
 static Vector3Int Cell(Vector3 p)=>new Vector3Int(Mathf.FloorToInt(p.x/12),Mathf.FloorToInt(p.y/12),Mathf.FloorToInt(p.z/12));
 public static IEnumerable<ParkourSolid> Candidates(ParkourGraphRecipe r,Bounds query){if(current==null||current.recipe!=r)return r.solids;return current.Find(query);}
 IEnumerable<ParkourSolid> Find(Bounds query){Vector3Int lo=Cell(query.min),hi=Cell(query.max);var found=new HashSet<ParkourSolid>();for(int x=lo.x;x<=hi.x;x++)for(int y=lo.y;y<=hi.y;y++)for(int z=lo.z;z<=hi.z;z++)if(cells.TryGetValue(new Vector3Int(x,y,z),out var list))foreach(var solid in list)if(bounds[solid].Intersects(query))found.Add(solid);var ordered=new List<ParkourSolid>(found);ordered.Sort((a,b)=>a.id.CompareTo(b.id));return ordered;}
 public void Dispose(){current=previous;}
}
}
