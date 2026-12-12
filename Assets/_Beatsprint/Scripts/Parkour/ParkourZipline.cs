using UnityEngine;
using UnityEngine.Serialization;
namespace Beatsprint.Parkour {
public enum ZiplineDirectionMode { OneWay,Bidirectional }
public sealed class ParkourZipline : MonoBehaviour {
 public Transform startAnchor,endAnchor,dismountZone;
 public ZiplineDirectionMode directionMode;
 public bool allowReturn=true;
 [FormerlySerializedAs("travelSpeed"),Min(1)]public float forwardSpeed=10;
 [Min(1)]public float reverseSpeed=8,acceleration=24;
 [Min(.2f)]public float attachRadius=1.5f,endPointInteractionRadius=2,cooldown=.7f;
 [Min(.01f)]public float dismountSafety=.12f;
 public float travelSpeed {get=>forwardSpeed;set=>forwardSpeed=value;}
 public bool CanReturn=>directionMode==ZiplineDirectionMode.Bidirectional&&allowReturn;
 [Min(.5f)]public float minimumHeight=1.5f;
 public bool allowEarlyRelease=true;
 public Vector3 StartFeet=>startAnchor.position-Vector3.up*minimumHeight;
 public Vector3 EndFeet=>dismountZone?dismountZone.position:endAnchor.position-Vector3.up*minimumHeight;
 void Start(){if(!GetComponent<ZiplinePresentation>())gameObject.AddComponent<ZiplinePresentation>().cable=this;}
 void OnTriggerStay(Collider other){var motor=other.GetComponentInParent<ParkourMotor>();if(motor&&motor.advanced)motor.advanced.OfferZipline(this);}
 void OnTriggerEnter(Collider other){var motor=other.GetComponentInParent<ParkourMotor>();if(motor&&motor.advanced)motor.advanced.OfferZipline(this);}
}
}
