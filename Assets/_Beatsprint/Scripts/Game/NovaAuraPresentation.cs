using UnityEngine;using Beatsprint.Parkour;using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
public sealed class NovaAuraPresentation:MonoBehaviour {
 ParkourSession session;ParkourNovaVisual[] novas;Renderer[] auras;Material material;MaterialPropertyBlock block;
 void Start(){session=GetComponent<ParkourSession>();novas=FindObjectsByType<ParkourNovaVisual>();auras=new Renderer[novas.Length];material=new Material(Resources.Load<Shader>("AeroAtmosphere")){name="NOVA golden aura"};material.SetFloat("_Mode",2);block=new MaterialPropertyBlock();for(int i=0;i<novas.Length;i++){var mesh=novas[i].surface.GetComponent<MeshFilter>();if(!mesh)continue;var glow=WorldArtGeometry.Piece(novas[i].model,"NOVA reward glow",mesh.sharedMesh,material,Vector3.back*.018f,Vector3.one*1.28f);auras[i]=glow.GetComponent<Renderer>();}}
 void LateUpdate(){if(!session||auras==null)return;var options=GameFlowController.Instance.Saves.Data.options;float pulse=options.reducedFlashes?0:Mathf.Exp(-(float)session.clock.BeatPhase*7);int active=0;for(int i=0;i<auras.Length;i++){if(!auras[i]||!novas[i])continue;bool show=QualitySettings.GetQualityLevel()>=2&&novas[i].gameObject.activeInHierarchy&&(novas[i].transform.position-session.motor.transform.position).sqrMagnitude<28*28&&active<24;auras[i].enabled=show;if(!show)continue;active++;block.Clear();block.SetColor("_BaseColor",new Color(1,.62f,.035f,(.10f+pulse*.07f)*options.visualIntensity));auras[i].SetPropertyBlock(block);}}
 void OnDestroy(){if(material)Destroy(material);}
}
}
