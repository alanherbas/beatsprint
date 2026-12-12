using System;
namespace Beatsprint.Game {
public enum TutorialAction { MoveCamera,Sprint,ShortJump,HeldJump,Novas,Slide,Climb,WallRun,WallJump,JumpPad,Zipline,Chase,Checkpoint,Read }
[Serializable]public sealed class TutorialStep {
 public string id,title,text,controls;public int module,stage;public TutorialAction action;
 public TutorialStep(string key,string name,string body,string keys,int at,int section,TutorialAction needed){id=key;title=name;text=body;controls=keys;module=at;stage=section;action=needed;}
 public static TutorialStep[] FirstFlow()=>new[]{
  new TutorialStep("move","ENCUENTRA TU CAMINO","Muévete en cualquier dirección y mira alrededor. Puedes detenerte y volver atrás.","WASD + RATÓN",0,0,TutorialAction.MoveCamera),
  new TutorialStep("sprint","CORRE CON LIBERTAD","Mantén SHIFT para correr más rápido. Suéltalo para moverte con más precisión.","SHIFT + WASD",1,0,TutorialAction.Sprint),
  new TutorialStep("short","SALTO CORTO","Pulsa y suelta enseguida. El salto es inmediato y no necesita coincidir con la música.","TOQUE DE ESPACIO",2,0,TutorialAction.ShortJump),
  new TutorialStep("held","SALTO LARGO","Mantén el salto para alcanzar más altura y llegar a plataformas alejadas.","MANTÉN ESPACIO",3,0,TutorialAction.HeldJump),
  new TutorialStep("novas","REÚNE NOVAS","Recoge NOVAS para desbloquear personajes. Reúne 5 para completar este reto. ¡Conseguir todas las del recorrido te acerca a Mastered!","ACÉRCATE A UNA NOVA",4,0,TutorialAction.Novas),
  new TutorialStep("slide","APROVECHA LA PENDIENTE","Corre y deslízate bajo el arco. La bajada te impulsa; la subida te frena. No puedes levantarte bajo un techo.","CTRL O C CON IMPULSO",19,1,TutorialAction.Slide),
  new TutorialStep("climb","AGÁRRATE Y SUBE","Salta hacia el borde marcado. Mantén salto para agarrarte y avanza para subir.","ESPACIO → W PARA SUBIR",22,1,TutorialAction.Climb),
  new TutorialStep("wallrun","CORRE POR LA PARED","Salta junto a la superficie marcada y continúa avanzando. Puedes mirar libremente sin soltar la pared.","SALTO + AVANZAR",24,1,TutorialAction.WallRun),
  new TutorialStep("walljump","IMPÚLSATE DESDE LA PARED","Pulsa ESPACIO mientras corres por la pared. Salta hacia la otra pared para seguir encadenando impulsos.","ESPACIO DESDE LA PARED",26,1,TutorialAction.WallJump),
  new TutorialStep("pad","DEJA QUE TE IMPULSE","Toca el centro del disco. Prepara tu aterrizaje y orienta el movimiento en el aire.","TOCA EL IMPULSOR",28,1,TutorialAction.JumpPad),
  new TutorialStep("chase","LA BARRERA TE SIGUE","¡La barrera te persigue! Sigue avanzando y corre para ganar ventaja. Mira atrás para verla.","SHIFT PARA GANAR MARGEN",42,2,TutorialAction.Chase),
  new TutorialStep("zip","VIAJA POR EL CABLE","Acércate al extremo y agárrate. Los cables eléctricos de doble sentido también permiten volver.","E PARA AGARRAR · ESPACIO PARA SOLTAR",43,2,TutorialAction.Zipline),
  new TutorialStep("deadline","LLEGA A TIEMPO","Cuando acabe la canción, tendrás 5 segundos extra para llegar. Si no alcanzas la meta, tendrás que empezar de nuevo.","MIRA EL TIEMPO RESTANTE",44,2,TutorialAction.Read),
  new TutorialStep("checkpoint","UN LUGAR PARA REINTENTAR","Cruza el checkpoint para guardar un punto seguro. Si caes, vuelves allí con la música y el tiempo de ese momento.","CRUZA EL PRÓXIMO CHECKPOINT",45,2,TutorialAction.Checkpoint),
  new TutorialStep("rhythm","TU ESTILO, TU RITMO","Sigue el ritmo para ganar puntos de estilo con PERFECT y GOOD. Tú decides cuándo saltar: seguir la música es opcional.","EL RITMO ES OPCIONAL",47,2,TutorialAction.Read)
 };
 public static string Objective(TutorialStep step){switch(step.action){case TutorialAction.MoveCamera:return "Muévete con WASD y mira alrededor";case TutorialAction.Sprint:return "Corre manteniendo SHIFT";case TutorialAction.ShortJump:return "Haz un salto corto";case TutorialAction.HeldJump:return "Prueba el salto largo";case TutorialAction.Novas:return "Recoge NOVAS";case TutorialAction.Slide:return "Deslízate bajo el arco";case TutorialAction.Climb:return "Agarra el borde y sube";case TutorialAction.WallRun:return "Corre por la pared marcada";case TutorialAction.WallJump:return "Salta desde la pared";case TutorialAction.JumpPad:return "Usa la plataforma impulsora";case TutorialAction.Zipline:return "Prueba la tirolina";case TutorialAction.Chase:return "Corre para mantener tu ventaja";case TutorialAction.Checkpoint:return "Alcanza el próximo checkpoint";default:return "Revisa la explicación";}}
}
}
