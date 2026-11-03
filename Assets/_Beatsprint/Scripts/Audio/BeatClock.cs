using UnityEngine;
namespace Beatsprint {
public sealed class BeatClock : MonoBehaviour {
 [SerializeField] PrototypeRun run;
 [SerializeField, Min(30)] float bpm=120;
 [SerializeField, Min(0)] float phaseOffsetSeconds;
 public float Elapsed { get; private set; }
 public float Pulse => Elapsed<phaseOffsetSeconds ? 0 : Mathf.Exp(-8*Mathf.Repeat((Elapsed-phaseOffsetSeconds)*bpm/60,1));
 public void Configure(PrototypeRun owner,float tempo,float offset) { run=owner; bpm=tempo; phaseOffsetSeconds=offset; }
 public void ResetClock() { Elapsed=0; }
 void Update() { if(run && run.IsRunning) Elapsed+=Time.deltaTime; }
}}
