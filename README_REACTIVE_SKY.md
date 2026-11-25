# Beatsprint — Fase 03.3: Reactive Sky

> Fase05.1: Parkour_Prototype activa interpolación de perfil/onda, attack/release independientes y fase visual continua. Configuración, diagnóstico y pruebas en [README_PARKOUR_RHYTHM_FEEL.md](README_PARKOUR_RHYTHM_FEEL.md). Los runners mantienen sus flags de presentación anteriores; el texto histórico siguiente describe su configuración original.

El fondo conserva Aero Pop, las paletas y los adornos anteriores. Añade seis modos de visualización, con cambios cada 16 beats (7.16 segundos a 134 BPM) y mezcla de dos beats. Burbujas, anillos y cintas anteriores permanecen visibles y flotan suavemente. No modifica el reloj, la canción ni los controles.

## Arquitectura

- `SkyAudioSignal`: lee el AudioSource del BeatClock existente a un máximo de 30 lecturas/segundo musical. Reutiliza arrays de 1024 muestras y FFT Blackman-Harris, calcula RMS y ocho bandas agrupadas. La compresión exponencial evita saturar todas las barras a la misma altura; la señal usa compresión suave en vez de recorte duro. No reproduce audio, no cambia pitch ni infiere BPM.
- `ReactiveSkyController`: escucha BeatClock.Beat y usa MusicTime absoluto para pulso, secuencia, desplazamiento y transición. Integra VisualThemeController.Current. Suscripciones simétricas; pausa congela señal/movimiento; un reinicio restaura modo inicial y envolvente.
- `SkyVisualizerPanel`: una malla dinámica de 96 quads por modo/estación. Se crea una sola vez al entrar en Play y se reutiliza. Solo actualiza la geometría de los modos activos. No depende de Renderer.isVisible para inicializar paneles, de modo que los giros y capturas no dejan mallas vacías. Las demás mallas permanecen preparadas para las transiciones.
- `ReactiveSky.shader`: URP transparente, colores por vértice, sin sombras, sin escritura de profundidad. Un material compartido para todos los paneles; no se instancian materiales por frame ni por beat. La pista mantiene su renderizado anterior.
- `ReactiveSkySetup`: herramienta idempotente que respalda la escena y compara la huella de gameplay antes/después. No elimina decoración. Doce estaciones candidatas fuera del recorrido y tres distancias/alturas. Dos se descartan por proximidad a otro tramo de la ruta; quedan diez estaciones, sesenta paneles preparados y diez instancias del modo principal visibles inicialmente.

## Modos

| Modo | Comportamiento |
|---|---|
| DJWaveform | Señal real sobre una onda portadora con scroll; RMS y beat amplían su movimiento. Es una visualización estilizada, no una previsualización de la canción completa. |
| EqualizerBars | 24 barras con ocho bandas FFT repetidas, suavizado y acento de beat. |
| RadialRings | Tres anillos concéntricos que se expanden con el pulso. |
| Oscilloscope | Señal del bloque de audio actual representada como línea continua. |
| AbstractRibbons | Dos ondas suaves superpuestas con amplitud musical. |
| PulseDiscs | Tres discos con escala de beat y RMS, coloreados por la paleta. |

Los modos se mezclan mediante opacidad, conservando su posición y la decoración base. La luminosidad se limita a un incremento moderado; no hay flash blanco global.

## Inspector

En `Aero Pop Visual System / Reactive Sky - Multi Visualizer`:

- **Enable Audio Reactive Background**: muestra/oculta los paneles nuevos y activa el flotado de los adornos existentes. El sistema visual anterior conserva sus propios controles.
- **Enable Mode Cycling**: alternancia automática. Desactivarlo para probar un modo manualmente.
- **Sequence** y **Enabled Modes**: orden y modos permitidos; los seis índices corresponden al orden de la tabla. Si todos están deshabilitados, queda la decoración base.
- **Initial Mode**: modo de inicio y reinicio. En Play, seleccionar un valor y usar el menú contextual `Preview Initial Mode (Play Mode)` para probarlo.
- **Visualizer Change Interval**: beats por modo, inicialmente 16; se puede usar 32.
- **Transition Beats**: duración de la mezcla, inicialmente 2 beats.
- **Beat Pulse Intensity / Duration**: fuerza y duración del pulso; duración expresada en beats.
- **Audio Reactivity Strength**: ganancia visual de RMS, señal y bandas. Cero permite observar solo beat y movimiento decorativo.
- **Wave Scroll Speed**: desplazamiento de ondas DJ y ribbons.
- **Visible Stations**: primeras estaciones visibles, de 1 a 12. No reconstruye objetos.
- **Use Theme Palette**: usa Primary/Secondary/Accent del tema actual. Desactivarlo permite colores propios.

En **Sky Audio Signal**, `FFT Band Sensitivity` ajusta las barras y `Sample Gain` ajusta señal/RMS. Mantener la referencia al AudioSource musical existente. Sin clip o con silencio, la señal y las bandas son cero; el beat y las ondas decorativas siguen funcionando. La lectura no incluye otros efectos sonoros.

Los controles siguen siendo A/D, W, Espacio y Escape. La configuración se aplica mediante `Tools > Beatsprint > Phase 03.3 > Apply Reactive Sky` si aún no está presente. Ejecutarlo otra vez conserva ajustes y no duplica objetos. Los paneles generan su geometría al entrar en Play.

## Verificación

Unity 6000.5.5f1 compiló y ejecutó esta revisión con D3D11. Pasaron las pruebas del recorrido y de los seis modos. Las pruebas de gameplay existentes recorren ambas esquinas y comprueban muerte/reintento, carriles, saltos, NOVAS y victoria. El recorrido automatizado desactiva otros peligros temporalmente después de probar una colisión real.

No se promete 60 FPS a 1080p sin medir un Player independiente. El arte es provisional y los paneles requieren recolocación si se cambia significativamente la ruta. No hay análisis de drops, generación procedural ni Fase 4.

Referencia de las APIs de lectura: [AudioSource.GetOutputData](https://docs.unity3d.com/ScriptReference/AudioSource.GetOutputData.html) y [AudioSource.GetSpectrumData](https://docs.unity3d.com/ScriptReference/AudioSource.GetSpectrumData.html).

Commit sugerido: `feat: add reactive sky with six audio-driven visualizer modes`.

## Resultados reales y archivos (2026-11-09)

- Aplicación idempotente comprobada: una segunda ejecución no duplicó controladores ni paneles. La huella de gameplay quedó idéntica; ningún identificador original de la escena desapareció. Respaldo Unity: Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreReactiveSky.unity; copia adicional en Backups/Phase03_3.
- Regresión final: 3058 frames de Play; 92 eventos observados a 134 BPM coinciden con las suscripciones del pulso visual anterior. Countdown de cinco segundos, muerte real por obstáculo, reintento, pausa/reanudación, ambos giros, A/D, saltos en curvas y aterrizaje musical, NOVA después del giro, progreso, victoria y reinicio de resultados: PASS. Cero errores de ejecución detectados.
- Se corrigió el arnés de la prueba del countdown: ahora inicia la medición mediante la API existente después de cargar el Editor y comprueba que el valor configurado sea cinco segundos. Las primeras dos ejecuciones fallaban por medir desde un callback tardío; no se cambió el countdown del juego.
- Prueba específica: los seis modos producen geometría y capturas; cinco alternancias automáticas conservan la suma de pesos; RMS y FFT reales no nulos; bandas diferenciadas; pausa congela pulso y pesos; reinicio y desactivar/reactivar no duplican suscripciones. Sesenta mallas permanecen preparadas. La prueba acelera la alternancia a cuatro beats solo en memoria; la escena guardada conserva 16.
- Las pruebas de tempo del sistema visual existente pasaron a 90, 134 y 180 BPM. Estas pruebas usan clones silenciosos; la prueba específica de señal usa el AudioSource y clip asignados de la escena a 134 BPM.
- Se revisaron capturas desde la cámara de juego y acercamientos a los modos. Se bajaron las capas nuevas a alturas relativas de 3, -1 y -5 metros para llenar el espacio lateral que ve la cámara inclinada; distancias laterales 23, 34 y 45 metros. El centro del recorrido queda despejado; no hay colliders nuevos.
- Rendimiento medido en Editor, Game View 640x480: mediana 16.66 ms, p95 16.87 ms, CPU principal media 17.02 ms, máximo 231891 triángulos. Capturas renderizadas a 1920x1080. El contador de draws devolvió cero y no se considera una medición válida. No es un benchmark Windows 1080p ni una garantía de 60 FPS.
- Materiales: se mantienen las nueve copias de ejecución del sistema anterior y se añade un único material compartido de fondo. No hay materiales por panel ni por beat.

Creados: Scripts/Visual/SkyAudioSignal.cs, ReactiveSkyController.cs, SkyVisualizerPanel.cs; Editor/ReactiveSkySetup.cs y ReactiveSkyValidation.cs; Visual/Shaders/ReactiveSky.shader; Visual/Materials/Reactive Sky Shared.mat; respaldo de escena y este README. Unity generó sus archivos meta.

Modificados: Prototype_01.unity y Editor/TrackTurnPlayValidation.cs (solo arnés de pruebas). Los scripts de movimiento, música, saltos, colisiones, progreso y cámara no cambiaron; tampoco el asset FreakIt.

Informes: TestResults/ReactiveSky.txt, VisualPlay.txt, VisualTempo.txt, TrackTurnsPlay.txt y VisualPerformance.txt. Capturas de recorrido: TestResults/Visual. Capturas de modos: TestResults/ReactiveSky.

Repetir comprobación específica desde Tools > Beatsprint > Phase 03.3 > Test Six Modes and Audio, guardando y saliendo de Play antes. Congela temporalmente al jugador y mueve la cámara únicamente en Play; al terminar se restaura la escena guardada. Para el recorrido completo usar Tools > Beatsprint > Phase 03.2 > Run Visual and Gameplay Tests.

Pendientes: evaluación auditiva humana, comodidad visual durante sesiones prolongadas y benchmark del Player Windows a 1080p. El aspecto es provisional; los visualizadores son paneles de geometría ligera situados en 3D, no un editor de efectos ni una representación científica de la señal.

API de integración: ReactiveSkyController.SelectMode(SkyVisualizerMode) inicia una transición suave; CurrentMode, Pulse y Weights exponen el estado visual. SkyAudioSignal ofrece Samples, Bands y Rms de solo lectura conceptual (arrays compartidos; los consumidores no deben modificarlos). Prueba específica final: 726 frames, 243 lecturas de señal, RMS máximo 0.9938474; PASS. No se debe guardar la escena durante la prueba de Play.

## Fase 03.4 — actualización vigente
El cielo base ahora incluye un backdrop panorámico reactivo y se añadieron burbujas y movimientos variados. Carrera única sin W, countdown de tres segundos y saltos acotados. Configuración, archivos y pruebas en [README_FLOW_TUNING.md](README_FLOW_TUNING.md). Los resultados anteriores de esta guía corresponden a 03.3.

Actualización Overdrive: el cielo combina barras FFT, trazos, ecos y diagonales simultáneos, y cada estación añade un visualizador secundario. Ajustes y pruebas en [README_BEAT_OVERDRIVE.md](README_BEAT_OVERDRIVE.md).
