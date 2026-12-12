# Fase 09.4 — Consolidación jugable de clase

09/12/2026. Unity 6000.5.5f1 / URP / Windows. GDD vigente completo leído en `GDD/Beatsprint_GDD_Maestro_v2_2026-12-06.docx`, sin modificar. Secciones aplicables: 6, 9–14, 17–20. [Decisiones posteriores del autor](GDD_CHANGE_REQUEST_094.md) delimitan la demo; la ruleta final sigue aplazada. No es empaquetado/distribución 09.5.

## Auditoría, implementación y riesgos

| Requisito | Archivos reales | Evidencia |
|---|---|---|
| Cola sin pausa por escena/estado | MusicImportQueue, ImportGameplayBudget, MainMenuImportPanel | Lote de 12 archivos, canción completa, pausa, resultados, regreso y cancelación |
| Cuatro modos y Jugar elegido | MainMenuHome, DemoBuildProfile/MainModeSelection, MainMenuUI | Selección/ruta, teclado/EventSystem y capturas |
| Volver contextual | MainMenuNavigation, MusicLibraryReturnState | Biblioteca → Opciones → Volver; editor/Tap; resultados |
| HUD compacto y barra | PlayerGameHud, RouteProgressBar, ChaseWarningSignals | Lectura del progreso real y retroceso; sin avisos de dirección |
| Cable visible | ZiplinePresentation, ParkourZipline, lectura ZiplinePrompt | Alcance real, ambos extremos, vista hacia atrás y collider intacto |
| Legacy demo | DemoBuildProfile, MainMenuDemoLegacy, GameFlowController, GameSessionBridge | Perfil demo solo 01; perfil normal mantiene 15 pruebas |

Riesgos revisados: competencia por CPU/disco/audio, cambios de foco/cursor, historial de navegación, bloqueo demo contaminando guardados, decoración con colisiones y lecturas de progreso confundidas con reglas de juego. No se modifica el estimador de duración ni las reglas físicas/deadline de 09.3b.

## Importación

Se reutiliza **una sola MusicImportQueue**, hija del GameFlowController persistente. Preparación, countdown, gameplay, pausa y resultados ya no forman parte de `Suspended`. La vista previa tampoco detiene toda la cola. Únicamente la coordinación explícita de paquetes ZIP utiliza su gate existente para evitar escrituras incompatibles.

La carga pesada sigue limitada a un archivo/analizador de cola. Los workers reciben cancelación y flags puros; no manipulan GameObjects/AudioClips. Cuando hay partida o preparación, se conserva el pequeño presupuesto de conversión PCM por frame y el gate de worker desacelera su trabajo. Frames lentos reducen ritmo de trabajo en vez de provocar pausas repetidas indefinidas. No se crea otro reproductor ni se recarga la música de la partida para importar.

El commit por archivo, staging, deduplicación y protección del BPM manual se mantienen. Una canción pendiente de ritmo muestra estado pendiente y su Jugar no está habilitado; una entrada completada puede utilizarse sin esperar el resto. El progreso distingue archivos añadidos de trabajos pendientes, incluido el BPM diferido. Cancelar conserva confirmadas y elimina staging incompleto. El audio original nunca se borra.

El panel compacto solo aparece dentro de Mi música y sus subpantallas; no ocupa el menú principal ni gameplay. Cuando finaliza el trabajo no muestra importación activa ni Cancelar. La cola sobrevive a escenas durante la sesión, **no se promete reanudación automática del lote después de cerrar el ejecutable**. El aviso de recuperación y las entradas confirmadas existentes sí se conservan.

## Menú y navegación provisional

Área de Bunnybot/apariencia elegida, NOVAS y Personalizar separada de las cuatro tarjetas: Tutorial, Legacy, Práctica y Mi música. Seleccionar una tarjeta no inicia otra práctica escondida: el único Jugar abre el modo seleccionado. El modelo de selección reside en el controlador persistente y es independiente de la vista, reemplazable por la ruleta futura. El retrato de Bunnybot es una ilustración UI provisional mediante formas simples, sin modelo final ni otro AudioListener.

Opciones, Créditos y Salir son secundarios. Salir pide confirmación. El historial de subpantallas restaura el contexto anterior; biblioteca mantiene sus IDs, filtros y scroll. Los resultados vuelven al selector de su modo o a la biblioteca/playlist; Menú principal continúa como acción explícita. El nombre visible es **Tutorial**; IDs `FirstFlow`, recetas y progreso guardado no cambian.

La pausa reutiliza la misma pantalla de opciones, con prioridad de foco sobre gameplay y sin consumir tiempo musical. Volver retorna a pausa; Continuar restaura la cámara. No se añade el botón inerte de pausa al HUD.

## HUD y tirolinas

El HUD muestra NOVAS, tiempo cuando procede, STYLE, juicio opcional y aviso breve de checkpoint. La barra horizontal utiliza exactamente `ParkourProgress.Distance / route.Length` y `ChaseZoneController.Distance / route.Length`; Bunnybot puede retroceder en ella y el marcador rojo representa la frontera real. No calcula el peligro mediante distancia XYZ ni escribe en el controlador de persecución.

Los avisos direccionales y frases repetitivas de margen salen del HUD normal; el diagnóstico permanece tras el HUD QA de desarrollo. Se desactiva el cuadrado luminoso de suelo en el HUD de juego y se usan bordes rojizos discretos, sin destellos. Son cambios de presentación; frontera letal, checkpoints, gracia de cinco segundos, salto, gravedad y geometría quedan intactos.

Las tirolinas conservan anclajes, velocidad, interacción y colliders. Se engrosa el cable y se añaden extremos/anillos visuales sin colliders activos. El prompt **E · Agarrar tirolina** solo aparece dentro del alcance y condiciones reales; al engancharse muestra **Espacio · Soltar** si el cable permite soltar. No se fuerza la cámara. El tutorial conserva su módulo existente.

## Perfiles de build

- `Beatsprint/Build/09.4 Demo QA Windows`: define de compilación **BEATSPRINT_CLASS_DEMO**; solo Legacy 01 con `developmentTrack`/freak_it existente. 02–15 permanecen Próximamente aunque el guardado canónico ya los tenga completados. Ganar 01 muestra Más niveles próximamente. El tutorial sigue habilitando Legacy según las reglas existentes.
- `Beatsprint/Build/09.4 Normal QA Windows`: sin el define; conserva progresión y pruebas provisionales de las 15 entradas. No es un bypass de progreso de la demo.

El perfil no cambia el esquema JSON ni borra desbloqueos. La build de prueba no es la distribución 09.5: no incorpora canciones personales nuevas, rutas de audio empaquetadas ni formulario Word. Builds previas se preservan antes de reconstruir.

## Pruebas y aceptación

Resultados reales, capturas, logs y checklist: [TestResults/Phase094](../TestResults/Phase094/). No interpretar un fixture de meta como recorrido humano completo. La automatización usa perfiles privados y silencia el AudioListener, por lo que confirma estado de reproducción y sincronización, no escucha humana.

### Resultados ejecutados

| Entorno | Resultado | Evidencia |
|---|---:|---|
| Windows demo final | **84/84**, cero errores críticos | [FinalDemo](../TestResults/Phase094/FinalDemo/Integration.txt) |
| Windows normal final | **129/129** | [FinalNormal](../TestResults/Phase094/FinalNormal/Phase082.txt) |
| Reapertura en proceso nuevo | **7/7** | [Reopen](../TestResults/Phase094/FinalNormal/Reopen.txt) |
| Editor Play Mode | **30/30** | [Editor](../TestResults/Phase094/Editor/Integration.txt) |
| Compilaciones demo/normal | Cero errores; siete advertencias cada una | [Demo](../TestResults/Phase094/Build_DemoTest.txt), [normal](../TestResults/Phase094/Build_NormalQA.txt) |

Los Player.log finales no presentan NullReferenceException ni errores críticos. El lote de **12 archivos** pasó de **1 a 7 añadidos durante un recorrido físico completo de 37.5 s**; lo restante continuó hasta terminar al regresar. Pendientes no jugables, cancelación antes del commit, staging vacío, duplicados y conservación de confirmadas se verificaron. Durante una pausa de 2 s el worker siguió en Validating sin suspensión; no se inventa una publicación adicional en ese intervalo.

Muestra aislada de 2.248 frames: media **16.671 ms**, P95 **16.769 ms**, máximo **20.774 ms**. Equipo: Core Ultra 9 275HX, RTX 5080 Laptop, 32175 MB RAM, Windows, 1080p. La repetición final dio 16.675/16.767/22.739 ms y coexistió con otro player QA. No es una garantía de 60 FPS en cualquier equipo, carpeta o geometría. Se confirmó reproducción activa continua, pero los altavoces están silenciados en automatización: la escucha humana permanece pendiente.

Se probó el deadline real cerca del EOF: pausa congela gracia, llegar en gracia gana, agotarla produce GAME OVER y repetir vuelve al comienzo conservando receta. La medición desde el frame que observó la gracia hasta GAME OVER fue **4.984 s**, coherente con cinco segundos y resolución de un frame. En Editor, una ruta física Mastered reunió **93/93 NOVAS en 42.564 s**, audio de 45 s y persecución activa. No certifica todas las rutas verticales humanas.

Las quince entradas Legacy normales se generaron/cargaron y sus resultados provisionales se guardaron; las victorias se activaron con fixtures explícitos de meta, no se anuncian quince recorridos humanos completados. El demo bloqueó 02–15 tanto desde UI como desde el backend, incluso con un registro de completado existente y después de ganar 01.

Revisión visual: primer pase detectó las orejas blancas poco distinguibles sobre blanco; se corrigieron fondo/acento y se revisaron capturas nuevas a **1920×1080 y 1280×720**. También se revisaron Mi música, opciones en pausa, Legacy Próximamente, HUD/frontera y cable en ambos ángulos. [Capturas finales](../TestResults/Phase094/FinalDemo/), [pase de revisión UI](../TestResults/Phase094/UiReview/). El HUD-frontera usa un checkpoint seguro preparado por QA para mostrar posiciones conocidas; no representa una travesía manual hasta allí.

El fixture histórico de teclado tuvo una intermitencia de estado en ventana oculta; se reforzó exclusivamente su dispositivo sintético con `InputState.Change` antes de que `ParkourInput` lo lea. El motor, bindings y detector didáctico no se modifican. Se conservan los intentos fallidos, sustituidos por las ejecuciones finales completas.

Permanecen separadas la revisión visual, las pruebas físicas automatizadas y la aceptación humana con un jugador nuevo. Inventario exacto: [TaskFiles](../TestResults/Phase094/TaskFiles.txt). Protección y hash del GDD: [Protection](../TestResults/Phase094/Protection.txt). Detalle de límites: [Results](../TestResults/Phase094/Results.txt).

### Checklist solicitado — implementación y evidencia automatizada

Estas marcas **no declaran aceptación manual del usuario**.

- [x] Unity compila, ambos perfiles construyen y los Player.log finales no tienen errores críticos.
- [x] Importación avanza durante una partida completa; estado de audio continuo y tiempos de frame medidos.
- [x] Pendientes no jugables; completas utilizables.
- [x] Cancelar conserva confirmadas y elimina staging incompleto.
- [x] Cuatro modos; Jugar abre el seleccionado; foco EventSystem probado.
- [x] Nombre Tutorial e IDs/progreso preservados.
- [x] Demo Legacy 01 con freak_it; 02–15 Próximamente mediante perfil independiente.
- [x] Volver contextual y cancelaciones sin pasos duplicados; capturas legibles en ambas resoluciones.
- [x] HUD sin textos direccionales de Chase ni estadísticas normales de depuración.
- [x] Barra Bunnybot/frontera implementada y ligada a progreso real reversible del jugador.
- [x] Cable/extremos legibles, prompts en alcance y trayecto eléctrico de ida/vuelta; decoración sin colliders activos.
- [x] Free/playlists/BPM/Tap/resultados y activación de checkpoint comprobados; sistemas físicos protegidos por hash.
- [x] Documentación, inventario y decisiones externas al GDD registrados.

Checklist manual del autor:

1. Jugar cada modo desde selección con ratón y teclado; revisar 1080p y 720p.
2. Importar una carpeta propia mientras se juega; probar pausa, resultados, regreso y cancelación.
3. Probar Tutorial, Legacy 01 y el bloqueo Próximamente de 02–15 con un guardado existente.
4. Revisar HUD/barra al retroceder y advertencias sutiles; confirmar parkour y checkpoints habituales.
5. Usar tirolinas desde distintas alturas/cámaras y enseñar E/Espacio a alguien nuevo.
6. Verificar audio subjetivo, Tap BPM, playlists y retorno conservando búsqueda/scroll.

Commit sugerido: `feat: consolidate class demo UI, continuous imports and readable parkour HUD`.
