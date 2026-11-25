# Beatsprint — validación de Fase 05

Escena nueva: `Assets/_Beatsprint/Scenes/Parkour_Prototype.unity`. Abrir en modo Single y pulsar Play. No ejecutar de nuevo herramientas de fases anteriores para entrar a parkour. Prototype_01/Procedural_Prototype continúan siendo los runners anteriores.

## Pruebas ejecutadas

- Auditoría de arquitectura real, instrucciones, README, scripts, materiales/prefabs y paquetes. CLI Unity actualizado; Editor6000.5.5f1 invocado localmente en batch porque no hay Pipeline instalado. No se instaló paquete en proyecto ni servicio online.
- Nueva escena mediante Editor, herramienta idempotente, respaldo del ajuste posterior. SHA256 de los dos prototipos antiguos y de RunnerMotor, FollowCamera, PrototypeRun, BeatClock y ProceduralValidator conservados frente a checkpoint de inicio de fase.
- Play real con New Input System y CharacterController: W/S/A/D, freno, diagonal normalizada, cámara relativa, Mouse delta y vista trasera; salto libre/variable sin doble salto, coyote, buffering; slide y techo que impide levantarse; pared que bloquea y cámara con colisión; borde autorizado y rechazo de superficie sin permiso; vacío/muerte única, checkpoint sin farming, respawn, pausa, Chase con jugador quieto y rechazo de piso verticalmente ajeno; meta física y R.
- Audio sintético corto terminado: no victoria automática ni bloqueo; checkpoint capturado después del fin del clip y reintento en timeline DSP silencioso con BPM/offset conservados. Sólo se modifican clones de prueba, no freak_it.wav.
- Obby completo con entradas reales: curva/rampas/brechas/túnel/borde/checkpoints/llegada, Chase habilitada. Sin teletransportes del personaje, sin quitar colliders ni morir. Las pruebas unitarias de fixtures sí reposicionan deliberadamente al actor entre casos; no se presentan como recorrido continuo.

Informes: `TestResults/Parkour/EditMode.txt`, `Play.txt`, `CoursePlay.txt`, `Arrival.png` y logs `Logs/Parkour*.log`.

Resultados del prototipo nuevo: suite funcional final PASS, recorrido continuo completo PASS. Longitud129.668m; recorrido con3 saltos y1 slide, ambos checkpoints, agarre/subida y llegada, sin muerte. Stretch máximo1.054 y squash mínimo0.939 sobre VisualRoot; escala física intacta y pool de partículas activo. Frame mediano16.66ms/P9517.05ms en el recorrido; suite funcional16.66ms/P9517.00ms. Son mediciones del Editor en batch con D3D11, no benchmark standalone1080p.

Regresión FixedPrototype/Prototype_01: PASS en Play real, muerte por hazard/reintento, countdown3s, pausa, dos giros, ocho cambiosA/D, saltos en ambas curvas, NOVA tras giro, victoria y reinicio. El test heredado reposiciona un hazard para probar muerte y desactiva los demás hazards sólo durante su recorrido controlado; no se considera una prueba de esquivar todo el nivel manualmente.

Regresión Procedural_Prototype: PASS en Play real, muerte/reintento, entradasA/D de la ruta testigo,12 giros, salto rítmico, pausa/reanudar, las261 NOVAS, victoria100% y restauración de coleccionables tras reiniciar. Duración observada185.173s frente a objetivo185.173s,415 eventos de beat. Geometría/receta sin cambios, cero errores de ejecución; mediana16.66ms/P9517.24ms de Editor. Informes `LegacyFixed.txt` y `LegacyRunner.txt` dentro de `TestResults/Parkour/`.

Auditoría final PASS: hash SHA256 de los siete archivos antiguos de referencia intacto; herramienta idempotente preserva bytes de escena; recetas históricas v7,v8,v9,v10 pasan validación musical almacenada y validador de todas las NOVAS (una receta por versión). Esto conserva la certificación aproximada existente, no añade una garantía matemática para cualquier recorrido. Cinco pasadas finales salieron con código0: funcional, obby, runner fijo, runner procedural y auditoría. Sin errores C# ni excepciones/errores de ejecución registrados en esas pasadas.

## Checklist manual — pendiente del usuario

| # | Acción | Esperado |
|---|---|---|
|1|Abrir Unity|Sin errores de compilación |
|2|Abrir prototipos antiguos|Runner y modos musicales previos conservados |
|3–6|WASD, soltar, S y diagonales|Movimiento libre, freno, retroceso, sin snap/carriles |
|7–9|Ratón360°, mirar atrás y pared|Control libre y colisión de cámara |
|10–14|Tap/hold, plataformas, rampas, salto al borde/antes de aterrizar|Salto inmediato, variable, coyote y buffer |
|15|Ctrl/C con velocidad bajo techo|Slide; no levantarse dentro del techo |
|16–17|Saltar contra borde marcado, W/Espacio; S/Ctrl para soltar|Hang/climb/cancel; no escalada de paredes arbitrarias |
|18|Saltar al vacío|Una muerte y reintento |
|19–21|Quedarse quieto y después avanzar|Chase avanza, es evitable con parkour, HUD avisa |
|22–23|Activar checkpoint y morir|Pose, orientación, progreso, Chase, música y countdown3s coherentes |
|24|Parar/retroceder y escuchar|La música no cambia velocidad ni espera movimiento |
|25|ESC, reanudar y R tras meta|Sin entradas fantasma ni errores |
|26|Observar despegue/aterrizaje/slide|Squash/stretch/lean/dust sólo visuales |
|27–28|Recorrer nivel y revisar consola/fluidez|Sin errores; valorar FPS y comodidad en el equipo real |

No se marca una prueba manual como completada por una simulación. La prueba automatizada fija cámara para navegación de obby, por lo que ratón, sensación de impulso, dificultad de Chase y comodidad requieren evaluación humana.

## Repetir automáticamente

Con Unity cerrado: Unity.exe `-batchmode -force-d3d11 -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.ParkourValidation.Batch -logFile Logs/ParkourFunctional.log`. No añadir `-quit`, la prueba sale sola. Para recorrido completo usar `Beatsprint.Editor.ParkourCoursePlayValidation.Batch`. Para auditoría/idempotencia/recetas previas usar `ParkourFinalChecks.VerifyLegacyAndScene` con `-quit`.

Las pruebas silencian temporalmente AudioListener del proceso de test y restauran al salir. No guardan mute en escena/clip. No necesitan reproducir la canción por altavoces.

## Inventario de esta fase

- `Assets/_Beatsprint/Scripts/Parkour/`: `ParkourSettings.cs`, `ParkourInput.cs`, `ParkourMotor.cs`, `ParkourLedgeTraversal.cs`, `ParkourClimbable.cs`, `ParkourOrbitCamera.cs`, `ParkourRoute.cs`, `ParkourProgress.cs`, `ParkourSession.cs`, `ChaseZoneController.cs`, `ParkourCheckpoint.cs`, `ParkourTrigger.cs`, `RhythmActionEvaluator.cs`, `ParkourBouncyVisual.cs`, `ParkourHud.cs`.
- `Assets/_Beatsprint/Editor/`: nuevos `ParkourPrototypeBuilder.cs`, `ParkourValidation.cs`, `ParkourCoursePlayValidation.cs`, `ParkourFinalChecks.cs`.
- `Assets/_Beatsprint/Tests/ParkourTestDriver.cs` y sus correspondientes `.meta`.
- `Assets/_Beatsprint/Scenes/Parkour_Prototype.unity`, respaldo `Scenes/Backups/Parkour_Prototype_BeforeCameraPolish.unity`; assets `Parkour/ParkourSettings.asset`, `Parkour/Chase Energy.mat`, `Parkour/Lead Bar.asset`.
- Nuevos README: `README_PARKOUR_MOVEMENT.md`, `README_CHASE_ZONE.md`, `README_PARKOUR_CAMERA.md` y este checklist. Documentación existente actualizada: `README.md`, `README_RHYTHM_JUMPS.md`, `README_PROCEDURAL_GENERATION.md` para distinguir ambos modos.
- Informes/captura bajo `TestResults/Parkour/`; respaldo de referencia bajo `Backups/Phase05_20261119/`. No se atribuyen a esta fase los cambios de fases anteriores que ya existían en el working tree al comenzar. No se revirtieron esos cambios ni se guardaron escenas antiguas.

## Límites de validación

Arte/animación provisionales, checkpoints sólo en memoria y ruta conectada de nodos sin bifurcaciones complejas. No se certificó cualquier geometría de usuario ni plataformas móviles. Cámara bajo techos muy bajos puede acercarse mucho. La integración física acota frames extremos; no se promete consistencia durante bloqueos prolongados ni60FPS1080p sin benchmark standalone. No se construyó ejecutable Windows ni se implementó generador de parkour.

Siguiente integración recomendada: definir capacidades y validación de módulos 3D libres, y después conectar la planificación musical existente. No se inició Fase06.

Commit sugerido: `feat: add free 3D parkour prototype with ledges checkpoints and chase zone`
