using System.Collections.Generic;using Beatsprint.Parkour;using Beatsprint.Parkour.Generation;using UnityEngine;
namespace Beatsprint.Game {
// Appearance layered around the certified route. Never writes recipe, progress or collisions.
public sealed class SculptedWorldPresentation:MonoBehaviour {
 sealed class Group {public Transform root;public Vector3 position,scale;public Renderer[] renderers;public int kind,checkpoint;public Bounds bounds;}
 readonly List<Group> groups=new List<Group>();ParkourSession session;ParkourMusicFeedback feedback;VisualThemeController theme;MaterialPropertyBlock block;GameObject[] kit;int checkpointIndex;float checkpointFlash;
 public static void Build(ParkourSession s,ParkourGraphRecipe recipe){var root=new GameObject("Sculpted world dressing");root.AddComponent<SculptedWorldPresentation>().Initialize(s,recipe);if(!s.chase.GetComponent<ChaseEnergyPresentation>())s.chase.gameObject.AddComponent<ChaseEnergyPresentation>();}
 static Vector3 Abs(Vector3 v)=>new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z));void Grouped(Transform root,int kind){groups.Add(new Group{root=root,position=root.localPosition,scale=root.localScale,renderers=root.GetComponentsInChildren<Renderer>(),kind=kind,bounds=WorldDecorationSafety.BoundsOf(root)});}
 void Initialize(ParkourSession s,ParkourGraphRecipe r){session=s;session.CheckpointActivated+=Activated;feedback=s.motor.GetComponent<ParkourMusicFeedback>();theme=Object.FindAnyObjectByType<VisualThemeController>();block=new MaterialPropertyBlock();kit=System.Array.FindAll(Resources.LoadAll<GameObject>("WorldKit"),asset=>asset.name.StartsWith("building-")&&!asset.name.Contains("windows"));var random=new System.Random(r.seed^0x1284);
  for(int i=0;i<r.segments.Count;i++){var segment=r.segments[i];if(i%2==0&&kit.Length>0){var root=new GameObject("Kenney floating skyline "+i).transform;root.SetParent(transform);Vector3 side=segment.rotation*Vector3.right*(i%4==0?-1:1);root.position=segment.position+side*(segment.definition.width*.5f+14)+Vector3.down*(4+i%3*2);root.rotation=segment.rotation;var model=Instantiate(kit[random.Next(kit.Length)],root,false);float height=7+i%5*3;model.transform.localScale=Vector3.one*height;
    for(int j=0;j<2;j++){var halo=WorldArtGeometry.Piece(root,"Architectural halo",WorldArtGeometry.Ring,j==0?WorldArtGeometry.Cyan:WorldArtGeometry.Pearl,new Vector3(0,height*.4f+j*2,0),Vector3.one*(2+j*.9f));halo.localRotation=Quaternion.Euler(80,j*30,0);}bool intersects=false;var bounds=new Bounds(root.position,Vector3.zero);foreach(var renderer in root.GetComponentsInChildren<Renderer>())bounds.Encapsulate(renderer.bounds);bounds.Expand(2);foreach(var solid in r.solids){Vector3 half=solid.size*.5f;Vector3 ext=Abs(solid.rotation*Vector3.right)*half.x+Abs(solid.rotation*Vector3.up)*half.y+Abs(solid.rotation*Vector3.forward)*half.z;if(bounds.Intersects(new Bounds(solid.center,ext*2))){intersects=true;break;}}if(intersects){root.gameObject.SetActive(false);Destroy(root.gameObject);}else Grouped(root,1);}
   // Deep structural fascia below the path makes platforms read as engineered objects.
   var deck=new GameObject("Deck details "+i).transform;deck.SetParent(transform);deck.SetPositionAndRotation(segment.position,segment.rotation);int amount=0;
   foreach(var solid in r.solids){if(solid.module!=segment.id||!solid.walkable||solid.size.x<1.5f||solid.size.z<1.5f||amount++>4)continue;var mount=new GameObject("Deck fascia").transform;mount.SetParent(deck);mount.SetPositionAndRotation(solid.center,solid.rotation);Vector3 size=solid.size;
    for(int side=-1;side<=1;side+=2){WorldArtGeometry.Piece(mount,"Gloss side molding",WorldArtGeometry.Cube,WorldArtGeometry.Pearl,new Vector3(side*(size.x*.5f+.025f),size.y*.5f-.035f,0),new Vector3(.09f,Mathf.Min(.22f,size.y*.6f),Mathf.Max(.2f,size.z-.2f)));WorldArtGeometry.Piece(mount,"Cyan route inlay",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(side*(size.x*.5f+.074f),size.y*.5f+.012f,0),new Vector3(.025f,.035f,Mathf.Max(.2f,size.z-.3f)));}
    for(int corner=-1;corner<=1;corner+=2)WorldArtGeometry.Piece(mount,"Porcelain deck cap",WorldArtGeometry.Cube,WorldArtGeometry.Pearl,new Vector3(0,size.y*.5f+.008f,corner*(size.z*.5f-.13f)),new Vector3(size.x*.8f,.014f,.1f));
    if(size.z>4){for(int k=-1;k<=1;k++)WorldArtGeometry.Piece(mount,"Suspension rib",WorldArtGeometry.Cube,WorldArtGeometry.Pearl,new Vector3(0,-size.y*.5f-.08f,k*size.z*.3f),new Vector3(size.x*.85f,.12f,.15f));}
   }Grouped(deck,0);
  }
  foreach(var checkpoint in Object.FindObjectsByType<ParkourCheckpoint>())if(checkpoint.session==s)CheckpointScanPresentation.Build(checkpoint);
 }
 void Activated(ParkourCheckpointSnapshot value){checkpointIndex=value.index;checkpointFlash=Time.unscaledTime+1.1f;}
 void OnDestroy(){if(session)session.CheckpointActivated-=Activated;}
 void LateUpdate(){if(!session||!session.motor)return;var flow=GameFlowController.Instance;float intensity=flow?flow.Saves.Data.options.visualIntensity:1;bool reduced=flow&&flow.Saves.Data.options.reducedMotion;float pulse=feedback?feedback.SurfacePulse:0;double time=session.clock.MusicTime;Color accent=theme?theme.Current.primary:GameUI.Cyan;float range=QualitySettings.GetQualityLevel()<2?65:120;
  foreach(var group in groups){bool active=(group.root.position-session.motor.transform.position).sqrMagnitude<range*range;if(group.root.gameObject.activeSelf!=active)group.root.gameObject.SetActive(active);if(group.kind==1&&active)active=!WorldDecorationSafety.Occludes(group.bounds,session);if(group.root.gameObject.activeSelf!=active)group.root.gameObject.SetActive(active);if(!active)continue;
   if(group.kind==1)group.root.localPosition=group.position+Vector3.up*(reduced?0:Mathf.Sin((float)time*.55f+group.position.x)*.25f);
   Color groupAccent=group.kind==2&&group.checkpoint<=checkpointIndex?GameUI.Lime:accent;if(group.kind==2){float celebration=group.checkpoint==checkpointIndex?Mathf.Clamp01(checkpointFlash-Time.unscaledTime):0;group.root.localScale=group.scale*(1+(reduced?0:Mathf.Sin(celebration*Mathf.PI)*.18f));}
   foreach(var renderer in group.renderers){renderer.GetPropertyBlock(block);Color tint=group.kind==1?Color.Lerp(Color.white,accent,.18f):Color.white;block.SetColor("_BaseColor",tint);block.SetColor("_EmissionColor",groupAccent*(.05f+pulse*intensity*(group.kind==2?1.2f:.35f)));renderer.SetPropertyBlock(block);}
  }
 }
}
}
