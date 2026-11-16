# Repetición de salto por beat — regla vigente

El salto normal mantenido se engancha a beats completos del reloj musical. Después del salto inicial (que puede salir en un cuarto de beat por respuesta de entrada), las repeticiones salen en beats consecutivos mientras el contacto y los límites físicos lo permiten. En los tempos validados de 60–180 BPM, esto da cuatro repeticiones por compás 4/4. El compás no modifica el intervalo del beat: el BPM define ese intervalo.

## Vuelo calculado desde la canción

`NormalJumpTiming.Match Beat Cadence` está activado en ambas escenas. El intervalo se obtiene de BeatClock.BeatDuration, sin un valor fijo para freak_it.wav. Se calcula el tiempo disponible hasta el siguiente beat y se reserva una antelación de contacto de 0.035 s. La trayectoria completa se decide al despegar; no se añaden impulsos ni se cambia la gravedad durante un salto normal.

| BPM | Beat | Vuelo ideal desde un beat exacto, antes del muestreo del frame |
|---|---|---|
| 60 | 1.000 s | 0.560 s (límite superior para evitar flotación) |
| 90 | 0.667 s | 0.560 s |
| 120 | 0.500 s | 0.465 s |
| 134 | 0.448 s | 0.413 s |
| 180 | 0.333 s | 0.298 s |

Un frame que observa el beat un poco tarde reduce el tiempo disponible para aterrizar antes del siguiente. La gravedad máxima se amplió a 220 m/s² para alcanzar una altura útil dentro de los vuelos rápidos. La altura deseada sigue siendo 1.8 m; si no cabe con los límites, puede bajar hasta la altura protegida de 1.2 m. Nunca se reduce por debajo de ella para seguir un tempo imposible. La velocidad terminal sigue limitada a 30 m/s.

Configuración en Bunnybot > Runner Motor > Normal Jump Timing:

- Match Beat Cadence: true.
- Beat Landing Lead Seconds: 0.035 s.
- Minimum / Maximum Beat Flight Seconds: 0.22 / 0.56 s (cotas previstas sobre suelo plano).
- Maximum Jump Gravity: 220 m/s²; Jump Height: 1.8 m; Minimum Jump Height: 1.2 m.
- Rhythm Subdivision: Quarter Beat para toques individuales. Mantener utiliza beats completos en este modo.

Los campos antiguos de duración 0.49–0.56 y ajuste de aterrizaje de 30 ms se conservan para el modo anterior cuando Match Beat Cadence está desactivado. No gobiernan el nuevo modo adaptado al BPM. `JumpTimingPlan.beatCadence`, `oneBeatFeasible` y `nextBeat` permiten inspeccionar la decisión; `LastEffectiveFlight` registra el contacto real. La bandera `quantized` y su contador de error pertenecen a la rejilla antigua: un contador cero en este modo NO significa precisión física perfecta.

## Límites y compatibilidad

No existe una garantía física de un salto completo de 1.2 m en cada beat para BPM arbitrariamente altos. Si el tiempo disponible es insuficiente, la trayectoria conserva altura y límites; la repetición usa un beat posterior al aterrizaje. No se reproduce una cola de beats perdidos ni se fuerza un doble salto. El sistema funciona con cualquier BPM válido como entrada, pero la cadencia exacta de un salto por beat queda condicionada por física y FPS. A BPM lentos aterriza antes y espera en suelo en lugar de flotar durante todo el beat.

Pausa, muerte, countdown y final cancelan solicitudes. Soltar detiene los próximos saltos sin interrumpir el vuelo. `SetExtendedJumpSection(true)` conserva la prolongación especial; esas secciones pueden necesitar más de un beat por salto.

La versión 6 de receta conserva este perfil. Generador, arcos de NOVAS, enlaces y validador comparten la trayectoria y su altura real. Cuando un arco no cabe a tempo rápido respetando el espaciado mínimo de NOVAS, se sustituye determinísticamente por un patrón seguro. No se alteran reloj, pitch, velocidad base de carrera (16 m/s) ni controles laterales.

## Pruebas realizadas

- Modelo dentro de Unity: 65 combinaciones de BPM/FPS, desde 45 a 600 BPM y de 15 a 240 FPS, 2.897 despegues. Verificó beats consecutivos entre 60–180 BPM, seguridad a tempos extremos, altura protegida, gravedad máxima y trayectoria balística.
- Generación: 120 casos de refinamiento (45 reparados, cero fallidos) y 180 de regresión (59 reparados, cero fallidos), determinismo y certificados de llegada/recolección completa.
- Play Mode real: 90/134/180 BPM, targets de FPS 30/60/144 y Fixed Timestep 0.01/0.02/0.033333 respectivamente. Diez segundos de entrada mantenida dieron 16/22/30 saltos contando la entrada inicial y los límites de la ventana. Después del enganche inicial, cada despegue comprobó exactamente un beat de avance, sin saltos de pulso.
- 72 contactos normales medidos: media 0.392778 s, mínimo 0.277333 s y máximo 0.576000 s. Las cotas previstas pueden diferir del contacto por el muestreo del frame. Pasaron entrada soltada, ausencia de impulso aéreo, liberación, pausa en suelo y vuelo, muerte/reinicio y sección prolongada.
- A 180 BPM se atravesaron repetidamente vallas físicas de 0.65 m de altura y 0.8 m de profundidad con Hazard activo, sin muertes.
- Procedural real: receta 8294E8CA408EB689673804D2, seed -756358889, 55/55 NOVAS, cuatro giros, peligros activos, pausa, muerte/reintento y victoria al 100%. Ruta 672 m/42 s; observada 41.963 s. Mediana de frame del Editor 16.66 ms y p95 17.21 ms; no es benchmark standalone.

Limitación del validador: sus envolventes conservadoras de 50 ms pueden rechazar una valla que un vuelo corto sí supera. Se documentó ese rechazo a 180 BPM y se contrastó el paso con el CharacterController real. Los candidatos rechazados no se publican silenciosamente; el generador sigue buscando una receta certificada. Esto no constituye una garantía matemática de PhysX.

Informes: TestResults/Refinement041b.txt, ProceduralBatch.txt, ProceduralPlay.txt, FlowJumpPlay.txt y TrackTurnsPlay.txt. Ejecutar Tools > Beatsprint > Phase 04.1b > Apply Fast Rhythmic Run para volver a aplicar estos parámetros y regenerar con respaldo. Las escenas actuales ya están configuradas.

Commit sugerido: `fix: adapt jump flight to BPM and lock held jumps to whole beats`

La regresión fija final también pasó a 16 m/s: giros a derecha e izquierda, ocho cambios A/D, saltos en ambas curvas, música continua, cámara, muerte/reintento y victoria. Esa prueba fija desactiva los otros peligros durante su recorrido controlado tras verificar una muerte real; la prueba procedural anterior conserva todos los peligros activos. Ambas ejecuciones finales terminaron con código 0, sin errores de compilación/ejecución en sus registros.

La colocación actual de vallas se documenta en README_RHYTHMIC_HURDLES.md: se validan sus colliders contra este salto y el modo procedural conserva el tiempo de ruta durante cambios de carril y curvas. La física de salto de esta guía no se modificó para ocultar errores de colocación.
