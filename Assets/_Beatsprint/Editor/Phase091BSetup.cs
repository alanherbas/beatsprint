using System;
using System.IO;
using System.Linq;
using UnityEditor;
using Beatsprint.Parkour.Generation;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase091BSetup {
 public const string Scene="Assets/_Beatsprint/Scenes/Parkour_Integrity_Test.unity";
 public static void Bake(){Directory.CreateDirectory("Assets/_Beatsprint/ParkourIntegrity");AssetDatabase.Refresh();const string path="Assets/_Beatsprint/ParkourIntegrity/IntegrityConfig.asset";var c=AssetDatabase.LoadAssetAtPath<ParkourWorldConfig>(path);if(!c){c=UnityEngine.Object.Instantiate(Phase091Setup.Install());AssetDatabase.CreateAsset(c,path);}var kinds=Phase091Demo.Course.ToList();kinds.Insert(kinds.IndexOf(ParkourModuleKind.WallRunLeft),ParkourModuleKind.AdvancedParkourCombination);var r=Phase091Demo.Sequence(c,kinds.ToArray());ParkourWorldBaker.Bake(c,Scene,r);Directory.CreateDirectory("TestResults/Phase091B");File.WriteAllText("TestResults/Phase091B/Scene.txt",r.fingerprint+"\n"+r.validation.diagnostic);}
}
}
