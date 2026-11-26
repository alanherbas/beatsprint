using System;
using System.IO;
using System.Linq;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase061Polish {
 public const float ChaseMultiplier=1.25f;
 public static ParkourGraphValidation CheckChase(ParkourGraphRecipe recipe){var effective=JsonUtility.FromJson<ParkourGraphRecipe>(JsonUtility.ToJson(recipe));effective.chaseSpeed*=ChaseMultiplier;effective.chasePressure*=ChaseMultiplier;var result=ParkourGraphValidator.Validate(effective);if(!result.Success)throw new InvalidOperationException("Faster chase rejected: "+result.diagnostic);return result;}
 [MenuItem("Tools/Beatsprint/Phase 06.1/Apply Coin and Chase Polish")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play before setup.");for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits first.");
  var scene=EditorSceneManager.OpenScene(ParkourWorldBaker.ScenePath);var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();var recipe=session.progress.route.graph.Data;var validation=CheckChase(recipe);
  string dir="Backups/Phase061_Polish/Editor_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");Directory.CreateDirectory(dir);File.Copy(ParkourWorldBaker.ScenePath,dir+"/Parkour_Procedural.unity");
  var visual=ParkourNovaVisualAuthor.Settings();visual.novaCameraFacingMode=NovaCameraFacingMode.SpinYaw;visual.novaRotationSpeed=45;visual.novaScaleBreathAmplitude=.065f;visual.novaScaleBreathPeriodSeconds=2.8f;
  foreach(var coin in UnityEngine.Object.FindObjectsByType<ParkourNovaVisual>())if(coin.model)coin.model.localRotation=Quaternion.Euler(0,coin.id*23,0);
  session.settings.chaseDifficultyMultiplier=ChaseMultiplier;EditorUtility.SetDirty(visual);EditorUtility.SetDirty(session.settings);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
  Directory.CreateDirectory("TestResults/Phase061");File.WriteAllText("TestResults/Phase061/PolishSetup.txt",$"PASS same phase/recipe {recipe.fingerprint}; chase pace +25%, effective cap {session.settings.baseChaseSpeed*ChaseMultiplier:F2}m/s, original initial lead/countdown/grace unchanged. Full-reward conservative validation minimum lead {validation.minimumLead:F2}m. NOVAS SpinYaw 45deg/s, scale breath +/-6.5% / 2.8s; collection roots/colliders unchanged.\n");
 }
 public static void ApplyAndPlay(){Apply();SessionState.SetBool(Phase061PolishProbe.Flag,true);ParkourGraphPlayChecks.StableApproachBatch();}
}
[InitializeOnLoad]public static class Phase061PolishProbe {
 public const string Flag="Beatsprint.Phase061.PolishProbe";static ParkourSession session;static ParkourNovaVisual sample;static Vector3 root,pauseScale;static Quaternion pauseRotation;static float smallest,largest;static bool sawPause,wasPaused;static string failure;
 static Phase061PolishProbe(){EditorApplication.playModeStateChanged+=Changed;EditorApplication.update+=Tick;}
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool(Flag,false))return;
  if(state==PlayModeStateChange.EnteredPlayMode){session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();sample=UnityEngine.Object.FindObjectsByType<ParkourNovaVisual>().OrderBy(v=>v.id).Last();root=sample.transform.position;smallest=float.MaxValue;largest=0;sawPause=wasPaused=false;failure=null;session.Finished+=Finished;}
  if(state==PlayModeStateChange.ExitingPlayMode){if(session)session.Finished-=Finished;SessionState.SetBool(Flag,false);}
 }
 static void Tick(){if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying||!sample||!session||(!session.ControlsAllowed&&!session.Paused))return;try{
  if(sample.transform.position!=root||sample.transform.localScale!=Vector3.one||Mathf.Abs(sample.GetComponent<SphereCollider>().radius-.55f)>.0001f)throw new Exception("Visual bounce moved/scaled pickup root or collider");
  if(Vector3.Dot(sample.model.up,Vector3.up)<.9999f)throw new Exception("NOVA rotates out of its vertical spin axis");
  if(session.Paused){if(wasPaused&&(sample.model.localScale!=pauseScale||Quaternion.Angle(sample.model.rotation,pauseRotation)>.001f))throw new Exception("Coin animation advanced during pause");pauseScale=sample.model.localScale;pauseRotation=sample.model.rotation;sawPause=wasPaused=true;}else{wasPaused=false;if(session.ControlsAllowed&&sample.gameObject.activeInHierarchy){smallest=Mathf.Min(smallest,sample.model.localScale.x);largest=Mathf.Max(largest,sample.model.localScale.x);}}
 }catch(Exception e){failure=e.Message;Debug.LogError(failure);}}
 static void Finished(){bool pass=failure==null&&sawPause&&largest/smallest>1.12f&&Mathf.Abs(session.settings.chaseDifficultyMultiplier-Phase061Polish.ChaseMultiplier)<.001f;File.WriteAllText("TestResults/Phase061/PolishPlay.txt",$"{(pass?"PASS":"FAIL")} continuous course probe: vertical-axis planet spin; rendered scale x={smallest:F4}..{largest:F4}; slow bounded breath; root/trigger unchanged; pause frozen={sawPause}; chase multiplier={session.settings.chaseDifficultyMultiplier:F2}. {failure}\n");if(!pass)Debug.LogError("Coin/chase polish probe failed.");}
}
}
