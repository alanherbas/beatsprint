using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourTriggerKind { Death,Finish }
public sealed class ParkourTrigger : MonoBehaviour {
 public ParkourSession session;public ParkourTriggerKind kind;
 void OnTriggerEnter(Collider other) {if(!session || !other.GetComponentInParent<ParkourMotor>()) return;if(kind==ParkourTriggerKind.Death) session.Die(name);else if(session.finishDetector)session.finishDetector.ObserveTrigger();else session.Win();}
 void OnTriggerStay(Collider other) {if(kind==ParkourTriggerKind.Finish && session && other.GetComponentInParent<ParkourMotor>()){if(session.finishDetector)session.finishDetector.ObserveTrigger();else session.Win();}}
}
}
