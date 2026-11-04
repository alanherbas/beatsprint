using UnityEngine;
namespace Beatsprint {
public sealed class FinishGate : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 public void Configure(PrototypeRun owner) { run=owner; }
 void OnTriggerEnter(Collider other) { if(run && other.GetComponent<RunnerMotor>()) run.Win(); }
}}
