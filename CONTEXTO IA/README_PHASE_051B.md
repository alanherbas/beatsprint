# Fase 05.1b — cadencia libre, aterrizajes, juicios y SFX

Actualización Fase 06: el pendiente histórico de generación musical 3D se aborda ahora en la escena separada `Parkour_Procedural`. Hay mediciones de composición por sección y recorrido automatizado real; la percepción humana del contraste sigue requiriendo validación manual. Ver [checklist y límites](README_PHASE_06_CHECKLIST.md). El resto de este documento conserva los resultados originales de 05.1b.

Escena: `Assets/_Beatsprint/Scenes/Parkour_Prototype.unity`. Abrir y pulsar Play, sin regenerar. WASD/ratón/Espacio/Shift/Ctrl-C/ESC conservan funciones; R reinicia desde resultados. No se añadió auto-run, carriles ni generador de parkour.

## Diagnóstico antes de cambiar física

`ParkourJumpMeasurement.Baseline` ejecutó el controlador anterior en Play con Keyboard virtual del Input System y CharacterController real. Cuatro objetivos de FPS:30/60/120/144; taps nominales30/70/120ms, salto mantenido y seis entradas de50ms separadas60/134s.

- Los taps de50ms ya producían6/6saltos en los cuatro casos. **No había un cooldown ni un bloqueo de animación** que impidiese toda repetición musical.
- Con liberación a70ms aparecieron vuelos de405–448ms; con120ms,448–512ms. Esos vuelos podían superar los447.761ms del beat134. La altura y duración dependían de cuánto había ascendido el personaje antes de multiplicar su velocidad vertical por0.5.
- Mantenido:661–704ms en esa medición. No debe tratarse como salto de un beat a134BPM.
- Entrada y evento de despegue se observaron en el mismo frame. Los timestamps DSP de esa pasada avanzaban por bloques de~21.333ms: un delta registrado0 no afirma latencia física/hardware cero. Las pruebas nuevas añaden reloj realtime de alta resolución y dato de simulación.
- El GroundProbe anterior podía notificar aterrizaje con pies a~55–87mm sobre el suelo, frente a35mm del skin del controlador. Se redujo la distancia de consulta a la tolerancia real de skin, evitando consumir un buffer sobre una falsa llegada anticipada.
- VisualRoot se escribía sólo desde LateUpdate; no tenía autoridad sobre Jumped, inputs o collider. Su suavizado visual hacía menos evidente el contacto, pero no era la causa de vuelos largos.

CSV original inmutable: `TestResults/Phase051B/Baseline.csv`; resumen `Baseline.txt`. No se presenta este diagnóstico como un fallo universal de todos los taps anteriores.

## Dos comportamientos dentro del salto libre

`ParkourMotor` se extendió sin reescribir el movimiento horizontal. El salto largo conserva `gravity=28m/s²`, `jumpHeight=1.7m` y despegue inmediato. No se cambió Physics.gravity global ni RhythmJumpGate del runner.

Para pulsaciones rápidas, el perfil corto usa:

| Campo de ParkourSettings.asset | Inicial | Significado |
|---|---:|---|
| Short Jump Flight Seconds |0.410s|Objetivo de vuelo en suelo a igual altura, no un timer musical |
| Short Tap Maximum Hold |0.150s|Ventana de liberación para elegir perfil corto |
| Short Jump Gravity |40m/s²|Gravedad del perfil corto desde la liberación hasta contacto |
| Gravity / Jump Height |28 /1.7m|Perfil mantenido original |
| Jump Buffer / Coyote Time |0.14 /0.12s|Se conservan; una única solicitud pendiente |

Se inicia inmediatamente con la velocidad del perfil mantenido. Si se suelta dentro de150ms, se calcula **una sola reducción** de velocidad ascendente con la altura ya recorrida y tiempo restante del perfil corto. Después la gravedad corta es constante durante el resto del vuelo; no cambia al final, por un beat o por una animación. No se añade impulso ni se fuerza de golpe velocidad descendente. Si la liberación ya no permite ese perfil, se conserva la liberación variable del salto mantenido.

Si el tap completo quedó almacenado en el buffer y Espacio ya está suelta al aterrizar, el despegue usa directamente velocidad inicial `shortGravity * shortFlight /2`. No se pierde la entrada ni se obliga a mantener la tecla. Repetir pulsaciones en el aire no añade impulsos ni aplica recortes ilimitados al mismo salto. El aterrizaje habilita el siguiente salto en el primer subpaso válido; no espera el siguiente beat.

La mayor gravedad corta es específica del personaje y elegida para dar altura útil de parkour con vuelo breve. Un salto simétrico de0.410s con gravedad28 sólo alcanzaría~0.588m; con40 alcanza~0.841m. Subir la gravedad global o acortar el salto largo dañaría el recorrido existente. Mantener Espacio conserva el alcance de brechas/bordes, y las pruebas del obby lo verifican por separado.

El resultado medido puede variar por frame/contacto y altura del terreno. En suelo inferior el personaje cae físicamente hasta encontrarlo; no se teletransporta al terminar0.410s. Esta duración no promete saltar un beat a cualquier BPM. A180BPM un beat son0.333s, por lo que se prueba explícitamente la alternativa de dos beats.

## Aterrizaje elástico

ParkourBouncyVisual usa una respuesta amortiguada analítica: squash negativo al contacto, pequeño overshoot y retorno a reposo. Parámetros del componente:

- Landing Squash0.25, Damping13, Frequency3.2Hz.
- Soft Landing Speed5m/s y Hard Landing Speed12m/s escalan la respuesta con impacto real.
- Límite de escala vertical relativo0.70..1.18; expansión lateral acotada. Collider y PhysicsRoot no se escalan.
- Un nuevo Jumped cancela la recuperación de aterrizaje y muestra stretch: la animación nunca retrasa el input.
- Orejas reciben un acento de esa respuesta; anillo y partículas siguen el evento real.
- Camera Landing Impulse0.10m es moderado y conserva la protección/colisiones de la cámara actual.

La prueba de feedback midió squash mínimo0.8526 y overshoot1.0306 para un salto corto normal; raíz física y altura de cápsula intactas. No equivale a una valoración humana de satisfacción.

## PERFECT / GOOD / FREE visibles

El evaluador existente conserva ventanas simétricas al beat completo: PERFECT≤50ms, GOOD≤120ms. Ya no hay puntos FREE:100/50/0. No se modifican A+, Mastered o dificultad.

Nuevo `ParkourRhythmHud` sobre el Canvas uGUI/TMP existente: un panel con STYLE total, último juicio y un único texto animado. PERFECT muestra+100 en lima y GOOD+50 en rosa; FREE no genera popup, no resta puntos y siempre permite actuar. Duración inicial0.8s, fade y escala pequeños; no hay cola ni creación de objetos por juicio. Pausa congela la animación/puntuación; muerte/reintento limpia la tentativa. Activar/desactivar el evaluador no duplica suscripciones ni puntos.

Configuración: `Assets/_Beatsprint/Parkour/ParkourRhythmFeel.asset` > Enable Style Score, Show Rhythm Hud, Judgement Duration y ventanas. La puntuación la calcula el evaluador una vez por evento; el HUD sólo presenta datos. Dos acciones reales distintas —aterrizar y despegar, por ejemplo— pueden recibir premios distintos, sin que eso sea doble clasificación de un mismo evento.

Las capturas `PerfectHUD.png` y `GoodHUD.png` incluyen el Canvas y muestran STYLE100 y150. La prueba inyecta acciones por el evaluador usando el tiempo real del reloj para verificar UI; el recorrido continuo verifica aparte las acciones físicas reales. Se pausa momentáneamente el proceso para las capturas, sin alterar el archivo musical.

## Sonido

Se sustituyó la síntesis tenue sólo en memoria por12 WAV originales persistentes y asignados. Hay cuatro ganancias independientes y un pool global de6voces. Misma clave no puede sonar dos veces en el mismo frame, con cooldown configurable por tipo. El sonido de muerte puede recuperar una voz si el pool está lleno; no roba la fuente musical. Ver [README_GAMEPLAY_AUDIO.md](README_GAMEPLAY_AUDIO.md).

Se añadió únicamente el evento observacional `ParkourSession.CheckpointActivated` para oír checkpoints aceptados, sin modificar su política de spawn/ventaja. NovaCollect y Bounce tienen clip/API preparados; la escena no incorpora NOVAS nuevas ni rebote físico.

## Protección y configuración

Backups de archivos y hashes: `Backups/Phase051B_20261125/`, rama de referencia `checkpoint/before-phase051b`. El working tree ya contenía fases previas sin commit y no se revirtió. Copia de escena antes de guardar: `Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051B.unity`.

Herramienta idempotente: **Tools > Beatsprint > Phase 05.1b > Apply Cadence HUD and Gameplay Audio**. Usa Editor/AssetDatabase; añade sólo lo necesario al prototipo existente. No es necesario ejecutarla para probar la entrega guardada. No escribe YAML manualmente ni sobrescribe el audio original.

Nuevos archivos: `Scripts/Parkour/ParkourRhythmHud.cs`; `Editor/ParkourJumpMeasurement.cs`, `Parkour051BSetup.cs`, `Parkour051BCadenceTests.cs`, `Parkour051BFeedbackTests.cs`, `Parkour051BAudit.cs`, `Parkour051BFullMusicVisuals.cs`;12 WAV con sus metas y copia de escena. Modificados: `ParkourMotor`, `ParkourSettings`, `ParkourBouncyVisual`, `ParkourMusicFeedback`, `RhythmActionEvaluator`, `ParkourRhythmFeelSettings`, `ParkourActionAudio`, `ParkourSession` (evento observacional), los dos settings assets y Parkour_Prototype mediante Editor. También se actualizan las dos guías técnicas de movimiento/feel y se crean estas dos guías051B/audio. Los cambios previos existentes en Git no pertenecen todos a esta fase.

## Pruebas y métricas

Informes en `TestResults/Phase051B/`, logs `Logs/Phase051B_*.log`. Resultados reales ya medidos:

| Prueba | Resultado |
|---|---|
| Cadencia libre |72casos:68obligatorios PASS y4diagnósticos de180BPM a un beat |
|134BPM, suelo plano, una pulsación por beat |12series x6:72/72despegues y aterrizajes; objetivos30/60/120/144FPS; jitter0/±15/±30ms |
| Duración corta, series134 |Media0.404461s;0.399160..0.410140s observados |
| Duración corta,244contactos planos/directos |Media0.404298s;0.389287..0.412052s; no incluye mantenidos, diagnóstico180 ni rampa |
| Altura en12taps individuales |0.810..1.086m de elevación; liberación30/120ms o press+release dentro del mismo frame |
| Mantenido,4casos |Media0.680468s;0.666816..0.688733s; altura~1.663..1.670m integrada, objetivo1.7m conservado |
| Buffer previo al contacto |2/2saltos por caso;8/8en cuatroFPS. Entre notificación de suelo y nuevo despegue:~0.07..16.67ms, como máximo un frame observado |
|180BPM un beat |6entradas/4saltos por caso: físicamente incompatible con esta duración, no se aprueba1:1 |
|180BPM dos beats |Todas las series6/6con variaciones±15/±30ms aprobadas |
| Elasticidad y UI |Squash0.8526/overshoot1.0306; PERFECT+100, GOOD+50, total150; FREE0; pausa y reset aprobados |
| Audio |12clips/fuentes comprobados, picoPCM0.82, ganancias por canal y límite6voces/deduplicación aprobados |
| Obby completo con persecución |PASS,3saltos,3aterrizajes,1slide,1grab,1climb, ambos checkpoints y victoria; sin muertes/teletransportes/quitar colliders |
| Regresión del movimiento libre |PASS:WASD/cámara/coyote/buffer/slide/ledge/vacío/Chase/checkpoint/pausa/fin de clip/reintento |

El generador de entradas entrega cada pulsación en el primer frame disponible y conserva sus bordes. La primera versión del test de30ms podía saltarse completamente una ventana menor que un frame de30FPS; se corrigió el fixture, no se atribuyó esa falta de input al motor. Se añadió la prueba explícita con ambos bordes en el mismo frame. Los cambios de Fixed Timestep fueron0.01/0.02/0.033333 según caso; no se afirma un factorial completo de todos los parámetros.

En total se registraron276entradas y268despegues/aterrizajes: las8diferencias corresponden a los cuatro diagnósticos incompatibles180BPM. Las181observaciones de buffer aéreo muestran una solicitud pendiente, no una cola. El delay de input de una entrada anticipada incluye esperar contacto físico; las cifras de espera entre aterrizajes de las series normales también incluyen esperar a la siguiente pulsación voluntaria. No interpretarlas como cooldown.

La altura del caso AfterRamp en el primer CSV acumulaba también la aproximación por rampa; no se usó como altura de un salto corto. Se corrigió exclusivamente esa medición del fixture y se repitieron los cuatro casos: `RampHeights.txt/csv` dan0.937..0.983m y0.394965..0.409905s, con1/1salto y aterrizaje en cadaFPS y despegue sobre la cubierta elevada. El informe original de72casos se conserva, sin reemplazarlo silenciosamente por los cuatro casos nuevos. No se cambió la física para esta repetición.

El obby midió frame mediano16.67ms/P9517.29ms; regresión de movimiento16.67ms/P9517.18ms en Editor. No es benchmark standalone Windows1080p ni garantía de60FPS. La ejecución del obby utiliza headings de cámara por API para dirigir teclado, sin sustituir una revisión humana del ratón o de la sensación de salto.

Pruebas repetibles con Unity cerrado: Unity.exe6000.5.5f1 `-batchmode -force-d3d11 -projectPath "<proyecto>" -executeMethod <método> -logFile <ruta>`:

- `ParkourJumpMeasurement.Baseline`: sólo corresponde al motor previo; su CSV se conserva. No volver a ejecutar sobre el motor nuevo para llamarlo baseline.
- `Beatsprint.Editor.Parkour051BCadenceTests.Batch`: entradas reales de teclado sobre fixtures temporales, framerates objetivo30/60/120/144, cadencias90/134/180, variación±15/±30ms, buffer, hold, carrera, frenado y rampa. BPM indica el metronomo de entrada: no se altera freak_it.wav a134.
- `Beatsprint.Editor.Parkour051BFeedbackTests.Batch`: salto, elasticidad, UI real,100/50/0, pausa,12fuentes/ganancias, deduplicación/límite de voces, checkpoint y muerte.
- `Beatsprint.Editor.Parkour051BCadenceTests.RampHeights`: repetir sólo los cuatro casos de rampa con altura de salto separada de aproximación; escribe un informe aparte.
- `Beatsprint.Editor.Parkour051BFullMusicVisuals.Batch`: reproducción completa con input/persecución desactivados sólo en la instancia de test; no guarda escena ni crea otro recorrido.
- `Beatsprint.Editor.Parkour051BAudit.Batch` con `-quit`: configuración/idempotencia, colliders, reloj, fronteras de grado y hashes protegidos.
- Regresiones existentes de movimiento, obby completo, runner fijo y procedural se ejecutan en procesos separados. Los fixtures de pruebas reposicionan al actor entre casos; el obby completo no lo teletransporta.

Todos los métodos pertenecen a `Beatsprint.Editor`; las pruebas de Play salen solas y no reciben `-quit`. Los procesos de prueba silencian temporalmente AudioListener y restauran al salir. No se guardó mute ni se reprodujo audio externo por altavoces. Las verificaciones de fuente/PCM no sustituyen una escucha humana de audibilidad y balance.

### Regresiones y aceptación

Runner fijo PASS en Play:countdown3s, muerte/reintento, ambos giros, ocho cambiosA/D, saltos durante las curvas, NOVA y victoria/reinicio. El test heredado desactiva otros hazards durante el recorrido controlado, tras probar una muerte real; no equivale a esquivar todo manualmente.

Runner procedural PASS:185.195s observados frente185.173s objetivo,12giros,261/261NOVAS,415eventos de beat, muerte/reintento, pausa y victoria100%. Receta/geometría conservadas; mediana16.68ms/P9517.40ms de Editor. Diferencia de22ms de llegada observada, no un cambio a la canción o a su tempo.

Auditoría PASS: colliders/transforms iguales a copia previa, setup idempotente, reloj/HUD únicos,27casos de fronteras90/134/180 y100/50/0; SHA256 de escenas runner, RunnerMotor y BeatClock intactos. Las pasadas finales compilaron sin errores; los logs preliminares conservan un error de importador obsoleto corregido usando SampleSettings y la primera falla del fixture corto de30ms. No se oculta su existencia ni se presentan como la versión final.

Visualizadores de canción completa PASS:186.184s observados, clip original completo y1s adicional de reloj silencioso; seis modos,25cambios,416beats únicos y4363lecturas de señal. Intensidad filtrada media en ventanas suaves/fuertes0.0806/0.7736,2633/3182observaciones. El actor permaneció quieto y activo; no hubo victoria ni errores. Se deshabilitaron input y Chase sólo en la instancia temporal para permitir esta prueba larga, sin guardar escena ni generar recorrido. Mediana16.65ms/P9517.15ms de Editor. Ver `FullMusicVisuals.txt`. **Este resultado no valida contraste de obstáculos/gameplay en un nivel procedural3D.**

Guías aplicadas: `unity:using-unity`, unity-cli, craft-game-floors/audio y create-ui/uGUI, con las páginas locales UICanvas y RectTransform del paquete instalado. Se reutilizó el Canvas/TMP existente con APIs6000.5; no se instaló paquete ni se migró a UI Toolkit. Capturas del HUD revisadas a1920x1080, sin prometer benchmark de Player a esa resolución.

| # | Criterio | Evidencia y pendiente |
|---|---|---|
|1–2|Compilación y motor libre|Editor/Play y regresión de movimiento aprobados |
|3–4|Corto consistente/largo conserva alcance|CSV de cadencia, held y obby continuo aprobados |
|5|Tap cada447.761ms a134|72/72mediante teclado virtual/Input System real; pulsación humana pendiente |
|6–8|Sin doble salto/buffer/sin bloqueo al aterrizar|Casos de vuelo y buffer, incluidos ambos bordes en un frame, aprobados |
|9–10|Squash visible/rebote satisfactorio|Transform visual medido, collider intacto; satisfacción y lectura a ojo pendientes |
|11|Impulso de cámara moderado|Máximo0.122m durante caída fuerte de14.70m/s; comodidad humana pendiente |
|12–14|PERFECT/GOOD/puntos|Capturas uGUI revisadas y100/50/150comprobados |
|15|FREE sin penalizar|Evento válido,0puntos y sin popup nuevo comprobados |
|16–17|SFX audibles/música protagonista|12PCM/fuentes/ganancias verificados; **escucha y balance humanos pendientes**, prueba automática muda |
|18|Sin duplicación de sonidos|Guardas de frame/cooldown y máximo6voces aprobados |
|19–20|Chase/checkpoints/pausa/muerte/reintento|Obby con Chase y suite completa de movimiento/feedback aprobados |
|21–22|Runners intactos/consola|Regresiones y hashes aprobados; sin errores finales |
|23|Rendimiento razonable|Métricas reales de Editor anteriores; Player1080p no medido |
|24|Contraste musical3D pendiente|Documentado abajo, **no aprobado como gameplay procedural** |

Prueba manual sugerida: abrir Parkour_Prototype, tocar Espacio al pulso de134BPM sobre la salida plana; mantener para las brechas/ledge; comprobar que se puede volver a saltar durante el squash. Buscar PERFECT/GOOD y mirar STYLE; hacer acciones FREE, slide, checkpoint y caída. Escuchar los canales normales, ajustar SFX/Rhythm/UI en el asset si hace falta, pausar y reintentar. No ejecutar las herramientas batch para una prueba de escucha porque silencian deliberadamente el listener de ese proceso.

## Pendiente de Fase06

**El contraste de gameplay entre breakdowns y drops en recorridos 3D completos queda pendiente de validar en Fase 06.**

Parkour_Prototype sigue siendo el circuito fijo, con música y visualizadores independientes. No se creó ahora otro nivel, no se rehízo el generador runner y no se marcó como aprobada una generación musical3D inexistente. La futura validación de módulos deberá conocer los perfiles corto y mantenido del motor libre.

Commit sugerido: `feat: stabilize free jump cadence and add elastic landings rhythm HUD and assigned SFX`
