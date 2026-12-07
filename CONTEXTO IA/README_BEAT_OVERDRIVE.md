> Actualización vigente: despegues en beats enteros, medios y cuartos; un beat de vuelo conservando la fase. Consulta [README_QUARTER_BEAT_FLOW.md](README_QUARTER_BEAT_FLOW.md). Las reglas anteriores de esta guía quedan como historial.

# Beatsprint — Beats completos y Overdrive visual

Esta revisión reemplaza la regla de vuelo normal de 0.36..0.50 s de la primera pasada 03.4. La prioridad actual es el beat completo, tanto para despegar como para aterrizar.

## Saltos estrictos

En **Bunnybot / Runner Motor**, `Strict Beat Jumps` está activado.

- Un toque fuera del beat se guarda para el siguiente beat entero, aunque se suelte Espacio antes de llegar a él. Esto introduce deliberadamente espera cuando se pulsa fuera de tiempo; ya no hay despegue libre entre beats.
- Mantener Espacio repite una vez por beat cuando hay contacto con el suelo. No se ejecutan impulsos en el aire ni dos inicios dentro del mismo beat.
- Los aterrizajes se calculan desde `BeatClock.Offset + índice * BeatDuration`, sin acumular duraciones relativas. La primera oportunidad de contacto puede tener el retraso propio de un frame; la ventana máxima es Beat Frame Tolerance, inicialmente 60 ms, limitada también al 20% del beat. No se permite lanzar un toque tardío libremente dentro de esa ventana: si no coincide con el cruce del beat, se agenda al siguiente.
- Un toque aéreo solo conserva el buffer corto existente. Pausa, muerte, countdown y reinicio cancelan las solicitudes. Una tecla que ya estaba mantenida requiere soltarse/rearmarse tras esas cancelaciones.
- A 90 BPM el beat dura 0.666667 s; a 134, 0.447761 s; a 180, 0.333333 s. El vuelo normal termina en el beat siguiente. Por eso la duración ya no es constante entre canciones de BPM distintos.
- Se conserva la altura mínima de 1.2 m. La altura deseada es 1.8 m; a 180 BPM puede reducirse dentro de esos límites para cumplir el beat sin exceder la gravedad de 120 m/s². Si una configuración personalizada hace imposible completar el salto con esa altura, se usa un beat posterior en vez de hacer un doble salto o atravesar el suelo.
- Las secciones prolongadas explícitas eligen su duración, alineada a beats, al despegar según si Espacio está mantenida. Soltar no añade impulsos ni cambia a mitad del vuelo la gravedad de ese salto estricto. No hay secciones prolongadas activas en la demostración actual.

La sintonización de duración/subdivisiones del modo anterior permanece para compatibilidad, pero Inspector la identifica como inactiva mientras `Strict Beat Jumps` esté activado. Carrera única, influencia ligera del BPM, countdown de tres segundos, controles de carril y cámara no cambiaron.

## Fondo y decoración más intensos

El skybox combina simultáneamente:

- ondas panorámicas y bandas grandes;
- barras FFT reflejadas alrededor de una banda del cielo;
- dos trazos continuos de audio;
- dos grupos de ecos/anillos a gran escala;
- diagonales móviles y una trama de puntos.

El modo principal de los paneles sigue alternando cada 16 beats. Cada estación ahora añade un modo secundario distinto al 42% de opacidad; el conjunto muestra variedad simultánea y sigue mezclando suavemente los modos principales.

Se activan 24 elementos por conjunto disponible, incluidas las 24 burbujas. Aumentaron el desplazamiento, el scroll, la escala reactiva y el pulso. Se conservan los límites previos de emisión y escala; no se añade un flash blanco de pantalla completa. No se crean materiales ni adornos cada beat.

### Inspector

En **Reactive Sky Backdrop**: `Visualizer Overdrive = 1`, `Backdrop Intensity = 0.95`, `Layer Movement Speed = 0.32`, `Large Wave Amplitude = 0.24`, `Audio Influence = 0.75`.

En **Reactive Sky Controller**: `Supporting Visualizer Opacity = 0.42`, `Beat Pulse Intensity = 1.8`, `Beat Pulse Duration = 0.75 beats`, `Audio Reactivity Strength = 1.65`, `Wave Scroll Speed = 1.25`, `Decoration Drift Amplitude = 1.35`, `Decoration Drift Speed = 1.05`.

En cada **Visual Decoration Set**, `Visible Count` controla la densidad. Los colores siguen perteneciendo a los VisualThemeData existentes. Se puede bajar Overdrive/opacidad sin cambiar el ritmo ni el gameplay.

## Archivos y respaldo

Modificados: RunnerMotor.cs, RhythmJumpGate.cs, ReactiveSkyBackdrop.cs, ReactiveSkyController.cs, AeroSky.shader, Aero Sky.mat, Prototype_01.unity y RhythmJumpPlayValidation.cs. Creados: StrictBeatOverdriveSetup.cs, Tools/StrictBeatTests.cs y esta guía.

La herramienta `Tools > Beatsprint > Strict Beat + Overdrive > Apply` es idempotente y ya se ejecutó. Respaldo de escena: `Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreStrictOverdrive.unity`; copias previas en `Backups/StrictBeatOverdrive`.

## Pruebas

- PASS: 1800 fases de toque con liberación antes del beat y 18 simulaciones de mantenimiento; 90/134/180 BPM, 30/60/120 FPS y offsets 0/0.137. Se comprueban beat completo, un salto por beat, altura protegida, cancelación y ausencia de salto aéreo. Informe: TestResults/StrictBeatPolicy.txt.
- PASS: regresión real de Prototype_01, compilación, música, countdown, giros, carriles, salto durante ambos giros, pausa, muerte/reintento, NOVAS y victoria. Otros peligros se desactivan solo en memoria durante el recorrido automatizado después de comprobar una muerte real. Informe: TestResults/TrackTurnsPlay.txt.
- La prueba física aislada de CharacterController comprueba toque de un frame, repetición por diez segundos, beats consecutivos sin omisiones, inicio dentro de la ventana de frame y aterrizaje entero. Informe actualizado: TestResults/FlowJumpPlay.txt.
- Medición en Editor: 2791 frames, Game View 640x480, mediana 16.66 ms, p95 16.82 ms, CPU principal media 17.13 ms, máximo 241367 triángulos. No es un benchmark del Player a 1080p. Capturas del recorrido: TestResults/Visual.

Pendientes: evaluación subjetiva de comodidad visual y del nuevo tacto de entrada, escucha humana y benchmark del Player Windows. No se modificó freak_it.wav ni se avanzó a otra fase.

Commit sugerido: `fix: lock jumps to whole beats and intensify reactive backdrop`.

### Prueba física final

CharacterController real, teclado virtual y diez segundos de mantenimiento: 15 saltos a 90 BPM, 23 a 134 BPM y 30 a 180 BPM. Máximos intervalos observados entre despegues: 0.6827 / 0.4480 / 0.3413 s respectivamente. Se verificaron índices consecutivos de beat en cada repetición, aterrizajes enteros, ventana de despegue, ausencia de impulsos aéreos, altura mínima y toque de un frame soltado antes del beat. Las diferencias respecto al periodo ideal reflejan el muestreo por frames; no se acumula deriva.

Validación visual final: PASS con 713 frames, 239 lecturas de audio, seis modos y al menos tres tipos visibles simultáneamente mediante los modos secundarios. Se conservaron 60 mallas preparadas y el mismo material compartido; sin errores de scripts/shader detectados. Las fotografías de modos están en TestResults/ReactiveSky. En frames excepcionalmente lentos o con límites físicos personalizados puede omitirse un beat si aún no hay contacto; no se fuerza un salto aéreo.
