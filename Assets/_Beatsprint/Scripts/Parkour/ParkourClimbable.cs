using UnityEngine;
namespace Beatsprint.Parkour {
// Deliberate authoring marker: ordinary walls can never become climbable by accident.
public sealed class ParkourClimbable : MonoBehaviour {public bool allowClimb=true;}
}
