using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ParkourCheckpoint : MonoBehaviour {
 public int index;public Transform safeSpawn;public float routeDistance;public ParkourSession session;
 void OnTriggerEnter(Collider other) {if(other.GetComponentInParent<ParkourMotor>()) session.Activate(this);}
}
}
