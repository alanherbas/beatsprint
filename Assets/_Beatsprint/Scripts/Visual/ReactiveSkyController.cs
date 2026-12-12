using UnityEngine;
namespace Beatsprint {
public enum SkyVisualizerMode { DJWaveform, EqualizerBars, RadialRings, Oscilloscope, AbstractRibbons, PulseDiscs }
[DefaultExecutionOrder(200)]
public sealed class ReactiveSkyController : MonoBehaviour {
 public BeatClock clock;
 public SkyAudioSignal signal;
 public VisualThemeController theme;
 public SkyVisualizerPanel[] panels;
 public Transform[] floatingAccents;
 public bool enableAudioReactiveBackground=true, enableModeCycling=true;
 public SkyVisualizerMode initialMode=SkyVisualizerMode.DJWaveform;
 public SkyVisualizerMode[] sequence={SkyVisualizerMode.DJWaveform,SkyVisualizerMode.EqualizerBars,SkyVisualizerMode.RadialRings,SkyVisualizerMode.Oscilloscope,SkyVisualizerMode.AbstractRibbons,SkyVisualizerMode.PulseDiscs};
 public bool[] enabledModes={true,true,true,true,true,true};
 [Min(4)] public int visualizerChangeInterval=16;
 [Range(.25f,4)] public float transitionBeats=2;
 [Range(0,2)] public float beatPulseIntensity=1.3f;
 [Range(.1f,1)] public float beatPulseDuration=.6f;
 [Range(0,3)] public float audioReactivityStrength=1.2f;
 [Range(0,3)] public float waveScrollSpeed=.8f;
 [Tooltip("Seconds. Zero preserves legacy transition measured in beats.")]
 [Range(0,3)] public float transitionDurationSeconds;
 public bool expressiveMotionSpeed;
 public double MotionTime {get;private set;}
 double previousMotionTime=-1;
 [Range(1,12)] public int visibleStations=10;
 public bool useThemePalette=true;
 [Tooltip("Additional quieter modes vary by station while the main mode keeps cycling.")]
 [Range(0,.6f)] public float supportingVisualizerOpacity=.35f;
 [Range(0,2)] public float decorationDriftAmplitude=.8f;
 [Range(0,2)] public float decorationDriftSpeed=.6f;
 public Color primary=Color.cyan,secondary=Color.magenta,accent=Color.white;
 public SkyVisualizerMode CurrentMode {get; private set;}
 public float Pulse {get; private set;}
 public int ReceivedBeats {get; private set;}
 public int ModeChanges {get; private set;}
 public readonly float[] Weights=new float[6];
 readonly float[] from=new float[6];
 Vector3[] rest;
 Quaternion[] restRotations;
 double onset=double.NegativeInfinity,transitionStart,lastTime;
 long lastBeat=long.MinValue;
 bool transitioning;
 void OnEnable() {
  if(!Application.isPlaying) return;
  rest=new Vector3[floatingAccents==null?0:floatingAccents.Length];
  restRotations=new Quaternion[rest.Length];
  for(int i=0;i<rest.Length;i++) if(floatingAccents[i]) {rest[i]=floatingAccents[i].localPosition;restRotations[i]=floatingAccents[i].localRotation;}
  ResetVisuals();if(clock){clock.Beat+=OnBeat;clock.TimelineReset+=ResetPresentation;}
 }
 void OnDisable() {
  if(clock){clock.Beat-=OnBeat;clock.TimelineReset-=ResetPresentation;}
  if(rest!=null) for(int i=0;i<rest.Length;i++) if(floatingAccents[i]) {floatingAccents[i].localPosition=rest[i];floatingAccents[i].localRotation=restRotations[i];}
  if(panels!=null) foreach(var p in panels) if(p) p.SetVisible(false);
 }
 bool Allowed(int mode)=>mode>=0 && mode<6 && enabledModes!=null && mode<enabledModes.Length && enabledModes[mode];
 void ResetVisuals() {
  MotionTime=clock?clock.MusicTime:0;previousMotionTime=MotionTime;
  lastBeat=long.MinValue;onset=double.NegativeInfinity;Pulse=0;transitioning=false;CurrentMode=initialMode;
  for(int i=0;i<6;i++) Weights[i]=0;
  if(!Allowed((int)CurrentMode)) for(int i=0;i<6;i++) if(Allowed(i)) {CurrentMode=(SkyVisualizerMode)i;break;}
  if(Allowed((int)CurrentMode)) Weights[(int)CurrentMode]=1;
 }
 public void ResetPresentation(){ResetVisuals();lastTime=clock?clock.MusicTime:0;}
 void OnBeat(long beat) {
  if(beat<=lastBeat) return;
  lastBeat=beat;ReceivedBeats++;onset=clock.Offset+beat*clock.BeatDuration;
  int interval=Mathf.Max(4,visualizerChangeInterval);
  if(enableModeCycling && beat>0 && beat%interval==0 && sequence!=null && sequence.Length>0) {
   int start=0;for(int i=0;i<sequence.Length;i++) if(sequence[i]==CurrentMode) {start=i+1;break;}
   for(int i=0;i<sequence.Length;i++) {var mode=sequence[(start+i)%sequence.Length];if(Allowed((int)mode)) {SelectMode(mode);break;}}
  }
 }
 public void SelectMode(SkyVisualizerMode mode) {
  if(!Allowed((int)mode) || mode==CurrentMode || !clock) return;
  for(int i=0;i<6;i++) from[i]=Weights[i];
  CurrentMode=mode;transitionStart=clock.MusicTime;transitioning=true;ModeChanges++;
 }
 [ContextMenu("Preview Initial Mode (Play Mode)")]
 void PreviewMode() {if(Application.isPlaying) SelectMode(initialMode);}
 void LateUpdate() {
  if(!clock || panels==null) return;
  double now=clock.MusicTime;
  if(now<lastTime || (now<=0 && !clock.IsPlaying)) ResetVisuals();
  lastTime=now;
  if(expressiveMotionSpeed && clock.IsPlaying){double dt=previousMotionTime<0?0:System.Math.Max(0,now-previousMotionTime);MotionTime+=dt*Mathf.Lerp(.65f,1.35f,signal?signal.ExpressiveIntensity:0);}
  else if(!expressiveMotionSpeed)MotionTime=now;
  previousMotionTime=now;
  if(clock.IsPlaying) {
   float expression=signal && signal.UseExpressiveProfile?Mathf.Lerp(.25f,1.15f,signal.ExpressiveIntensity):1;
   Pulse=Mathf.Clamp(BeatReactiveVisual.Envelope(now,onset,clock.BeatDuration*Mathf.Clamp(beatPulseDuration,.1f,1),null)*Mathf.Clamp(beatPulseIntensity,0,2)*expression+(signal?signal.TransientAccent*.15f:0),0,2);
  }
  if(transitioning) {
   double duration=transitionDurationSeconds>0?transitionDurationSeconds:clock.BeatDuration*Mathf.Clamp(transitionBeats,.25f,4);
   float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((float)((now-transitionStart)/duration)));
   for(int i=0;i<6;i++) Weights[i]=Mathf.Lerp(from[i],i==(int)CurrentMode?1:0,t);
   if(t>=1) transitioning=false;
  }
  if(!Allowed((int)CurrentMode)) for(int i=0;i<6;i++) if(Allowed(i)) {SelectMode((SkyVisualizerMode)i);break;}
  Color a=useThemePalette&&theme?theme.Current.primary:primary;
  Color b=useThemePalette&&theme?theme.Current.secondary:secondary;
  Color c=useThemePalette&&theme?theme.Current.accent:accent;
  foreach(var panel in panels) if(panel) {
   int mode=(int)panel.mode;
   float weight=Weights[mode];
   if(mode==(panel.station+2)%6) weight=Mathf.Max(weight,Mathf.Clamp(supportingVisualizerOpacity,0,.6f));
   bool visible=enableAudioReactiveBackground && panel.station<Mathf.Clamp(visibleStations,1,12) && Allowed(mode) && weight>.001f;
   panel.SetVisible(visible);
   if(visible) panel.Animate(MotionTime,Pulse,weight,signal,Mathf.Clamp(audioReactivityStrength,0,3),Mathf.Clamp(waveScrollSpeed,0,3),a,b,c);
  }
  if(rest!=null) for(int i=0;i<rest.Length;i++) if(floatingAccents[i]) {
   float phase=(float)MotionTime*Mathf.Clamp(decorationDriftSpeed,0,2)*(1+i%3*.2f)+i;
   float amount=enableAudioReactiveBackground?Mathf.Clamp(decorationDriftAmplitude,0,2):0;
   Vector3 drift=i%3==0?new Vector3(Mathf.Sin(phase)*.8f,Mathf.Sin(phase*.5f)*.35f,0):
    i%3==1?new Vector3(0,Mathf.Sin(phase)*.7f,Mathf.Cos(phase*.65f)*.3f):
    new Vector3(Mathf.Sin(phase)*.4f,Mathf.Cos(phase)*.4f,Mathf.Sin(phase*.5f)*.4f);
   floatingAccents[i].localPosition=rest[i]+drift*amount;
   floatingAccents[i].localRotation=restRotations[i]*Quaternion.Euler(0,Mathf.Sin(phase*.4f)*12*amount,Mathf.Sin(phase*.7f)*8*amount);
  }
 }
}
}
