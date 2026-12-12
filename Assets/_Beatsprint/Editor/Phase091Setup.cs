using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase091Setup {
 public const string Root="Assets/_Beatsprint/ParkourVertical";
 public const string DemoScene="Assets/_Beatsprint/Scenes/Parkour_Vertical_Demo.unity";
 public static ParkourWorldConfig Install(){
  Directory.CreateDirectory(Root+"/Modules");AssetDatabase.Refresh();var source=ParkourGraphBootstrap.Config();
  var modules=source.catalog.Where(d=>d).ToList();
  foreach(ParkourModuleKind kind in Enum.GetValues(typeof(ParkourModuleKind))){if(!ParkourVerticalTuning.IsVertical(kind)||modules.Any(d=>d.kind==kind))continue;
   string path=Root+"/Modules/"+kind+".asset";var d=AssetDatabase.LoadAssetAtPath<ParkourModuleDefinition>(path);
   if(!d){d=ScriptableObject.CreateInstance<ParkourModuleDefinition>();d.identifier="parkour.v4."+kind;d.kind=kind;d.selectionWeight=1;d.width=5;d.length=18;d.rise=.6f;d.requiredCapabilities=ParkourCapabilities.Walk|ParkourCapabilities.Jump;if(kind==ParkourModuleKind.CombinedVerticalParkour)d.requiredCapabilities|=ParkourCapabilities.Climb;if(kind==ParkourModuleKind.VerticalBranch)d.requiredCapabilities|=ParkourCapabilities.ChooseBranch;AssetDatabase.CreateAsset(d,path);}modules.Add(d);
  }
  source.catalog=modules.ToArray();source.enableVerticalGeometry=true;EditorUtility.SetDirty(source);  var content=Resources.Load<Beatsprint.Game.GameContent>("GameContent");
  if(content&&content.catalog&&content.catalog.generator){var game=content.catalog.generator;game.catalog=game.catalog.Where(d=>d).Concat(modules.Where(d=>ParkourVerticalTuning.IsVertical(d.kind)&&!game.catalog.Any(old=>old&&old.kind==d.kind))).ToArray();game.enableVerticalGeometry=true;EditorUtility.SetDirty(game);}
  string configPath=Root+"/VerticalDemoConfig.asset";var c=AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(configPath);
  if(!c){c=UnityEngine.Object.Instantiate(source);c.seed=910134;c.targetDurationSeconds=125;c.difficulty=.65f;c.guaranteeEnabledModuleVariety=true;AssetDatabase.CreateAsset(c,configPath);}
  AssetDatabase.SaveAssets();return c;
 }
 [MenuItem("Tools/Beatsprint/Phase 09.1/Install vertical catalogue")]
 public static void InstallMenu(){Install();}
 [MenuItem("Tools/Beatsprint/Phase 09.1/Bake vertical demo")]
 public static void Demo(){var c=Install();ParkourWorldBaker.Bake(c,DemoScene);}
 [MenuItem("Tools/Beatsprint/Phase 09.1/Run geometry checks")]
 public static void Checks(){Phase091Checks.Batch();}
}
public static class Phase091Checks {
 static void Need(bool value,string message){if(!value)throw new InvalidOperationException(message);}
 public static void Batch(){
  var c=Phase091Setup.Install();var movement=AssetDatabase.LoadAssetAtPath<ParkourSettings>(ParkourPrototypeBuilder.SettingsPath);
  Directory.CreateDirectory("TestResults/Phase091");var text=new StringBuilder();int passed=0;
  foreach(var d in c.catalog.Where(d=>ParkourVerticalTuning.IsVertical(d.kind)||d.kind==ParkourModuleKind.SlideTunnel))foreach(float difficulty in new[]{.15f,.65f,.95f}){
   var r=Empty(c,movement);var entry=ParkourModuleGeometry.Build(r,c.catalog.First(x=>x.kind==ParkourModuleKind.WideStraight).Snapshot(),Vector3.zero,Quaternion.identity,-1);var s=d.Snapshot();c.vertical.Apply(s,difficulty,.6f);
   try {var module=ParkourModuleGeometry.Build(r,s,entry.exitPosition,entry.exitRotation,entry.exit);var final=ParkourModuleGeometry.Build(r,c.catalog.First(x=>x.kind==ParkourModuleKind.WideStraight).Snapshot(),module.exitPosition,module.exitRotation,module.exit);
    foreach(var m in r.segments){m.expectedDuration=ParkourGraphWitness.EstimateModule(r,m)+.8f;r.expectedDuration+=m.expectedDuration;}
    ParkourGraphWitness.Populate(r,3.5f);r.advanced.budget=ParkourTimePlanning.Evaluate(r,c);r.advanced.budget.enabled=false;r.validation=ParkourGraphValidator.Validate(r);
    text.AppendLine(d.kind+","+difficulty+","+r.validation.Success+","+r.validation.diagnostic);Need(r.validation.Success,d.kind+" "+difficulty+": "+r.validation.diagnostic);passed++;
   }catch(Exception e){text.AppendLine("FAIL "+e.Message);File.WriteAllText("TestResults/Phase091/Modules.csv",text.ToString());throw;}
  }
  File.WriteAllText("TestResults/Phase091/Modules.csv",text.ToString());Debug.Log("PASS Phase091 isolated modules "+passed);
 }
 public static ParkourGraphRecipe Empty(ParkourWorldConfig c,ParkourSettings movement)=>new ParkourGraphRecipe{motion=ParkourTraversalProfile.From(movement),initialLead=30,chasePressure=.65f,chaseSpeed=2.8f,chaseGrace=3,advanced=new AdvancedParkourRecipe{capabilities=AdvancedTraversalSnapshot.From(c.advancedSettings)},phase071=new Phase071RecipeData()};
}
}
