using System;
using System.Diagnostics;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
namespace Beatsprint.Game {
// Temporary edit state belongs to this page. Only confirmation writes an applied BPM.
public sealed class SongRhythmEditor:MonoBehaviour {
 GameFlowController flow;LocalSong song;string path;int owner,lastTapFrame=-1;bool closed;float multiplier=1;TempoEstimate detected;GameObject previousFocus;
 TMP_Text detectedText,tapText,tapState,help;UnityEngine.UI.Button preview,apply,half,twice,applyDetected;GameObject overlay;
 public TMP_InputField BpmField {get;private set;}public TapTempoEstimator Tapper {get;}=new TapTempoEstimator();public double MarkedBpm=>Tapper.Bpm*multiplier;public event Action<TempoEstimate> RecommendationChanged;public TempoEstimate CurrentEstimate=>detected;public string RhythmSource {get;private set;}="Manual";public bool TapOpen=>overlay&&overlay.activeSelf;
 static double Now=>(double)Stopwatch.GetTimestamp()/Stopwatch.Frequency;
 public void Bind(GameFlowController controller,string file,LocalSong existing,TMP_InputField field){flow=controller;path=file;song=existing;BpmField=field;owner=flow.OpenRhythmEditor();detected=existing?.tempo;RhythmSource=existing==null?"Automatic":string.IsNullOrEmpty(existing.bpmSource)?existing.manualBpm?"Manual":"Automatic":existing.bpmSource;
  detectedText=GameUI.Text(transform,"",1010,365,760,105,26);RefreshDetected();BpmField.onValueChanged.AddListener(_=>RhythmSource=string.IsNullOrWhiteSpace(BpmField.text)?"Automatic":"Manual");
  preview=GameUI.Button(transform,"Escuchar canción",130,490,350,65,TogglePreview,GameUI.Cyan);GameUI.Button(transform,"Detectar BPM",530,490,350,65,Detect,GameUI.Cyan);GameUI.Button(transform,"Marcar ritmo",1010,490,760,65,OpenTap,GameUI.Pink);
  GameUI.Button(transform,"Editar manualmente",1010,580,360,65,()=>{BpmField.Select();BpmField.ActivateInputField();});applyDetected=GameUI.Button(transform,"Aplicar ritmo detectado",1410,580,360,65,ApplyDetection,GameUI.Lime);applyDetected.interactable=detected!=null&&detected.bpm>=30&&detected.bpm<=300;
 }
 string Applied()=>song==null?"Sin guardar":song.bpm.ToString("0.##")+" BPM · "+(song.bpmSource=="Tap"?"marcado":song.manualBpm?"manual":"automático");
 void RefreshDetected(){if(!detectedText)return;detectedText.text=(detected==null||detected.bpm<=0?"Ritmo detectado: pendiente":"Ritmo detectado: "+detected.bpm.ToString("0.##")+" BPM · "+(detected.confidence<.55?"Confianza baja":detected.confidence<.8?"Confianza media":"Confianza alta"))+"\nAplicado: "+Applied();if(applyDetected)applyDetected.interactable=detected!=null&&detected.bpm>=30&&detected.bpm<=300;}
 public void Detect(){if(flow.Busy)return;flow.DetectTempoForEdit(owner,path,song,result=>{if(this&&!closed&&result!=null){detected=result;RefreshDetected();RecommendationChanged?.Invoke(result);}});}
 void TogglePreview(){if(closed)return;flow.ToggleEditPreview(owner,path,()=>{if(this&&!closed)preview.GetComponentInChildren<TMP_Text>().text=flow.EditPreviewPlaying?"Pausar canción":"Escuchar canción";});}
 void ApplyValue(float value,string source,TempoEstimate estimate=null){if(!float.IsFinite(value)||value<30||value>300)return;if(song!=null&&!flow.ApplyConfirmedBpm(song,value,source,estimate)){if(help)help.text="No se pudo guardar. Tu BPM anterior se conserva.";return;}BpmField.SetTextWithoutNotify(value.ToString("0.##",CultureInfo.InvariantCulture));RhythmSource=source;RefreshDetected();if(help)help.text=song==null?"Ritmo preparado. Guarda la canción para conservarlo.":"BPM aplicado y guardado.";}
 public void ApplyDetection(){if(detected!=null&&detected.bpm>=30&&detected.bpm<=300)ApplyValue(detected.bpm,"Automatic",detected);}
 public void OpenTap(){if(flow.Busy||closed||TapOpen)return;previousFocus=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;BpmField.DeactivateInputField();Tapper.Reset();multiplier=1;lastTapFrame=Time.frameCount;if(!overlay)BuildTap();overlay.SetActive(true);help.text="Preparando canción…";RefreshTap();var target=overlay.transform.Find("Tap dialog/Button Pulsa al ritmo");if(target&&EventSystem.current)EventSystem.current.SetSelectedGameObject(target.gameObject);flow.StartEditPreview(owner,path,()=>{if(this&&!closed&&TapOpen)help.text=flow.EditPreviewPlaying?"Pulsa Espacio o haz clic siguiendo la música":flow.Status;});}
 void BuildTap(){overlay=GameUI.Panel(transform,"Tap BPM overlay",new Color(.025f,.07f,.16f,.82f)).gameObject;var capture=overlay.AddComponent<CanvasGroup>();capture.ignoreParentGroups=true;var dialog=GameUI.Rect(overlay.transform,"Tap dialog",320,180,1280,700);dialog.gameObject.AddComponent<UnityEngine.UI.Image>().color=GameUI.Paper;GameUI.Text(dialog,"Marca el ritmo",45,30,900,65,40);help=GameUI.Text(dialog,"Preparando canción…",45,105,1190,60,27);tapText=GameUI.Text(dialog,"",45,180,1190,90,58);tapState=GameUI.Text(dialog,"",45,270,1190,45,25);GameUI.Button(dialog,"Pulsa al ritmo",45,330,1190,85,MarkTap,GameUI.Cyan);GameUI.Button(dialog,"Reiniciar",45,440,350,55,()=>{Tapper.Reset();multiplier=1;RefreshTap();});half=GameUI.Button(dialog,"Mitad",440,440,350,55,()=>{multiplier*=.5f;RefreshTap();});twice=GameUI.Button(dialog,"Doble",880,440,350,55,()=>{multiplier*=2;RefreshTap();});GameUI.Button(dialog,"Escuchar desde el inicio",45,515,570,45,()=>RestartPreview(0),Color.white);GameUI.Button(dialog,"Escuchar parte central",655,515,575,45,()=>RestartPreview((song?.duration??60)*.5f),Color.white);apply=GameUI.Button(dialog,"Usar este BPM",45,600,740,65,ApplyTap,GameUI.Lime);GameUI.Button(dialog,"Cancelar",830,600,400,65,CloseTap,GameUI.Pink);}
 void RestartPreview(float seconds){help.text="Preparando canción…";flow.StartEditPreview(owner,path,()=>{if(this&&!closed&&TapOpen)help.text=flow.EditPreviewPlaying?"Pulsa Espacio o haz clic siguiendo la música":flow.Status;},seconds);}
 public void MarkTap(){if(!TapOpen||!flow.EditPreviewPlaying||lastTapFrame==Time.frameCount)return;lastTapFrame=Time.frameCount;Tapper.Tap(Now);multiplier=1;RefreshTap();}
 public void ApplyTap(){float bpm=(float)Math.Round(Tapper.Bpm*multiplier,2);if(!Tapper.CanApply||bpm<30||bpm>300)return;ApplyValue(bpm,"Tap");if(song==null||song.bpmSource=="Tap")CloseTap();}
 void RefreshTap(){float bpm=(float)(Tapper.Bpm*multiplier);tapText.text=Tapper.TapCount<2?"Pulsa varias veces al ritmo":bpm.ToString("0.##")+" BPM marcados";tapState.text=Tapper.TapCount+" pulsaciones · "+(Tapper.Confidence<.55?"Sigue marcando para estabilizar":"Ritmo estable");apply.interactable=Tapper.CanApply&&bpm>=30&&bpm<=300;half.interactable=Tapper.CanApply&&bpm/2>=30;twice.interactable=Tapper.CanApply&&bpm*2<=300;}
 public void CloseTap(){flow.StopEditPreview();if(overlay)overlay.SetActive(false);Tapper.Reset();multiplier=1;if(EventSystem.current&&previousFocus&&previousFocus.activeInHierarchy)EventSystem.current.SetSelectedGameObject(previousFocus);previousFocus=null;if(preview)preview.GetComponentInChildren<TMP_Text>().text="Escuchar canción";}
 public void Close(){if(closed)return;CloseTap();closed=true;flow.CloseRhythmEditor(owner);Tapper.Reset();}
 void Update(){if(TapOpen&&!closed&&Keyboard.current!=null&&Keyboard.current.spaceKey.wasPressedThisFrame)MarkTap();}
 void OnApplicationFocus(bool focused){if(!focused&&TapOpen)CloseTap();}
 void OnDisable(){if(flow)Close();}
 void OnDestroy(){if(flow)Close();}
}
}
