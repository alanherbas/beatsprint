using UnityEngine;
namespace Beatsprint.Game {
// Cosmetic only: all variants share the approved mesh, rig, clips and collision root.
[DefaultExecutionOrder(420)]public sealed class BunnybotAppearance:MonoBehaviour {
 public string look="bunnybot";Renderer surface;MaterialPropertyBlock block;BeatClock clock;Transform[] accents;Vector3[] scales;float nextClockLookup;
 public static Color Accent(string id)=>id=="bubblegum"?new Color(1,.14f,.53f):id=="acid"?new Color(.55f,1,.025f):id=="aero"?new Color(.08f,.65f,1):GameUI.Cyan;
 public static void Apply(GameObject model,string id){if(id!="bubblegum"&&id!="acid"&&id!="aero")return;var driver=model.AddComponent<BunnybotAppearance>();driver.look=id;driver.surface=model.GetComponentInChildren<SkinnedMeshRenderer>();driver.block=new MaterialPropertyBlock();var mats=driver.surface.sharedMaterials;for(int i=0;i<mats.Length;i++){var m=Resources.Load<Material>("Characters/Looks/"+id+"_"+mats[i].name);if(m)mats[i]=m;}driver.surface.sharedMaterials=mats;
  Transform wrist=null;foreach(var t in model.GetComponentsInChildren<Transform>())if(t.name=="Hand_L")wrist=t;if(wrist){driver.accents=new Transform[2];driver.scales=new Vector3[2];for(int i=0;i<2;i++){var ring=WorldArtGeometry.Piece(wrist,"Cosmetic orbit",WorldArtGeometry.Ring,id=="acid"?WorldArtGeometry.Cyan:WorldArtGeometry.Pink,new Vector3(0,.015f+i*.025f,0),Vector3.one*(.065f+i*.012f));ring.localRotation=Quaternion.Euler(90,0,0);ring.gameObject.layer=wrist.gameObject.layer;driver.accents[i]=ring;driver.scales[i]=ring.localScale;}}
 }
 void LateUpdate(){var flow=GameFlowController.Instance;if(!clock&&Time.unscaledTime>=nextClockLookup){nextClockLookup=Time.unscaledTime+1;var session=FindAnyObjectByType<Beatsprint.Parkour.ParkourSession>();if(session)clock=session.clock;}float phase=clock?(float)clock.BeatPhase:Time.unscaledTime*ArtPresentationSettings.Current.menuBpm/60%1;bool reduce=flow&&(flow.Saves.Data.options.reducedFlashes||flow.Saves.Data.options.reducedMotion);float pulse=reduce?.12f:Mathf.Exp(-phase*7);Color accent=Accent(look);if(surface&&look=="acid"){surface.GetPropertyBlock(block);block.SetColor("_EmissionColor",accent*(.035f+pulse*.22f));surface.SetPropertyBlock(block);}if(accents!=null)for(int i=0;i<accents.Length;i++){accents[i].localScale=scales[i]*(1+pulse*.09f);var renderer=accents[i].GetComponent<Renderer>();renderer.GetPropertyBlock(block);block.SetColor("_BaseColor",accent);block.SetColor("_EmissionColor",accent*(.25f+pulse*.5f));renderer.SetPropertyBlock(block);}
 }
}
}
