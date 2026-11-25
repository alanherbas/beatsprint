using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
namespace Beatsprint.Editor {
public sealed class MusicAnalysisDebugWindow : EditorWindow {
 [SerializeField] MusicTrackData track;[SerializeField] ProceduralLevelConfig config;
 [SerializeField] MusicAnalysisSettings settings;[SerializeField] MusicAnalysisProfileAsset profile;
 Label status,details;ListView sections;AnalysisTimeline timeline;FloatField from,to,confidence;EnumField kind;
 FloatField viewFrom,viewTo;
 FloatField manualIntensity;
 List<MusicSection> sectionRows=new List<MusicSection>();
 [MenuItem("Tools/Beatsprint/Phase 04.2/Music Analysis")]
 public static void Open()=>GetWindow<MusicAnalysisDebugWindow>("Music Analysis");
 public void CreateGUI() {
  config=config?config:ProceduralLevelBaker.Config();settings=settings?settings:config.analysisSettings?config.analysisSettings:MusicAnalysisEditor.DefaultSettings();
  if(!track) {var ids=AssetDatabase.FindAssets("t:MusicTrackData",new[]{"Assets/_Beatsprint"});if(ids.Length>0) track=AssetDatabase.LoadAssetAtPath<MusicTrackData>(AssetDatabase.GUIDToAssetPath(ids[0]));}
  profile=profile?profile:config.analysisProfile;
  var root=rootVisualElement;root.Clear();var scroll=new ScrollView();root.Add(scroll);
  var song=new ObjectField("MusicTrackData"){objectType=typeof(MusicTrackData),allowSceneObjects=false,value=track};song.RegisterValueChangedCallback(e=>{track=e.newValue as MusicTrackData;Refresh();});scroll.Add(song);
  var cfg=new ObjectField("Procedural config"){objectType=typeof(ProceduralLevelConfig),allowSceneObjects=false,value=config};cfg.RegisterValueChangedCallback(e=>{config=e.newValue as ProceduralLevelConfig;Refresh();});scroll.Add(cfg);
  var set=new ObjectField("Analysis settings"){objectType=typeof(MusicAnalysisSettings),allowSceneObjects=false,value=settings};set.RegisterValueChangedCallback(e=>{settings=e.newValue as MusicAnalysisSettings;});scroll.Add(set);
  var prof=new ObjectField("Stored profile"){objectType=typeof(MusicAnalysisProfileAsset),allowSceneObjects=false,value=profile};prof.RegisterValueChangedCallback(e=>{profile=e.newValue as MusicAnalysisProfileAsset;Refresh();});scroll.Add(prof);
  var mode=new EnumField("Planning mode",config.musicMode);mode.RegisterValueChangedCallback(e=>{Undo.RecordObject(config,"Music generation mode");config.musicMode=(ProceduralMusicMode)e.newValue;EditorUtility.SetDirty(config);Refresh();});scroll.Add(mode);
  var buttons=new VisualElement();buttons.style.flexDirection=FlexDirection.Row;scroll.Add(buttons);
  void Button(string text,Action action) {var button=new Button(()=>Safe(action)){text=text};button.style.flexGrow=1;buttons.Add(button);}
  Button("Analyze clip offline",()=>{profile=MusicAnalysisEditor.Analyze(track,settings,config);prof.SetValueWithoutNotify(profile);Refresh();});
  scroll.Add(new Button(()=>Safe(()=>{profile=MusicalIntensitySetup.Analyze(track,config);prof.SetValueWithoutNotify(profile);Refresh();})){text="Analyze MusicAwareExpressive (preserves previous profile)"});
  Button("Generate level",()=>{AssignProfile();AssetDatabase.SaveAssets();ProceduralLevelBaker.Generate(false,false,null,config);Refresh();});
  Button("Verify saved recipe",Verify);
  scroll.Add(new Button(()=>Safe(()=>{
   if(!track || !track.Clip || !config) throw new InvalidOperationException("Select a track with an AudioClip and a procedural config first.");
   Undo.RecordObject(config,"Use full song duration");config.trackDurationSeconds=track.Clip.length;
   EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();Refresh();
  })){text="Use full song duration (then Generate level)"});
  scroll.Add(new Button(()=>{Selection.activeObject=settings;}){text="Edit window / FFT / thresholds in Inspector"});
  scroll.Add(new Button(()=>{Selection.activeObject=config;}){text="Edit musical difficulty / density in Inspector"});
  status=new Label();status.style.whiteSpace=WhiteSpace.Normal;scroll.Add(status);
  scroll.Add(new Label("Gray: raw RMS | Cyan: normalized energy | Green: expressive intensity | Orange: target density | Red ticks: actual obstacles | Yellow: onsets | Bottom: sections"));
  var view=new VisualElement();view.style.flexDirection=FlexDirection.Row;
  viewFrom=new FloatField("View from (s)"){value=0};viewTo=new FloatField("View to (s)"){value=config.trackDurationSeconds};
  viewFrom.RegisterValueChangedCallback(_=>Refresh());viewTo.RegisterValueChangedCallback(_=>Refresh());view.Add(viewFrom);view.Add(viewTo);scroll.Add(view);
  timeline=new AnalysisTimeline();timeline.style.height=240;timeline.Selected=time=>SelectTime(time);scroll.Add(timeline);
  sections=new ListView();sections.fixedItemHeight=23;sections.style.height=165;sections.selectionType=SelectionType.Single;
  sections.makeItem=()=>new Label();sections.bindItem=(element,index)=>{var s=sectionRows[index];((Label)element).text=$"{s.start:F2}–{s.end:F2}s | {Title(s.kind)} | confidence {s.confidence:F2} | {s.origin}";};
  sections.selectionChanged+=selection=>{if(profile && sections.selectedIndex>=0 && sections.selectedIndex<sectionRows.Count) Select(sectionRows[sections.selectedIndex]);};scroll.Add(sections);
  details=new Label();details.style.whiteSpace=WhiteSpace.Normal;scroll.Add(details);
  kind=new EnumField("Corrected section",MusicSectionKind.NormalEnergy);from=new FloatField("Start (file seconds)");to=new FloatField("End (file seconds)");confidence=new FloatField("Heuristic confidence (not a probability)"){value=1};
  scroll.Add(kind);scroll.Add(from);scroll.Add(to);scroll.Add(confidence);
  manualIntensity=new FloatField("Desired intensity (-1: automatic)"){value=-1};scroll.Add(manualIntensity);
  scroll.Add(new Button(()=>Safe(SaveManual)){text="Save manual correction as NEW profile (overrides automatic)"});
  Refresh();
 }
 void Safe(Action action) {try {action();} catch(Exception e) {Debug.LogError(e);if(status!=null) status.text="ERROR: "+e.Message;}}
 void AssignProfile() {if(!config) throw new InvalidOperationException("Select config.");Undo.RecordObject(config,"Assign analysis profile");config.analysisProfile=profile;config.analysisSettings=settings;EditorUtility.SetDirty(config);}
 void Refresh() {
  if(status==null || timeline==null) return;
  var p=profile?profile.profile:null;
  status.text=$"Song: {(track?track.Title:"none")} | BPM {(track?track.Bpm:0):F3} | Offset {(track?track.BeatOffsetSeconds:0):F3}s\n";
  MusicPlanningProfile plan=null;
  if(config) status.text+=$"Configured route target: {config.trackDurationSeconds:F3}s. Generate level must succeed to replace the saved scene.\n";
  if(p!=null) {
   status.text+=$"{p.status}: {p.diagnostic}\nDuration {p.duration:F3}s, {p.sampleRate} Hz, {p.channels} channels, {p.frames?.Length??0} windows, {p.onsets?.Length??0} onsets, {p.impacts?.Length??0} impact candidates. Profile {p.fingerprint}\n";
   if(config) {
    var copy=UnityEngine.Object.Instantiate(config);copy.analysisProfile=profile;copy.analysisSettings=settings;
    try {plan=MusicGameplayMapper.Build(copy);status.text+=plan.usedAnalysis?"Preview uses real stored analysis.":"BPMOnly preview: "+plan.fallbackReason;}
    finally {UnityEngine.Object.DestroyImmediate(copy);}
   }
  } else status.text+="No profile. Analysis and generation are explicit Editor actions; retries do not analyze audio.";
  timeline.Profile=p;timeline.Plan=plan;timeline.From=Math.Max(0,viewFrom.value);timeline.To=Math.Max(timeline.From+.1f,viewTo.value);timeline.MarkDirtyRepaint();
  var sceneMode=UnityEngine.Object.FindAnyObjectByType<ProceduralLevelMode>();
  timeline.Recipe=sceneMode && sceneMode.recipeAsset?sceneMode.recipeAsset.recipe:null;
  if(timeline.Recipe!=null && p!=null) {
   var saved=timeline.Recipe;
   string auditPath="TestResults/Intensity/Attempts_"+ProceduralLevelBaker.Hash(saved)+".json";
   if(saved.challenges!=null && (saved.challenges.attempts==null || saved.challenges.attempts.Length==0) && File.Exists(auditPath)) saved.challenges.attempts=JsonUtility.FromJson<ChallengeAttemptAudit>(File.ReadAllText(auditPath)).attempts;
   status.text+="\nSAVED RECIPE (may differ from preview until Generate succeeds):\n"+MusicalIntensityMetrics.Report(p,timeline.Recipe);
  }
  sectionRows=p==null || p.sections==null?new List<MusicSection>():p.sections.ToList();
  if(p!=null && p.impacts!=null) foreach(var impact in p.impacts) sectionRows.Add(new MusicSection {start=impact.time,end=Math.Min(p.duration,impact.time+impact.duration),kind=MusicSectionKind.Impact,confidence=impact.confidence,origin=MusicSectionOrigin.Automatic});
  sectionRows=sectionRows.OrderBy(s=>s.start).ToList();sections.itemsSource=sectionRows;sections.Rebuild();
 }
 void SelectTime(float time) {
  if(!profile) return;var data=sectionRows;
  for(int i=data.Count-1;i>=0;i--) if(time>=data[i].start && time<data[i].end) {sections.selectedIndex=i;Select(data[i]);return;}
 }
 void Select(MusicSection s) {
  kind.SetValueWithoutNotify(s.kind);from.SetValueWithoutNotify(s.start);to.SetValueWithoutNotify(s.end);confidence.SetValueWithoutNotify(s.confidence);
  var f=profile.profile.At((s.start+s.end)/2);
  details.text=$"{Title(s.kind)} — {s.origin}, confidence {s.confidence:F2}. Midpoint energy {f.energy:F3}, context {f.contextEnergy:F3}, trend {f.trend:F3}/s; bass/mid/treble {f.bass:F2}/{f.mid:F2}/{f.treble:F2}. Estimates do not recognize chorus/drop with certainty.";
 }
 void SaveManual() {
  if(!profile) throw new InvalidOperationException("Analyze/select a profile first.");
  if(from.value<0 || to.value>profile.profile.duration || to.value<=from.value || confidence.value<0 || confidence.value>1) throw new ArgumentException("Invalid correction times/confidence.");
  var p=JsonUtility.FromJson<MusicAnalysisProfile>(JsonUtility.ToJson(profile.profile));var list=p.sections.ToList();
  var corrected=new MusicSection {start=from.value,end=to.value,kind=(MusicSectionKind)kind.value,confidence=confidence.value,origin=MusicSectionOrigin.Manual};
  int prior=list.FindIndex(s=>s.origin==MusicSectionOrigin.Manual && Math.Abs(s.start-corrected.start)<.000001 && Math.Abs(s.end-corrected.end)<.000001);
  if(manualIntensity!=null && manualIntensity.value>=0) {
   if(manualIntensity.value>1 || float.IsNaN(manualIntensity.value) || float.IsInfinity(manualIntensity.value) || p.dynamics==null) throw new ArgumentException("Intensity must be 0..1 on an expressive profile.");
   var annotations=(p.dynamics.manual??Array.Empty<MusicalIntensityAnnotation>()).Where(a=>a.start!=corrected.start || a.end!=corrected.end).ToList();
   annotations.Add(new MusicalIntensityAnnotation {start=corrected.start,end=corrected.end,intensity=manualIntensity.value});p.dynamics.manual=annotations.ToArray();
  }
  if(prior>=0) list[prior]=corrected;else list.Add(corrected);p.sections=list.ToArray();p.fingerprint=p.ContentHash();
  if(!p.Validate(out string reason)) throw new InvalidOperationException(reason);
  profile=MusicAnalysisEditor.SaveProfile(p);AssignProfile();AssetDatabase.SaveAssets();Refresh();
 }
 void Verify() {
  var modes=UnityEngine.Object.FindObjectsByType<ProceduralLevelMode>(FindObjectsInactive.Include);
  var mode=modes.FirstOrDefault(m=>m.config==config && m.recipeAsset);
  if(!mode) throw new InvalidOperationException("Open a configured prototype scene first.");
  var r=mode.recipeAsset.recipe;var profileMotion=r.motion;
  var mastered=ProceduralValidator.Validate(r,profileMotion,true);var finish=ProceduralValidator.ValidateCompletion(r,profileMotion);
  if(!MusicGameplayMapper.ValidateStored(r.musicPlanning,out string why)) throw new InvalidOperationException(why);
  status.text=$"Finish={finish.success}; all NOVAS={mastered.success}, {mastered.collectedNovas}/{r.novas.Length}; seed={r.seed}; version={r.version}; analysis={(r.musicPlanning!=null && r.musicPlanning.usedAnalysis)}\n{mastered.message}";
 }
 public static string Title(MusicSectionKind kind)=>kind==MusicSectionKind.Impact?"Impact / DropCandidate":kind==MusicSectionKind.RisingEnergy?"RisingEnergy / BuildUpCandidate":kind==MusicSectionKind.LowEnergy?"LowEnergy / BreakdownCandidate":kind.ToString();
}
public sealed class AnalysisTimeline : VisualElement {
 public ProceduralRecipe Recipe;
 public MusicAnalysisProfile Profile;public MusicPlanningProfile Plan;public float From,To=42;public Action<float> Selected;
 public AnalysisTimeline() {
  generateVisualContent+=Draw;
  RegisterCallback<PointerDownEvent>(e=>Selected?.Invoke(From+(To-From)*Mathf.Clamp01(e.localPosition.x/Math.Max(1,contentRect.width))));
 }
 void Draw(MeshGenerationContext context) {
  if(Profile==null || Profile.frames==null || Profile.sections==null || Profile.onsets==null || To<=From) return;var p=context.painter2D;float width=contentRect.width,height=contentRect.height;if(width<2) return;
  float X(float t)=>(t-From)/(To-From)*width;
  foreach(var s in Profile.sections) {
   if(s.end<From || s.start>To) continue;
   Color color=s.kind==MusicSectionKind.LowEnergy?new Color(.2f,.4f,.7f):s.kind==MusicSectionKind.HighEnergy?new Color(1,.3f,.3f):s.kind==MusicSectionKind.RisingEnergy?new Color(.8f,.6f,.15f):new Color(.3f,.6f,.4f);
   if(s.origin==MusicSectionOrigin.Manual) color=Color.magenta;
   p.fillColor=color;p.BeginPath();p.MoveTo(new Vector2(Math.Max(0,X(s.start)),height-25));p.LineTo(new Vector2(Math.Min(width,X(s.end)),height-25));p.LineTo(new Vector2(Math.Min(width,X(s.end)),height));p.LineTo(new Vector2(Math.Max(0,X(s.start)),height));p.ClosePath();p.Fill();
  }
  if(Profile.impacts!=null) foreach(var impact in Profile.impacts) {
   if(impact.time+impact.duration<From || impact.time>To) continue;
   float a=Math.Max(0,X(impact.time)),b=Math.Min(width,X(impact.time+impact.duration));
   p.fillColor=Color.magenta;p.BeginPath();p.MoveTo(new Vector2(a,0));p.LineTo(new Vector2(b,0));p.LineTo(new Vector2(b,7));p.LineTo(new Vector2(a,7));p.ClosePath();p.Fill();
  }
  p.lineWidth=1;p.strokeColor=new Color(1,1,0,.25f);
  foreach(var o in Profile.onsets) if(o.time>=From && o.time<=To) {p.BeginPath();p.MoveTo(new Vector2(X(o.time),5));p.LineTo(new Vector2(X(o.time),height-30));p.Stroke();}
  p.lineWidth=2;p.strokeColor=Color.cyan;p.BeginPath();bool first=true;int step=Math.Max(1,Profile.frames.Length/1500);
  for(int i=0;i<Profile.frames.Length;i+=step) {var f=Profile.frames[i];if(f.time<From || f.time>To) continue;var point=new Vector2(X(f.time),height-30-f.energy*(height-40));if(first){p.MoveTo(point);first=false;}else p.LineTo(point);}p.Stroke();
  if(Plan!=null && Plan.usedAnalysis) {p.strokeColor=new Color(1,.55f,.1f);p.BeginPath();first=true;foreach(var f in Plan.windows) {if(f.time<From || f.time>To) continue;var point=new Vector2(X(f.time),height-30-f.obstacleDensity*(height-40));if(first){p.MoveTo(point);first=false;}else p.LineTo(point);}p.Stroke();}
  void Series(Color color,Func<int,float> value) {p.strokeColor=color;p.lineWidth=1.5f;p.BeginPath();bool begin=true;for(int i=0;i<Profile.frames.Length;i+=step) {float t=Profile.frames[i].time;if(t<From || t>To) continue;var point=new Vector2(X(t),height-30-Mathf.Clamp01(value(i))*(height-40));if(begin){p.MoveTo(point);begin=false;}else p.LineTo(point);}p.Stroke();}
  Series(Color.gray,i=>Profile.frames[i].rms);
  if(Profile.dynamics!=null) {Series(Color.green,i=>Profile.dynamics.frames[i].gameplayIntensity);Series(new Color(.3f,.7f,1,.5f),i=>Profile.dynamics.frames[i].normalizedEnergy);}
  if(Recipe!=null) {p.strokeColor=Color.red;p.lineWidth=2;foreach(var time in MusicalIntensityMetrics.Rows(Recipe)) if(time>=From && time<=To) {p.BeginPath();p.MoveTo(new Vector2(X((float)time),height-40));p.LineTo(new Vector2(X((float)time),height-10));p.Stroke();}}
 }
}
}
