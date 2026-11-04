using UnityEngine;
namespace Beatsprint {
public sealed class FollowCamera : MonoBehaviour {
 [SerializeField] Transform target;
 [SerializeField] Vector3 offset=new Vector3(0,5.8f,-9);
 [SerializeField, Min(.01f)] float damping=.14f;
 Vector3 velocity;
 public void Configure(Transform runner) { target=runner; }
 Vector3 Desired => new Vector3(target.position.x*.25f,0,target.position.z)+offset;
 public void Snap() { if(!target) return; transform.position=Desired; transform.rotation=Quaternion.Euler(24,0,0); velocity=Vector3.zero; }
 void LateUpdate() { if(target) transform.position=Vector3.SmoothDamp(transform.position,Desired,ref velocity,damping); }
}}
