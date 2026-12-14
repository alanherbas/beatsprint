using UnityEngine;
using UnityEngine.Serialization;
namespace Beatsprint.Parkour {
public enum ZiplineDirectionMode { OneWay,Bidirectional }
public sealed class ParkourZipline : MonoBehaviour {
 static readonly System.Collections.Generic.HashSet<ParkourZipline> active=new System.Collections.Generic.HashSet<ParkourZipline>();
 [Range(0,.75f)]public float groundedBoardingAllowance=.55f;
 void OnEnable(){active.Add(this);}void OnDisable(){active.Remove(this);}
 public bool CanBoard(ParkourMotor motor,bool reverse){if(!motor||!motor.advanced||!motor.advanced.settings||!startAnchor||!endAnchor||reverse&&!CanReturn)return false;Vector3 entry=reverse?EndFeet:StartFeet,delta=entry-motor.transform.position;float reach=Mathf.Min(motor.advanced.settings.ziplineAttachReach,attachRadius)+(motor.Grounded?groundedBoardingAllowance:0);if(Vector3.ProjectOnPlane(delta,Vector3.up).magnitude>reach||Mathf.Abs(delta.y)>motor.advanced.settings.ziplineAttachReach||!motor.CanOccupy(entry,motor.settings.standingHeight))return false;var from=motor.transform.position+Vector3.up*.9f;var to=entry+Vector3.up*.9f;return !Physics.Linecast(from,to,motor.settings.environmentMask,QueryTriggerInteraction.Ignore);}
 public static ParkourZipline Nearby(ParkourMotor motor,out bool reverse){reverse=false;ParkourZipline best=null;float distance=float.PositiveInfinity;foreach(var cable in active){if(!cable)continue;for(int end=0;end<(cable.CanReturn?2:1);end++){if(!cable.CanBoard(motor,end==1))continue;float d=(motor.transform.position-(end==1?cable.EndFeet:cable.StartFeet)).sqrMagnitude;if(d<distance){best=cable;distance=d;reverse=end==1;}}}return best;}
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
