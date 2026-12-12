# Fase 09.2 — Music & Chase Refinement

Fecha: 2026-12-07. GDD vigente leído completo: §8, §9, §11.4, §13.3, §14.3, §16–20. Instrucción posterior del autor: advertencias visibles y anticipables de persecución, sin alterar su frontera irreversible. El DOCX permanece sin modificar. Decisiones en [DECISION-LOG](DECISION-LOG.md).

## Auditoría y protección

Git conservaba cambios de fases anteriores, incluidos ajustes del autor. Se creó `Backups/Phase092_Before` y la referencia `checkpoint/before-phase092`, sin reset global, commit ni push. No se editó YAML de escenas/prefabs. Los cambios se dividieron en presentación, análisis, edición/Tap y regresión.

| Requisito | Implementación | Evidencia |
|---|---|---|
| Amenaza anticipable con oclusión | ChaseContextualVisual + ChaseWarningSignals + HUD | Física y render URP |
| Mantener frontera/parkour/meta | Sin cambios en controlador letal, motor, ocupación ni Finish | Hashes y recorrido completo |
| BPM robusto y conservador | OfflineTempoEstimator v2 + TempoConsensus | 83 assertions y corpus real/sintético |
| Tap confirmado y persistente | SongRhythmEditor + GameFlowRhythm + editor existente | Windows 26 + reapertura 6 |
| Modos y datos anteriores | Misma arquitectura, esquema 3 aditivo, detector v1 legible | Windows 129 + reapertura 7 |

## A — Persecución

El visual anterior se ocultaba por diferencia vertical mayor de 2,2 m y por distancia de módulos; además, el aviso sonoro quedaba después de un retorno por invisibilidad. Durante la gracia inicial, el controlador tampoco pedía refresco visual, por lo que la dirección podía quedar atrasada al mirar alrededor.

Se elimina el descarte automático por piso/módulo. El frente pequeño sigue en su posición real sobre la ruta y respeta depth test y geometría sólida. El render no debe atravesar edificios: si un suelo lo tapa físicamente, el jugador conserva aviso por un canal distinto.

`ChaseWarningSignals` combina **ventaja de progreso**, indicador de estado/dirección/altura, contorno local sobre suelo transitable y sonido progresivo con el pool existente. La dirección considera cámara libre. El contorno visual no lleva collider, no cambia alturas y no mueve PhysicsRoot. La actualización visual es independiente del avance, con guardia de un refresco por frame; pausa congela las envolventes y el reintento las reinicia.

### Parámetros

Componente `ChaseWarningSignals`, en el mismo GameObject que ChaseZoneController:

| Campo | Default | Unidad / efecto |
|---|---:|---|
| warningDistance | 40 | Metros de ventaja sobre la ruta para iniciar aviso |
| visualIntensity | 0,65 | Intensidad del contorno local, 0–1 |
| transitionSeconds | 0,45 | Suavizado de aviso y transición del plano |
| maximumDisplayDistance | 100 | Presupuesto de representación en progreso y espacio |
| soundIntensity | 0,35 | Fuerza de aviso, además del volumen global de efectos |
| reduceMotion | false | Quita la oscilación secundaria |

Se crea automáticamente si falta. Para persistir ajustes antes de Play, añadir/configurar ese componente en el GameObject del ChaseZoneController: el inicializador reutiliza el existente. Modificarlo durante Play sirve para ajuste temporal. Se conserva el parámetro VisualOpacity de ParkourSettings para el plano.

Estados legibles: margen amplio / se aproxima / muy cerca; dirección y DEBAJO/ARRIBA cuando procede. Aviso sonoro de 2,6 a 0,7 s según proximidad, sin depender de ver el plano. Se reutiliza temporalmente el SFX Good, sin generar juicios ni puntos de estilo. Oscilación local suave de 0,45 Hz y ±8 % de opacidad; «Opciones > Accesibilidad > Reducir pulsos visuales» la desactiva y se guarda. No hay flashes fuertes ni cambios de cámara.

La velocidad, frontera irreversible, checkpoints, rutas alternativas y política de Music Deadline permanecen intactos.

## B y C — Música

[Detector y métricas](README_BPM_DETECTION.md), [Tap BPM y uso](README_TAP_BPM.md).

Round & Round se reprodujo con 165 BPM en v1 y dio 137 en v2, manteniendo incertidumbre. No hay reglas basadas en título, artista o un BPM concreto. freak_it.wav quedó en 134,04 frente a 134. El archivo musical original del autor coincide con su hash de importación; no se modificó ni copió al repositorio.

La edición distingue recomendación y valor aplicado. Reanalizar no cambia el BPM manual/marcado ni la receta. Confirmar otro valor invalida solo la referencia dependiente; se conservan archivos anteriores. El cargador sigue admitiendo WAV, MP3, Ogg Vorbis y FLAC; M4A/AAC y la cola progresiva completa del GDD continúan fuera de esta fase.

## Pruebas ejecutadas

- [83 comprobaciones puras](../TestResults/Phase092/Checks.txt): 42/42 pulsos estables dentro de ±1 BPM, variantes densas, octavas, silencio, cambio de tempo, determinismo real, Tap, guardado y protección de archivos críticos.
- [49 comprobaciones físicas](../TestResults/Phase092/Physical.txt): cruce lateral/por arriba/por abajo, retorno por cable, torre, rama, checkpoint, aviso entre pisos, dirección con cámara, pausa, pool SFX, meta y gracia real de cinco segundos. Son fixtures controlados con CharacterController; reposicionan al jugador para preparar cada caso.
- [Oclusión URP](../TestResults/Phase092/ChaseVisibility/Render.txt): 240 píxeles coloreados sin bloqueo; 0 detrás del bloque opaco desde cada lado. Se fuerza brillo solo para medir este fixture; no prueba todas las arquitecturas posibles.
- [Recorrido completo real por teclado](../TestResults/Phase092/Practice_910134/FullCoursePlay.txt): seed 910134, 109/109 NOVAS, 38 saltos, 1 climb, 2 wall-runs, victoria, cero muertes y cero errores. Chase activa y pausa comprobada; sin teletransportes ni colliders desactivados. Hash DA372B92B41CD416B531B61B2B770AEE1D91A0AFEA4E1A158F9A81C957EB516D, idéntico a 09.1b.
- [Windows, interfaz musical](../TestResults/Phase092/StandaloneAccepted/RhythmUI.txt): 26/26; [otro proceso](../TestResults/Phase092/StandaloneAccepted/Reopen.txt): 6/6.
- [Windows, regresión general](../TestResults/Phase092/StandaloneRegression/Phase082.txt): 129/129; [reapertura a 1280×720](../TestResults/Phase092/StandaloneRegression/Reopen.txt): 7/7. Importación/reproducción/análisis/generación de WAV/MP3/OGG/FLAC, biblioteca, playlists, tutorial, Legacy 15 y resultados. Las victorias Legacy son fixtures de meta, no quince partidas completas.
- [Logs revisados](../TestResults/Phase092/PlayerLogReview.txt): sin nuevas excepciones críticas en esas ejecuciones.
- [Build Release Windows](../TestResults/Phase092/Build_ReleaseTest.txt): cero errores y seis advertencias heredadas. Salida: `Builds/Phase092/ReleaseTest/Beatsprint.exe`, sin Development Build; se conserva la build anterior.

Los listeners se silenciaron únicamente durante automatización. No se reprodujo música por altavoces en pruebas externas. Los perfiles de prueba son privados y no alteran el guardado del usuario. Las capturas musicales a 1080p/720p se revisaron visualmente. No se ha medido un benchmark Windows de 60 FPS.

## Limitaciones y checklist manual

- Probar mezcla/legibilidad desde una torre, detrás de un edificio, al subir/bajar y al mirar atrás. No se garantiza ver literalmente el plano cuando una pared opaca lo tapa; los avisos deben mantener percepción del peligro.
- Probar pausa, checkpoint, muerte y reinicio con avisos activos; la invisibilidad no puede proteger detrás del frontier.
- Abrir Round & Round, detectar: recomendación cercana a 137, confianza baja y valor aplicado conservado hasta confirmar.
- Marcar 8–16 pulsos con ratón físico y Espacio; comprobar mitad/doble, cancelar, aplicar y reabrir. Revisar offset manual sin atribuirle fase automática al Tap.
- Comprobar volumen/preview, cambio de canción, límites del cargador y cancelación. No se afirma cancelación instantánea de un decode nativo ya iniciado.
- Volver a probar los prototipos históricos y la percepción musical con canciones propias. No se certifica precisión universal con solo dos referencias reales, ni todas las seeds o físicas posibles.

Se detectó un error en el primer fixture de Tap: usaba división entera para programar los intervalos. Se corrigió a segundos double antes de los resultados finales. No se atribuyó ese fallo del test al input del juego.

## Archivos y entrega

Inventario comparado con el respaldo: [TaskFiles.txt](../TestResults/Phase092/TaskFiles.txt). Nuevos principales: `Audio/TempoConsensus.cs`, `Audio/TapTempoEstimator.cs`, `Parkour/ChaseWarningSignals.cs`, `Game/GameFlowRhythm.cs`, `Game/MainMenuRhythm.cs`, `Game/SongRhythmEditor.cs`. Se extendieron `OfflineTempoEstimator`, edición/biblioteca, SaveService, HUD y preferencias existentes. Herramientas/tests Phase092 separados, con flags explícitos y perfiles aislados. Metas Unity nuevas deben acompañar sus scripts.

No se cambió la versión del generador ni la estructura de recetas. Nuevos campos opcionales `bpmSource` y `reducedMotion` conservan el esquema de guardado 3; metadata de detector v1 sigue siendo válida. La versión del análisis energético/MusicAnalysisProfile no cambia. La caché del detector sí usa versión/parámetros v2.

No se hizo rollback de producción, commit ni push automáticamente. No se empezó 09.3. Commit sugerido: `feat: refine chase anticipation, BPM consensus and confirmed Tap BPM editing`.