using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;
namespace Beatsprint.Editor {
[CustomEditor(typeof(ProceduralLevelMode))]
public sealed class ProceduralLevelModeEditor : UnityEditor.Editor {
 public override VisualElement CreateInspectorGUI() {
  var root=new VisualElement();var mode=(ProceduralLevelMode)target;
  foreach(string name in new[]{"mode","config","recipeAsset"}) root.Add(new PropertyField(serializedObject.FindProperty(name)));
  var music=new EnumField("Procedural music",mode.MusicMode);
  music.RegisterValueChangedCallback(e=>{var config=mode.config?mode.config:ProceduralLevelBaker.Config();Undo.RecordObject(config,"Music planning mode");config.musicMode=(ProceduralMusicMode)e.newValue;EditorUtility.SetDirty(config);});root.Add(music);
  root.Add(new Button(MusicAnalysisDebugWindow.Open){text="Open music analysis / timeline"});
  var stats=new Label();stats.style.whiteSpace=WhiteSpace.Normal;root.Add(stats);
  void Refresh() {
   if(!mode) return;var r=mode.recipeAsset?mode.recipeAsset.recipe:null;
   stats.text=r==null?"Generate a recipe before selecting ProceduralPrototype.":
    $"Seed: {r.seed} | Algorithm: {r.version}\nSegments: {r.segments.Length} | Turns: {r.segments.Count(s=>s.kind!=TrackPieceKind.Straight)}\nObstacles: {r.hazards.Length} | NOVAS: {r.novas.Length}\nTarget: {r.duration:F2}s | Validated: {r.validation.simulatedSeconds:F2}s | Play: {mode.ActualDurationSeconds:F2}s\nValidation: {r.validation.message}\nMusic: {(r.musicPlanning!=null && r.musicPlanning.usedAnalysis?"MusicAware (stored analysis)":"BPMOnly")} | {(r.musicPlanning==null?"Legacy recipe":r.musicPlanning.fallbackReason)}";
  }
  root.Add(new Button(()=>{Selection.activeObject=mode.config?mode.config:ProceduralLevelBaker.Config();}){text="Edit seed and configuration"});
  root.Add(new Button(()=>{serializedObject.ApplyModifiedProperties();ProceduralLevelBaker.Generate(false,false,null,mode.config);}){text="Regenerate SAME seed"});
  root.Add(new Button(()=>{serializedObject.ApplyModifiedProperties();ProceduralLevelBaker.Generate(true,false,null,mode.config);}){text="Generate NEW seed"});
  root.Add(new Button(()=>{if(UnityEngine.Application.isPlaying) return;serializedObject.ApplyModifiedProperties();mode.Apply();EditorUtility.SetDirty(mode);EditorSceneManager.MarkSceneDirty(mode.gameObject.scene);Refresh();}){text="Preview selected mode (save scene afterwards)"});
  Refresh();root.schedule.Execute(Refresh).Every(500);return root;
 }
}
}
