using UnityEngine;
namespace Beatsprint {
// Authoring anchor only. Runtime movement/collection remains owned by existing components.
[DisallowMultipleComponent]
public sealed class TrackPlacement : MonoBehaviour {
 [SerializeField] TrackRoute route;
 [SerializeField, Min(0)] float distance;
 [SerializeField, Range(-1,1)] int lane;
 [SerializeField] float lateralOffset, height;
 [SerializeField] Vector3 localEuler;
 public float Distance => distance;
 public void RebindDistance(TrackRoute value,float s) { route=value; distance=s; Apply(); }
 public void Configure(TrackRoute value,float s,int laneIndex,float lateral,float y,Vector3 rotation) {
  route=value; distance=s; lane=Mathf.Clamp(laneIndex,-1,1); lateralOffset=lateral; height=y; localEuler=rotation;
 }
 [ContextMenu("Apply Track Placement")]
 public void Apply() {
  if(!route) { Debug.LogError("BEATSPRINT: TrackPlacement needs a route.",this); return; }
  var frame=route.Evaluate(distance);
  transform.SetPositionAndRotation(frame.At(lane*route.LaneSpacing+lateralOffset,height),
   frame.Rotation*Quaternion.Euler(localEuler));
 }
}}

