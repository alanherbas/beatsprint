using System;using System.Linq;using System.Collections;using UnityEngine;using Beatsprint.Parkour;using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator PolishGameplayCases(){
  flow.Practice(11013,45,.25f,false);yield return Ready();var s=Session;string hash=flow.Current.recipe.fingerprint;
  var guard=s.GetComponent<FatalFallGuard>();Need(guard,"runtime route recovery guard bound");
  var go=new GameObject("QA physical pad",typeof(BoxCollider));go.transform.position=s.spawn.position+Vector3.forward*2;go.GetComponent<BoxCollider>().isTrigger=true;var pad=go.AddComponent<JumpPad>();var visual=GameObject.CreatePrimitive(PrimitiveType.Cylinder);Destroy(visual.GetComponent<Collider>());visual.transform.SetParent(go.transform,false);visual.transform.localScale=new Vector3(1.8f,.04f,1.8f);pad.visualRoot=visual.transform;yield return null;
  foreach(var offset in new[]{Vector3.zero,Vector3.right*.88f,Vector3.left*.88f,Vector3.forward*.88f,Vector3.back*.88f,new Vector3(.65f,0,.65f)}){
   s.motor.advanced.ResetTraversal();s.motor.ResetTo(go.transform.position+offset,Quaternion.identity);s.motor.MoveBody(Vector3.forward*.01f);Need(s.motor.VerticalSpeed>7,"physical pad footprint launches at "+offset);Need(!pad.TryContact(s.motor,s.motor.transform.position,s.motor.transform.position),"pad does not duplicate its impulse in cooldown");
  }
  s.motor.advanced.ResetTraversal();s.motor.ResetTo(go.transform.position+Vector3.left*3,Quaternion.identity);s.motor.MoveBody(Vector3.right*6);Need(s.motor.VerticalSpeed>7,"swept CharacterController crossing catches pad between frames");
  s.motor.advanced.ResetTraversal();s.motor.ResetTo(go.transform.position+Vector3.right*3,Quaternion.identity);Need(!pad.TryContact(s.motor,s.motor.transform.position,s.motor.transform.position),"distant feet do not activate pad");Need(visual.transform.localScale.x>1,"late-bound pad visual retains real scale");Destroy(go);
  var test=new ParkourGraphRecipe();test.solids.Add(new ParkourSolid{walkable=true,center=new Vector3(0,-20,0),size=new Vector3(8,1,8),rotation=Quaternion.identity});
  Need(FatalFallGuard.CanRecover(test,Vector3.zero,Vector3.down*8,9,25),"legitimate twenty-metre descent has recoverable floor");Need(!FatalFallGuard.CanRecover(test,new Vector3(100,0,0),Vector3.down*8,9,25),"unrecoverable lateral void is rejected");Need(!FatalFallGuard.CanRecover(test,new Vector3(0,-25,0),Vector3.down*8,9,25),"floor already far above feet is not a false landing");
  var cableObject=new GameObject("QA cable");var cable=cableObject.AddComponent<ParkourZipline>();cable.startAnchor=new GameObject("start").transform;cable.endAnchor=new GameObject("end").transform;cable.startAnchor.SetParent(cableObject.transform);cable.endAnchor.SetParent(cableObject.transform);cable.startAnchor.position=s.spawn.position+Vector3.up*1.5f;cable.endAnchor.position=s.spawn.position+Vector3.forward*8+Vector3.up*1.5f;
  s.motor.ResetTo(s.spawn.position+Vector3.right*1.8f,Quaternion.identity);yield return Until101(()=>s.motor.Grounded,2,"actual floor contact before grounded boarding");report.WriteLine("BOARD feet="+s.motor.transform.position+" entry="+cable.StartFeet+" grounded="+s.motor.Grounded+" occupy="+s.motor.CanOccupy(cable.StartFeet,s.settings.standingHeight));Need(cable.CanBoard(s.motor,false),"safe grounded approach can board before late edge jump");Need(!cable.CanBoard(s.motor,true),"one-way cable does not offer return endpoint");cable.directionMode=ZiplineDirectionMode.Bidirectional;Need(cable.CanReturn,"return direction remains explicit");Destroy(cableObject);
  Need(flow.Current.recipe.fingerprint==hash,"contact and recovery fixes do not mutate deterministic recipe");yield return Capture095("P0-world");yield return Home();Need(errors==0,"P0 integration has no runtime exceptions");
 }
}
}
