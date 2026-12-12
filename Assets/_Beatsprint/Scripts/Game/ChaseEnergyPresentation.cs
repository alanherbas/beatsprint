using System.Collections.Generic;
using Beatsprint.Parkour;
using UnityEngine;
namespace Beatsprint.Game {
[DefaultExecutionOrder(250)]public sealed class ChaseEnergyPresentation:MonoBehaviour {
 sealed class Panel {public Transform root;public Renderer renderer;public Material original,live;}
 ChaseZoneController chase;readonly List<Panel> panels=new List<Panel>();MaterialPropertyBlock block;
 void Awake(){chase=GetComponent<ChaseZoneController>();block=new MaterialPropertyBlock();}
 void Bind(Transform root){if(!root||panels.Exists(p=>p.root==root))return;var surface=root.GetComponent<Renderer>();if(!surface)return;var shader=Resources.Load<Shader>("ChasePulse");if(!shader)return;var panel=new Panel{root=root,renderer=surface,original=surface.sharedMaterial,live=new Material(shader){name="Localized layered chase energy"}};surface.sharedMaterial=panel.live;panels.Add(panel);for(int i=0;i<2;i++)WorldArtGeometry.Piece(root,"Energy scan layer",WorldArtGeometry.Cube,panel.live,new Vector3(0,0,i==0?-.65f:.65f),new Vector3(.98f,.96f,.05f));}
 void LateUpdate(){if(!chase||!chase.session)return;Bind(chase.energyWall);var graph=chase.progress&&chase.progress.route?chase.progress.route.graph:null;if(graph)Bind(graph.branchEnergyWall);var flow=GameFlowController.Instance;bool reduce=flow&&flow.Saves.Data.options.reducedFlashes;float pulse=reduce?0:Mathf.Exp(-(float)chase.session.clock.BeatPhase*8)*(flow?flow.Saves.Data.options.visualIntensity:1);float phase=(float)chase.session.clock.MusicTime;
  foreach(var panel in panels){if(!panel.renderer)continue;panel.renderer.GetPropertyBlock(block);block.SetFloat("_MusicPhase",phase);block.SetFloat("_Pulse",pulse);block.SetFloat("_Warning",Mathf.Clamp01(1-chase.Lead/40));panel.renderer.SetPropertyBlock(block);panel.live.SetFloat("_MusicPhase",phase);panel.live.SetFloat("_Pulse",pulse);panel.live.SetColor("_BaseColor",block.GetColor("_BaseColor"));}
 }
 void OnDestroy(){foreach(var panel in panels){if(panel.renderer&&panel.original)panel.renderer.sharedMaterial=panel.original;if(panel.live)Destroy(panel.live);}}
}
}
