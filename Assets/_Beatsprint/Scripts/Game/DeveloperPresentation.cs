using UnityEngine;
using UnityEngine.InputSystem;
namespace Beatsprint.Game {
public sealed class DeveloperPresentation : MonoBehaviour {
 public static bool Visible {get;private set;}
 void Awake(){Visible=false;}
 void Update(){if(Debug.isDebugBuild&&Keyboard.current!=null&&Keyboard.current.f3Key.wasPressedThisFrame)Visible=!Visible;}
}
}
