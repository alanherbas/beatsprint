using UnityEngine;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(350)]
public sealed class ParkourMusicFeedback : MonoBehaviour {
 public ParkourSession session;public ParkourRhythmFeelSettings settings;public SkyAudioSignal signal;
 public MusicFeatureProvider features;public ReactiveSkyController sky;public ParkourActionFeedback actions;
 public Transform model;public Transform[] ears;public Renderer[] surfaces;public LineRenderer[] edges;
 public VisualThemeController theme;
 Quaternion[] earRest;Vector3 modelRest;MaterialPropertyBlock[] originals;MaterialPropertyBlock block;
 double previous=-1,motionTime;
 public float BeatEnvelope {get;private set;}public float VisualIntensity=>signal?signal.ExpressiveIntensity:0;
 public float SectionIntensity=>features && features.UsingAnalysis?features.Current.visualIntensity:0;
 public float SurfacePulse {get;private set;}
 public void RebindCharacter(Transform nextModel,Transform[] nextEars){RestorePose();model=nextModel;ears=nextEars??System.Array.Empty<Transform>();modelRest=model?model.localPosition:Vector3.zero;earRest=new Quaternion[ears.Length];for(int i=0;i<ears.Length;i++)if(ears[i])earRest[i]=ears[i].localRotation;}
 public void RebindSurfaces(Renderer[] nextSurfaces,LineRenderer[] nextEdges){ClearTransient();surfaces=nextSurfaces;edges=nextEdges;originals=new MaterialPropertyBlock[surfaces==null?0:surfaces.Length];for(int i=0;i<originals.Length;i++){originals[i]=new MaterialPropertyBlock();if(surfaces[i])surfaces[i].GetPropertyBlock(originals[i]);}}
 void OnEnable(){if(session){session.Respawned+=ResetPresentation;session.Died+=ClearTransient;session.Finished+=ClearTransient;}}
 void Start(){
  if(!session||!settings||!signal){Debug.LogError("Parkour musical presentation missing bindings.",this);enabled=false;return;}
  modelRest=model?model.localPosition:Vector3.zero;earRest=new Quaternion[ears==null?0:ears.Length];for(int i=0;i<earRest.Length;i++)if(ears[i])earRest[i]=ears[i].localRotation;
  block=new MaterialPropertyBlock();originals=new MaterialPropertyBlock[surfaces==null?0:surfaces.Length];for(int i=0;i<originals.Length;i++){originals[i]=new MaterialPropertyBlock();if(surfaces[i])surfaces[i].GetPropertyBlock(originals[i]);}
 }
 void ClearTransient(){BeatEnvelope=SurfacePulse=0;previous=-1;
  if(originals!=null)for(int i=0;i<originals.Length;i++)if(surfaces[i])surfaces[i].SetPropertyBlock(originals[i]);
  if(edges!=null && settings)foreach(var edge in edges)if(edge)edge.startColor=edge.endColor=settings.freeColor;
 }
 public void ResetPresentation(){ClearTransient();motionTime=0;if(features)features.ResetPresentation();if(signal)signal.ResetResponse();if(sky)sky.ResetPresentation();if(actions)actions.ResetEffects();RestorePose();}
 void RestorePose(){if(model)model.localPosition=modelRest;if(earRest!=null)for(int i=0;i<earRest.Length;i++)if(ears[i])ears[i].localRotation=earRest[i];}
 void OnDisable(){if(session){session.Respawned-=ResetPresentation;session.Died-=ClearTransient;session.Finished-=ClearTransient;}RestorePose();if(originals!=null)for(int i=0;i<originals.Length;i++)if(surfaces[i])surfaces[i].SetPropertyBlock(originals[i]);}
 void LateUpdate(){
  if(!session||!settings)return;
  bool reading=session.TutorialReading;
  if(!session.ControlsAllowed&&!reading)return;
  double now=session.clock.MusicTime;double dt=previous<0?0:System.Math.Max(0,now-previous);previous=now;
  float intensity=VisualIntensity;if(!reading)motionTime+=dt*Mathf.Lerp(.65f,1.35f,intensity);
  BeatEnvelope=(float)System.Math.Exp(-session.clock.BeatPhase*session.clock.BeatDuration/Mathf.Max(.05f,settings.pulseDecay));
  float transient=signal.TransientAccent,bass=features?features.Current.bass:0;
  SurfacePulse=Mathf.Clamp(BeatEnvelope*Mathf.Lerp(.1f,.55f,intensity)+bass*intensity*.16f+transient*.12f,0,.85f);
  float action=actions?actions.EmissionAccent:0;
  Color primary=theme?theme.Current.primary:settings.freeColor;
  if(surfaces!=null && block!=null)for(int i=0;i<surfaces.Length;i++)if(surfaces[i]){
   var material=surfaces[i].sharedMaterial;if(!material)continue;surfaces[i].GetPropertyBlock(block);
   Color baseColor=material.HasProperty("_BaseColor")?material.GetColor("_BaseColor"):Color.white;
   block.SetColor("_BaseColor",baseColor*(1+SurfacePulse*.18f+action*.12f));
   block.SetColor("_EmissionColor",primary*Mathf.Clamp(SurfacePulse+action,0,1.6f));surfaces[i].SetPropertyBlock(block);
  }
  if(edges!=null)foreach(var edge in edges)if(edge){Color tint=Color.Lerp(primary,settings.perfectColor,Mathf.Clamp01(bass*.3f))*(.65f+SurfacePulse+action*.15f);tint.a=.85f;edge.startColor=edge.endColor=tint;}
  if(reading)return; // Palette follows the sole musical clock; body/ears remain frozen during teaching.
  float speed=session.motor.Speed;float moving=Mathf.Clamp01(speed/session.settings.runSpeed);
  if(model)model.localPosition=modelRest+(session.motor.State==ParkourMotionState.Crouching||session.motor.State==ParkourMotionState.Sliding?Vector3.zero:Vector3.up*(Mathf.Sin((float)motionTime*(2+moving*3))*settings.idleBob*Mathf.Lerp(1,.35f,moving)));
  if(earRest!=null)for(int i=0;i<earRest.Length;i++)if(ears[i]){
   float sway=Mathf.Sin((float)motionTime*3.3f+i*.7f)*settings.earMotionDegrees*Mathf.Lerp(.35f,1,intensity);
   float landing=actions && actions.bouncy?actions.bouncy.LandingResponse:0;
   ears[i].localRotation=earRest[i]*Quaternion.Euler(sway+BeatEnvelope*settings.earMotionDegrees*.25f+landing*35,0,(i%2==0?-1:1)*sway*.35f);
  }
 }
}
}
