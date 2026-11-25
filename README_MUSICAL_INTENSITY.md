# Beatsprint — Fase 04.2b: dinámica e intensidad musical

Esta fase amplía el sistema existente. No cambia RunnerMotor, salto, reloj DSP, audio original, controles, colisiones, ProceduralValidator ni NovaCoverage. freak_it.wav permanece a 134 BPM, velocidad de carrera configurada de 16 m/s con su ajuste previo y countdown de 3 s. El recorrido continúa abarcando la canción completa.

## Diagnóstico medido

`TestResults/MusicalIntensityBaseline.txt` conserva la auditoría inicial. El audio sí tenía dinámica: RMS P10/P50/P90 = 0.185976/0.313836/0.512770; mínimo 0.000010, máximo 0.656004. Energía normalizada anterior P10/P90 = 0.402724/0.849077. Bandas relativas bass P10/P90 = 0.039038/0.887161; mid = 0.070229/0.831443; treble = 0.026426/0.291986. Había 249 onsets y 17 secciones, con largos intervalos NormalEnergy.

El contraste se perdía en varios puntos:

- Normalizar sólo contra RMS P95 y clasificar principalmente por energía no aprovechaba suficiente novedad/textura local.
- El mapper mezclaba el resultado con una progresión conservadora y el planner volvía a multiplicar probabilidades; una densidad pedida no era densidad conseguida.
- Muchos peligros estaban expresamente fuera del carril del testigo. Aumentar esos objetos no obligaba a saltar/esquivar.
- Se excluían 28.8 m antes/después de cada curva, además de toda la curva.
- Los visualizadores usaban `1-exp(-RMS*gain)` y pulsos similares en todos los beats. La curva comprimía diferencias y los movimientos constantes ocultaban la dinámica.
- La configuración guardada al empezar estaba en BPMOnly, seed -553026859. No se asumió que la selección en la ventana coincidía con el modo realmente horneado.

La receta MusicAware histórica de referencia (otra seed, 1880298261) tenía 40 filas de obstáculos y un hueco máximo de 11.87 s. La comparación formal usa en cambio la misma seed/configuración para los tres modos; no mezcla esas cifras.

## Datos multiescala y normalización

Se reutiliza la FFT por canales del analizador offline (ventana 2048/hop1024, 42.67/21.33 ms a 48 kHz). `MusicDynamicsAnalysis` enriquece el perfil usando los RMS, bandas, flujo y onsets ya extraídos. El audio se lee de nuevo al solicitar análisis explícito, con verificación de muestras no vacías mediante GetData; nunca se reproduce en las pruebas externas.

Se conservan las series originales. `MusicDynamicsData` añade:

- Normalización robusta entre percentiles configurables P10 y P90.
- Escala corta 0.35 s, media 4 s y contexto largo 16 s, con suavizados independientes.
- Contraste corto/largo, novedad espectral y actividad de onsets alrededor de cada ventana (el análisis offline puede usar contexto futuro).
- Intensidad expresiva de gameplay y visual separadas.

La mezcla inicial pondera energía global 0.45, contraste local 0.15, novedad/bandas 0.25 y onsets 0.15. Un gate relativo de ruido evita amplificar silencios. Una AnimationCurve editable transforma la mezcla; valores iniciales (0,0.03), (0.3,0.12), (0.6,0.7), (1,1). No cambia el volumen del clip. Una señal constante sin novedad no se convierte automáticamente en intensidad alta.

Las secciones sostenidas se reclasifican con intensidad expresiva, histéresis 0.045, confirmación 0.35 s y duración mínima 3 s. Impactos siguen siendo candidatos heurísticos, no reconocimiento fiable de drops o coros. Las anotaciones manuales prevalecen.

## Programación de desafíos

`MusicAwareExpressive` es un tercer valor del modo musical dentro de ProceduralPrototype. FixedPrototype, BPMOnly y MusicAware anterior siguen disponibles.

`MusicalChallengePlanner` programa oportunidades globales sobre la cuadrícula de beats y evalúa el testigo de recolección real. Los objetivos iniciales por ocho beats son Low=1, Normal=3, Rising=5, High=7, Impact=8. La intensidad continua reduce cuotas en colas tranquilas aunque la etiqueta aún no haya cambiado y puede aumentar actividad antes de que se estabilice la etiqueta alta.

El máximo de hueco normal (4 beats) y alto (2 beats) es un objetivo para zonas activas; no rellena automáticamente un breakdown. Las curvas, reacción, vuelo y transiciones pueden impedir cumplirlo y se reportan. No se garantizan siete saltos por ocho beats a cualquier BPM.

Catálogo de preferencias: salto/esquiva, esquiva/salto, doble salto compatible, alternancia lateral, valla baja y ráfaga de recompensa. Se construyen con:

- Puertas de bloqueadores altos que dejan el carril del testigo y aprovechan cambios laterales válidos.
- Vallas bajas en tiempos compatibles con la cadencia mantenida. Se reutiliza el prefab con dimensiones de una valla corta (0.4 m de altura y 0.15 m de profundidad), sometida a los mismos chequeos; no se alteran prefabs históricos ni física del salto.
- Saltos normales añadidos al testigo sin solapamientos. Las NOVAS atravesadas se sitúan dentro de la ventana vertical de recogida, considerando incertidumbre temporal.
- Catálogo de NOVAS y sus arcos/recompensas anteriores, ponderados por sección.

Se conserva una separación recta explícita de 12.8 m alrededor de curvas en el perfil expresivo; se siguen excluyendo peligros dentro de ellas. Es menor que los 28.8 m previos, pero los certificados físicos/geométricos se ejecutan completos. Los límites de reacción siguen siendo configurables.

La cobertura de NOVAS se establece antes de insertar vuelos y vuelve a comprobarse después. Así las nuevas solicitudes de salto no impiden rellenar huecos de monedas a BPM altos. NovaCoverage no se modificó ni se desactivó.

Cada nivel exige certificados independientes de final y todas las NOVAS; pueden compartir un testigo seguro. También pasa RhythmHurdlePlacement. El validador incluye márgenes longitudinales y verticales conservadores: en BPM rápidos una valla obligatoria puede no ser certificable, aunque visualmente parezca caber. Se sustituye por esquiva cuando existe una transición segura; de lo contrario se rechaza la oportunidad con diagnóstico. No se alarga el salto ni se reducen márgenes del validador.

## Proveedor compartido y visuales

`MusicFeatureLookup.GetFeaturesAtSongTime(profile, seconds)` ofrece RMS, energía anterior, normalización robusta, intensidad de gameplay/visual, bandas, sección y acento de onset. Tiempo relativo al inicio del archivo; BeatClock sigue siendo el único reloj.

`MusicFeatureProvider` carga una vez el snapshot inmutable de la receta procedural. Los visualizadores leen ese mismo perfil, no otro análisis. El fallback para el modo fijo es el perfil asignado. Las referencias se cachean; no hay búsquedas por frame ni FFT de canción completa en gameplay.

SkyAudioSignal conserva su lectura ligera en tiempo real a 30 Hz para detalle de onda/espectro. Se separan movimiento permanente, beat, amplitud continua, acento transitorio e intensidad de sección. Las ondas, barras, pulso de anillos, emisión compartida y amplitud/overdrive del skybox reciben el contraste nuevo, con límites de desplazamiento/emisión. Pausa congela el tiempo musical; reintentos no añaden objetos, materiales ni suscripciones.

## Configuración y uso

Asset inicial: `Assets/_Beatsprint/MusicAnalysis/MusicAwareExpressive.asset`. Contiene análisis, objetivos de desafío y fuerza visual. El perfil/configuración anterior se conserva en `Assets/_Beatsprint/Procedural/PreExpressiveConfig.asset`, además de todos los perfiles/recetas anteriores.

1. Jugar `Procedural_Prototype` después de una generación satisfactoria; no necesita recalcular al reintentar.
2. Abrir **Tools > Beatsprint > Phase 04.2 > Music Analysis**. Seleccionar modo MusicAwareExpressive, perfil expresivo y configuración correcta.
3. Tras cambiar percentiles, pesos, escalas o curva: **Analyze MusicAwareExpressive**, después **Generate level** y **Verify saved recipe**.
4. Tras cambiar cuotas, presión, descansos o parámetros procedurales: generar y verificar. Los reintentos conservan el diseño anterior hasta esa acción explícita.
5. Para comparar MusicAware anterior: seleccionar PreExpressiveConfig, su perfil previo y MusicAware; conservar seed/duración. Para volver al expresivo, seleccionar la configuración principal y su perfil expresivo. Las recetas anteriores no se reescriben.
6. Alternativa de configuración completa: **Tools > Beatsprint > Phase 04.2b > Analyze and Generate Expressive Full Song**. Requiere salir de Play y guardar cambios de escena; crea respaldos con el baker existente.

La línea temporal muestra RMS gris, energía cyan, intensidad verde, densidad objetivo naranja, onsets amarillos y obstáculos colocados rojos. La lista contiene secciones/confianza y el informe muestra densidad lograda, huecos y causas de rechazo; distingue receta guardada de previsualización. Seleccionar sección permite corregir tipo, inicio, final, confianza e intensidad deseada (0..1; -1 mantiene automática). Guardar crea un perfil nuevo; no modifica clip ni receta activa.

Parámetros: percentiles/curva/pesos y escalas en Analysis; TargetChallengesPer8Beats, MaxChallengeGapNormal/HighEnergy en beats, ChallengePatternLength en oportunidades, ChallengeRestInterval en beats y HighEnergyPressure en Challenges. VisualIntensity, WaveAmplitude, BarSensitivity, TransientResponse y VisualSmoothingSeconds controlan presentación. MinimumReactionTime está en ProceduralLevelConfig, en segundos.

## Versiones, resultados y límites

Recetas nuevas v10; análisis expresivo v2 y mapper v2. El hash canónico v1 se conserva mediante su esquema original para poder validar snapshots históricos. Se probaron recetas v7/v8/v9 sin reescribirlas. Configuración y datos musicales usados se guardan en la receta; cambios de Inspector no regeneran durante una partida.

Informes reproducibles en `TestResults/Intensity`: BPMOnly/MusicAware/MusicAwareExpressive JSON y texto, Comparison.txt, Synthetic.txt, Auxiliary.txt y VisualPlay.txt. Compare.ps1 calcula tasas con las mismas ventanas musicales de referencia para todos los modos. Los resultados intermedios de calibración no son una entrega aprobada; los resultados finales se añaden abajo tras Play Mode.

Limitaciones: clasificaciones heurísticas; testigo discretizado y barridos conservadores, no demostración matemática de toda la física Unity; curvas sin peligros y zonas seguras pueden superar objetivos de hueco; cuotas de sección son objetivos, no garantías. No se promete 60 FPS sin benchmark standalone. Capturas y mediciones no sustituyen una valoración humana de comodidad visual, musicalidad o diversión.

Commit sugerido: `feat: add expressive musical dynamics and validated challenge chains`

## Comparación final medida

Misma seed **-553026859**, freak_it.wav a 134 BPM, duración185.173s. Se cuentan **filas/oportunidades**, no se infla la intensidad contando cada bloque de una misma puerta como desafío separado. Las zonas fuertes/suaves se evalúan contra el mismo perfil expresivo de referencia para los tres diseños: intensidad >0.65 (69.376s) y <0.25 (48.619s). Las tasas incluyen exclusiones geométricas y zonas seguras; no son una comparación con idéntica geometría, porque el proceso de reparación puede aceptar distintos candidatos.

| Modo | Objetos / filas | NOVAS | Filas/s fuertes | Filas/s suaves | Contraste fuerte/suave | Mayor hueco global | Generación |
|---|---:|---:|---:|---:|---:|---:|---:|
| BPMOnly |42/37|266|0.2162|0.1851|1.168x|13.881s|23.716s|
| MusicAware anterior |34/27|260|0.2306|0.1440|1.602x|24.403s|17.591s|
| MusicAwareExpressive |197/79|261|0.5189|0.2263|2.294x|7.164s|7.710s|

El contraste no se explica sólo por más objetos: la tasa en zonas fuertes se multiplicó por2.25 frente a MusicAware, mientras la de zonas suaves aumentó por1.57. El cociente entre ambas subió de1.602 a2.294. La configuración expresiva tiene39 oportunidades de valla obligatoria y40 puertas de esquiva, más el catálogo de NOVAS. Expresividad detectada P10/P90=0.124/0.741;0.15% de muestras en el extremo inferior y0% permanentemente saturadas arriba. No implica que toda sección intensa alcance la cuota de7/8beats.

La aceptación del nivel final necesitó7 candidatos:6 rechazados por autointersección geométrica; el aceptado pasó ambos certificados. En sus369 intentos de ranura hubo79 colocaciones,15 sustituciones por esquiva,153 exclusiones de curva,30 por separación/reacción y107 por vuelo/carril. Los intentos incluyen reintentos en la siguiente subdivisión: no equivalen a369 desafíos pedidos al jugador. No se retiraron vallas ni se desplazaron después de colocarlas en este diseño. Cada sección muestra presupuesto, exclusiones y sustituciones mediante el sidecar `Attempts_<recipeHash>.json` y el informe `Sections_<recipeHash>.txt`.

Pruebas adicionales: nueve casos de generación sintética (tres seeds x90/134/180BPM), todos repetidos con hash idéntico; ambos certificados y vallas compatibles aprobados. Nueve casos tuvieron alguna sustitución/reparación; cero fallidos. Se ejecutaron señales de silencio/tono/subida/bajada/transitorios/secciones, lecturas inválidas, canales y FFT. El perfil constante sin novedad no produjo impactos; un tono PCM estéreo de440Hz a amplitud0.01 alcanzó intensidad máxima0.4972, sin clasificarse como máximo/drop. Son heurísticas, no una medición perceptual calibrada.

Se verificaron snapshots históricos v7/v8/v9, anotaciones manuales y precedencia, inmutabilidad, carga real de muestras GetData no vacías y persistencia del componente proveedor. La UI de desarrollo fue instanciada/verificada por código; su apariencia completa en el Editor no se revisó manualmente.

BPMOnly pasó Play real de42s con55/55NOVAS, cinco giros, muerte, pausa y victoria. FixedPrototype pasó countdown, muerte/reintento, ambos giros, ocho cambios A/D, saltos en ambas curvas, cámara, NOVA posterior al giro y victoria. En el recorrido fijo controlado se desactivaron otros peligros sólo después de verificar una muerte real; en el procedural se conservaron todos los peligros activos.

## Archivos de esta fase

Nuevos bajo `Assets/_Beatsprint`:

- `Scripts/Data/MusicAwareExpressiveProfile.cs`.
- `Scripts/Audio/MusicDynamicsAnalysis.cs`, `MusicFeatureLookup.cs` (incluye el adaptador MusicFeatureProvider).
- `Scripts/Procedural/MusicalChallengePlanner.cs`, `MusicalIntensityMetrics.cs`.
- `Editor/MusicalIntensitySetup.cs`, `MusicalIntensityValidation.cs`, `MusicalIntensityPlayProbe.cs`.
- Perfil/configuración de comparación, perfiles de análisis/JSON y receta v10 con meshes por hash. Sus GUIDs/metas se generan mediante Unity.

Modificados: `Scripts/Data/MusicAnalysisProfile.cs`, `ProceduralLevelConfig.cs`; `Scripts/Procedural/MusicGameplayMapper.cs`, `ProceduralPlanner.cs`, `ProceduralRecipe.cs`; `Scripts/Visual/SkyAudioSignal.cs`, `ReactiveSkyController.cs`, `SkyVisualizerPanel.cs`, `ReactiveSkyBackdrop.cs`, `VisualThemeController.cs`; `Editor/ProceduralLevelBaker.cs`, `MusicAnalysisDebugWindow.cs`, `ProceduralPlayCheck.cs`. Ambas escenas se guardaron mediante el baker con respaldos. Se actualizaron las dos guías previas y se añadió esta guía, informes y capturas.

El controlador automatizado pulsa Espacio dentro del buffer real y reintenta A/D con pulsaciones liberadas si una transición aún no aceptó la orden; no teletransporta ni asigna directamente carriles. Las capturas PNG bloqueantes se toman con pausa temporal conjunta de audio/movimiento y fuera de un vuelo para no introducir deriva en el experimento. Esto no demuestra tolerancia del juego a cualquier bloqueo largo del hilo principal: el avance existente sigue integrado con Time.deltaTime y el salto con tiempo musical. Ese límite preexistente no se ocultó cambiando la física.

## Cierre de pruebas de 04.2b

- Compilación final en Unity6000.5.5f1 sin errores. No se instalaron paquetes.
- **Play procedural completo:**261/261NOVAS,12giros, todos los peligros activos, muerte/reintento, pausa, saltos, victoria100% y reinicio de resultados.185.179s observados frente185.173s objetivo;415eventos de beat. Receta/objetos conservados en reintentos. Hash de receta final `DBD7AD13F69A6B3D7BC31A43`, v10.
- **Visuales reales:**1203muestras suaves y1191fuertes (muestreo limitado a30Hz). RMS visual medio0.131/0.463; pulso0.298/0.631; multiplicador de onda0.677/1.746. Saturación de bandas observada0.00%. Identidad de perfil runtime idéntica al snapshot de la receta. Capturas1920x1080 en `TestResults/Visual/Intensity-low.png` e `Intensity-high.png`, revisadas para legibilidad. No constituyen evaluación humana de comodidad o escucha.
- **Cadencia matemática:**65combinaciones BPM/FPS,2897despegues,45..600BPM y15..240FPS; cadencia consecutiva entera a60..180BPM y límites físicos en extremos. Duración prevista0.22..0.56s.
- **Mantener Espacio en Play real:**16/22/30saltos en10s a90/134/180BPM. Se verificaron toque, liberación, altura mínima, ausencia de doble impulso, pausa/muerte/rearme, salto prolongado especial y paso por vallas reales de0.65m a180BPM.72contactos normales: media0.393667s, mínimo0.277333s, máximo0.576000s. Variación por BPM y frame; no mezclar contacto real con duración matemática. El informe marca0/72planes con la cuantización antigua en octavos porque la política vigente es BeatCadence. FPS objetivo30/60/144 y Fixed Timestep0.01/0.02/0.033333 respectivamente; no un factorial completo de Play.
- **BPMOnly y fijo:** pruebas descritas arriba aprobadas en procesos separados. Toda prueba de audio externo fue offline o silenció temporalmente el listener del proceso de pruebas; escenas, AudioSource y volumen normal del juego no quedaron silenciados.
- **Rendimiento:** en el Play procedural, mediana de frame16.66ms y p9517.41ms del Editor; no benchmark Player1080p. Una regeneración final midió7357.897ms de planificación y16028.580ms de bake; delta administrado observado105582592bytes (no pico, incluye datos/hashes/cachés del Editor). El análisis no se ejecuta en cada reintento ni Update.

Prueba manual recomendada: abrir **Procedural_Prototype** y jugar sin regenerar. Comparar aproximadamente11–19s o161–169s con38–61s o105–122s. Revisar presión de saltos/esquivas, continuidad musical, visibilidad de peligros/NOVAS y comodidad de ondas/pulsos; pausar, morir y comprobar que el trazado sigue igual. A/D, Espacio mantenido o por toque y Escape conservan sus funciones; no hace falta W. `Prototype_01` abre el modo fijo deliberadamente.

Los informes detallan oportunidades rechazadas incluso cuando la ruta es válida. Curvas y ventanas físicas siguen impidiendo alcanzar algunas cuotas altas; no se declaró éxito por cumplir sólo el certificado. Quedan para valoración manual la diversión, la lectura musical subjetiva y la comodidad durante sesiones largas; queda pendiente benchmark standalone Windows1080p.
