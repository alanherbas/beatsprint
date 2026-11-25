# Beatsprint — Fase 03.1: pista modular y giros de 90 grados

## Escena lista para jugar

Abrir `Assets/_Beatsprint/Scenes/Prototype_01.unity` y pulsar Play. La escena ya está configurada; no ejecutar el constructor antiguo del Prototype 0.1.

Recorrido fijo, sin generación procedural:

| Pieza | Longitud central | Orientación al salir |
| --- | ---: | --- |
| Recta inicial | 120 m | Orientación inicial |
| Derecha 90° | 18.8496 m, radio 12 m | Inicial +90° |
| Segunda recta | 120 m | Inicial +90° |
| Izquierda 90° | 18.8496 m, radio 12 m | Inicial |
| Recta final | 120 m | Inicial |

Total: **397.6991 m**. Ancho: **9 m**; centros de carril a **−3, 0, +3 m**. Con la entrada actual en el origen, la meta está en X=144, Z=264. Su coordenada Z no representa el progreso.

Se conservan los **21 obstáculos y las 28 NOVAS**, sus componentes y referencias. Se recolocaron sobre las rectas, dejando las curvas y sus accesos libres de peligros. El suelo recto antiguo, las barandillas antiguas y las líneas de beat antiguas están desactivados, no eliminados. La nueva superficie tiene tres franjas y delimitadores visuales, con MeshCollider continuo. Las marcas no tienen collider ni componente Hazard.

Controles existentes: A/D carriles locales, W sprint, Espacio toque/salto y mantener/repetir, S feedback existente, Escape pausa, R reinicio desde resultados. Countdown: cinco segundos.

## Inspección y cambios mínimos

Se leyeron AGENTS.md, paquetes, escena, RunnerMotor, FollowCamera, PrototypeRun, BeatClock, Hazard, NovaPickup, FinishGate y README_RHYTHM_JUMPS.md antes de implementar.

Dependencias adaptadas:

- RunnerMotor desplazaba X para los carriles, avanzaba en Z y reiniciaba en una posición mundial fija. Ahora evalúa posición y orientación de ruta; conserva el CharacterController y la lógica vertical.
- FollowCamera usaba un desplazamiento mundial y orientación fija. Ahora utiliza el marco local de ruta y suaviza el giro.
- PrototypeRun calculaba porcentaje con position.z / finishZ. Ahora usa RouteDistance / RouteLength; la ruta decide el final verdadero.
- FinishGate podía anticipar la victoria por el volumen de su trigger. Win comprueba el final de ruta y el trigger también comprueba permanencia.
- NovaPickup restablecía Quaternion.identity. Ahora conserva su orientación colocada al reactivarse.
- El montaje antiguo colocaba suelo, obstáculos y NOVAS por X/Z. TrackPlacement permite colocarlos por distancia/carril de la ruta.

**No se modificaron BeatClock, MusicTrackData, JumpFlight, RhythmJumpGate ni los cuerpos AdvanceJump/TryStartJump de RunnerMotor.** La canción, su pitch, BPM 134, offset, altura mínima 1.2, altura deseada 1.8, cuantización, tiempo mínimo de vuelo y prolongación se conservan. Los giros no emiten ninguna orden de reinicio musical.

La versión inspeccionada tiene la selección de velocidad existente trotSpeed/sprintSpeed (6/10 en la escena); no se encontró un multiplicador de velocidad por BPM en ese movimiento. Se preservó esa expresión y sus valores, sin inventar ni cambiar un ajuste musical en esta fase. La escena tiene Maximum Jump Gravity=60, aunque el valor predeterminado de código y la guía anterior muestran 120; se respetó el valor serializado.

## Arquitectura e interfaces

| Archivo | Responsabilidad e interfaces principales |
| --- | --- |
| Scripts/Track/TrackCurve.cs | Matemática C# pura. TrackPiece/TrackPieceKind, TrackPose; Evaluate, Advance, SegmentAt, Entry, StartDistance, Length. |
| Scripts/Track/TrackSegment.cs | Definición de una pieza: recta/izquierda/derecha, longitud, radio, ancho. Entry, Exit, EntryDirection, Definition, LaneSpacing. |
| Scripts/Track/TrackRoute.cs | Orden de segmentos, validación de conexiones y evaluación en Unity. Configure, Rebuild/TryRebuild, Evaluate, Advance, Curve, Length, Width. |
| Scripts/Track/TrackPlacement.cs | Colocación de autoría por distancia, carril y altura. Configure y Apply. No controla colisiones ni recolección. |
| Scripts/Player/RunnerMotor.cs | Avance por ruta, transición de carril y orientación del personaje. RouteDistance, PathFrame, LaneIndex, SetRoute, ReachedRouteEnd; salto existente independiente. |
| Scripts/Player/FollowCamera.cs | Seguimiento local, suavizado angular/posicional, protección de cámara mediante SphereCast y Snap al reiniciar. |
| Scripts/Core/PrototypeRun.cs | Único estado de partida, progreso, victoria, pausa y reintento existentes. |

Las rutas son planas y admiten cualquier posición y orientación inicial sobre el plano horizontal. `TrackFrame` expone Center, Forward, Right, Rotation y At(lateral,height). No depende del jugador ni de la cámara.

Las esquinas son arcos circulares tangentes a las rectas. La distancia central acumulada no se reinicia al cambiar de segmento. Para conservar la velocidad física del auto-run en un carril interior o exterior, Advance usa la métrica `1 - curvatura * desplazamientoLateral` y divide el avance cuando cruza una unión. Un cambio de carril añade su movimiento lateral habitual; no cambia la velocidad longitudinal configurada.

RunnerMotor mueve el CharacterController con pequeños pasos horizontales sobre la curva, combinados con el desplazamiento vertical que ya calculaba el salto. La rotación visual se suaviza por separado. Si una pared sólida impide avanzar, no se acumula progreso ficticio. No se añaden impulsos verticales al girar.

Reiniciar restaura distancia cero, posición/orientación de entrada, carril central, salto y cámara; PrototypeRun conserva su countdown, estadísticas y llamada musical existentes.

## Inspector

En **Modular Track 03.1 > Track Route**, Segments contiene las cinco piezas en orden. En cada **Track Segment**:

- Kind: Straight, Right90 o Left90.
- Straight Length: longitud útil para rectas.
- Turn Radius: radio de la línea central para curvas.
- Track Width: ancho común de todas las piezas; tres carriles de igual ancho.
- La entrada es el Transform de la pieza. Los hijos Entry/Exit son marcadores generados.

En **Bunnybot > Runner Motor**, Route referencia Modular Track 03.1. Facing Damping=0.08 suaviza su orientación. Los campos de salto existentes no necesitan cambios.

En la cámara existente, **Follow Camera** mantiene el target Bunnybot y Offset=(0,5.8,−9). Damping=0.14, Turn Damping=0.18, Lane Follow=0.25 y Collision Radius=0.25. Collision Mask determina qué sólidos protegen la cámara; los triggers se ignoran.

La referencia musical existente sigue siendo el asset MusicTrackData usado por BeatClock. Esta fase no reasigna clips ni cambia su configuración.

## Crear o modificar tramos

1. Salir de Play y guardar una copia de la escena antes de cambiar el recorrido.
2. Bajo una raíz con TrackRoute, crear objetos vacíos con TrackSegment, o duplicar las piezas existentes. Mantener escala (1,1,1), ancho común y la primera entrada horizontal.
3. Configurar Kind, Straight Length y Turn Radius. El radio debe ser mayor que medio ancho +0.5 m. Con ancho 9, usar radio 12 como referencia estable.
4. Añadir las referencias al array Segments en el orden deseado. No repetir la misma instancia. Guardar la escena para disponer de identificadores persistentes.
5. Seleccionar el objeto con TrackRoute y ejecutar **Tools > Beatsprint > Phase 03.1 > Rebuild Selected Route Surfaces**.
6. La herramienta mantiene la primera entrada, conecta cada entrada a la salida anterior y reconstruye suelo, collider y marcas. Guarda meshes propios por identidad de segmento; repetirla no crea otro juego de objetos. Guardar la escena después.
7. Recolocar obstáculos/NOVAS con sus TrackPlacement. Ajustar FINISH y decoración final a la nueva longitud total; mover también Start apron y Finish apron para que sus bordes coincidan con las entradas/salidas. Las plataformas auxiliares y los anchors no se mueven automáticamente al cambiar dimensiones.
8. Mantener libre el interior de las curvas y comprobar que partes alejadas del recorrido no se cruzan. Play valida continuidad/orientación/ancho/escala; no resuelve intersecciones entre piezas no contiguas.

Para conexión manual, alinear posición y rotación de la siguiente pieza con el Exit de la anterior. Tras cambiar dimensiones, reconstruir superficies: cambiar solamente el número del Inspector no redimensiona un mesh ya generado.

La herramienta construye la geometría de las piezas seleccionadas en autoría. No decide una secuencia de nivel ni genera recorridos en tiempo de ejecución.

## Colocar obstáculos y NOVAS

Añadir TrackPlacement al objeto o usar el que ya tiene. Asignar Route, Distance en metros centrales acumulados y Lane: −1 izquierda, 0 centro, +1 derecha. Height es la altura del pivote sobre el suelo; Lateral Offset añade un desplazamiento local y Local Euler permite orientar la decoración.

En el menú contextual del componente ejecutar **Apply Track Placement**, y guardar. Los colliders y componentes Hazard/NovaPickup existentes siguen siendo los responsables de muerte y recolección. TrackPlacement no se evalúa continuamente en runtime, por lo que no compite con el giro visual de las NOVAS.

## Configuración y copias de seguridad

- **Configure Track Turns** configura Prototype_01 una sola vez. Si ya existe la ruta, valida referencias y conserva los valores editados; no vuelve a recolocar el contenido.
- **Validate Track Scene** revisa la demo fija de cinco piezas, referencias, hazards y continuidad física del suelo.
- **Run Track Play Test** abre la demo guardada y ejecuta una prueba con teclado virtual; salir de Play restaura la escena. Guardar cambios antes. Usa un conductor de prueba temporal, sin cambiar los assets.
- La configuración se hizo mediante Unity Editor y AssetDatabase, no editando YAML.
- Copia anterior de la escena: `Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreTurns.unity`.
- Copia externa de escena/scripts: `Backups/Phase03_1_20261103_222102/`.
- Checkpoint Git: `checkpoint/before-phase03-1-turns`.

Para consultar el prototipo anterior, abrir la copia PreTurns como escena separada; no sobrescribir la escena actual indiscriminadamente.

## Archivos

Nuevos: cuatro scripts en Scripts/Track; Editor/TrackSurfaceBuilder.cs, TrackTurnSetup.cs, TrackTurnValidation.cs, TrackTurnPlayValidation.cs; Tests/TrackTurnPlayDriver.cs (solo compilación de Editor); Tools/TrackCurveTests.cs y VerifyTrackTurns.ps1; diez meshes en Track/Meshes y sus metas; copia de escena y este README.

Modificados: RunnerMotor.cs, FollowCamera.cs, PrototypeRun.cs, FinishGate.cs, NovaPickup.cs y Prototype_01.unity. No se añadieron paquetes.

Unity regeneró también archivos de proyecto/caché. Algunos Library y csproj ya estaban versionados en el repositorio; no se deben incluir en el commit de esta fase. No se cambió el historial ni se eliminaron archivos del usuario.

## Verificación reproducible

Desde la raíz:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/VerifyTrackTurns.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/VerifyRhythmJumps.ps1
```

Con el Editor cerrado, el ejecutable instalado admite:

```text
Unity.exe -batchmode -nographics -projectPath "<ruta del proyecto>" -executeMethod Beatsprint.Editor.TrackTurnSetup.ApplyBatch -quit -logFile Logs/TrackTurnsSetup.log
Unity.exe -batchmode -nographics -projectPath "<ruta del proyecto>" -executeMethod Beatsprint.Editor.TrackTurnPlayValidation.BeginBatch -logFile Logs/TrackTurnsPlay.log
```

El segundo comando NO lleva -quit: la prueba sale del Editor al completar o fallar. No ejecutar otra instancia sobre un proyecto abierto.

## Resultados reales — 2026-11-03

- Unity **6000.5.5f1** compiló runtime y Editor sin errores C#.
- La configuración se ejecutó dos veces: la segunda confirmó idempotencia. Referencias válidas, un único gestor/clock, cinco piezas conectadas y cero scripts perdidos.
- **2.388 raycasts reales de PhysX** confirmaron suelo bajo los tres carriles, incluidas las uniones.
- **VerifyTrackTurns.ps1: PASS**. Longitud/meta, continuidad de carriles, cinco orientaciones iniciales, velocidad interior/exterior, pasos en límites, cambios de carril, curvas consecutivas y rechazo de dimensiones inválidas.
- **VerifyRhythmJumps.ps1: PASS**. Regresión existente: 1.800 perfiles de altura/aterrizaje y 54 simulaciones de mantenimiento, con BPM 90/134/180, además de pulsación, cancelación y prolongación.
- **Play Mode real automatizado: PASS**, usando CharacterController, Input System, PhysX, AudioSource y reloj DSP de la escena. Countdown de cinco segundos; colisión mortal real; reintento; restauración de posición, orientación y carril; pausa/reanudación; ambos giros; ocho cambios A/D alrededor de curvas; continuidad de posición y progreso; límites de pista; **cuatro saltos durante cada giro** con aterrizajes musicales; audio reproduciéndose sin reiniciar su reloj; rotación de cámara acotada y orientación correcta; NOVA recogida después del giro; victoria al final y reinicio desde resultados.
- Comparación con el respaldo: AdvanceJump y TryStartJump permanecen iguales. Sin cambios a módulos musicales, JumpFlight, RhythmJumpGate ni paquetes.

Informe final: `TestResults/TrackTurnsPlay.txt`. Trazas: `TestResults/TrackTurnsPlay.progress.txt`. La prueba temporal controla el paso de entrada y su política de foco para el teclado virtual; restaura los ajustes al terminar. El código del jugador sigue leyendo sus controles habituales.

La ejecución usó `-nographics`: **no se hizo inspección visual ni escucha humana**. Se midió la rotación de cámara; no se evaluó subjetivamente su encuadre. No se generó un ejecutable de Windows. La herramienta adicional Rebuild Selected Route Surfaces compiló; su operación interactiva de autoría queda para la comprobación manual indicada arriba.

## Checklist visual pendiente

Abrir Prototype_01 y probar primero el carril central, luego A/D cerca de ambas curvas y saltar antes/durante/después de ellas. Mantener W y Espacio, soltar, pausar y reintentar. Observar cámara, bordes, animación, altura mínima y escuchar continuidad del audio. Recoger NOVAS después de girar y chocar con un obstáculo para comprobar HUD/estadísticas. Completar el recorrido evitando los obstáculos para ver los resultados.

La prueba automática desactiva obstáculos durante el recorrido controlado después de comprobar una colisión real. No sustituye una partida humana de la demo completa con todos los peligros ni la inspección visual/sonora.

## Límites de esta fase

Solo pistas planas, ancho constante y una ruta ordenada. Se validan uniones, tangencia, radio y escala; no hay detector general de auto-intersección. La cámara protege el seguimiento frente a sólidos mediante un barrido, pero falta revisión visual en curvas y futuros corredores estrechos. No se implementan bifurcaciones, wall-running, huecos, tirolinas, generación procedural, nuevos menús ni Fase 03.2. Las definiciones/evaluación están separadas para que esas fases puedan extenderlas.

Commit sugerido: `feat: add modular three-lane tracks with automatic 90-degree turns`.

