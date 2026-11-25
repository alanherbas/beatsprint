using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
// Batch tests only. Never serialized into a scene, clip, mixer or AudioSource.
[InitializeOnLoad] public static class AutomatedAudioSilence {
 const string Flag="Beatsprint.AutomatedSilentAudio";
 static AutomatedAudioSilence() {
  EditorApplication.playModeStateChanged+=state=> {
   if(!SessionState.GetBool(Flag,false)) return;
   if(state==PlayModeStateChange.EnteredPlayMode) {SessionState.SetFloat(Flag+"Previous",AudioListener.volume);AudioListener.volume=0;}
   if(state==PlayModeStateChange.ExitingPlayMode) AudioListener.volume=SessionState.GetFloat(Flag+"Previous",1);
  };
 }
 public static void EnableForBatch() {SessionState.SetBool(Flag,true);}
}
}
