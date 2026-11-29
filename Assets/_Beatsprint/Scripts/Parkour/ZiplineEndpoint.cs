using UnityEngine;
namespace Beatsprint.Parkour {
public sealed class ZiplineEndpoint : MonoBehaviour {
 public ParkourZipline cable;public bool reverse=true;
 void OnTriggerEnter(Collider other)=>Offer(other);
 void OnTriggerStay(Collider other)=>Offer(other);
 void Offer(Collider other){var motor=other.GetComponentInParent<ParkourMotor>();if(motor&&motor.advanced&&cable)motor.advanced.OfferZipline(cable,reverse);}
}
}
