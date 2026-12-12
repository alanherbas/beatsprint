using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Game;
using Beatsprint.Parkour.Generation;
using UnityEditor;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Phase08ContentChecks {
 public static void RebuildAndCheck(){Phase08Setup.Build();Batch();}
 public static void Batch(){var a=Resources.Load<GameContent>("GameContent");if(!a||a.catalog.legacy.Length!=15||a.catalog.tutorials.Length!=4)throw new Exception("Catalog missing");var text=new StringBuilder();foreach(var l in a.catalog.tutorials){var c=UnityEngine.Object.Instantiate(a.catalog.generator);c.track=a.catalog.developmentTrack;c.enableChase=l.enableChase;c.catalog=c.catalog.Where(d=>l.modules.Contains(d.kind)).ToArray();var r=TutorialRecipePlanner.Build(c,a.movement,l);if(!r.validation.Success)throw new Exception("Invalid tutorial");text.AppendLine($"PASS {l.id} modules={r.segments.Count}, NOVAS={r.novas.Count}, deadlineMargin={r.advanced.budget.estimatedTimeMargin:F1}s");}
  foreach(var l in a.catalog.legacy){if(l.track||l.OfficialAudio)throw new Exception("Pending Legacy silently assigned music");var c=UnityEngine.Object.Instantiate(a.catalog.generator);c.track=a.catalog.developmentTrack;c.analysisProfile=a.catalog.developmentAnalysis;c.targetDurationSeconds=l.duration;c.difficulty=l.difficulty;c.catalog=c.catalog.Where(d=>l.modules.Contains(d.kind)).ToArray();var r=ParkourGraphPlanner.Generate(c,a.movement,l.seed);var again=ParkourGraphPlanner.Generate(c,a.movement,l.seed);if(r.fingerprint!=again.fingerprint||!r.validation.Success)throw new Exception("Recipe mismatch");text.AppendLine($"PASS {l.id} PROVISIONAL preview only, seed={l.seed}, modules={r.segments.Count}, NOVAS={r.novas.Count}, margin={r.advanced.budget.estimatedTimeMargin:F1}s");}
  Directory.CreateDirectory("TestResults/Phase08");File.WriteAllText("TestResults/Phase08/Catalog.txt",text+"19 validated definitions; 15 pending official audio slots. Constructive route/all-NOVA validation is approximate, not physical Play certification of all levels.\n");Debug.Log("PASS Phase08 content checks");}
}
}
