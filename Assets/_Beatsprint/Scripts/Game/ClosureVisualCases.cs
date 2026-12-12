using System;using System.Linq;using System.Collections;using UnityEngine;using Beatsprint.Parkour;
namespace Beatsprint.Game {
public sealed partial class Phase095Verification {
 IEnumerator ClosureVisualCases(){
  int quality=QualitySettings.GetQualityLevel();QualitySettings.SetQualityLevel(Mathf.Min(3,QualitySettings.names.Length-1),true);
  flow.Practice(12012,75,.65f,false);yield return Ready();var s=Session;string fingerprint=flow.Current.recipe.fingerprint;
  var director=s.GetComponent<MusicalArtDirection>();var world=FindAnyObjectByType<FinalWorldPresentation>();Need(director&&world,"existing art systems provide mood director and bounded spot rig");
  s.SetPaused(true);s.InstructionOpen=true;s.view.enabled=false;director.overrideMood=true;director.previewMood=MusicalWorldMood.DayAero;yield return new WaitForSecondsRealtime(3);yield return Capture095("SameView_Day");
  float day=RenderSettings.ambientSkyColor.maxColorComponent;director.previewMood=MusicalWorldMood.NightNeon;yield return new WaitForSecondsRealtime(3);
  Need(director.NightAmount>.95f&&RenderSettings.ambientSkyColor.maxColorComponent<day*.4f,"Night Neon darkens actual environment rather than changing only palette");
  report.WriteLine("SPOT count="+world.ActiveSpotLights+" quality="+QualitySettings.GetQualityLevel()+" budget="+ArtPresentationSettings.Current.maximumSpotLights);yield return Capture095("Night_Light_Diagnostic");Need(world.ActiveSpotLights>=4&&world.ActiveSpotLights<=8,"bounded real URP spotlights active in route space");
  var lights=world.GetComponentsInChildren<Light>().Where(l=>l.enabled&&l.type==LightType.Spot).ToArray();var rotations=lights.Select(l=>l.transform.rotation).ToArray();
  yield return Capture095("SameView_Night_Spots");yield return new WaitForEndOfFrame();var on=ScreenCapture.CaptureScreenshotAsTexture();world.EnableSpotLights=false;yield return null;yield return null;yield return new WaitForEndOfFrame();var off=ScreenCapture.CaptureScreenshotAsTexture();
  double delta=0;int pixels=0;for(int y=Screen.height/4;y<Screen.height*3/5;y+=4)for(int x=Screen.width*3/10;x<Screen.width*7/10;x+=4){Color a=on.GetPixel(x,y),b=off.GetPixel(x,y);delta+=Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b);pixels++;}delta/=pixels;report.WriteLine("MEASURE real spot on/off central route RGB delta="+delta.ToString("F6"));Need(delta>.003,"spotlights visibly illuminate rendered route surfaces");Destroy(on);Destroy(off);world.EnableSpotLights=true;
  director.previewMood=MusicalWorldMood.ClubRush;yield return new WaitForSecondsRealtime(3);yield return Capture095("SameView_Club");
  Need(RenderSettings.fog&&RenderSettings.fogDensity>.006&&GameObject.Find("Lower-world mist"),"night fog plus lower-world layered haze enabled");
  s.InstructionOpen=false;s.SetPaused(false);while(!s.ControlsAllowed)yield return null;yield return new WaitForSecondsRealtime(1);
  Need(lights.Where((l,i)=>Quaternion.Angle(l.transform.rotation,rotations[i])>1).Any(),"moving heads sweep from actual musical beat position");
  var frames=new System.Collections.Generic.List<float>();for(int i=0;i<120;i++){frames.Add(Time.unscaledDeltaTime*1000);yield return null;}frames.Sort();report.WriteLine($"FRAME 1080p quality={QualitySettings.names[QualitySettings.GetQualityLevel()]} mean={frames.Average():F3}ms p95={frames[(int)(frames.Count*.95f)]:F3}ms CPU={SystemInfo.processorType} GPU={SystemInfo.graphicsDeviceName}; stationary QA, not full-course benchmark");
  flow.Saves.Data.options.reducedMotion=true;flow.Saves.Data.options.reducedFlashes=true;yield return null;var rotation=lights[0].transform.rotation;yield return new WaitForSecondsRealtime(.3f);Need(Quaternion.Angle(lights[0].transform.rotation,rotation)<.1f,"reduced motion stops sweeping fixture");
  QualitySettings.SetQualityLevel(0,true);yield return null;yield return null;Need(world.ActiveSpotLights==0,"Low quality removes real spot cost and retains emissive fallback");
  Need(flow.Current.recipe.fingerprint==fingerprint,"visual pass does not change certified recipe");yield return Home();QualitySettings.SetQualityLevel(quality,true);Need(errors==0,"visual Windows pass without critical runtime errors");
 }
}
}
