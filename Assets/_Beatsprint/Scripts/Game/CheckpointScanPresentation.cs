using UnityEngine;using Beatsprint.Parkour;using TMPro;
namespace Beatsprint.Game {
// Non-colliding outline of the EXISTING checkpoint volume, clipped to supported floor.
public sealed class CheckpointScanPresentation:MonoBehaviour {
 ParkourCheckpoint checkpoint;ParkourSession session;Transform sweep;TMP_Text label;Renderer[] surfaces;MaterialPropertyBlock block;bool activated;float flash;
 public float Width {get;private set;}
 public static void Build(ParkourCheckpoint cp){var root=new GameObject("Checkpoint transverse scanner");root.transform.SetParent(cp.transform,false);root.AddComponent<CheckpointScanPresentation>().Bind(cp);}
 void Bind(ParkourCheckpoint cp){checkpoint=cp;session=cp.session;block=new MaterialPropertyBlock();var box=cp.GetComponent<BoxCollider>();if(!box){enabled=false;return;}
  transform.localPosition=box.center-Vector3.up*(box.size.y*.5f);Width=box.size.x;
  // Narrow platforms must not look like a bridge across empty space.
  float half=0;for(float x=.1f;x<=box.size.x*.5f;x+=.1f){bool supported=true;foreach(float sign in new[]{-1f,1f}){Vector3 p=transform.TransformPoint(new Vector3(sign*x,.5f,0));if(!Physics.Raycast(p,Vector3.down,out var hit,1.2f,session.settings.environmentMask,QueryTriggerInteraction.Ignore)||hit.normal.y<.55f){supported=false;break;}}if(!supported)break;half=x;}
  Width=Mathf.Min(Width,Mathf.Max(.2f,half*2));
  WorldArtGeometry.Piece(transform,"Activation line",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(0,.035f,0),new Vector3(Width,.045f,.09f));
  for(int i=-1;i<=1;i+=2){WorldArtGeometry.Piece(transform,"Scanner endpoint",WorldArtGeometry.Cube,WorldArtGeometry.Pearl,new Vector3(i*(Width*.5f-.06f),.6f,0),new Vector3(.1f,1.2f,.12f));WorldArtGeometry.Piece(transform,"Endpoint light",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(i*(Width*.5f-.06f),1.25f,0),new Vector3(.15f,.15f,.15f));}
  sweep=WorldArtGeometry.Piece(transform,"Holographic sweep",WorldArtGeometry.Cube,WorldArtGeometry.Cyan,new Vector3(0,.45f,0),new Vector3(Width,.022f,.025f));
  label=new GameObject("Checkpoint sign").AddComponent<TextMeshPro>();label.transform.SetParent(transform,false);label.transform.localPosition=new Vector3(0,2.05f,0);label.rectTransform.sizeDelta=new Vector2(5,.6f);label.text="CHECKPOINT "+cp.index;label.font=TMP_Settings.defaultFontAsset;label.fontSize=1.5f;label.alignment=TextAlignmentOptions.Center;label.color=GameUI.Cyan;
  surfaces=GetComponentsInChildren<Renderer>();session.CheckpointActivated+=Activated;
 }
 void Activated(ParkourCheckpointSnapshot cp){if(cp.index!=checkpoint.index)return;activated=true;flash=1;label.text="CHECKPOINT ACTIVADO";}
 void LateUpdate(){if(!session)return;var flow=GameFlowController.Instance;bool reduced=flow&&flow.Saves.Data.options.reducedMotion;float beat=(float)((session.clock.MusicTime-session.clock.Offset)/session.clock.BeatDuration);if(sweep)sweep.localPosition=new Vector3(0,reduced?.7f:.18f+Mathf.PingPong(beat*.3f,1)*1.1f,0);if(label&&session.view)label.transform.rotation=Quaternion.LookRotation(label.transform.position-session.view.transform.position,Vector3.up);flash=Mathf.MoveTowards(flash,0,Time.unscaledDeltaTime);Color c=activated?GameUI.Lime:GameUI.Cyan;foreach(var r in surfaces){if(label&&r.gameObject==label.gameObject)continue;r.GetPropertyBlock(block);block.SetColor("_EmissionColor",c*(.7f+(reduced?0:flash)));r.SetPropertyBlock(block);}}
 void OnDestroy(){if(session)session.CheckpointActivated-=Activated;}
}
}
