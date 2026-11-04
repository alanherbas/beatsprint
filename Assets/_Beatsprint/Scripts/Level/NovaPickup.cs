using UnityEngine;
namespace Beatsprint {
public sealed class NovaPickup : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 public void Configure(PrototypeRun owner) { run=owner; }
 void Update() { if(run && run.IsRunning) transform.Rotate(0,100*Time.deltaTime,0,Space.World); }
 Quaternion restingRotation; bool capturedRotation;
 void OnEnable() { if(!capturedRotation) { restingRotation=transform.rotation; capturedRotation=true; } transform.rotation=restingRotation; }
 void OnTriggerEnter(Collider other) {
  if(!run || !run.IsRunning || !other.GetComponent<RunnerMotor>()) return;
  run.Collect(); gameObject.SetActive(false);
 }
}}
