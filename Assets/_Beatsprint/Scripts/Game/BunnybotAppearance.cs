using UnityEngine;
namespace Beatsprint.Game {
// Cosmetic only: all variants share the approved mesh, rig, clips and collision root.
[DefaultExecutionOrder(420)]public sealed class BunnybotAppearance:MonoBehaviour {
 public string look="bunnybot";Renderer surface;Material[] originalMaterials;MaterialPropertyBlock block;BeatClock clock;float nextClockLookup;
 public static Color Accent(string id)=>id=="bubblegum"?new Color(1,.14f,.53f):id=="acid"?new Color(.5f,1,.005f):id=="aero"?new Color(.08f,.65f,1):GameUI.Cyan;
 public static void Apply(GameObject model,string id){var driver=model.GetComponent<BunnybotAppearance>();if(id!="bubblegum"&&id!="acid"&&id!="aero"){if(driver){driver.look="bunnybot";if(driver.surface&&driver.originalMaterials!=null){driver.surface.sharedMaterials=driver.originalMaterials;driver.surface.SetPropertyBlock(null);}}return;}if(!driver)driver=model.AddComponent<BunnybotAppearance>();driver.look=id;driver.surface=model.GetComponentInChildren<SkinnedMeshRenderer>();if(!driver.surface){Debug.LogError("Bunnybot appearance requires its approved skinned renderer.",model);return;}if(driver.originalMaterials==null)driver.originalMaterials=driver.surface.sharedMaterials;driver.block=new MaterialPropertyBlock();var mats=(Material[])driver.originalMaterials.Clone();driver.surface.SetPropertyBlock(null);for(int i=0;i<mats.Length;i++){var m=Resources.Load<Material>("Characters/Looks/"+id+"_"+mats[i].name);if(m)mats[i]=m;}driver.surface.sharedMaterials=mats;

 }
 void LateUpdate(){var flow=GameFlowController.Instance;if(!clock&&Time.unscaledTime>=nextClockLookup){nextClockLookup=Time.unscaledTime+1;var session=FindAnyObjectByType<Beatsprint.Parkour.ParkourSession>();if(session)clock=session.clock;}float phase=clock?(float)clock.BeatPhase:Time.unscaledTime*ArtPresentationSettings.Current.menuBpm/60%1;bool reduce=flow&&(flow.Saves.Data.options.reducedFlashes||flow.Saves.Data.options.reducedMotion);float pulse=reduce?.12f:Mathf.Exp(-phase*7);Color accent=Accent(look);if(surface&&look=="acid"){surface.GetPropertyBlock(block);block.SetColor("_EmissionColor",accent*(.035f+pulse*.22f));surface.SetPropertyBlock(block);}
 }
}
}
