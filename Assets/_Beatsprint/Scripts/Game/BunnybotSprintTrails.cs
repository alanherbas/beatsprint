using Beatsprint.Parkour;using UnityEngine;
namespace Beatsprint.Game {
public sealed class BunnybotSprintTrails:MonoBehaviour {
 public ParkourMotor motor;TrailRenderer[] trails;Vector3 previous;
 void Start(){if(!motor){enabled=false;return;}var feedback=motor.GetComponent<ParkourActionFeedback>();if(!feedback||!feedback.effectMaterial){enabled=false;return;}trails=new TrailRenderer[2];for(int i=0;i<2;i++){var go=new GameObject("Cyan sprint ribbon");go.transform.SetParent(transform,false);go.transform.localPosition=new Vector3(i==0?-.12f:.12f,.9f,-.12f);var line=go.AddComponent<TrailRenderer>();line.sharedMaterial=feedback.effectMaterial;line.time=.18f;line.minVertexDistance=.09f;line.startWidth=.045f;line.endWidth=0;var accent=BunnybotAppearance.Accent(GameFlowController.Instance.Saves.Data.equipped);accent.a=.65f;line.startColor=accent;accent.a=0;line.endColor=accent;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;line.emitting=false;trails[i]=line;}previous=motor.transform.position;}
 void LateUpdate(){if(trails==null)return;var flow=GameFlowController.Instance;bool active=motor.session.ControlsAllowed&&motor.Speed>motor.settings.runSpeed+.8f&&(!flow||!flow.Saves.Data.options.reducedMotion&&flow.Saves.Data.options.visualIntensity>.01f);bool reset=!motor.session.ControlsAllowed||(motor.transform.position-previous).sqrMagnitude>9;previous=motor.transform.position;foreach(var t in trails){t.emitting=active;if(reset)t.Clear();}}
}
}
