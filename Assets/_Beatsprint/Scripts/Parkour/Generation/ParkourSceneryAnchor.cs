using UnityEngine;
namespace Beatsprint.Parkour.Generation {
// Only parent decorations here, never surfaces, triggers or physics roots.
public sealed class ParkourSceneryAnchor : MonoBehaviour {
 public Transform player;public ParkourSession session;
 void LateUpdate(){if(player&&session&&!session.Paused)transform.position=player.position;}
}
}
