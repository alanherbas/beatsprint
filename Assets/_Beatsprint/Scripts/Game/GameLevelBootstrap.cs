using System.Collections;
using Beatsprint.Parkour;
using UnityEngine;
namespace Beatsprint.Game {
[DefaultExecutionOrder(-1200)]public sealed class GameLevelBootstrap : MonoBehaviour {
 public GameContent content;public ParkourSession session;ScriptableObject[] owned;
 void OnDestroy(){if(owned!=null)foreach(var value in owned)if(value)Destroy(value);}
 void Awake(){session.enabled=session.motor.enabled=session.chase.enabled=session.progress.enabled=session.view.enabled=false;var feature=Object.FindAnyObjectByType<MusicFeatureProvider>();if(feature)feature.enabled=false;}
 IEnumerator Start(){var flow=GameFlowController.Ensure(content);if(flow.Current==null){flow.Practice(251106,60,.4f,true);yield break;}yield return null;
  var inventory=RuntimeParkourWorld.Build(session,content,flow.Current.recipe);var o=flow.Saves.Data.options;float sensitivityRatio=session.settings.sensitivityY/Mathf.Max(.001f,session.settings.sensitivityX);session.settings.sensitivityX=o.sensitivity;session.settings.sensitivityY=o.sensitivity*sensitivityRatio;var audio=session.motor.GetComponent<ParkourActionAudio>();audio.settings=Object.Instantiate(audio.settings);audio.settings.musicVolume=o.music;audio.settings.sfxVolume=o.sfx;audio.settings.rhythmFeedbackVolume*=o.sfx;audio.settings.uiVolume*=o.sfx;owned=new ScriptableObject[]{session.settings,session.progress.route.graph.recipeAsset,audio.settings};
  session.gameObject.AddComponent<GameSessionBridge>().Bind(session,inventory,content);session.gameObject.AddComponent<PlayerGameHud>().Bind(session,inventory);var arrival=session.gameObject.AddComponent<LevelArrivalPresentation>();session.InitialPresentation=()=>arrival.Show(session);session.enabled=session.motor.enabled=session.chase.enabled=session.progress.enabled=session.view.enabled=true;
  if(flow.Current.level&&flow.Current.level.theme){var theme=Object.FindAnyObjectByType<VisualThemeController>();if(theme)theme.TransitionTo(flow.Current.level.theme);}
  if(flow.Current.level&&flow.Current.level.continuousTutorial){var tutorial=session.gameObject.AddComponent<TutorialProgress>();tutorial.Bind(session);session.gameObject.AddComponent<TutorialPopup>().Bind(session);}
  PearlEnvironment.Apply();BunnybotPresentation.Install(session);MusicalArchitecture.Build(session,flow.Current.recipe);SculptedWorldPresentation.Build(session,flow.Current.recipe);session.gameObject.AddComponent<MusicalArtDirection>();FinalWorldPresentation.Build(session,flow.Current.recipe);session.gameObject.AddComponent<NovaAuraPresentation>();flow.CompleteLevelPresentation(); // Original only. Existing cosmetic ownership remains saved for the later skin review.
 }
}
}
