# Beatsprint — Fase 05.1: rhythm feel y visuales continuos

Actualización Fase 06: la escena procedural libre mantiene estos efectos, SFX y juicios. MusicFeatureProvider admite un snapshot inmutable del mismo perfil usado para planificar el grafo. Los fondos visuales acompañan al jugador sin desplazar plataformas ni colliders. La música en directo continúa independiente del progreso. Ver [Fase 06](README_PHASE_06_CHECKLIST.md).

Abrir **Assets/_Beatsprint/Scenes/Parkour_Prototype.unity** y pulsar Play. Ya está configurada; no hace falta regenerar el nivel. Se conserva WASD, ratón, Espacio, Shift, Ctrl/C, ESC y R desde resultados. Música de prueba freak_it.wav a134BPM. Las acciones siguen siendo libres: no hay auto-run, espera al beat, cambios de velocidad física por beat ni aterrizaje musical impuesto.

## Auditoría y protección

> Vigente desde05.1b: HUD de juicios visible sin debug,100/50/0puntos, aterrizaje amortiguado y12WAV originales asignados con ganancias separadas. La síntesis tenue sólo en memoria y los flags ocultos por defecto descritos abajo son históricos. Ver [README_PHASE_051B.md](README_PHASE_051B.md) y [README_GAMEPLAY_AUDIO.md](README_GAMEPLAY_AUDIO.md). El circuito sigue fijo: el contraste de gameplay musical3D completo queda pendiente de Fase06.

Se reutilizaron ParkourMotor/StateChanged, ParkourBouncyVisual, ParkourOrbitCamera, ParkourSession, ChaseZoneController, checkpoints, BeatClock, MusicFeatureProvider/MusicAnalysisProfile, SkyAudioSignal, ReactiveSkyController, sus seis tipos de panel y ReactiveSkyBackdrop. El motor físico, controles, cámara y reloj no se reescribieron. No se creó otro análisis ni reloj musical.

Puntos encontrados: el evaluador anterior sólo registraba Jump/Land/Slide, sin clasificación ni consumidores de feedback; la señal en vivo actualizaba Samples/RMS/Bands a30Hz, y bandas usaban Lerp con factores fijos por lectura. La consulta del perfil interpolaba intensidad expresiva, pero devolvía RMS y bandas del frame anterior. Esto producía escalones incluso cuando el mesh se dibujaba cada frame. Las transiciones de modo ya tenían blend; se conservaron y se añadió una duración opcional en segundos.

Restauración: rama de referencia `checkpoint/before-phase051`, copia de fuentes y SHA256 en `Backups/Phase051_20261123/`. Antes de guardar cambios se creó con AssetDatabase `Assets/_Beatsprint/Scenes/Backups/Parkour_Prototype_PrePhase051.unity`. El working tree contenía fases anteriores sin commit; no se revirtieron ni atribuyeron sus cambios a esta fase. Prototype_01 y Procedural_Prototype conservan sus archivos y controles.

## Acciones y precisión opcional

RhythmActionEvaluator escucha Jumped, Landed, SlideStarted y StateChanged del motor. Entrar en LedgeHanging registra LedgeGrab; pasar de Climbing a Grounded registra ClimbComplete. Bounce y WallRunStart son puntos de integración mediante Record: **no hay una nueva habilidad de rebote ni wall-run**.

Resultado público `ParkourRhythmResult`: acción, tiempo de canción, índice del beat más cercano, error firmado en segundos, magnitud y grado. Evento C# `Evaluated`. La evaluación toma el tiempo relativo del archivo de BeatClock.MusicTime, no Time.time ni un timestamp DSP sin convertir:

```text
beatDuration = 60 / BPM
nearestBeat = round((songTime - offset) / beatDuration)
error = songTime - (offset + nearestBeat * beatDuration)
```

PERFECT si |error|≤0.050s; GOOD si |error|≤0.120s; FREE en otro caso. Ventanas simétricas y tolerancia numérica1e-9s para sus bordes. Se evalúa un único beat completo, no la unión de todas las subdivisiones. A BPM altos una ventana fija ocupa una fracción mayor del beat: eso es consecuencia de esas ventanas en milisegundos, no evaluación de subdivisiones adicionales.

Todas las acciones se ejecutan igual en los tres grados. No se escribe velocidad, gravedad, collider, posición ni duración del salto desde el evaluador. La puntuación de estilo es opcional y está desactivada inicialmente. Suscripciones/desuscripciones en OnEnable/OnDisable; no hay cola de acciones. Pausa/countdown/muerte/resultados rechazan evaluaciones; el reintento limpia la última muestra y puntuación de la tentativa.

## Feedback de movimiento

- ParkourActionFeedback mantiene seis anillos y dos trazos de slide. Un anillo corto aparece en jump/land/slide/grab/climb; aterrizaje escala el efecto según impacto. Los trazos de slide siguen visualmente al personaje sin colliders. Se reutilizan las partículas existentes.
- FREE conserva feedback normal; GOOD multiplica inicialmente1.12 y PERFECT1.25. Color, intensidad emisiva y acento del squash/stretch varían moderadamente. Los textos por acción están desactivados por defecto.
- ParkourBouncyVisual conserva el stretch, squash, inclinación al acelerar y tilt del slide. Añade Accent cosmético, limpieza en respawn y pausa de partículas. La cámara conserva su impulso moderado de aterrizaje existente; no se añadió shake brusco ni hit-stop.
- ParkourMusicFeedback mueve las orejas y un bob leve del hijo BunnybotPlaceholder. La amplitud/movimiento toma velocidad real y datos musicales, sin forzar pisadas al beat. VisualRoot sigue separado de PhysicsRoot.
- Veinte contornos de plataformas son LineRenderers sin collider. Veintidós renderers cacheados reciben variación moderada de base/emisión y acentos de graves, transitorios y acciones. No se mueven colliders ni se cambian alturas.
- Las partículas usan una textura radial original32×32 y material transparente compartido; no cubos opacos. No se crean objetos por beat o acción.

Para Blender: conservar la jerarquía documentada en README_PARKOUR_MOVEMENT.md. Sustituir BunnybotPlaceholder bajo VisualRoot; asignar los transforms reales de orejas en ParkourMusicFeedback. Si un Animator ya controla esos huesos, desactivar esta animación de transform o migrar sus valores a una capa aditiva para evitar dos escritores sobre el mismo hueso. Nunca aplicar esta capa al root motion o collider.

## Visualizadores continuos

Se mantienen DJWaveform, EqualizerBars, RadialRings, Oscilloscope, AbstractRibbons y PulseDiscs, además del skybox/backdrop. El perfil ya existente se reutiliza sin recalcular FFT de la canción.

1. `MusicFeatureLookup.GetInterpolatedFeaturesAtSongTime` interpola RMS, energía y bandas entre frames usando songTime double. Intensidades expresivas conservan la interpolación existente. Secciones/eventos siguen siendo discretos; las envolventes visuales suavizan su respuesta. No modifica perfil, hash ni receta.
2. `MusicFeatureProvider.interpolatePresentation=true` selecciona esa consulta únicamente para presentación y evita aplicar el filtro antiguo adicional. La consulta original utilizada por el planner se conserva.
3. `SkyAudioSignal.smoothPresentation=true` mantiene lectura ligera de audio a30Hz, pero hace crossfade de la onda en cada frame durante el intervalo entre lecturas. Bandas, RMS e intensidad reciben un único filtro exponencial dependiente de dt musical: attack0.035s y release0.16s. Un ataque rápido no obliga a una caída abrupta ni a un filtro lento en ambas direcciones.
4. La curva de intensidad, pulso del beat, acento transitorio y movimiento continuo se mantienen separados. El movimiento de fase integra la velocidad visual desde el tiempo musical y no multiplica bruscamente un timestamp por una intensidad cambiante. No depende de FixedUpdate.
5. Cambio principal de modo con SmoothStep y0.65s; suma de pesos conserva1. Los modos de soporte siguen visibles. La duración nueva cero mantiene la transición antigua medida en beats.

Los flags nuevos están activados en parkour y quedan desactivados en las escenas runner históricas. Sus recetas, generación y políticas de movimiento no cambian. La interpolación de onda en vivo introduce hasta un intervalo de lectura (~33ms) de transición visual; no retrasa controles ni audio.

## Configuración en Inspector

Asset principal: **Assets/_Beatsprint/Parkour/ParkourRhythmFeel.asset**.

| Campo | Inicial | Efecto |
|---|---:|---|
| Perfect / Good Window |0.05 /0.12s|Error absoluto al beat completo |
| Perfect / Good Multiplier |1.25 /1.12|Sólo feedback |
| Enable Style Score / Show Action Label |false /false|Opcionales; FREE también recibe feedback |
| Ring Duration / Radius |0.42s /1.05m|Pool existente; tamaño acotado |
| Emission Accent / Pulse Decay |0.65 /0.18s|Acentos visuales, sin luz blanca extrema |
| Ear Motion / Idle Bob |9° /0.018m|Sólo hijos cosméticos |
| SFX / Music / Rhythm Feedback Volume |0.18 /0.75 /0.10|Ganancias independientes0..1 |
| Maximum Simultaneous SFX |4|Capacidad del pool; cambiar antes de entrar en Play |
| Synthesize Missing SFX |true|Chirps originales si faltan clips |
| Show Debug Panel |false|Panel de desarrollo opcional |

En **Parkour Aero musical environment > SkyAudioSignal**: Smooth Presentation, Attack Time, Release Time e Intensity Curve. En **ReactiveSkyController**: Wave Scroll Speed, Transition Duration Seconds, Expressive Motion Speed, Pulse Duration/Intensity y Mode Cycling. En **ParkourMusicFeedback**: referencias a orejas, modelo, superficies y contornos. No tocar ParkourSettings ni ParkourMotor para ajustar la fuerza musical.

Los valores iniciales del perfil expresivo anterior (sensibilidad de barras, amplitud y transitorios) siguen disponibles en MusicAwareExpressive.asset. No se sobrescribió su configuración ni se reanalizó freak_it.wav. Para ajustar sólo esta escena, usar campos de presentación y el asset nuevo.

## SFX

ParkourActionAudio crea una vez hasta cuatro AudioSources y hasta cinco clips pequeños de seno con envolvente/fade, originales y sin descargas. Jump, landing, slide y bounce tienen slots de AudioClip; grab/climb reutilizan el tono de llegada. PERFECT añade un tono corto distintivo. No cambia pitch del archivo musical ni lo detiene al parar el personaje.

No había un mixer específico de parkour: se usa una capa de ganancias sobre sus fuentes. Los SFX son2D discretos, con amplitud contenida, sin ducking ni cambios al volumen del archivo importado. Se pueden asignar posteriormente grupos de un mixer existente a estas fuentes. Si el pool está ocupado se descarta la solicitud adicional y se registra Dropped para debug; no se roba la fuente de música. Pausa utiliza Pause/UnPause, muerte/respawn/resultados limpian voces; desactivar el componente restaura el gain musical previo.

Las pruebas batch silencian temporalmente AudioListener sólo en ese proceso y restauran al salir. No guardan mute ni modifican freak_it.wav. Se comprobó programación/reproducción de fuentes, no calidad subjetiva de escucha.

## Estados y depuración

BeatClock continúa como único reloj. Al pausar se congelan muestras, fase integrada, orejas, anillos y partículas. En reintento se limpian muestras/targets, estados del evaluador, anillos, trazos, voces y acentos de materiales; no se recrean pools. La política de checkpoint/fin musical de Fase05 se conserva.

Show Debug Panel muestra Song Time, BPM, Beat Index, error al beat cercano, última acción y grado, intensidad de sección frente a visual filtrada, modo principal y uso real del perfil/fallback. El panel no es HUD final. Show Action Label activa una sola etiqueta breve, sin crear popups por acción.

Herramienta idempotente: **Tools > Beatsprint > Phase 05.1 > Apply Parkour Rhythm Feel**. Salir de Play y guardar cambios antes de usarla. Añade componentes sólo si faltan, conserva objetos esenciales y hace respaldo antes de guardar. No hace falta ejecutarla para probar la escena ya configurada.

## Archivos

Nuevos bajo `Assets/_Beatsprint`:

- `Scripts/Parkour/ParkourRhythmFeelSettings.cs`, `ParkourActionFeedback.cs`, `ParkourActionAudio.cs`, `ParkourMusicFeedback.cs`, `ParkourRhythmDebug.cs`.
- `Editor/ParkourRhythmSetup.cs`, `ParkourRhythmValidation.cs`, `ParkourRhythmPlayValidation.cs`, `ParkourRhythmCourseChecks.cs`.
- `Parkour/ParkourRhythmFeel.asset`, `Parkour Musical FX.mat`, `Parkour Soft Dust.mat`, `Parkour Soft Particle.asset`, sus metas y copia de escena previa.

Modificados: `Scripts/Parkour/RhythmActionEvaluator.cs`, `ParkourBouncyVisual.cs`; `Scripts/Audio/MusicFeatureLookup.cs`; `Scripts/Visual/SkyAudioSignal.cs`, `ReactiveSkyController.cs`, `ReactiveSkyBackdrop.cs`; `Scenes/Parkour_Prototype.unity` mediante Editor. Se añadió esta guía y referencias en README_REACTIVE_SKY.md, README_PARKOUR_MOVEMENT.md y README.md. No se atribuyen los cambios anteriores que ya existían en Git a esta fase.

## Pruebas reproducibles

Con Unity cerrado, usar Unity.exe6000.5.5f1 con `-batchmode -force-d3d11 -projectPath "<proyecto>" -executeMethod <método> -logFile <log>`:

- `Beatsprint.Editor.ParkourRhythmValidation.Prepare` con `-quit`: configuración, límites simétricos, interpolación, FPS matemáticos, invariantes físicos/idempotencia/hashes.
- `Beatsprint.Editor.ParkourRhythmPlayValidation.Batch` sin `-quit`: feedback real, salto FREE, pools, pausa, ganancias, objetivos30/60/144FPS, cambio de modo, respawn y contraste del perfil real.
- `Beatsprint.Editor.ParkourRhythmCourseChecks.Batch` sin `-quit`: obby completo con Chase y eventos reales jump/land/slide/ledge/climb. Guía teclado real y headings de cámara por API; no mide comodidad humana del ratón.
- `Beatsprint.Editor.ParkourValidation.Batch` sin `-quit`: regresión completa del movimiento libre y sus fixtures.
- Wrappers heredados `ParkourFinalChecks.LegacyFixedPlay` / `LegacyRunnerPlay`: regresión de los runners anteriores, sin guardar escenas ni regenerar recetas.

Los fixtures reposicionan al actor entre casos aislados; la prueba del obby completo no teletransporta ni desactiva colliders. Los seeks silenciosos de la prueba de contraste sólo pertenecen al experimento, no a la lógica normal de parkour. Informes y capturas: `TestResults/ParkourRhythm/`; logs `Logs/ParkourRhythm*.log`.

## Resultados y límites

Resultados del código final medidos el23/11/2026:

- EditMode PASS:468 clasificaciones simétricas a90/134/180BPM con offsets, beats lejanos, límites exactos50/120ms y valores a ambos lados;1001 consultas interpoladas; filtros attack/release a15/30/60/144/240FPS matemáticos. Perfil inmutable y ausencia de cambios a colliders, motor, reloj y escenas runner por SHA256; configuración idempotente.
- Play de feedback PASS: salto FREE real inmediato con anillo/partículas/SFX y aterrizaje; sin auto-run ni escala física. Pausa0.8s, rechazo de acciones pausadas, estrés de24acciones con pools/voces constantes y rechazo de exceso de SFX; gain musical0/restauración; muerte/respawn limpia estados.
- Visuales en Play: objetivos30/60/144FPS en la misma prueba,106 observaciones de movimiento entre lecturas30Hz. Mayor cambio de peso por frame en transiciones0.0983; suma de pesos1, sin vaciar el fondo. Mediana7.07ms/P9517.04ms en esa prueba de tasas mezcladas; **no es benchmark1080p ni prueba de alcanzar todos los targets**.
- Contraste real, misma fuente/perfil: tras seek de prueba a113s, intensidad filtrada0.0337 y escala de onda0.3708; tras seek a168s,0.7625 y1.9012. Se midió0.5s después de cada entrada. Pitch1.0; no se cambió la canción ni se eligió otro BPM. Son consultas/ventanas experimentales, no etiquetas de breakdown/drop confirmadas por escucha.
- Obby continuo PASS con Chase:3saltos,2aterrizajes,1slide,1agarre,1subida;8eventos de feedback y9reproducciones de SFX,0solicitudes descartadas. Sin teletransportes, muertes ni quitar colliders; ambos checkpoints y victoria. Stretch/squash visual1.060/0.933, root físico intacto. Frame mediano16.66ms/P9516.94ms de Editor.
- Regresión de movimiento de Fase05 PASS en Play: teclado/ratón/cámara, coyote/buffer, paredes/slide, ledge válido/inválido, caída y muerte única, checkpoint, Chase, pausa, final/reinicio y final de clip. Mediana16.66ms/P9516.98ms.
- Runner fijo PASS en Play: muerte/reintento,3s, giros derecha/izquierda, ocho cambiosA/D, saltos musicales en ambas curvas, NOVA posterior y victoria/reinicio. El test heredado desactiva otros hazards sólo durante el recorrido controlado; no simula esquivar todos manualmente.
- Runner procedural PASS en Play:185.173s observados y objetivo185.173s,12giros,261/261NOVAS,415eventos de beat, muerte/reintento, pausa, victoria100% y restauración de coleccionables al reiniciar. Receta/geometría conservadas, sin errores de ejecución. Mediana16.66ms/P9517.18ms del Editor, no benchmark Player1080p.
- Las siete pasadas finales salieron con código0: configuración/EditMode, regresión de movimiento libre, feedback musical, obby continuo, runner fijo, runner procedural y auditoría/EditMode final. Sin errores de compilación ni excepciones/errores de ejecución en esos logs. Scene/physics/clock checks finales y setup idempotente aprobados; todos los reportes están en `TestResults/ParkourRhythm/`.

Revisión visual de la superficie tocada: feedback visibility3/5 — la captura `Action.png` muestra anillo y partículas durante un salto real; no oculta al personaje ni plataformas. La primera captura reveló motas cuadradas opacas; la pasada de corrección aplica alpha radial y tamaño decreciente, comprobados en la captura final. Se mantuvo la paleta cian/rosa/lima existente, sin puntuar ni rediseñar el arte completo. La captura directa de cámara omite el Canvas Overlay: no se usa para declarar revisado el HUD o panel debug.

No se interpreta un target FPS como FPS alcanzado ni una animación de prueba como revisión manual. El análisis de secciones es heurístico y la musicalidad/fuerza de SFX requiere escucha humana. No se implementaron Bounce físico, WallRun, generación3D, Fase06 ni un menú final.

### Checklist manual de aceptación

Las siguientes20 comprobaciones quedan para valoración humana; los informes anteriores sólo certifican sus coberturas automatizadas concretas.

1. Abrir Parkour_Prototype y recorrer con WASD: libertad total y freno.
2. Caminar/saltar deliberadamente fuera de beat: no hay espera ni penalización física.
3. Mirar360°/atrás con ratón y acercarse a una pared.
4. Pulsar Espacio: despegue inmediato.
5. Repetir acciones FREE: mantienen feedback normal.
6. Activar Show Debug Panel y comparar PERFECT/GOOD/FREE con el error mostrado.
7. Observar anillo, stretch y motas al despegar.
8. Caer de diferente altura: squash/onda/impulso de cámara moderado.
9. Slide bajo techo y grab/climb: trazos y respuesta de llegada.
10. Observar contornos/materiales de plataformas sin cambiar su altura física.
11. Mirar waveform/equalizer entre beats: movimiento continuo.
12. Usar Preview Initial Mode en Play y comprobar fade sin desaparecer todo.
13. Comparar partes suaves/fuertes de freak_it.wav; valorar expresividad y comodidad.
14. Escuchar música/SFX: balance, sin cambios de tempo ni sincronía impuesta.
15. Pausar durante un efecto y morir/reintentar: sin residuos ni duplicados.
16. Detenerse para que la Chase Zone se acerque; después superar el obby.
17. Activar ambos checkpoints y comprobar reaparición.
18. Abrir por separado los runners anteriores y confirmar controles/música previos.
19. Revisar consola después de la sesión.
20. Valorar fluidez en el equipo real, con debug desactivado; medir Player Windows si se necesita certificar1080p60FPS.

No se crean materiales por frame. Los MaterialPropertyBlocks se limitan a22 renderers del nuevo modo; permiten no clonar materiales por acción, pero pueden reducir compatibilidad con SRP Batcher, por lo que no se promete una mejora de draw calls sin perfilado. API consultada: [MaterialPropertyBlock](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MaterialPropertyBlock.html). Lectura reutilizable del audio: [GetOutputData](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioSource.GetOutputData.html); placeholders originales: [AudioClip.Create](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioClip.Create.html). Se verificó compilación contra6000.5.5f1; las páginas consultadas pertenecen a la referencia6000.0 de estas APIs compartidas.

Guías usadas: Unity using-unity, unity-cli/common-workflows y craft-game-floors (game-feel, vfx, game-audio, visual-scorecard). Se limitaron al feedback pedido, respetando el arte, cámara, gameplay y UI existentes; sin instalar paquetes ni introducir servicios.

Commit sugerido: `feat: add optional parkour rhythm feedback and continuous music visuals`
