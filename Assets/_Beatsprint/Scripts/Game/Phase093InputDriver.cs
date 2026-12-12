using System;using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;
namespace Beatsprint.Game {
[DefaultExecutionOrder(-400)]public sealed class Phase093InputDriver:MonoBehaviour {
 public Vector2 mouseDelta;public bool SupplyPhysicsState;Parkour.ParkourInput physicsInput;Key[] previous=Array.Empty<Key>();readonly System.Collections.Generic.Dictionary<string,System.Reflection.PropertyInfo> properties=new System.Collections.Generic.Dictionary<string,System.Reflection.PropertyInfo>();
 public Key[] keys=Array.Empty<Key>();Keyboard keyboard;Mouse mouse;InputSettings.UpdateMode oldMode;InputSettings.BackgroundBehavior oldBackground;readonly System.Collections.Generic.List<InputDevice> disabled=new System.Collections.Generic.List<InputDevice>();
#if UNITY_EDITOR
InputSettings.EditorInputBehaviorInPlayMode oldEditor;
#endif

 void Awake(){
#if UNITY_EDITOR
oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif

keyboard=InputSystem.AddDevice<Keyboard>("Phase093 test keyboard");mouse=InputSystem.AddDevice<Mouse>("Phase093 test mouse");oldMode=InputSystem.settings.updateMode;oldBackground=InputSystem.settings.backgroundBehavior;InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;}
 void Update(){keyboard.MakeCurrent();mouse.MakeCurrent();InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));var mouseState=new MouseState{delta=mouseDelta};InputSystem.QueueStateEvent(mouse,mouseState);InputSystem.Update();InputState.Change(keyboard,new KeyboardState(keys));InputState.Change(mouse,mouseState);keyboard.MakeCurrent();mouse.MakeCurrent();if(SupplyPhysicsState)Supply();previous=(Key[])keys.Clone();}
 void Set(string name,object value){if(!properties.TryGetValue(name,out var property)){property=typeof(Parkour.ParkourInput).GetProperty(name);properties.Add(name,property);}property.SetValue(physicsInput,value);}
 bool Held(Key key)=>Array.IndexOf(keys,key)>=0;bool Was(Key key)=>Array.IndexOf(previous,key)>=0;
 void Supply(){if(!physicsInput){physicsInput=UnityEngine.Object.FindAnyObjectByType<Parkour.ParkourInput>();if(physicsInput)physicsInput.enabled=false;}if(!physicsInput)return;
 Set("Move",Vector2.ClampMagnitude(new Vector2((Held(Key.D)?1:0)-(Held(Key.A)?1:0),(Held(Key.W)?1:0)-(Held(Key.S)?1:0)),1));Set("Look",mouseDelta);Set("Scroll",0f);Set("JumpHeld",Held(Key.Space));Set("JumpPressed",Held(Key.Space)&&!Was(Key.Space));Set("JumpReleased",!Held(Key.Space)&&Was(Key.Space));Set("CrouchHeld",Held(Key.C)||Held(Key.LeftCtrl));Set("CrouchPressed",(Held(Key.C)&&!Was(Key.C))||(Held(Key.LeftCtrl)&&!Was(Key.LeftCtrl)));Set("Sprint",Held(Key.LeftShift));Set("PausePressed",Held(Key.Escape)&&!Was(Key.Escape));Set("RestartPressed",Held(Key.R)&&!Was(Key.R));Set("InteractPressed",Held(Key.E)&&!Was(Key.E));}
 void OnDestroy(){if(physicsInput)physicsInput.enabled=true;
#if UNITY_EDITOR
InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;
#endif
foreach(var device in disabled)if(device.added)InputSystem.EnableDevice(device);InputSystem.settings.updateMode=oldMode;InputSystem.settings.backgroundBehavior=oldBackground;if(keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse.added)InputSystem.RemoveDevice(mouse);}
}
}
