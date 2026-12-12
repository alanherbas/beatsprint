using System;using System.Collections;using System.Linq;using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class Phase094Verification {
 IEnumerator PackagedLegacySmoke(){flow.Saves.Data.Record("FirstFlow").completed=true;flow.Saves.Save();Menu.ShowLegacy(0);yield return null;Need(Menu.LegacyButtons==15&&Button("Jugar").interactable,"15-track catalog and first playable entry");Button("Jugar").onClick.Invoke();yield return Ready();var s=Session;Need(Math.Abs(s.clock.Bpm-DemoPackage.Entry(1).bpm)<.001,"packaged Legacy author BPM");Need(s.deadline.gracePeriodSeconds==5&&flow.Current.recipe.validation.Success,"packaged Legacy route and grace");var volume=s.finishDetector.Volume;var p=volume.WorldCenter;p.y=volume.origin.y+.03f;s.settings.enableChaseZone=false;s.motor.ResetTo(p,volume.rotation);s.progress.ResetAt(s.progress.route.Length-.5f,p);s.finishDetector.CheckCurrent();yield return null;Need(flow.LastResult!=null&&flow.LastResult.victory,"actual terminal arrival creates results");yield return Home();Menu.ShowLegacy(1);yield return null;Need(Button("Jugar").interactable,"next Legacy unlocks after canonical victory");}
}
}
