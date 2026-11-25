# Beatsprint — Salto fluido en medios y cuartos de beat

Esta es la regla vigente. Sustituye la restricción anterior de despegue solamente en beats enteros, sin volver al salto libre fuera de ritmo.

## Comportamiento

- La rejilla predeterminada es **Quarter Beat**: admite 0, 1/4, 1/2 y 3/4 de cada beat.
- Un toque solicita el siguiente punto de esa rejilla. Soltar antes de llegar a él no elimina el salto individual.
- Un toque poco antes de aterrizar conserva el buffer hasta el contacto previsto, dentro de su límite temporal; no se consume en una subdivisión anterior mientras el personaje sigue en el aire.
- A 134 BPM, las oportunidades están separadas por 0.111940 s; antes había que esperar hasta 0.447761 s. El frame de entrada/renderizado puede añadir su pequeña latencia.
- No se reduce el vuelo a un cuarto de beat. Ejemplo: despegue en 1.25, aterrizaje en 2.25. Mantener Espacio continúa 2.25 -> 3.25 -> 4.25, conservando la fase.
- Se mantienen contacto con el suelo, altura mínima 1.2 m, altura deseada 1.8 m cuando los límites físicos lo permiten, ausencia de impulsos aéreos y cancelación por pausa/muerte/reinicio.
- La duración normal sigue siendo un beat. Configuraciones físicas extremas pueden requerir un beat adicional para proteger la altura. Las secciones prolongadas explícitas conservan su elección de duración al despegar.

## Inspector

En **Bunnybot > Runner Motor**, mantener **Strict Beat Jumps** activado y usar **Rhythm Subdivision**:

| Valor | Despegues permitidos |
|---|---|
| Whole Beat | Beats enteros |
| Half Beat | Beats enteros y medios |
| Quarter Beat | Beats enteros, medios y cuartos; valor aplicado |

`Landing Subdivision` pertenece al modo antiguo de despegue libre y no es el ajuste de esta rejilla. La tolerancia de frame nunca supera la mitad de una subdivisión. No hay cuatro saltos por beat: la subdivisión mejora la oportunidad de entrada, mientras la física y el vuelo impiden relanzar en el aire.

## Cambios

- RhythmJumpGate.cs: el planificador musical acepta una cantidad configurable de subdivisiones; mantiene cola única, cancelación, buffer aéreo y protección por índice de subdivisión.
- RunnerMotor.cs: nueva opción Rhythm Subdivision; calcula el aterrizaje un beat después de la subdivisión de despegue, conservando la fase en las repeticiones.
- QuarterBeatFlowSetup.cs: aplica el valor 4 mediante el Editor y respalda Prototype_01 antes de guardar. No reconstruye la escena.
- RhythmJumpPlayValidation.cs y Tools/StrictBeatTests.cs: comprueban la rejilla seleccionada y la conservación de fase.

La carrera única, countdown de tres segundos, freak_it.wav a 134 BPM, pista, cámara, obstáculos, NOVAS, progreso, victoria y el fondo Overdrive no se cambiaron en esta corrección.

Respaldo: `Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreQuarterBeatFlow.unity`; copias previas en `Backups/QuarterBeatFlow`. La escena ya está configurada; basta abrirla y pulsar Play.

## Pruebas

- PASS: 5400 fases de toque con liberación, 54 simulaciones de mantenimiento; rejillas 1/1, 1/2 y 1/4, BPM 90/134/180, FPS 30/60/120 y offsets 0/0.137. Comprueba latencia acotada, fase, altura, cancelación y ausencia de salto aéreo. Informe: TestResults/QuarterBeatPolicy.txt.
- Prueba física real y regresión de recorrido: consultar los informes actualizados TestResults/FlowJumpPlay.txt y TestResults/TrackTurnsPlay.txt.
- PASS tras el ajuste final del buffer: CharacterController e Input System reales, con toque individual, mantenimiento diez segundos, liberación, altura mínima y cancelación. Se registraron 15/23/30 saltos a 90/134/180 BPM respectivamente; máximo intervalo observado a 134 BPM: 0.4480 s. Unity compiló sin errores. El caso de buffer justo antes del aterrizaje también pasó su prueba lógica específica.
- PASS en Play Mode del recorrido: countdown de tres segundos, muerte real y reintento, pausa, ambos giros, ocho cambios A/D, saltos durante giros, NOVA tras girar, meta y reinicio desde resultados. Para completar el recorrido controlado se desactivaron los demás peligros solo durante la prueba, sin guardar ese cambio.
- PASS visual automatizado: 91 beats a 134 BPM coincidieron con las suscripciones de pulso; transiciones de paleta, escala y emisiones verificadas; pool de nueve materiales estable tras reintento. Sin errores de ejecución.
- Medición del Editor: 2791 frames a GameView 640x480, mediana 16.67 ms y percentil 95 de 16.86 ms. No constituye una medición de un ejecutable a 1080p ni una evaluación humana de la sensación de salto.

Commit sugerido: `fix: allow half and quarter beat jumps while preserving flight cadence`.
