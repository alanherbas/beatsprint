using UnityEditor;using UnityEditor.SceneManagement;
namespace Beatsprint.Editor {
[InitializeOnLoad]public static class PolishCalibrationMenu {
 const string Flag="Beatsprint.OpenCalibration";
 static PolishCalibrationMenu(){EditorApplication.update+=()=>{if(!SessionState.GetBool(Flag,false)||!EditorApplication.isPlaying)return;var flow=Game.GameFlowController.Instance;if(!flow||flow.Busy)return;var screen=flow.GetComponent<Game.MusicCalibrationScreen>();if(!screen)return;SessionState.SetBool(Flag,false);screen.Open();};}
 [MenuItem("Beatsprint/Audio/Calibrar música (F8 en Play Mode)")]
 public static void Open(){if(EditorApplication.isPlaying){var flow=Game.GameFlowController.Instance;if(flow)flow.GetComponent<Game.MusicCalibrationScreen>().Open();return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene("Assets/_Beatsprint/Scenes/Beatsprint_Main.unity");SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();}
}
}
