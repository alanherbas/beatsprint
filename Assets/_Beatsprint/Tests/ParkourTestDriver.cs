#if UNITY_EDITOR
using System;
using UnityEngine;
namespace Beatsprint.Tests {
[DefaultExecutionOrder(-400)]
public sealed class ParkourTestDriver : MonoBehaviour {
 public Action BeforeUpdate,AfterUpdate;
 void Update()=>BeforeUpdate?.Invoke();
 void LateUpdate()=>AfterUpdate?.Invoke();
}
}
#endif
