# Fase 07.1 — presión, cadenas, cables eléctricos y deadline

## Cambios aplicados

- `ParkourAdvancedTraversal`: rearmado por contacto alterno, bloqueo de última pared/coplanar, gracia de contacto, asistencia corta, buffer de wall-jump y roll independiente del ratón. La física del salto normal no se cambia.
- `ParkourZipline`/`ZiplineEndpoint`: OneWay o Bidirectional, entrada con E desde extremos, velocidades forward/reverse, cooldown y salida con dirección coherente. La cámara permanece libre.
- `ChasePressureSettings`/`ChasePressureModel`: presión suave respecto a progreso esperado y ventaja temporal; castigo moderado al retroceso, aceleración/deceleración y techo de velocidad. Se enlaza sólo a la escena procedural; las escenas antiguas conservan la política anterior cuando no tienen perfil asignado.
- Recetas **v3**: ZiplineOneWay, ZiplineBidirectional, WallJumpChain, snapshots de presión/contacto, validación de transición y presupuesto musical. Las recetas finales v1 y v2 siguen teniendo sus hashes originales; no se reescriben. La misma seed/configuración produce el mismo diseño. Reintentar no regenera.
- `MusicDeadlineHarnessWindow`: ensayo manual cerca del final real del audio, antes de la meta física y sin barrera, sólo durante Play.
- `ParkourSession`: una muerte durante gracia puede restaurar posición de checkpoint, pero no rebobina más atrás que el instante de muerte. El reinicio completo limpia ese mínimo.

## Persecución

La política anterior era `min(baseSpeed, progresoDelMódulo / tiempoEstimado × chasePressure) × 1.25`, consultada en la posición de la barrera. Un módulo lento podía mantenerla lenta mientras el jugador acumulaba ventaja muy lejos. No se añadió otro porcentaje fijo.

La política nueva toma el ritmo esperado del módulo ocupado por el jugador y su ventaja en segundos. Busca una ventaja de referencia de 5 s, aumenta presión cuando sobra margen y aplica ×1.3 al retroceso. Tope 5 m/s, aceleración 0.9 m/s², deceleración 1.8 m/s². Al quedar por debajo de 2.5 s puede recuperar margen gradualmente; durante salto, wall-run, cable o climb no introduce un nuevo aumento de objetivo por encima del ritmo ya alcanzado. Nunca retrocede la frontera ni la congela por usar cable. Conserva la comprobación física del corredor/segmento, incluidas ramas y alturas.

`ParkourWorldConfig`: Base Chase Speed=2.8, Initial Lead Distance=22, Checkpoint Lead Distance=24, Chase Difficulty Multiplier=1.25 (preserva el incremento anterior). `ChasePressureSettings.asset`: Target/Minimum Lead Time, Maximum Chase Speed, Chase Acceleration/Deceleration, Backtracking Pressure Multiplier, Expected Pace Influence, Excess Lead Pressure, Recovery Behavior. Cambiar perfil/capacidades exige regenerar explícitamente; el mundo rechaza snapshots desactualizados.

No confundir los 5 s de ventaja objetivo con 5 s garantizados para quedarse quieto. Dependen de geometría, velocidad de frontera, progreso y gracia inicial de persecución. No es auto-run: detenerse, retroceder y mirar atrás siguen permitidos.

## Métricas reales

`TestResults/Phase071/Generation.txt`: seis casos (seeds 1,2,251106 × objetivos 90/185.173 s), cada uno repetido con hash idéntico. Todos válidos; sin reparación de receta completa ni fallos en este lote. Cada caso incluye cadena de paredes y cable bidireccional. Se mantienen certificados separados de llegada y todas las NOVAS.

Modelo con ventaja de 22 m, ritmo esperado 3.8 m/s, sin gracia inicial: detenido alcanza cero ventaja en **6.74 s**, retrocediendo a 2 m/s en **3.76 s**; avanzar a 3 m/s no fue alcanzado en los 60 s del ensayo. Son medidas del modelo y no se presentan como Play.

Play real, jugador quieto desde el inicio: muerte por la barrera a **9.98 s de fase activa**, incluidos tres segundos de gracia inicial. Velocidad media sobre esa fase 2.17 m/s (incluye la gracia sin avance). Una muerte de persecución deliberada en ese ensayo; cero muertes en el recorrido continuo. Esto no estima una tasa de mortalidad humana.

Recorrido continuo: **22 módulos, 96/96 NOVAS, victoria, cero muertes y cero errores**. Incluye 12 entradas de wall-run, 3 viajes en cable, 4 rebotes de pads y la cadena larga. Música, pausa, SFX y feedback siguen activos. El test usa teclado real simulado y orientación de cámara asistida por API; no sustituye la evaluación manual del ratón.

Repetición final: receta `A654549B592249E3`, media de barrera **4.75 m/s**, ventaja al llegar **39.50 m**, 181 reproducciones SFX, 1900 puntos de estilo. Frame del Editor limitado: mediana 16.66 ms/P95 16.93 ms; no es medición de build a 1080p. En una cadena aislada adicional se giró la cámara 180° con W mantenida sin interrumpir el contacto. Regresión real de Parkour_Prototype: circuito completo con saltos, slide, ledge/climb y checkpoints, victoria sin muertes ni errores. Informes en `TestResults/Phase071/LegacyParkour`.

`TraversalPlay.txt`: cadenas reales de 2/3/5/10 impulsos, cámara 0/90/180°, límites de FPS solicitados 30/60/120/144 y separaciones entre centros de paredes 3.2/3.6 m. Los límites solicitados no se confunden con un benchmark de FPS garantizado. A→B y B→A con E y triggers físicos; OneWay rechaza la oferta inversa.

`DeadlinePlay.txt`: clip sintético silencioso, EOF natural, gracia real de cinco segundos, pausa, llegada durante gracia, timeout, reinicio completo, checkpoint antes del deadline y checkpoint durante gracia sin tiempo regalado. Pruebas de arbitraje de llegada son fixtures de API/eventos; no se afirma que un humano pulsó exactamente en cero. Se acepta el límite exacto y se rechaza +1 ms.

## Uso y revisión manual

Abrir `Parkour_Procedural` y Play. WASD/ratón/Shift/Espacio/C/ESC continúan. E agarra cable. Regeneración: **Tools → Beatsprint → Phase 07.1 → Configure and Generate**. Se respalda la escena y se reemplaza sólo la raíz del generador; no se modifica el WAV.

Práctica de paredes: **Tools → Beatsprint → Phase 07.1 → Wall Chain Practice**, durante Play. Dos paredes ajustables, suelo inicial y llegada, fuera del recorrido de producción. Salir de Play descarta el fixture. Para deadline ver [guía de prueba manual](README_DEADLINE_TESTING.md).

Pendiente de revisión humana: nivel de presión deseado, sensación del ratón al girar durante maniobras, entrada/salida de cables, SFX y legibilidad de HUD. Validación de rutas y tiempo es aproximada; no garantiza habilidad humana ni todas las configuraciones posibles. No se promete 60 FPS de build sin benchmark. La llegada antes de terminar la canción continúa siendo válida: no se alarga el nivel sólo para ensayar timeout.

## Archivos

Nuevos: ChasePressureSettings.cs, ZiplineEndpoint.cs; Generation/Phase071RecipeData.cs, Phase071Validation.cs, LegacyParkourGraphRecipeV2.cs; Editor/Phase071Setup.cs, Phase071Checks.cs, Phase071TraversalChecks.cs, MusicDeadlineHarnessWindow.cs, WallChainPracticeWindow.cs; SO de presión, tres definiciones de módulo y recetas v3.

Modificados: AdvancedParkourSettings, ParkourAdvancedTraversal, ParkourZipline, ChaseZoneController, ParkourSession; ParkourGraphRecipe/Planner/Validator/World, ParkourWorldConfig, ParkourModuleDefinition, ParkourAdvancedModuleGeometry; Phase07Setup, ParkourWorldBaker, ParkourGraphPlayChecks, MusicDeadlinePlayChecks; escena Parkour_Procedural y referencias de configuración. Documentación: este archivo y tres guías nuevas; referencias previas actualizadas. No se modifica RunnerMotor ni RhythmJumpGate.

Commit sugerido: `feat: refinar Fase 07.1 con cadenas de paredes, cables eléctricos y presión progresiva`

No se inicia Fase 08.

## Corrección adicional — barrera que parecía desaparecer

Se auditó el mismo recorrido guardado sin regenerarlo. Antes del cambio: 5779 fotogramas activos muestreados, cero desactivaciones, cero detenciones y cero retrocesos de frontera. El centro de la lámina quedó oculto por geometría en 278 muestras; su superficie original era transparente, de 6 m de altura y 0.08 m de espesor. Esto demuestra continuidad lógica en el ensayo, sin atribuir con certeza todos los casos visuales del usuario a una sola causa.

La presentación ahora usa altura visual 14 m, espesor 0.3 m y un contorno magenta sin iluminación/fog, visible por delante y detrás de plataformas. Sólo el contorno puede dibujarse a través de geometría; no cambia colisiones, daño, velocidad ni posición real de la frontera. El HUD indica DELANTE/DETRÁS/IZQUIERDA/DERECHA y distancia, o DESACTIVADA si el modo de prueba la apagó. Una barrera fuera del campo de visión sigue fuera de la imagen: la indicación de dirección permite localizarla.

Parámetros en `ChaseZoneController`: Frontier Visual Height, Frontier Visual Thickness, Show Frontier Outline Through Geometry. Se aplica también a la representación de la segunda rama. No hace falta regenerar la receta. El material se crea una vez por representación y se reutiliza; no se crean objetos cada beat/frame.

Después: recorrido completo con 96/96 NOVAS y victoria sin errores; 5777 fotogramas muestreados, cero desactivaciones, detenciones o contornos ausentes. Render real URP con un bloque opaco delante: 960 píxeles de borde visibles por cada lado en imágenes 256×256. Cinco ensayos adicionales de espera a 16.5, 132.98, 241.48, 351.27 y 482.61 m terminaron en muerte real por persecución en 5.15–5.40 s, con una ventaja inicial de prueba de 6 m y la gracia inicial incluida. Los reposicionamientos sólo preparan esos casos; el recorrido completo no utiliza teletransportes.

Se corrigió además el harness de deadline: su copia temporal de ajustes podía conservar Chase Zone desactivada después de reiniciar. El próximo reinicio/respawn restaura los ajustes originales automáticamente; salir de Play también limpia el fixture. Los informes y renders están en `TestResults/Phase071/ChaseVisibility`.

Archivos de esta corrección: ChaseZoneController.cs, Generation/ParkourGraphRoute.cs, ParkourHud.cs, nuevo ChaseWallOutline.cs y Resources/ChaseOutline.shader; MusicDeadlineHarnessWindow.cs y comprobaciones de continuidad/render/captura/restauración en Editor. La escena y la receta no se reescriben.
