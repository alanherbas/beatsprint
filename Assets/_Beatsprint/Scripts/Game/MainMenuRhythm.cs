using System;
using System.IO;
using System.Linq;
using System.Globalization;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class MainMenuUI {
 SongRhythmEditor songRhythm;
 public void EditSong(string path,LocalSong existing){LocalSongMetadata metadata;try{metadata=existing==null?LocalSongMetadata.Read(path):new LocalSongMetadata{title=existing.title,artist=existing.artist};}catch(Exception e)when(e is IOException||e is UnauthorizedAccessException){notice="No se pudo abrir esta canción. Revisa el archivo y sus permisos.";return;}
  Begin(existing==null?"AÑADIR CANCIÓN":"EDITAR CANCIÓN","FreeEdit");bool routeReady=existing!=null&&!string.IsNullOrEmpty(existing.recipeHash)&&File.Exists(Path.Combine(flow.Saves.DirectoryPath,"recipes",existing.recipeHash+".json"));GameUI.Text(page,"Duración: "+(existing!=null?TimeLabel(existing.duration):"al guardar")+" · "+Path.GetExtension(path).TrimStart('.').ToUpperInvariant()+" · "+(routeReady?"Recorrido guardado":"Recorrido al jugar"),130,155,1640,40,24);
  var title=GameUI.Input(page,"Título",existing?.title??metadata.title,130,210,760);var artist=GameUI.Input(page,"Artista",existing?.artist??metadata.artist,1010,210,760);var bpm=GameUI.Input(page,"BPM actual",existing?.bpm.ToString(CultureInfo.InvariantCulture)??"",130,370,760);bpm.name="Input Pulso de la canción (BPM)";songRhythm=page.gameObject.AddComponent<SongRhythmEditor>();songRhythm.Bind(flow,path,existing,bpm);
  float initialOffset=existing?.offset??0;int initialSeed=existing?.seed??251106;var advanced=GameUI.Rect(page,"Audio advanced",0,665,1920,165);var offset=GameUI.Input(advanced,"Ajuste musical (segundos)",initialOffset.ToString(CultureInfo.InvariantCulture),130,0,760);var seed=GameUI.Input(advanced,"Recorrido",initialSeed.ToString(),1010,0,760);
  if(existing?.tempo!=null){var estimate=existing.tempo;var alternatives=GameUI.Text(advanced,"Alternativas: "+string.Join(" / ",estimate.candidates.Take(3).Select(v=>v.ToString("0.##")))+" BPM",130,100,1100,50,23);songRhythm.RecommendationChanged+=value=>alternatives.text="Alternativas: "+string.Join(" / ",value.candidates.Take(3).Select(v=>v.ToString("0.##")))+" BPM";GameUI.Button(advanced,"Probar ajuste estimado",1320,100,450,55,()=>{var current=songRhythm.CurrentEstimate;if(current!=null)offset.text=current.offsetSeconds.ToString("0.000",CultureInfo.InvariantCulture);});}
  advanced.gameObject.SetActive(libraryAdvanced);GameUI.Button(page,"Opciones avanzadas",130,580,760,65,()=>{libraryAdvanced=!libraryAdvanced;advanced.gameObject.SetActive(libraryAdvanced);});
  GameUI.Button(page,"Guardar canción",130,850,1640,85,()=>{bool detect=string.IsNullOrWhiteSpace(bpm.text);float b=134,o;int n;if((!detect&&(!float.TryParse(bpm.text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out b)||b<30||b>300||!float.IsFinite(b)))||!float.TryParse(offset.text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out o)||!int.TryParse(seed.text,out n)){notice="Revisa el BPM y las opciones avanzadas.";return;}string source=songRhythm.RhythmSource;var estimate=songRhythm.CurrentEstimate;songRhythm.Close();flow.ImportSong(path,title.text,artist.text,b,o,n,existing,song=>{if(this){selectedSong=song;Back();if(Page=="Free")ShowFree(song);}},detect,source,estimate);},GameUI.Lime);
 }
}
}