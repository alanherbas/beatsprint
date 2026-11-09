#if UNITY_EDITOR
using System;
using UnityEngine;
namespace Beatsprint.Tests {
[DefaultExecutionOrder(20000)]
public sealed class VisualPlayProbe : MonoBehaviour {
 public Action Tick;
 void LateUpdate() { Tick?.Invoke(); }
}}
#endif
