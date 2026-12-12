using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public static class Phase071Validation {
 public static float DifficultyMultiplier(ParkourGraphRecipe r){const string key="|chaseDifficulty:";int i=r.configSnapshot?.LastIndexOf(key,System.StringComparison.Ordinal)??-1;if(i<0)return 1.25f;string value=r.configSnapshot.Substring(i+key.Length).Split('|')[0];if(!float.TryParse(value,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float multiplier)||float.IsNaN(multiplier)||float.IsInfinity(multiplier)||multiplier<.5f||multiplier>2)throw new InvalidOperationException("Invalid chase difficulty snapshot.");return multiplier;}
 public static void Validate(ParkourGraphRecipe r){
  if(r.algorithmVersion<3)return;if(r.phase071==null)throw new InvalidOperationException("Missing Phase071 snapshot.");
  foreach(var t in r.phase071.transitions){var edge=r.edges[t.edge];var link=r.advanced.links.Find(l=>l.edge==t.edge);
   if(t.requiredWallJumps>0){var c=r.advanced.capabilities;float crossing=t.wallSeparation/Mathf.Max(.01f,c.wallJumpAway);if(!r.phase071.alternatingChains||crossing<c.wallCooldown||t.wallSeparation>c.wallJumpAway*(2*c.wallJumpUp/r.motion.heldGravity)||link.seconds<t.requiredWallJumps*(crossing+.15f))throw new InvalidOperationException("Wall chain exceeds alternation/crossing/time capabilities.");}
   if(t.zipMode==ZiplineDirectionMode.Bidirectional){if(t.reverseSeconds<Vector3.Distance(link.start,link.end)/8f||!ParkourGraphGeometry.CapsuleClear(r,link.start,r.motion.standingHeight,out _)||ParkourGraphGeometry.Support(r,edge.points[0],.12f,r.motion.landingMargin)<0)throw new InvalidOperationException("Reverse cable destination/time invalid.");}
  }
  if(r.algorithmVersion<6&&r.phase071.pressure!=null&&r.enableChase){r.phase071.pressure.Validate();float multiplier=DifficultyMultiplier(r),frontier=-r.initialLead,speed=r.chaseSpeed*multiplier,elapsed=0;
   foreach(var m in r.segments){float rate=(m.progressEnd-m.progressStart)/m.expectedDuration;int n=Mathf.CeilToInt(m.expectedDuration/.05f);float dt=m.expectedDuration/n;for(int i=1;i<=n;i++){elapsed+=dt;float player=Mathf.Lerp(m.progressStart,m.progressEnd,(float)i/n);if(elapsed>r.chaseGrace){speed=ChasePressureModel.Step(r.phase071.pressure,speed,player-frontier,rate,rate,r.chaseSpeed,multiplier,false,dt);frontier+=speed*dt;}if(player-frontier<4)throw new InvalidOperationException("Pressure profile overtakes conservative all-reward route.");}}
  }
 }
}
}
