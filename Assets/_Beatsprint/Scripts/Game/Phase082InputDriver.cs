using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Game {
// Explicit standalone verification fixture. Feeds New Input System before ParkourInput.Update.
[DefaultExecutionOrder(-400)]public sealed class Phase082InputDriver : MonoBehaviour {
 public Key[] keys=System.Array.Empty<Key>();public Vector2 mouseDelta;
 Keyboard keyboard;Mouse mouse;InputSettings.UpdateMode oldMode;InputSettings.BackgroundBehavior oldBackground;
 void Awake(){if(!Phase082StandaloneVerification.Enabled){enabled=false;return;}keyboard=InputSystem.AddDevice<Keyboard>("Phase082 fixture keyboard");mouse=InputSystem.AddDevice<Mouse>("Phase082 fixture mouse");oldMode=InputSystem.settings.updateMode;oldBackground=InputSystem.settings.backgroundBehavior;InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;}
 void Update(){var keyState=new KeyboardState(keys);var mouseState=new MouseState{delta=mouseDelta};mouseDelta=Vector2.zero;if(!keyboard.enabled)InputSystem.EnableDevice(keyboard);if(!mouse.enabled)InputSystem.EnableDevice(mouse);InputSystem.QueueStateEvent(keyboard,keyState);InputSystem.QueueStateEvent(mouse,mouseState);InputSystem.Update();
  // Hidden-player focus/device resync may overwrite queued synthetic states.
  // Feed the test devices immediately before the ordinary ParkourInput polls.
  // Production controls and the tutorial action detector remain unmodified.
  InputState.Change(keyboard,keyState);InputState.Change(mouse,mouseState);keyboard.MakeCurrent();mouse.MakeCurrent();}
 void OnDestroy(){if(keyboard==null)return;InputSystem.settings.updateMode=oldMode;InputSystem.settings.backgroundBehavior=oldBackground;if(keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse.added)InputSystem.RemoveDevice(mouse);}
}
}
