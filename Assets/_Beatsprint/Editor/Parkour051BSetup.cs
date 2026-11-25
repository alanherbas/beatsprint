using System;
using System.IO;
using System.Linq;
using System.Text;
using Beatsprint.Parkour;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Beatsprint.Editor {
public static class Parkour051BSetup {
 const string AudioFolder="Assets/_Beatsprint/Audio/Parkour";
 [MenuItem("Tools/Beatsprint/Phase 05.1b/Apply Cadence HUD and Gameplay Audio")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play before configuration.");
  for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before configuration.");
  var scene=EditorSceneManager.OpenScene(ParkourPrototypeBuilder.ScenePath);const string backup="Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051B.unity";
  if(!File.Exists(backup)&&!AssetDatabase.CopyAsset(scene.path,backup))throw new IOException("Parkour scene backup failed.");
  var session=UnityEngine.Object.FindAnyObjectByType<ParkourSession>();if(!session)throw new InvalidOperationException("Parkour session missing.");
  var evaluator=session.motor.GetComponent<RhythmActionEvaluator>();var settings=evaluator.settings;
  var clips=GenerateAudio();settings.jumpSfx=clips[0];settings.landingSfx=clips[1];settings.landHardSfx=clips[2];settings.slideSfx=clips[3];settings.ledgeGrabSfx=clips[4];settings.climbSfx=clips[5];settings.bounceSfx=clips[6];settings.perfectSfx=clips[7];settings.goodSfx=clips[8];settings.novaCollectSfx=clips[9];settings.checkpointSfx=clips[10];settings.deathSfx=clips[11];
  settings.enableStyleScore=true;settings.showRhythmHud=true;settings.showActionLabel=false;settings.synthesizeMissingSfx=false;settings.sfxVolume=.55f;settings.rhythmFeedbackVolume=.35f;settings.uiVolume=.5f;settings.maximumSimultaneousSfx=6;
  session.settings.shortJumpFlightSeconds=.41f;session.settings.shortTapMaximumHold=.15f;session.settings.shortJumpGravity=40;session.settings.landingCameraImpulse=.10f;
  var bouncy=session.motor.GetComponent<ParkourBouncyVisual>();bouncy.landingSquash=.25f;bouncy.landingDamping=13;bouncy.landingFrequency=3.2f;
  BuildHud(session,evaluator,settings);EditorUtility.SetDirty(settings);EditorUtility.SetDirty(session.settings);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/Setup.txt","PASS scene backed up and configured through Editor; 12 real assigned original WAV clips, 4 gain channels, visible uGUI style/judgement HUD, same existing scene/colliders and musical clock.\n");
 }
 static AudioClip[] GenerateAudio(){
  Directory.CreateDirectory(AudioFolder);var report=new StringBuilder("cue,seconds,peak,rms,channels,frequency\n");var clips=new AudioClip[12];
  float[] from={520,155,90,350,680,550,400,880,659,990,523,180};float[] to={760,100,55,170,800,880,1100,1320,784,1485,784,75};float[] duration={.12f,.12f,.18f,.14f,.09f,.15f,.15f,.12f,.10f,.10f,.20f,.24f};
  for(int i=0;i<clips.Length;i++){
   string path=AudioFolder+"/Phase051B_"+(ParkourSound)i+".wav";
   if(!File.Exists(path))WriteWave(path,i,from[i],to[i],duration[i]);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
   var importer=(AudioImporter)AssetImporter.GetAtPath(path);var sample=importer.defaultSampleSettings;sample.loadType=AudioClipLoadType.DecompressOnLoad;sample.compressionFormat=AudioCompressionFormat.PCM;sample.preloadAudioData=true;importer.defaultSampleSettings=sample;importer.loadInBackground=false;importer.SaveAndReimport();
   clips[i]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);if(!clips[i])throw new IOException("Generated clip could not be imported: "+path);
   clips[i].LoadAudioData();var pcm=new float[clips[i].samples*clips[i].channels];if(!clips[i].GetData(pcm,0))throw new IOException("Generated PCM unreadable: "+path);
   double power=0;float peak=0;foreach(float value in pcm){power+=value*value;peak=Mathf.Max(peak,Mathf.Abs(value));}double rms=Math.Sqrt(power/pcm.Length);
   if(peak<.7f||rms<.1||double.IsNaN(rms))throw new Exception("SFX buffer is silent or under-level: "+path);
   report.AppendLine(FormattableString.Invariant($"{(ParkourSound)i},{clips[i].length:F4},{peak:F4},{rms:F4},{clips[i].channels},{clips[i].frequency}"));
  }Directory.CreateDirectory("TestResults/Phase051B");File.WriteAllText("TestResults/Phase051B/AudioPCM.csv",report.ToString());return clips;
 }
 static void WriteWave(string path,int kind,float from,float to,float seconds){
  const int rate=22050;int count=Mathf.CeilToInt(seconds*rate);var pcm=new float[count];var random=new System.Random(51000+kind);double phase=0;float filtered=0,peak=0;
  for(int i=0;i<count;i++){
   float t=(float)i/(count-1);phase+=2*Math.PI*Mathf.Lerp(from,to,t)/rate;filtered=Mathf.Lerp(filtered,(float)(random.NextDouble()*2-1),.18f);
   float noise=kind==1||kind==2||kind==3?.65f:.12f;
   float signal=(float)(Math.Sin(phase)+.22*Math.Sin(phase*.5))+filtered*noise;
   float envelope=Mathf.Min(1,i/(rate*.005f))*Mathf.Min(1,(count-1-i)/(rate*.005f))*Mathf.Pow(1-t,1.35f);
   pcm[i]=signal*envelope;peak=Mathf.Max(peak,Mathf.Abs(pcm[i]));
  }
  using(var writer=new BinaryWriter(File.Create(path))){writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+count*2);writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(rate);writer.Write(rate*2);writer.Write((short)2);writer.Write((short)16);writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(count*2);foreach(float value in pcm)writer.Write((short)Mathf.RoundToInt(value/Mathf.Max(.001f,peak)*.82f*32767));}
 }
 static GameObject Child(Transform parent,string name){var existing=parent.Find(name);if(existing)return existing.gameObject;var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);return go;}
 static TMP_Text Label(Transform parent,string name,string text,Vector2 position,Vector2 size,int font,TMP_FontAsset face,Color color){
  var go=Child(parent,name);var rect=(RectTransform)go.transform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0,1);rect.anchoredPosition=position;rect.sizeDelta=size;
  var label=go.GetComponent<TextMeshProUGUI>();if(!label)label=go.AddComponent<TextMeshProUGUI>();label.font=face;label.fontSharedMaterial=face.material;label.fontSize=font;label.color=color;label.text=text;label.raycastTarget=false;return label;
 }
 static void BuildHud(ParkourSession session,RhythmActionEvaluator evaluator,ParkourRhythmFeelSettings settings){
  var existing=UnityEngine.Object.FindAnyObjectByType<ParkourHud>();if(!existing)throw new InvalidOperationException("Existing parkour HUD missing.");var canvas=existing.GetComponent<Canvas>();var font=existing.stats.font;
  var panel=Child(canvas.transform,"Rhythm style panel");var rect=(RectTransform)panel.transform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(1,1);rect.anchoredPosition=new Vector2(-24,-180);rect.sizeDelta=new Vector2(360,170);
  var image=panel.GetComponent<UnityEngine.UI.Image>();if(!image)image=panel.AddComponent<UnityEngine.UI.Image>();image.color=new Color(.02f,.055f,.12f,.92f);image.raycastTarget=false;
  Label(panel.transform,"Rhythm title","RHYTHM / STYLE",new Vector2(18,-12),new Vector2(325,25),18,font,settings.freeColor);
  var total=Label(panel.transform,"Style total","STYLE  0",new Vector2(18,-40),new Vector2(325,46),35,font,Color.white);
  var last=Label(panel.transform,"Last judgement","FREE MOVEMENT / OPTIONAL RHYTHM",new Vector2(18,-91),new Vector2(325,24),15,font,new Color(.7f,.85f,1));
  var judgement=Label(panel.transform,"Animated judgement","",new Vector2(18,-120),new Vector2(325,45),31,font,settings.perfectColor);var group=judgement.GetComponent<CanvasGroup>();if(!group)group=judgement.gameObject.AddComponent<CanvasGroup>();group.alpha=0;group.blocksRaycasts=false;
  var hud=canvas.GetComponent<ParkourRhythmHud>();if(!hud)hud=canvas.gameObject.AddComponent<ParkourRhythmHud>();hud.evaluator=evaluator;hud.session=session;hud.settings=settings;hud.panel=panel;hud.total=total;hud.last=last;hud.judgement=judgement;hud.judgementGroup=group;hud.judgementRoot=judgement.rectTransform;
 }
}
}
