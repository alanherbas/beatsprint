> Fase 04.2b: el modo MusicAwareExpressive, las nuevas señales multiescala, desafíos obligatorios certificados y visuales compartidos se documentan en [README_MUSICAL_INTENSITY.md](README_MUSICAL_INTENSITY.md). Se conservan BPMOnly/MusicAware y los perfiles anteriores. Las cifras de versiones previas permanecen como historial.

> Corrección posterior: configuración de canción completa 185.17 s; generación v9 añade respaldo determinista de curvas alternadas para evitar agotar intentos por autointersecciones en recorridos largos. Mantiene validadores y compatibilidad con recetas v7/v8. Las cifras previas de 42 s se conservan como historial.

> Fase 04.2: análisis offline, BPMOnly/MusicAware y recetas v8 están documentados en [README_MUSIC_AWARE_GENERATION.md](README_MUSIC_AWARE_GENERATION.md). Las recetas v7 siguen admitidas. El validador de final y todas las NOVAS permanece obligatorio.

La escena Procedural_Prototype incluye MusicAware generado para freak_it.wav (134 BPM), seed 1880298261: 42 s, 672 m, cuatro curvas, doce obstáculos y 51 NOVAS. No se reanaliza ni regenera al morir. Prototype_01 conserva el modo fijo. Los datos previos de esta guía se conservan como historial.
> Fase 04.1b: la especificación vigente de patrones, vuelo y resultados está en las secciones finales de esta guía. Las cifras de 04.1 se conservan como historial.

> Fase 05: el nuevo [Parkour_Prototype](README_PARKOUR_MOVEMENT.md) es manual y libre en 3D. Este generador y sus validadores continúan perteneciendo al runner de tres carriles; no se han aplicado a parkour. FixedPrototype, BPMOnly, MusicAware y MusicAwareExpressive permanecen disponibles en las escenas anteriores.

# Beatsprint — Fase 04.1: generación procedural determinista

Actualización Fase 06: este generador/validador sigue perteneciendo al runner de tres carriles. El parkour libre usa un grafo y certificados propios, sin alterar las recetas anteriores. Consultar [README_PROCEDURAL_PARKOUR_3D.md](README_PROCEDURAL_PARKOUR_3D.md).

## Uso

Abrir `Assets/_Beatsprint/Scenes/Prototype_01.unity`, seleccionar **Level generation mode** y elegir **FixedPrototype** o **ProceduralPrototype**. El botón **Preview selected mode** muestra el modo seleccionado; guardar la escena después. En Play, el modo se aplica antes del countdown existente de tres segundos. `Procedural_Prototype.unity` contiene la misma configuración con el modo procedural seleccionado.

El generador es de autoría previa: usar los botones del Inspector o `Tools > Beatsprint > Phase 04.1`. **Regenerate SAME seed** conserva la semilla; **Generate NEW seed** elige una nueva y la guarda. **Generate Using Config** respeta `Use Random Seed`. **Select Generator Config** permite editar la configuración. La geometría se construye y valida antes de publicar la escena, nunca durante Update ni al morir. Después de modificar parámetros, ejecutar generación antes de probarlos.

Para recuperar exactamente una receta guardada, seleccionar `Recipe_<hash>.asset` en `Assets/_Beatsprint/Procedural` y usar **Rebuild Selected Saved Recipe**. Su JSON vecino conserva los mismos datos para un futuro sistema de guardado. La receta guarda versión de algoritmo, seed, snapshot de configuración, perfil físico, segmentos, peligros, NOVAS y secuencia de acciones certificada. Reconstruir esa receta no vuelve a sortear el nivel. Una versión desconocida o una configuración musical incompatible se rechaza con diagnóstico.

## Arquitectura

Se reutilizan `TrackCurve`, `TrackSegment`, `TrackRoute`, `TrackPlacement`, `RunnerMotor`, `PrototypeRun`, `BeatClock`, `MusicTrackData`, `Hazard`, `NovaPickup`, cámara y visualizadores existentes. El único cambio de cálculo en RunnerMotor extrae `SpeedForBpm` de su expresión anterior, sin alterar su resultado. No hay nuevo reloj ni GameManager.

- `ProceduralLevelConfig`: parámetros de diseño y límites de trabajo.
- `ProceduralRecipe` / `ProceduralRecipeAsset`: representación serializable e independiente de la escena.
- `ProceduralPlanner`: PRNG local con operaciones enteras definidas, selección de segmentos y patrones musicales, dificultad y reintentos acotados.
- `ProceduralGeometry`: comprobación conservadora de intersecciones entre celdas de la superficie de pista.
- `ProceduralValidator`: simulación temporal de una secuencia de acciones concreta; exige completar y, cuando se solicita, recoger todas las NOVAS.
- `ProceduralLevelBaker`: valida, crea prefabs reutilizables a partir de los obstáculos/NOVAS existentes, construye las escenas mediante Editor y guarda respaldos. Restaura las escenas anteriores si falla la publicación.
- `ProceduralSceneGeometry`: superficies, bordes, meta, plataformas y colocación visual según orientación local.
- `ProceduralLevelMode`: activa exclusivamente la pista fija o procedural, enlaza el jugador y el total real de NOVAS al controlador de partida existente. Sus campos de tiempo son diagnósticos, no estados alternativos de partida.
- `ProceduralLevelModeEditor`: configuración y resumen de seed, versión, segmentos, curvas, obstáculos, NOVAS, duración prevista, validada y observada en Play.

## Configuración

La configuración inicial está en `Assets/_Beatsprint/Procedural/ProceduralLevelConfig.asset`. Se pueden crear otras con `Create > Beatsprint > Procedural Level Config` y asignarlas al componente de modo.

| Campo | Efecto |
|---|---|
| Enabled Generator | Habilita autoría procedural; desactivarlo selecciona el modo fijo al iniciar. |
| Seed / Use Random Seed | Semilla reproducible / nueva semilla al usar Generate Using Config. |
| Track Duration Seconds | Duración de la ruta certificada; límites admitidos por código: hasta 600 s. |
| BPM / Beat Offset Seconds | Snapshot de MusicTrackData; al generar se actualizan desde la canción asignada. No alteran su pitch. |
| Initial / Final Safe Seconds | Ventanas de inicio y llegada libres de nuevos peligros. |
| Min / Max Straight Length | Límites de longitud de cada recta; configuraciones incompatibles se rechazan. |
| Minimum Turn Separation | Separación entre curvas y margen de exclusión de peligros cerca de ellas. |
| Turn Probability | Preferencia de giro en las uniones, condicionada a que la duración y dimensiones puedan cumplirse. 0 produce rectas; 1 usa giros en todas las uniones factibles. |
| Obstacle / Nova Density | Probabilidad de patrones, respetando seguridad, separación y grupos legibles. 0 permite escenas sin ese tipo de objeto. |
| Difficulty Start / End | Perfil progresivo: crece hasta la zona media y reserva un incremento final cercano al 10% cuando los extremos lo permiten. Modifica combinaciones y tipo de peligro; no elimina los márgenes de seguridad. |
| Beat Subdivision | Cuadrícula de colocación derivada del BPM y offset. |
| Minimum Reaction Time | Tiempo mínimo entre estaciones de peligros, más margen geométrico. |
| Maximum Consecutive Hazards | Máximo de estaciones sucesivas antes de introducir un hueco. |
| Use Moving Obstacles | Debe permanecer false. Activarlo produce un error explícito: no se implementan obstáculos móviles en esta fase. |
| Track Width / Turn Radius | Dimensiones compartidas por piezas y carriles. El radio debe superar el semiancho con margen. |
| Maximum Generation Attempts | Límite explícito de regeneración determinista; al agotarlo se rechaza el nivel con motivo. |

Las NOVAS forman frases cortas de dos o tres unidades separadas por huecos. Los peligros reutilizan bloque alto y valla baja, y se colocan sobre rectas. La ruta certificada puede cambiar de carril en rectas y vuelve al centro antes de una curva. No hay un límite fijo de 28 NOVAS ni una cantidad fija de segmentos.

## Tiempo, curvas y ritmo

`RunnerMotor.SpeedForBpm` es la fuente de velocidad. `ProceduralValidator.GetRouteDistanceAtSongTime(recipe, profile, songTime)` integra `TrackCurve.Advance` con la transición lateral real: el carril interior y exterior tienen métricas distintas en una curva. No es un segundo reloj; solo evalúa una receta para un tiempo de canción dado. Countdown y pausa no hacen avanzar el tiempo musical.

La cuadrícula del contenido se expresa en tiempo de canción mediante BPM y offset. La secuencia certificada permanece en el centro de las curvas, por lo que allí la distancia central coincide con velocidad por tiempo; en rectas los cambios laterales no alteran la distancia longitudinal. Una ejecución diferente puede llegar antes o después al final si toma carriles distintos en curvas. El juego conserva la física actual: el final real de la ruta decide la victoria.

Si la duración del clip difiere de la de la ruta, se avisa al iniciar el modo procedural. Si el clip acaba antes, su sonido termina y el reloj lógico continúa hasta la meta; si es más largo, la victoria detiene la reproducción. No se cambia el tempo ni se repite el archivo.

## Validación de jugabilidad

La receta incluye una secuencia concreta de acciones —no solamente una fila libre— y el validador la reproduce con pasos de 1/120 s o menores, cortados en los límites de las transiciones. Modela carril objetivo, interpolación SmoothStep, duración del cambio, distancia longitudinal por carril, vuelo balístico, altura, estados aéreos y aterrizajes musicales. Rechaza cambios no adyacentes o solapados, despegues fuera de rejilla y saltos en el aire.

Para los obstáculos comprueba el volumen barrido entre muestras en el marco local del peligro, incluye extremos de las curvas y añade un margen temporal de 50 ms y el radio del personaje. Para las NOVAS exige una intersección conservadora con el cuerpo durante el paso. La misma ejecución certificada debe obtenerlas todas. La política de generación no exige saltar para sobrevivir: proporciona una ruta esquivable; los obstáculos bajos siguen siendo saltables y las pruebas verifican también el estado de salto.

Un fallo rechaza esa secuencia; **no prueba que todas las ejecuciones posibles sean imposibles**. El generador intenta otra receta dentro del límite. Es una certificación por simulación de una ejecución, no una búsqueda exhaustiva ni una reproducción completa de PhysX. Geometrías no planas, cambios de velocidad durante la canción, obstáculos móviles y mecánicas especiales quedan fuera de este contrato. Las pruebas manuales continúan siendo necesarias para valorar lectura visual y dificultad.

## Integridad de la escena y correcciones visuales

El modo procedural desactiva suelo, obstáculos, NOVAS, trigger de llegada y fascias del modo fijo. Solo hay un jugador, un reloj, un HUD y un controlador de partida. Al reintentar se restauran las NOVAS registradas, sin llamar al generador ni cambiar seed o receta.

Cada segmento genera sus bordes desde su propia curva: un giro izquierdo ya no conserva una fascia derecha. La meta completa —trigger, cartel, postes y plataforma— usa el marco de salida y el ancho de la nueva pista. Se conservan materiales compartidos y reacción musical. Las mallas se identifican por el hash de la receta para no alterar respaldos de otros diseños.

El fondo y las decoraciones mantienen sus sistemas actuales; sus posiciones para cada modo se almacenan por separado, con márgenes respecto a la pista. No consumen el PRNG del recorrido. No se crea decoración por beat ni materiales por frame.

## Pruebas y resultados

Los informes finales de esta implementación se escriben en `TestResults/ProceduralBatch.txt`, `ProceduralGeneration.txt` y `ProceduralPlay.txt`. El lote verifica determinismo, variedad, guardado/restauración, geometría, tres carriles, patrones, todas las NOVAS, extremos de densidad/probabilidad y casos inválidos. La prueba Play usa Input System para reproducir las acciones con colliders activos y comprueba muerte/reintento, pausa, saltos, meta, progreso y restauración de coleccionables. Consultar la fecha y el resultado de cada informe; un informe anterior no valida modificaciones posteriores.

Controles: A/D, Espacio (toque o mantener), Escape y R desde resultados. No se necesita W.

Commit sugerido: `feat: complete deterministic procedural recipes, validated replay and fixed/procedural modes`

## Resultados finales comprobados — 10 noviembre 2026

- Unity 6000.5.5f1: compilación y ejecuciones de Editor/Play sin errores.
- Lote: 60 semillas distintas × 90/134/180 BPM = 180 casos. Cada caso se generó dos veces y se reconstruyó desde JSON: 172 válidos al primer intento, 8 reparados mediante reintento determinista, 0 semillas rechazadas y 0 fallos inesperados. Ocho casos inválidos preparados fueron rechazados correctamente. Se obtuvieron 180 geometrías distintas entre las combinaciones seed/tempo.
- Integración guardada: misma seed conserva el hash `C4B194B01DF11A55D8A3B66E`; el recorrido fijo no cambia; una sola partida/reloj/jugador; colliders y metas mutuamente excluyentes; 1260 raycasts confirman suelo en los tres carriles; todas las fascias coinciden en vértices y orientación con su segmento; meta centrada.
- Demostración guardada: seed `-1145682399`, 420 m, 5 segmentos, 1 giro, 19 obstáculos y 75 NOVAS. El número de curvas depende de la seed; la regresión del prototipo fijo comprobó ambos sentidos.
- Play procedural real: colisión mortal provocada, reintento, acciones A/D de la receta, salto rítmico, pausa/reanudación, 75/75 NOVAS, 100%, victoria y reinicio desde resultados. Los obstáculos permanecieron activos durante la ejecución certificada. La modificación temporal del obstáculo usado para comprobar la muerte se restauró antes de ese recorrido y nunca se guardó.
- Duración observada: 42.005 s frente a 42.000 s previstos. Mediana de frame 16.66 ms y percentil 95 de 17.07 ms en Editor. No es un benchmark de un ejecutable a 1080p.
- Play fijo real: ambos giros, ocho cambios de carril, saltos en ambos giros, audio reproduciéndose, cámara suave, muerte/reinicio, NOVA tras una curva y meta. Esa prueba controlada desactiva otros peligros temporalmente tras verificar una muerte; no modifica los assets.
- Visuales: 91 beats a 134 BPM coincidieron con las suscripciones de pulso, paletas y emisiones activas, pool estable de nueve materiales. Pruebas de pulso a 90/134/180 BPM y pausa/reanudación correctas. Capturas renderizadas disponibles en `TestResults/Visual`, incluida `Procedural-finish.png`.

Los identificadores de segmentos son su índice estable dentro de la receta y el nombre `Segment <índice> <tipo>`. `recipe.CreateCurve()` expone `Entry`, `StartDistance`, `Piece` y `Evaluate`; cada `TrackSegment` proporciona además entrada, salida, orientación y separación entre carriles.

## Archivos de esta fase

Nuevos sistemas: `Scripts/Procedural/ProceduralRecipe.cs`, `ProceduralPlanner.cs`, `ProceduralGeometry.cs`, `ProceduralValidator.cs`; `Scripts/Data/ProceduralRecipeAsset.cs`; `Scripts/Core/ProceduralLevelMode.cs`.

Autoría y depuración: `Editor/ProceduralLevelBaker.cs`, `ProceduralSceneGeometry.cs`, `ProceduralLevelModeEditor.cs`, `ProceduralBatchValidation.cs`, `ProceduralIntegrationValidation.cs`. `ProceduralPrototypeBuilder.cs` conserva los menús originales como entrada al nuevo generador; `ProceduralPlayCheck.cs` reproduce la receta con Input System. El helper anterior `ProceduralRouteVisuals.cs` queda conservado por compatibilidad, pero el generador final usa `ProceduralSceneGeometry`.

Ampliados/modificados: `ProceduralLevelConfig.cs`; `RunnerMotor.cs` (API de velocidad, sin cambio de fórmula); `TrackPlacement.cs` (recolocación conservando offsets); `TrackTurnValidation.cs`, `VisualSystemValidation.cs`, `VisualSystemSetup.cs`, `VisualPunchSetup.cs`, `ReactiveSkySetup.cs` y `FlowTuningSetup.cs` (usan la ruta enlazada al jugador al coexistir los dos modos); ambas escenas y este README.

Assets de autoría: configuración, prefabs `Low hurdle`, `Tall blocker` y `NOVA`, recetas `.asset` y `.json`, mallas por hash de receta y respaldos de escena. Se conservan sus GUIDs y los objetos esenciales existentes. No se hicieron commits de cachés ni se instalaron paquetes.

Para repetir pruebas desde CLI: usar `-executeMethod Beatsprint.Editor.ProceduralBatchValidation.BatchAndBake -quit` para lote y autoría; usar `-executeMethod Beatsprint.Editor.ProceduralIntegrationValidation.AuditAndPlay` sin `-quit` para regeneración/inspección y Play. Ambas pruebas escriben informes y registran errores explícitos.

## Fase 04.1b: especificación vigente de NOVAS y salto

Esta sección sustituye las descripciones anteriores sobre frases de dos o tres unidades en un único carril y despegue estricto. El motor conserva el movimiento horizontal; comparte `NormalJumpTiming` con el validador. Consulta README_RHYTHM_JUMPS.md para el vuelo estable y el aterrizaje musical acotado.

La causa de las líneas largas era reutilizar un único carril testigo durante casi toda una recta. Los huecos entre grupos no cambiaban ese carril. Ahora `NovaPatterns` crea frases con acciones laterales y, para arcos, despegues explícitos. Se vuelve al centro antes de las curvas.

### Configuración

Editar `Assets/_Beatsprint/Procedural/ProceduralLevelConfig.asset` y regenerar la misma seed:

- Nova Pattern Weights: peso por tipo; cero lo deshabilita.
- Maximum Same Lane Novas: 4, límite también entre grupos diferentes.
- Nova Variation: 0.75; Nova Pattern Difficulty: 0.7. Las figuras complejas aumentan gradualmente, conservando líneas sencillas.
- Minimum Nova Spacing Seconds: 0.3; se redondea hacia arriba a una subdivisión válida. Los cambios laterales también respetan reacción, transición y margen temporal.
- Nova Rest Seconds: 0.7, con variación determinista moderada.
- Minimum / Maximum Nova Group: 3–5 como tamaño solicitado; un arco puede reducirse a dos unidades si el espaciado no permite tres durante el vuelo. Si ni dos caben, se sustituye por una línea corta y se registra la reparación.

| Patrón | Diseño |
|---|---|
| ShortLine | Línea breve con límite global. |
| Zigzag | Alternancia entre carriles vecinos. |
| Staircase | Izquierda-centro-derecha-centro. |
| Slalom | Centro-lateral-centro-lateral opuesto. |
| Burst | Ráfaga breve seguida de descanso. |
| Formation | Parejas escalonadas lateralmente. |
| Arc | Grupo elevado sobre la trayectoria de un salto normal. |
| Reward | Grupo tras una valla baja cuando cabe con margen. |
| RiskReward | Arco opcional sobre valla baja; se puede completar por el centro. |

Si no cabe la valla opcional por la exclusión de curvas, se conserva la frase sin agregar peligro. No todas las frases Reward/RiskReward requieren una valla. Las NOVAS están en subdivisiones; no se exige una unidad en cada beat. La decoración no consume aleatoriedad de gameplay.

### Recetas y Mastered

La versión 2 guarda `novaPatterns`, perfil físico de salto, radio real de recogida, `witness` (todas las NOVAS), `completionWitness` (llegada sin obligación de coleccionar), ambos resultados y reparaciones/descartes de frases. Misma seed, configuración y versión producen la misma receta. Las recetas v1 no se reescriben ni se sortean de nuevo: conservan geometría y contenido explícitos.

El validador reproduce conjuntamente peligros, vuelo balístico, transiciones laterales, métrica de curvas y recogidas con margen de 50 ms. Se mide el SphereCollider del prefab existente y se usa una cota conservadora de intersección cápsula/esfera (75% de su radio). La misma ejecución debe recoger todas las NOVAS. Un fallo provoca reintento determinista acotado; nunca se publica silenciosamente la receta fallida.

Es una certificación mediante un modelo aproximado, **no una garantía matemática de PhysX**. La ruta mínima de esta versión reserva el centro sin salto obligatorio; la ruta Mastered añade cambios laterales y arcos opcionales. Las recetas v1 con saltos explícitos conservan su certificado histórico; para usarlas con otro perfil físico deben revalidarse. Los niveles v1 generados por la fase anterior no tenían saltos obligatorios en su testigo.

### Herramientas y archivos

`Tools > Beatsprint > Phase 04.1b > Validate refinement` comprueba semillas y límites. `RefinementValidation.ValidateAndBake` además aplica la generación mediante Editor con respaldos. El modo fijo/procedural y los controles A/D/Espacio no cambian. Los reintentos no regeneran contenido.

Nuevos: `Scripts/Player/NormalJumpTiming.cs`, `Scripts/Procedural/NovaPatterns.cs`, `Editor/RefinementValidation.cs`.
Modificados: RunnerMotor, RhythmJumpGate, ProceduralLevelConfig, ProceduralRecipe, ProceduralPlanner, ProceduralValidator, ProceduralLevelBaker, RhythmJumpPlayValidation, ProceduralPlayCheck y ProceduralBatchValidation. Escenas y recetas generadas se guardan mediante la herramienta existente.

Informes de esta fase: `TestResults/Refinement041b.txt`, `FlowJumpPlay.txt`, `ProceduralPlay.txt`. Los resultados históricos anteriores en esta guía no son pruebas del código nuevo.

## Resultados de la Fase 04.1b

- Compilación de Unity 6000.5.5f1 completada sin errores. Permanecen advertencias de APIs obsoletas y campos heredados; no impiden Play Mode.
- Lote de refinamiento: 120 casos semilla/BPM, 4 recetas reparadas por reintento, cero fallidas; ambas rutas certificadas y determinismo verificado. 2.133 NOVAS: izquierda 846, centro 384, derecha 903. 1.444 órdenes laterales en los certificados. 737 intentos de frase, 78 ajustes de tamaño y 130 descartes por espacio (17,64%). Los descartes son candidatos, no niveles publicados inválidos.
- Cobertura de frases aceptadas: líneas 228, zigzag 37, escaleras 32, slalom 35, ráfagas 127, formaciones 44, arcos 52, recompensa 26 y riesgo/recompensa 26. Ninguna cadena supera cuatro NOVAS consecutivas en el mismo carril.
- Regresión adicional con offset 0.137 s: 180 casos, 171 válidos al primer intento, 9 reparados, cero fallidos, 180 geometrías distintas. Ocho casos deliberadamente inválidos fueron rechazados.
- Receta aplicada: seed 904879517, versión 2, hash 4C0BECC9078472F537024FCC, 420 m / 42 s, seis segmentos, dos giros, doce obstáculos y 26 NOVAS.
- Integración: regeneración conserva el hash; nivel fijo intacto; 1.260 comprobaciones físicas de suelo en tres carriles; meta centrada y vértices/orientación de luces de giro coincidentes; controladores y pistas activos sin duplicación.
- Play Mode procedural real: una muerte provocada y reintento, ambos giros, pausa, recorrido con obstáculos activos, 26/26 NOVAS, victoria al 100% y restauración de coleccionables. Tiempo observado 41.984 s. Sin errores de ejecución. Editor: mediana 16.65 ms, percentil 95 de 17.19 ms; no es un benchmark standalone a 1080p.

Limitaciones: pruebas de modelo y una ejecución automatizada completa no equivalen a garantía matemática de Mastered ni a evaluación manual del game feel. Los cambios de carril en curvas tienen su métrica real; los certificados se centran antes de entrar en ellas. No hay arcos obligatorios dentro de curvas, obstáculos móviles ni saltos prolongados requeridos por el generador. La duración del clip sigue gestionándose como en 04.1: la meta controla victoria y la longitud objetivo puede diferir de la canción.

Commit sugerido: `feat: refine deterministic nova patterns and stabilize rhythm jump timing`

La regresión final de **FixedPrototype** también pasó en Play Mode: countdown de 3 s, muerte real y reintento, restauración de ruta/carril/orientación, pausa, ambos giros, ocho cambios A/D, saltos durante ambas curvas, continuidad de música, seguimiento de cámara, recogida después del giro, victoria y reinicio desde resultados. Esta prueba fija desactiva temporalmente los demás peligros después de comprobar una colisión; la prueba procedural anterior sí recorre todos sus peligros activos. Informe: `TestResults/TrackTurnsPlay.txt`. También se adaptó `Editor/TrackTurnPlayValidation.cs` para comprobar la nueva política de aterrizaje acotado.

Las dos ejecuciones finales de Unity (salto aislado y nivel fijo) terminaron con código 0. No quedaron errores de compilación ni de ejecución en los registros finales. Se conservaron respaldos de escena en `Assets/_Beatsprint/Scenes/Backups` y una copia previa de scripts, herramientas, escenas y documentación en `Logs/Before041b_*.zip`. No se creó un commit automático.


## Continuidad de NOVAS — actualización posterior a 04.1b

Generación versión 3: frases más frecuentes y mayor peso de zigzag/escaleras/slalom. NovaCoverage rellena huecos sobre la misma ruta de recolección certificada, incluyendo el centro de las curvas, sin agregar acciones ni peligros. Maximum Nova Gap Seconds limita el vacío dentro de la zona de coleccionables (1.5 s); quedan excluidas las zonas inicial y final configuradas. Los candidatos que incumplen cobertura se rechazan con reintentos deterministas acotados. Nova Density = 0 sigue deshabilitando coleccionables; valores positivos modulan su espaciado de relleno, con continuidad mínima obligatoria.

Las NOVAS de continuidad llevan `coverage=true`. El límite de cuatro consecutivas sigue aplicándose a las frases principales; los enlaces de seguridad pueden continuar por el centro, especialmente en curvas. No se fuerza un cambio lateral peligroso para cumplir una preferencia estética. El validador comprueba la ejecución completa con todas las NOVAS añadidas.

Aplicación: guardar escena, salir de Play y ejecutar **Tools > Beatsprint > Phase 04.1b > Apply Continuous NOVAS**. La herramienta ajusta descanso a 0.2 s, variación a 0.95 y hueco máximo a 1.5 s; conserva la seed y utiliza el generador con sus respaldos de escena. Las recetas anteriores mantienen sus datos explícitos.

Validación independiente del modelo: 120 casos (40 semillas a 90/134/180 BPM), con reproducción determinista y certificados de llegada/recolección completa. Entre 50 y 58 NOVAS por ruta de 42 s; hueco máximo observado 1.3433 s. Este ensayo utiliza adaptadores mínimos para atributos/serialización de Unity; no equivale a compilar ni ejecutar la escena en Unity. La aplicación y comprobación de Play Mode requieren cerrar el Editor actual o ejecutar el menú indicado.

La física del salto no cambió en esta actualización. Recomendación visual: conservar despegue inmediato y vuelo acotado, explorar aterrizaje en octavos y feedback de contacto. Forzar todo aterrizaje a cuartos volvería a introducir variaciones grandes cuando no cabe dentro de 30 ms.

## Cierre aplicado de 04.1b — versión 4

Esta sección sustituye el estado pendiente de aplicación de la actualización anterior. Se aplicó la distribución continua y se reconstruyeron las escenas mediante Unity Editor, conservando respaldos. El salto ahora aterriza en octavos con corrección máxima de 30 ms; la entrada mantenida conserva su rejilla de cuartos. El perfil físico compartido por generador/validador coincide con RunnerMotor.

Escena procedural guardada: seed **1791091744**, versión **4**, receta **927D7B44F22F8C5FF04C748F**, 420 m, 42 s, nueve segmentos y cuatro giros. Contiene **54 NOVAS y cinco obstáculos**. Máximo hueco observado de NOVAS dentro de la zona coleccionable: **1.231343 s**, frente al límite configurable de 1.5 s. Los enlaces siguen el testigo de recolección; en curvas se conservan en el centro por seguridad.

Pruebas finales:

- 120 casos de refinamiento: 89 válidos al primer intento, 31 reparados, cero fallidos. Determinismo, ambas rutas, espaciado y huecos máximos comprobados dentro de Unity. Se generaron 6.320 NOVAS en total: 1.198 izquierda, 4.043 centro y 1.079 derecha; 2.512 órdenes laterales en las rutas certificadas.
- Regresión adicional: 180 casos, 134 al primer intento, 46 reparados, cero fallidos, 180 geometrías diferentes; ocho entradas deliberadamente inválidas rechazadas.
- Mismo hash al regenerar la seed; nivel fijo conservado; 1.260 sondeos de suelo en tres carriles; meta centrada y luces de giro coincidentes con los segmentos; sin controladores duplicados ni scripts ausentes.
- Play Mode procedural real: 54/54 NOVAS, cuatro giros, obstáculos activos, muerte/reintento, pausa/reanudación, victoria al 100% y restauración de coleccionables. Diseño y receta sin cambios al reintentar. Duración observada 41.984 s frente a 42 s. Sin errores de ejecución. Mediana de frame del Editor 16.65 ms, p95 17.31 ms; no es una medición standalone a 1080p.
- Saltos en octavos: resultados detallados en README_RHYTHM_JUMPS.md y TestResults/FlowJumpPlay.txt.

La garantía de cobertura se aplica a recetas aceptadas; si una configuración no permite cumplirla con seguridad, se rechaza tras reintentos acotados. El validador certifica una ejecución mediante simulación conservadora, no una garantía matemática de PhysX. Los enlaces pueden superar la preferencia de cuatro seguidas en el centro; los grupos principales mantienen ese límite. La variedad por carril no exige cantidades idénticas, y las curvas se recorren por el centro en el certificado.

Archivos nuevos de la corrección continua: Scripts/Procedural/NovaCoverage.cs, Editor/ContinuousNovaSetup.cs y README_PHASE_041B_CHECKLIST.md. Cambios del cierre: RunnerMotor (rejillas separadas), ProceduralRecipe (versión 4), RefinementValidation, RhythmJumpPlayValidation, configuración procedural, recetas y ambas escenas. Se conserva la documentación de los demás archivos de la fase en las secciones anteriores.

Para probar: abrir Procedural_Prototype o elegir ProceduralPrototype en Level generation mode de Prototype_01. No hay pasos de aplicación pendientes. Seguir [README_PHASE_041B_CHECKLIST.md](README_PHASE_041B_CHECKLIST.md) para la aceptación manual completa.

Commit sugerido: `fix: finish 04.1b with bounded eighth-beat landings and continuous NOVA coverage`

Regresión final del nivel fijo completada en Play Mode después del cierre: ambos giros, ocho cambios A/D, saltos durante las dos curvas, música continua, cámara, countdown, muerte/reintento, recogida posterior al giro y victoria. Informe: TestResults/TrackTurnsPlay.txt. La prueba fija desactiva los demás peligros solo durante su recorrido controlado tras verificar una muerte real; la prueba procedural de 54/54 NOVAS conserva sus peligros activos.

Estado del cierre: implementación aplicada y pruebas automatizadas terminadas. Queda la aceptación manual del game feel mediante README_PHASE_041B_CHECKLIST.md. No hay pasos de aplicación pendientes ni se inició 04.2. Permanecen las limitaciones del modelo conservador y la precisión de contacto por frame, además de advertencias de compilación heredadas; no se detectaron errores de compilación/ejecución en las pruebas finales.

## Carrera rápida y despegue rítmico — actualización vigente

La velocidad base aplicada es 16 m/s (+60%); el ajuste BPM de 6% se conserva. Las rectas procedurales pasan a un mínimo de 88 m y máximo de 208 m, manteniendo la ventana temporal de lectura de 5.5–13 s a 134 BPM. La exclusión de peligros junto a curvas se conserva en 1.8 s (28.8 m). No se modifican los prefabs ni la física vertical para compensar velocidad.

El despegue usa ahora una única solicitud programada en cuartos de beat. `TickMusical` solo acepta el primer frame que cruza una frontera musical y conserva los toques soltados hasta su frontera. No permite comenzar en el aire ni acumular impulsos. La versión 5 guarda `inputSubdivisions` (4) y `subdivisions` de aterrizaje (8). Los arcos elevados se reconstruyen desde un despegue válido y el validador rechaza acciones de salto fuera de la rejilla de entrada. Las recetas anteriores quedan conservadas; el diseño activo nuevo se hornea antes de Play.

`Tools > Beatsprint > Phase 04.1b > Apply Fast Rhythmic Run` aplica la velocidad mediante Editor, crea respaldo y regenera el nivel con los nuevos parámetros. La distribución continua aprobada se conserva: no se cambian densidad, descansos, pesos ni altura de NOVAS arbitrariamente. La longitud de la ruta aumenta para conservar los 42 s objetivo. Los reintentos siguen reutilizando esa receta.

Archivos de esta actualización: RhythmJumpGate, RunnerMotor, ProceduralMotionProfile/ProceduralRecipe, NovaPatterns, ProceduralValidator, ProceduralLevelBaker, RefinementValidation, RhythmJumpPlayValidation y la herramienta nueva Editor/FastRhythmSetup.cs. Ambas escenas y la receta activa se actualizan mediante Editor con respaldo. Los README documentan la nueva prioridad de despegue rítmico sobre despegue libre.

Resultados finales de la corrección rápida/rítmica:

- Compilación sin errores. Refinamiento: 120 casos, 48 reparados por reintento y cero fallidos. Regresión: 180 casos, 112 válidos al primer intento, 68 reparados y cero fallidos; ocho casos inválidos deliberados rechazados. Pasaron determinismo, cobertura de NOVAS y ambos certificados.
- Despegue musical verificado en el modelo a 90/134/180 BPM y 15/30/60/144/240 FPS: conserva un toque soltado, dispara en el frame de frontera, no duplica y se cancela correctamente.
- Play Mode aislado con 16 m/s base: 57 contactos normales, media 0.533193 s, mínimo 0.512000 s, máximo 0.554667 s; máximo error observado de contacto frente a aterrizaje cuantizado 25 ms. Mantener diez segundos produjo 17/18/18 saltos a 90/134/180 BPM. Se comprobó en cada despegue que ocurrió en el frame correspondiente a la rejilla de entrada. Pasaron toque suelto, liberación, pausa, muerte, countdown, rearme y prolongación especial. El vuelo y la altura no se acortaron para forzar beats.
- Receta activa: versión 5, seed 861966639, hash 1B5B067136E9E8F8F8A2E50E, 672 m/42 s, tres giros, doce obstáculos y 53 NOVAS. Play Mode recogió 53/53 y ganó; muerte, pausa y reinicio conservaron la receta. Duración observada 41.963 s. Editor mediana 16.66 ms/p95 17.18 ms, sin afirmar benchmark standalone.
- Integración: 2.016 sondeos físicos de suelo, meta centrada, luces de giro alineadas y ausencia de controladores/colliders duplicados.

La respuesta por frame depende del FPS: se mide cruce de frontera musical, no ejecución física subframe. El testigo de Mastered continúa siendo una simulación conservadora contrastada con una ejecución real, no una garantía matemática de PhysX.

El nivel fijo también pasó a 16 m/s en Play Mode: ambos giros, ocho cambios A/D, saltos durante ambas curvas (2/3 observados), cámara, música continua, muerte/reintento y victoria. La prueba aislada y la fija terminaron con código 0. No se detectaron errores de compilación ni ejecución en los registros finales. El recorrido fijo controlado desactiva otros peligros después de verificar una muerte; el procedural recorrió todos los peligros activos.

Commit sugerido para esta corrección: `fix: quantize jump takeoff and increase base run speed to 16`

## Repetición mantenida por beat — versión 6

La especificación vigente de salto está en [README_BEAT_CADENCE.md](README_BEAT_CADENCE.md). Match Beat Cadence adapta duración y altura segura al BPM para que las repeticiones normales salgan en beats completos; los toques individuales conservan cuartos. Generador, arcos, enlaces y validador comparten el cálculo. La nueva receta activa es 8294E8CA408EB689673804D2 (seed -756358889), 55 NOVAS y cuatro giros; se completó en Play Mode con todas las NOVAS y peligros activos.

El perfil eleva el techo de gravedad a 220 m/s² y protege 1.2 m de altura. Las frases aéreas que no caben a tempo rápido se sustituyen por patrones seguros manteniendo cobertura. Se preservan la carrera a 16 m/s, la duración objetivo, las NOVAS continuas y la receta durante reintentos. La documentación de versiones anteriores describe sus políticas históricas.

Se añadieron pruebas de cadencia entera y vallas reales a 180 BPM. La certificación conservadora puede rechazar un vuelo corto físicamente seguro; ese límite se informa y nunca se acepta una receta fallida para ocultarlo.

## Vallas rítmicas — versión 7

La auditoría confirmó vallas normales sobre beats enteros durante el despegue y recompensas fuera de rejilla. Se corrigieron mediante validación de la ventana completa del salto mantenido, no solo redondeo de posiciones. Las nueve vallas de la receta actual quedaron en medios beats; cinco filas se desplazaron y ninguna se eliminó. En el modo procedural nuevo, los carriles mantienen el mismo tiempo longitudinal al girar; el nivel fijo conserva la métrica anterior.

Ver [README_RHYTHMIC_HURDLES.md](README_RHYTHMIC_HURDLES.md) para causas, configuración, archivos y pruebas reales. Pasaron 300 casos de generación, 18 variantes de rejilla/offset y tres recorridos completos de vallas con Espacio mantenido, uno por carril. También se completó la ruta original con todos los peligros activos y 53/53 NOVAS.
