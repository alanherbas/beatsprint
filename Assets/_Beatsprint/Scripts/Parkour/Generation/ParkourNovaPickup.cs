using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public sealed class ParkourNovaPickup : MonoBehaviour {
 public int id;public ParkourNovaInventory inventory;
 void OnTriggerEnter(Collider other){if(inventory&&other.GetComponentInParent<ParkourMotor>())inventory.Collect(id);}
 void OnTriggerStay(Collider other){if(inventory&&other.GetComponentInParent<ParkourMotor>())inventory.Collect(id);}
}
}
