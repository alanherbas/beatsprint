using UnityEngine;
namespace Beatsprint.Parkour {
public enum ParkourTriggerKind { Death,Finish }
public sealed class ParkourTrigger : MonoBehaviour {
 public ParkourSession session;public ParkourTriggerKind kind;
 void OnTriggerEnter(Collider other) {if(!session || !other.GetComponentInParent<ParkourMotor>()) return;if(kind==ParkourTriggerKind.Death) session.Die(name);else session.Win();}
 void OnTriggerStay(Collider other) {if(kind==ParkourTriggerKind.Finish && session && other.GetComponentInParent<ParkourMotor>()) session.Win();}
}
}
