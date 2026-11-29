using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint.Parkour {
[DefaultExecutionOrder(-300)]
public sealed class ParkourInput : MonoBehaviour {
 public Vector2 Move {get;private set;}
 public Vector2 Look {get;private set;}
 public float Scroll {get;private set;}
 public bool JumpPressed {get;private set;} public bool JumpReleased {get;private set;} public bool JumpHeld {get;private set;}
 public bool CrouchPressed {get;private set;} public bool CrouchHeld {get;private set;} public bool Sprint {get;private set;}
 public bool PausePressed {get;private set;} public bool RestartPressed {get;private set;}
 public bool InteractPressed {get;private set;}
 void Update() {
  var k=Keyboard.current;var m=Mouse.current;
  Move=k==null?Vector2.zero:Vector2.ClampMagnitude(new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)),1);
  Look=m==null?Vector2.zero:m.delta.ReadValue();Scroll=m==null?0:m.scroll.ReadValue().y;
  JumpPressed=k!=null&&k.spaceKey.wasPressedThisFrame;JumpReleased=k!=null&&k.spaceKey.wasReleasedThisFrame;JumpHeld=k!=null&&k.spaceKey.isPressed;
  CrouchPressed=k!=null&&(k.cKey.wasPressedThisFrame||k.leftCtrlKey.wasPressedThisFrame);
  CrouchHeld=k!=null&&(k.cKey.isPressed||k.leftCtrlKey.isPressed);Sprint=k!=null&&(k.leftShiftKey.isPressed||k.rightShiftKey.isPressed);
  PausePressed=k!=null&&k.escapeKey.wasPressedThisFrame;RestartPressed=k!=null&&k.rKey.wasPressedThisFrame;
  InteractPressed=k!=null&&k.eKey.wasPressedThisFrame;
 }
}
}
