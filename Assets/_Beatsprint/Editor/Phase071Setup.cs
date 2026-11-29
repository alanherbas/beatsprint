using Beatsprint.Parkour;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase071Setup {
 public const string PressurePath=ParkourGraphBootstrap.Root+"/ChasePressureSettings.asset";
 [MenuItem("Tools/Beatsprint/Phase 07.1/Configure and Generate")]
 public static void Build(){var config=ParkourGraphBootstrap.Config();var pressure=AssetDatabase.LoadAssetAtPath<ChasePressureSettings>(PressurePath);if(!pressure){pressure=ScriptableObject.CreateInstance<ChasePressureSettings>();AssetDatabase.CreateAsset(pressure,PressurePath);}config.chasePressureSettings=pressure;EditorUtility.SetDirty(config);Phase07Setup.Build();}
}
}
