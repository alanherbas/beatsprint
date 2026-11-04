#if UNITY_EDITOR
using System;
using UnityEngine;
namespace Beatsprint.Tests {
// Runtime-only test driver. Never stored in a scene or included in a player build.
[DefaultExecutionOrder(-200)]
public sealed class TrackTurnPlayDriver : MonoBehaviour {
 public Action Tick,BeforeUpdate;
 void Update() { BeforeUpdate?.Invoke(); }
 void LateUpdate() { Tick?.Invoke(); }
}}
#endif