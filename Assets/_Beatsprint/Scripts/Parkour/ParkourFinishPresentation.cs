using UnityEngine;using TMPro;using Beatsprint.Game;
namespace Beatsprint.Parkour {
public static class ParkourFinishPresentation {
 public static void Build(Transform parent,Generation.ParkourFinishVolume volume,Material material){
  var root=new GameObject("Musical arrival portal").transform;root.SetParent(parent);root.SetPositionAndRotation(volume.origin+volume.rotation*new Vector3(0,0,volume.center.z),volume.rotation);float radius=Mathf.Max(1.2f,volume.size.x*.45f);
  for(int i=0;i<3;i++){var ring=WorldArtGeometry.Piece(root,"Arrival orbit "+i,WorldArtGeometry.Ring,i==1?WorldArtGeometry.Pearl:WorldArtGeometry.Cyan,new Vector3(0,1.9f,(i-1)*.30f),new Vector3(radius+i*.12f,1.9f+i*.12f,1.5f));ring.localRotation=Quaternion.Euler(0,0,i==1?12:-8);}
  for(int side=-1;side<=1;side+=2){WorldArtGeometry.Piece(root,"Portal pedestal",WorldArtGeometry.Sphere,WorldArtGeometry.Pearl,new Vector3(side*radius,.2f,0),new Vector3(.65f,.4f,.75f));for(int k=0;k<3;k++){var wing=WorldArtGeometry.Piece(root,"Portal wing",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(side*(radius+.10f+k*.12f),1.45f+k*.25f,0),new Vector3(.08f,.50f,.16f));wing.localRotation=Quaternion.Euler(0,0,side*25);}}
  var crown=WorldArtGeometry.Piece(root,"Finish diamond",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(0,4.15f,0),Vector3.one*.30f);crown.localRotation=Quaternion.Euler(0,0,45);
  var label=new GameObject("META").AddComponent<TextMeshPro>();label.transform.SetParent(root,false);label.transform.localPosition=Vector3.up*4.7f;label.text="META";label.font=TMP_Settings.defaultFontAsset;label.fontSize=2.7f;label.fontStyle=FontStyles.Bold|FontStyles.Italic;label.color=new Color(.02f,.25f,.5f);label.alignment=TextAlignmentOptions.Center;root.gameObject.AddComponent<FinishPortalPulse>();
 }
}
public sealed class FinishPortalPulse:MonoBehaviour {
 ParkourSession session;Transform[] rings;Vector3[] scales;
 void Start(){session=Object.FindAnyObjectByType<ParkourSession>();rings=new[]{transform.GetChild(0),transform.GetChild(1),transform.GetChild(2)};scales=new Vector3[3];for(int i=0;i<3;i++)scales[i]=rings[i].localScale;}
 void LateUpdate(){if(!session||!session.clock)return;float beat=Mathf.Exp(-(float)session.clock.BeatPhase*8);bool reduced=GameFlowController.Instance&&GameFlowController.Instance.Saves.Data.options.reducedMotion;for(int i=0;i<rings.Length;i++)rings[i].localScale=scales[i]*(1+(reduced?0:beat*.045f));}
}
}