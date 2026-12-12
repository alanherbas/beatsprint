using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum ParkourSlideRole { RequiredPassage,OptionalObstacle,AlternativeBranch }
// One constructor for both standalone tunnels and pad/slide combinations; poses are local to the module.
public sealed partial class ParkourModuleGeometry {
 void SlidePassage(string label,float top,float center,float clearance,float depth=4){
  float wall=.25f;Box(label+" roof",new Vector3(0,top+clearance+1.5f,center),new Vector3(s.width,3,depth),Quaternion.identity,false,false,true);
  foreach(float side in new[]{-1f,1f})Box(label+" side support",new Vector3(side*(s.width*.5f-wall*.5f),top+clearance*.5f,center),new Vector3(wall,clearance,depth),Quaternion.identity,false);
 }
}
}
