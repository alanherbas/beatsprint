using System.IO;
using System.Linq;
using Beatsprint.Game;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase08LegacyBake {
 [MenuItem("Tools/Beatsprint/Phase 08/Bake Explicit Development Recipes")]
 public static void Bake(){var content=Resources.Load<GameContent>("GameContent");Directory.CreateDirectory(Phase08Setup.Root+"/DevelopmentRecipes");AssetDatabase.Refresh();foreach(var l in content.catalog.legacy){var c=Object.Instantiate(content.catalog.generator);c.track=content.catalog.developmentTrack;c.analysisProfile=content.catalog.developmentAnalysis;c.targetDurationSeconds=l.duration;c.difficulty=l.difficulty;c.catalog=c.catalog.Where(d=>l.modules.Contains(d.kind)).ToArray();var r=ParkourGraphPlanner.Generate(c,content.movement,l.seed);r.configSnapshot+="|game-rules-v1:"+l.chaseBlend.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+":"+l.manoeuvreBudget.ToString("R",System.Globalization.CultureInfo.InvariantCulture);r.fingerprint=r.ContentHash();string path=Phase08Setup.Root+"/DevelopmentRecipes/"+l.id+"_PREVIEW_"+r.fingerprint.Substring(0,16)+".asset";var asset=AssetDatabase.LoadAssetAtPath<ParkourGraphRecipeAsset>(path);if(!asset){asset=ScriptableObject.CreateInstance<ParkourGraphRecipeAsset>();asset.recipe=r;AssetDatabase.CreateAsset(asset,path);}l.developmentRecipe=asset;EditorUtility.SetDirty(l);}AssetDatabase.SaveAssets();Debug.Log("PASS 15 explicit development recipes baked; official music remains unassigned.");}
}
}
