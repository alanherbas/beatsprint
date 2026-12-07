> Vigente: vuelo adaptado al BPM y repetición mantenida en beats completos. Ver README_BEAT_CADENCE.md; los valores y cifras anteriores quedan como historial.

> Alcance: este documento describe el runner musical conservado. La Fase 05 usa un salto libre independiente, documentado en [README_PARKOUR_MOVEMENT.md](README_PARKOUR_MOVEMENT.md); no reemplaza RhythmJumpGate ni altera esta cadencia en las escenas anteriores.

# Beatsprint — saltos estables (Fase 04.1b)

Esta especificación sustituye las reglas históricas de un beat completo de vuelo de las fases 03.x. Los controles siguen siendo A/D y Espacio; W no cambia la velocidad. Countdown: 3 segundos.

## Causa y solución

El modo anterior elegía aterrizaje un beat después del despegue y añadía beats completos mientras no alcanzara el mínimo físico. Con 1.2 m mínimos y gravedad máxima 60, ese mínimo es 0.4 s: a 180 BPM un beat de 0.333 s obligaba a saltar a 0.667 s. Cerca de un límite, una pequeña demora también podía activar otra vuelta del bucle. No era solamente precisión numérica. Además, a 90 BPM el vuelo ya duraba 0.667 s por diseño.

Ahora `NormalJumpTiming` decide una trayectoria balística antes de despegar. Comparte exactamente ese cálculo con el validador procedural. Se calcula el tiempo físico mínimo con `max(sqrt(8*h/g), 4*h/vMax)`. Se elige la subdivisión más cercana al aterrizaje natural; si queda fuera del intervalo o del margen, se mantiene el aterrizaje natural. No se busca otro beat posterior ni se altera la gravedad durante un salto normal.

## Inspector: Bunnybot > Runner Motor > Normal Jump Timing

| Parámetro | Predeterminado |
|---|---|
| Target Flight Seconds | 0.52 s |
| Minimum / Maximum Flight Seconds | 0.49 / 0.56 s |
| Maximum Landing Adjustment | 0.03 s |
| Quantization Tolerance | 0.00001 s (10 microsegundos) |
| Jump Height / Minimum Jump Height | 1.8 / 1.2 m |
| Landing Subdivision | Eighth Beat (aterrizaje) |
| Rhythm Subdivision | Quarter Beat (repetición automática) |
| Rhythm Jump Buffer | 0.125 s |

Los límites físicos prevalecen si se introduce una configuración incompatible: no se reduce arbitrariamente la altura ni se sobrepasa la gravedad máxima para aparentar cumplir la duración. Con los valores de la escena (gravedad máxima 60, caída máxima 30), 1.8 m requiere aproximadamente 0.489898 s y cabe en los límites normales. Las vallas existentes miden 0.65 m; los bloqueadores de 2.7 m siguen exigiendo esquiva.

## Entrada, física y reloj

- Un toque en suelo despega inmediatamente. Un toque aéreo puede quedar en buffer 125 ms, nunca añade un impulso en vuelo.
- Mantener permite repetir en la siguiente subdivisión disponible una vez detectado contacto real. No hay cola de saltos ni enfriamiento artificial. El muestreo por frame admite la tolerancia de contacto configurada; no se afirma precisión subframe en PhysX.
- Soltar impide nuevas repeticiones automáticas y no interrumpe el salto actual.
- `BeatClock.MusicTime` (DSP) aporta tiempo absoluto; `Update` consume su diferencia completa. FixedUpdate no integra el salto. La física del CharacterController decide el contacto, no un temporizador de aterrizaje.
- Pausa, muerte, countdown y final cancelan solicitudes y requieren liberar/rearmar la entrada mantenida.
- `SetExtendedJumpSection(true)` habilita explícitamente parkour. Solo allí mantener aplica el descenso prolongado existente (0.75 s normal especial / hasta 1.2 s mantenido). No añade impulsos y soltar recupera la gravedad normal sin cambiar instantáneamente la velocidad.

`LastJumpPlan` expone despegue, aterrizaje natural, subdivisión candidata, aterrizaje elegido, corrección y si realmente se cuantizó. `LastEffectiveFlight` y `JumpLanded(plan, duration)` registran el contacto observado. Las plataformas elevadas, techos y caídas pueden cambiar el vuelo real; las cotas se refieren al salto normal sobre suelo plano.

## Validación

`Tools > Beatsprint > Phase 04.1b > Validate refinement` comprueba semillas y límites temporales. `Validate Rhythm Jumps in Play Mode` ejecuta CharacterController e Input System reales en una pista aislada. Los informes de esta fase son `TestResults/Refinement041b.txt`, `FlowJumpPlay.txt` y `ProceduralPlay.txt`; los informes históricos no prueban el comportamiento nuevo.

La simulación incluye 90/134/180 BPM, tiempos antes/en/después de subdivisiones (±1/5/10 ms), integración a 15/30/60/144/240 FPS, altura y corrección. La repetición de valores de Fixed Timestep en el modelo comprueba independencia matemática; se distingue de ejecutar esos ajustes en Unity. Las pruebas manuales siguen siendo necesarias para valorar sensación de control.

## Resultados del modelo 04.1b

5.040 integraciones a 90/134/180 BPM y 15/30/60/144/240 FPS, con entradas exactamente sobre subdivisiones y desplazadas ±1/5/10 ms. Duración media 0.508081 s, mínima 0.490000 s, máxima 0.549701 s. Cero correcciones extremas; 3.600 aterrizajes cuantizados; error numérico máximo de rejilla 1.591e-15 s. Los demás conservan el vuelo natural deliberadamente. También pasaron entrada inmediata, rechazo de impulso aéreo, cancelación/rearme y trayectoria prolongada.

La prueba real de Play Mode registra las duraciones de contacto en `TestResults/FlowJumpPlay.txt`; no confundir error numérico de selección con precisión de contacto de PhysX por frame. La escena procedural también se completó con todos sus obstáculos activos y 26/26 NOVAS, incluidos arcos elevados.

## Contactos reales en Unity

La prueba aislada final ejecutó 59 contactos normales: media **0.529944 s**, mínimo **0.490667 s**, máximo **0.554667 s**. El máximo error observado entre aterrizaje cuantizado previsto y contacto real fue **0.020 s**. No hubo correcciones extremas ni vuelos anómalos.

Mantener Espacio diez segundos produjo **18 / 18 / 19 saltos** a 90 / 134 / 180 BPM. Se probaron targets de FPS 30 / 60 / 144 y Fixed Timestep 0.01 / 0.02 / 0.033333 respectivamente (no un factorial completo de todas las combinaciones en Play Mode). Pasaron toque individual, liberación, altura mínima, pausa en suelo y durante el vuelo, muerte, countdown, rearme y sección prolongada mantenida. La prueba matemática adicional sí recorrió todas las combinaciones indicadas en su informe.

Para probar manualmente: abrir Prototype_01 y elegir ProceduralPrototype en Level generation mode, o abrir Procedural_Prototype. Mantener y soltar Espacio, pulsar cerca de los límites de beat y recorrer los arcos elevados. Editar los parámetros nuevos en Bunnybot > Runner Motor > Normal Jump Timing; regenerar después para actualizar el perfil del validador. Las recetas horneadas no se actualizan automáticamente al cambiar la física.

## Cierre de 04.1b — aterrizajes en octavos

La implementación vigente usa **Landing Subdivision = Eighth Beat (8)** para el aterrizaje y conserva **Rhythm Subdivision = Quarter Beat (4)** para la repetición automática. Son parámetros independientes. Un toque en suelo sigue despegando inmediatamente; no se pone en espera hasta un octavo. El vuelo normal conserva altura, límites de gravedad, objetivo 0.52 s, intervalo previsto 0.49–0.56 s y corrección máxima de 30 ms.

A 134 BPM un octavo dura aproximadamente 55.970 ms. El ajuste más cercano requiere como máximo 27.985 ms, que cabe en el margen de 30 ms y en las cotas físicas actuales. Una prueba de 2.000 fases arbitrarias dentro del beat verificó el 100% de aterrizajes previstos sobre esa rejilla. A otros BPM o con otra física puede mantenerse el aterrizaje natural cuando ninguna subdivisión cabe: no se añade otro beat ni se reduce la altura para forzar la coincidencia.

La receta procedural actual es versión 4 y guarda ocho subdivisiones de aterrizaje en su perfil. Generador, arcos elevados, enlaces de NOVAS y validador usan el mismo cálculo `NormalJumpTiming.Plan`. Las recetas anteriores no se sobrescriben. Se aplicaron los cambios a las escenas mediante Editor con respaldos.

Pruebas finales del modelo ejecutadas dentro de Unity: 5.040 integraciones, 90/134/180 BPM, FPS 15/30/60/144/240 y límites temporales ±1/5/10 ms. Media prevista 0.507196 s, mínima 0.490000 s, máxima 0.540667 s; cero correcciones extremas. Todos los casos de ese conjunto particular encontraron rejilla (no implica que todas las fases arbitrarias de cualquier BPM la encuentren).

Play Mode real: 58 contactos normales, media 0.533563 s, mínimo 0.512000 s y máximo 0.554667 s. Máximo error observado entre contacto y aterrizaje cuantizado previsto: 21 ms. Se cuantizaron 51 de 58 planes; los demás conservaron física natural a otros BPM. Los saltos normales probados a 134 BPM sí debían cuantizarse y pasaron esa condición. Mantener Espacio diez segundos produjo 18 saltos a cada tempo. Pasaron toque individual, liberación, ausencia de impulso aéreo, altura mínima, pausa en suelo y en vuelo, muerte, rearme, countdown y sección prolongada.

La prueba usó targets de FPS 30/60/144 y Fixed Timestep 0.01/0.02/0.033333 respectivamente a 90/134/180 BPM. No es una matriz completa de Play Mode; el modelo sí recorrió todas las combinaciones indicadas. La precisión física observable depende del frame, por lo que no debe confundirse el error numérico de rejilla (~1e-15 s) con precisión de contacto subframe.

La lista completa de aceptación manual está en [README_PHASE_041B_CHECKLIST.md](README_PHASE_041B_CHECKLIST.md). Ya está aplicada la escena: no es necesario ejecutar herramientas para probarla.


## Corrección de despegue rítmico y carrera rápida

La regla vigente vuelve a cuantizar **también el despegue**. `TickMusical` conserva una única pulsación hasta el próximo cuarto de beat y la ejecuta únicamente en el primer frame observado que cruza esa frontera. Soltar la tecla después del toque no pierde esa solicitud. Mantener repite en la siguiente frontera válida después del contacto real. Pausa, muerte y reinicio cancelan la solicitud y requieren liberar/rearmar la entrada.

El cambio se limita a la decisión de inicio: no recupera el antiguo vuelo de un beat completo ni el bucle que añadía beats al aterrizaje. Siguen vigentes altura deseada 1.8 m, mínimo 1.2 m, vuelo normal previsto 0.49–0.56 s, ajuste máximo de aterrizaje 30 ms y rejilla de aterrizaje en octavos. El salto prolongado solo se habilita explícitamente en secciones especiales.

Espera máxima nominal de entrada: 166.667 ms a 90 BPM, 111.940 ms a 134 BPM y 83.333 ms a 180 BPM, más el muestreo del frame. La detección usa el reloj musical; no introduce un temporizador basado en Time.time. Una caída de FPS no reproduce una cola de beats perdidos. No se promete un salto por cada beat si aún está en el aire: la física y el contacto prevalecen.

Velocidad base: **16 m/s** (antes 10), con influencia BPM de 6%: 15.04 a 90 BPM, 16 a 134 BPM y 16.96 a 180 BPM. La versión 5 de generación guarda las subdivisiones de entrada y aterrizaje por separado. Los arcos de NOVAS se calculan desde un despegue en la rejilla de entrada; el validador rechaza despegues fuera de ella y conserva la comprobación de recolección completa.

Mediciones de la corrección de despegue: el ensayo de entrada a 90/134/180 BPM y 15/30/60/144/240 FPS verificó que un toque ya soltado sigue disparando exactamente una vez en el frame que cruza una subdivisión. En Play Mode cada inicio verifica esa misma condición. A velocidad base 16 m/s se observaron 57 contactos normales: media 0.533193 s, rango 0.512000–0.554667 s. Mantener diez segundos: 17/18/18 saltos a 90/134/180 BPM. Pasaron cancelación, pausa durante vuelo y sección prolongada. Las cifras anteriores de despegue libre quedan como historial.
