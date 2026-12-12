using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum ParkourMusicGeneration { BPMOnly,MusicAware }
[CreateAssetMenu(menuName="Beatsprint/Parkour/3D World Config")]
public sealed class ParkourWorldConfig : ScriptableObject {
 public bool useCalibratedTiming=true;public bool targetFullSong=true;public ParkourTimingTuning timing=new ParkourTimingTuning();
 [Tooltip("New packaged Legacy generation only: reserve the unchanged final pad while selecting modules. Existing recipes are preserved.")]
 public bool reserveFinalApproach;
 public int seed=251106;public bool useRandomSeed;
 public ParkourMusicGeneration musicMode=ParkourMusicGeneration.MusicAware;
 public MusicTrackData track;public MusicAnalysisProfileAsset analysisProfile;public ParkourModuleDefinition[] catalog;
 [Range(20,900)]public float targetDurationSeconds=185.173f;
 [Range(0,1)]public float difficulty=.55f;
 [Header("Phase 09.1 — geometry, only on explicit new generation")]
 public bool enableVerticalGeometry=true;
 public ParkourVerticalTuning vertical=new ParkourVerticalTuning();
 [Range(.15f,.8f)]public float runPressureBlend=.4f;
 [Range(.5f,5)]public float manoeuvreBudget=3.5f;
 [Range(.5f,1.5f)]public float moduleDensity=1;
 [Range(4,32)]public int phraseBeats=16;
 [Range(12,320)]public int maximumModules=120;
 [Range(1,24)]public int maximumAttempts=12;
 [Range(2,10)]public int checkpointEveryModules=4;
 [Range(1,4)]public float maximumNovaSpacing=3.5f;
 public bool enableChase=true;
 [Range(.5f,4.5f)]public float baseChaseSpeed=2.8f;
 [Range(.35f,.9f)]public float chasePressure=.65f;
 [Range(0,8)]public float chaseGraceSeconds=3;
 [Range(12,40)]public float initialLeadDistance=22,checkpointLeadDistance=24;
 [Tooltip("Extra estimated arrival time reserved for looking/adjusting per module.")]
 [Range(.2f,2)]public float sectionGraceSeconds=.8f;
 public bool guaranteeEnabledModuleVariety=true;
 [Header("Phase 07 — explicit generation; legacy recipes remain available")]
 public bool enableAdvancedParkour=true,enableMusicDeadline=true;
 public AdvancedParkourSettings advancedSettings;
 public ChasePressureSettings chasePressureSettings;
 [Range(.5f,2)]public float chaseDifficultyMultiplier=1.25f;
 public ParkourSkillProfile skillProfile=ParkourSkillProfile.Normal;
 [Range(0,15)]public float deadlineGraceSeconds=5;
 [Range(0,20)]public float deadlineReserveSeconds=5;
 void ValidateAdvanced(){if(!Finite(chaseDifficultyMultiplier)||chaseDifficultyMultiplier<.5f||chaseDifficultyMultiplier>2||!Finite(deadlineGraceSeconds)||deadlineGraceSeconds<0||deadlineGraceSeconds>15||!Finite(deadlineReserveSeconds)||deadlineReserveSeconds<0||deadlineReserveSeconds>20||enableAdvancedParkour&&!advancedSettings)throw new System.ArgumentException("Invalid Phase07 deadline/advanced configuration.");}
 public void Validate(){if(useCalibratedTiming){if(timing==null)throw new System.ArgumentException("Missing timing tuning.");timing.Validate();}if(enableVerticalGeometry&&vertical==null)throw new System.ArgumentException("Vertical geometry tuning is missing.");if(!Finite(runPressureBlend)||runPressureBlend<.15f||runPressureBlend>.8f||!Finite(manoeuvreBudget)||manoeuvreBudget<.5f||manoeuvreBudget>5)throw new System.ArgumentException("Invalid run pressure budget.");ValidateAdvanced();if(catalog==null||catalog.Length==0||!Finite(targetDurationSeconds)||targetDurationSeconds<20||targetDurationSeconds>900||maximumModules<4||maximumModules>320||maximumAttempts<1||maximumAttempts>24)throw new System.ArgumentException("Incomplete/out-of-budget procedural parkour config.");if(!track||!track.IsValid)throw new System.ArgumentException("A valid manual BPM track is required (audio optional).");if(!Finite(moduleDensity)||moduleDensity<.5f||moduleDensity>1.5f||!Finite(difficulty)||difficulty<0||difficulty>1||phraseBeats<4||checkpointEveryModules<2||!Finite(maximumNovaSpacing)||maximumNovaSpacing<1||maximumNovaSpacing>4||!Finite(baseChaseSpeed)||baseChaseSpeed<.5f||baseChaseSpeed>4.5f||!Finite(chasePressure)||chasePressure<.35f||chasePressure>.9f||!Finite(chaseGraceSeconds)||chaseGraceSeconds<0||!Finite(initialLeadDistance)||initialLeadDistance<5||!Finite(checkpointLeadDistance)||checkpointLeadDistance<5||!Finite(sectionGraceSeconds)||sectionGraceSeconds<.2f)throw new System.ArgumentException("Invalid parkour timing/density/chase ranges.");}
 static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value);
}
}
