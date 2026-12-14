using System.Collections.Generic;using UnityEngine;using Beatsprint.Parkour;using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
// Three combined meshes, deterministic skyline and distant concert beams. No colliders.
public sealed class DistantMusicalCity:MonoBehaviour {
 ParkourSession session;MusicalArtDirection director;Renderer towers,leds;MaterialPropertyBlock block;
 readonly List<Mesh> meshes=new List<Mesh>();readonly List<Transform> beams=new List<Transform>();Material beamMaterial;
 public int Buildings {get;private set;}
 public static void Build(ParkourSession s,ParkourGraphRecipe recipe){var g=new GameObject("Distant city and concert horizon");g.AddComponent<DistantMusicalCity>().Bind(s,recipe);}
 void Bind(ParkourSession s,ParkourGraphRecipe recipe){session=s;block=new MaterialPropertyBlock();var bodies=new List<CombineInstance>();var windows=new List<CombineInstance>();var random=new System.Random(recipe.seed^0x7313);float lowest=float.PositiveInfinity;foreach(var solid in recipe.solids)if(solid.walkable)lowest=Mathf.Min(lowest,solid.center.y-solid.size.y*.5f);
  int count=ArtPresentationSettings.Current.skylineBuildings;for(int i=0;i<count;i++){var segment=recipe.segments[Mathf.Min(recipe.segments.Count-1,i*recipe.segments.Count/count)];Vector3 side=segment.rotation*Vector3.right*(i%2==0?-1:1);float width=5+(float)random.NextDouble()*9,height=20+(float)random.NextDouble()*52;Vector3 p=segment.position+side*(82+i%4*23)+segment.rotation*Vector3.forward*((float)random.NextDouble()*70-35);p.y=lowest-42+height*.5f;var size=new Vector3(width,height,width*.8f);if(!WorldDecorationSafety.Clear(new Bounds(p,size+Vector3.one*3),recipe))continue;
   bodies.Add(Cube(p,size));for(int level=0;level<4;level++)windows.Add(Cube(p+new Vector3(0,height*(level/5f-.3f),-size.z*.51f),new Vector3(width*.85f,.15f,.12f)));windows.Add(Cube(p+new Vector3(-width*.5f,0,-size.z*.51f),new Vector3(.13f,height,.13f)));Buildings++;
  }
  int accents=0;foreach(var solid in recipe.solids){if(solid.size.y<4||solid.size.x<2||solid.size.z<2||solid.roof||accents++>40)continue;for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)windows.Add(new CombineInstance{mesh=WorldArtGeometry.Cube,transform=Matrix4x4.TRS(solid.center+solid.rotation*new Vector3(x*(solid.size.x*.5f+.02f),0,z*(solid.size.z*.5f+.02f)),solid.rotation,new Vector3(.055f,solid.size.y,.055f))});}
  towers=Combined("Horizon buildings",bodies,WorldArtGeometry.Pearl);leds=Combined("Horizon LED windows",windows,WorldArtGeometry.Cyan);
  beamMaterial=new Material(Resources.Load<Shader>("AeroAtmosphere")){name="Distant concert rays"};beamMaterial.SetFloat("_Mode",1);
  int rays=ArtPresentationSettings.Current.distantBeams;var vertices=new[]{Vector3.zero,new Vector3(-7,65,0),new Vector3(7,65,0)};var mesh=new Mesh{name="Concert fan"};mesh.vertices=vertices;mesh.uv=new[]{new Vector2(.5f,0),new Vector2(0,1),new Vector2(1,1)};mesh.triangles=new[]{0,1,2};mesh.RecalculateBounds();meshes.Add(mesh);
  for(int i=0;i<rays;i++){var segment=recipe.segments[i*recipe.segments.Count/Mathf.Max(1,rays)];var position=segment.position+segment.rotation*Vector3.right*(i%2==0?-110:110);position.y=lowest-15;beams.Add(WorldArtGeometry.Piece(transform,"Distant festival beam "+i,mesh,beamMaterial,position,Vector3.one));}
 }
 static CombineInstance Cube(Vector3 p,Vector3 scale)=>new CombineInstance{mesh=WorldArtGeometry.Cube,transform=Matrix4x4.TRS(p,Quaternion.identity,scale)};
 Renderer Combined(string name,List<CombineInstance> pieces,Material material){var mesh=new Mesh{name=name};mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;mesh.CombineMeshes(pieces.ToArray(),true,true);meshes.Add(mesh);return WorldArtGeometry.Piece(transform,name,mesh,material,Vector3.zero,Vector3.one).GetComponent<Renderer>();}
 void LateUpdate(){if(!session)return;if(!director)director=session.GetComponent<MusicalArtDirection>();var options=GameFlowController.Instance.Saves.Data.options;float night=director?director.NightAmount:0,beat=(float)((session.clock.MusicTime-session.clock.Offset)/session.clock.BeatDuration);Color accent=director?director.MoodAccent:GameUI.Cyan;float pulse=options.reducedFlashes?0:Mathf.Exp(-(float)session.clock.BeatPhase*7)*options.visualIntensity;
  block.Clear();block.SetColor("_BaseColor",Color.Lerp(new Color(.55f,.78f,.86f),new Color(.015f,.035f,.08f),night));towers.SetPropertyBlock(block);block.Clear();block.SetColor("_BaseColor",accent);block.SetColor("_EmissionColor",accent*(.4f+night*2+pulse));leds.SetPropertyBlock(block);
  for(int i=0;i<beams.Count;i++){bool active=QualitySettings.GetQualityLevel()>0&&(beams[i].position-session.motor.transform.position).sqrMagnitude<350*350;beams[i].gameObject.SetActive(active);if(!active)continue;float sweep=options.reducedMotion?0:Mathf.Sin(beat*.08f+i)*26;beams[i].rotation=Quaternion.Euler(0,session.view.transform.eulerAngles.y,Mathf.Sin(i)*12+sweep);var r=beams[i].GetComponent<Renderer>();r.GetPropertyBlock(block);Color c=Color.Lerp(accent,i%2==0?GameUI.Cyan:GameUI.Pink,.35f);c.a=(.014f+night*.095f)*(1+pulse*.2f)*options.visualIntensity;block.SetColor("_BaseColor",c);block.SetFloat("_Phase",beat);r.SetPropertyBlock(block);}
 }
 void OnDestroy(){foreach(var mesh in meshes)if(mesh)Destroy(mesh);if(beamMaterial)Destroy(beamMaterial);}
}
}
