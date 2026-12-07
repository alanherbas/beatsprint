> Fase 04.2b: el modo MusicAwareExpressive, las nuevas señales multiescala, desafíos obligatorios certificados y visuales compartidos se documentan en [README_MUSICAL_INTENSITY.md](README_MUSICAL_INTENSITY.md). Se conservan BPMOnly/MusicAware y los perfiles anteriores. Las cifras de versiones previas permanecen como historial.

> Corrección de duración completa: el recorrido inicial de 42 s era una prueba corta. El objetivo guardado ahora es 185.17 s, equivalente a freak_it.wav completo. La generación anterior fallaba por autointersecciones y conservaba correctamente la escena corta; no se había publicado la nueva pista. Recetas nuevas v9 reservan la segunda mitad de los intentos para curvas alternadas, con orientaciones dentro de un cuadrante, y ejecutan todos los validadores existentes. Las recetas v7/v8 no se modifican. La ventana incorpora **Use full song duration (then Generate level)** y el warning muestra duración de receta, audio y configuración. Consulte TestResults/FullSongGeneration.txt y FullSongPlay.txt para el resultado final de esta corrección; las cifras de 42 s de esta guía son históricas.
# Beatsprint — Fase 04.2: Music-Aware Generation

Implementado en Unity 6000.5.5f1. Análisis offline, generación previa al countdown y conservación de BeatClock/DSP, RunnerMotor, salto, cámara, colisiones y validadores físicos. Sin paquetes nuevos, servicios ni reproducción de audio durante el análisis.

## Uso

1. Abrir `Assets/_Beatsprint/Scenes/Procedural_Prototype.unity`. `Prototype_01` conserva FixedPrototype.
2. Abrir **Tools > Beatsprint > Phase 04.2 > Music Analysis**.
3. Seleccionar MusicTrackData, ProceduralLevelConfig y `MusicAnalysis/AnalysisSettings.asset`. freak_it.wav sigue a 134 BPM, sin modificar WAV ni pitch.
4. El perfil real ya está calculado/asignado. **Analyze clip offline** recalcula explícitamente; nunca reproduce música.
5. Elegir **Planning mode: MusicAware**, **Generate level**, **Verify saved recipe**. Generar usa la canción del BeatClock de la escena: seleccionar otra canción en la ventana no cambia automáticamente esa referencia.
6. Para comparar, conservar seed/configuración y UseRandomSeed desactivado; generar en BPMOnly y después en MusicAware. Cada receta queda guardada por hash; no se sobrescribe la anterior.
7. Play: countdown 3 s, carrera automática sin W, A/D carriles, Espacio salto y repetición manteniendo; pausa/reinicio conservan sus controles anteriores.

La receta activa usa seed **1880298261**, **42 s / 672 m**, nueve segmentos, cuatro curvas, doce obstáculos y **51 NOVAS**. El perfil analiza toda la canción (185.1729 s); se conserva deliberadamente la duración de prueba de 42 s. Para extenderla cambiar TrackDurationSeconds y generar.

## Arquitectura auditada

Se reutilizan MusicTrackData, BeatClock (MusicConductor del proyecto), ProceduralLevelConfig/Recipe/Planner/Validator/LevelMode/Baker, TrackRoute/TrackCurve, RunnerMotor.SpeedForBpm, NormalJumpTiming, RhythmJumpGate, RhythmHurdlePlacement, NovaPatterns y NovaCoverage. Geometría por distancia de ruta, sin nuevo supuesto de avance mundial Z. Visuales independientes del PRNG de gameplay.

**PCM -> MusicAnalysisService -> MusicAnalysisProfile -> MusicGameplayMapper -> ProceduralPlanner -> validadores -> ProceduralLevelBaker**.

- MusicAnalysisService consume IMusicPcmSource, independiente del jugador/reloj. MusicAnalysisSettings controla parámetros y presupuestos; MusicAnalysisProfileAsset y JSON almacenan el resultado reproducible.
- MusicGameplayMapper.Build combina energía/secciones con progresión existente y precalcula ventanas de dificultad/densidad. At consulta datos, no calcula FFT en Update.
- Planner usa esos límites; NovaPatterns pondera el catálogo 04.1b sin eliminar límites de líneas ni cobertura máxima de NOVAS de 1.5 s.
- ProceduralValidator conserva certificados separados de final y todas las NOVAS; RhythmHurdlePlacement mantiene comprobación de vallas. Reparaciones deterministas y seguridad prevalecen sobre música.

## Lectura, extracción y memoria

AudioClip.GetData se utiliza sólo con carga compatible, comprobando muestras intercaladas, frames por canal, frecuencia, retorno y valores finitos. El analizador descarga audio nativo únicamente si él lo cargó. Audio comprimido requiere DecompressOnLoad; Streaming no permite esa lectura. [Documentación Unity GetData](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/audioclip/getdata).

Si carga/presupuesto lo impide, el Editor lee el WAV original PCM16/24/32 o float32 con FileStream por bloques. Otros formatos incompatibles producen diagnóstico/fallback. No cambia importador ni archivo. freak_it.wav ya tenía DecompressOnLoad, preload y background desactivados: no se modificaron.

Buffers PCM/FFT reutilizables; presupuesto nativo inicial 256 MiB, máximo 3600 s y 200000 ventanas. El perfil crece con la duración; superar presupuestos produce error explícito, no una carga ilimitada.

Ventana Hann 2048 muestras/canal, hop1024, FFT radix-2 de2048: a48kHz son42.67/21.33ms. Se elimina DC y suman potencias de canales, evitando cancelación de estéreo en antifase.

- RMS original y energía normalizada por percentil95 de la canción, limitada y suavizada exponencialmente.
- Bandas graves<250Hz, medios hasta2500Hz, agudos hastaNyquist. No se confunden Hz y BPM.
- Novedad por flujo espectral positivo y cambio de RMS; umbral adaptativo según historial, fuerza/separación mínimas. Onsets no equivalen a beats.
- Contexto4s y tendencia2s describen cambios relativos.
- Etiquetas sostenidas LowEnergy, NormalEnergy, RisingEnergy y HighEnergy usan histéresis, confirmación y duración mínima. Impact es un evento breve separado que requiere contraste/onset y cooldown.

BreakdownCandidate, BuildUpCandidate y DropCandidate son **estimaciones heurísticas**, no reconocimiento cierto de estructura musical. Confianza es puntuación de evidencias, no probabilidad calibrada; existen omisiones y falsos positivos.

## Tiempo, snapshots y compatibilidad

Tiempos en segundos relativos al inicio del archivo, nunca DSP absoluto. La cuadrícula existente usa BPM/offset y convierte tiempo de canción a distancia con el modelo real de movimiento. No se crea reloj ni se altera tempo.

Análisis v1, mapper v1, nuevas recetas **v8**. Perfil incluye identidad (GUID, hash del WAV, metadatos/importador), parámetros, BPM/offset, ventanas, bandas, onsets, impactos, secciones y SHA256 canónico. Fechas/mediciones de ejecución no entran en el hash.

Receta guarda snapshot JSON completo e inmutable del análisis y mapeo. Cambiar assets después no cambia el nivel actual. Se excluyen IDs de instancia de Unity de la configuración canónica; la información musical se conserva por contenido. Misma fuente/perfil/configuración/seed/versiones produce mismo diseño entre sesiones.

Recetas v7 guardadas siguen verificables/reconstruibles sin perfil avanzado. No se migran ni sobrescriben silenciosamente; regeneración crea v8. Al reconstruir conservar canción y capacidades originales. El snapshot actual ocupa unos2.2millones de caracteres; compactarlo queda para fases futuras.

## Ajustes de Inspector

| Campo | Inicial / unidad / efecto |
|---|---|
| Window Size / FFT Size | 2048 muestras/canal; FFT potencia de dos >=ventana. Más tamaño: resolución espectral y coste mayores. |
| Analysis Hop Size | 1024 muestras, <=ventana. Menor hop aumenta resolución temporal/tamaño del perfil. |
| Energy Smoothing | 0.18s. Suaviza variaciones rápidas. |
| Onset Sensitivity / Minimum Separation | 2.5 /0.12s. Mayor sensibilidad numérica exige mayor contraste; separación evita duplicados. |
| Section Minimum Duration / Confirmation | 4s /0.6s. Estabilidad de etiquetas sostenidas. |
| Low / High Threshold / Hysteresis | 0.30 /0.75 /0.08 normalizados. Umbrales relativos por canción. |
| Musical Difficulty Influence | 0..1, inicial0.7. Mezcla música con progresión original. |
| Minimum / Maximum Obstacle Density | 0..1, inicial0.10/0.75. Siempre subordinadas a seguridad; densidad base cero sigue siendo cero. |
| BuildUp / Impact Influence | 0.35/0.20. Énfasis limitado. |
| Enable Music-Aware Generation | Permite desactivar análisis avanzado conservando BPMOnly. |

Validación de valores finitos, rangos y consistencia. Tras cambiar análisis: analizar y generar explícitamente. Tras cambiar mapeo: generar. Un reintento nunca aplica cambios al diseño.

## Debug y correcciones

Timeline: cyan energía, naranja dificultad, amarillo onsets, rosa impactos; bandas inferiores secciones. View from/to delimita segundos. Clic/lista consulta métricas, tiempos y confianza.

Seleccionar tipo/inicio/final/confianza y **Save manual correction as NEW profile**. Manual prevalece sobre automático/impactos; si se solapan manuales prevalece la última. Se guarda nuevo hash, sin cambiar original ni receta activa. Generar para aplicarlo. No es editor final de niveles.

LowEnergy favorece patrones sencillos y descanso; RisingEnergy escaleras/arcos y subida controlada; HighEnergy zigzag/slalom; Impact formaciones/ráfagas. Se conserva catálogo, límites físicos y validación de todas las NOVAS.

## Fallback

Ausencia/lectura fallida/silencio, duración insuficiente, perfil inválido/incompleto, fuente/BPM/offset incompatibles, parámetros cambiados o análisis fallido impiden usarlo. `usedAnalysis=false` y `fallbackReason` explican motivo; baker registra advertencia. BPMOnly conserva determinismo/validación. Nunca se presenta fallback como análisis real. El nivel ya generado conserva su snapshot hasta regeneración explícita.

## Resultados reales

Informes en TestResults y logs en Logs. Compilación y Play Mode ejecutados con Unity. Audio automatizado silenciado únicamente mediante AudioListener temporal, restaurado al salir; no se guardó mute en escenas ni clip. Análisis offline sin reproducción.

| Prueba | Resultado |
|---|---|
| Sintéticas | Silencio, tono, antifase estéreo, bandas, energía ascendente/descendente, transitorios periódicos, secciones alternadas, JSON/manual, lecturas fallidas/NaN y buffers acotados: PASS. |
| freak_it.wav |185.1729s,48000Hz,2canales,8678ventanas,249onsets,6impactos candidatos,17secciones. Dos análisis con idéntico hash; WAV/importador sin cambios. |
| Coste análisis |2262.920ms; buffers/características estimados429056bytes; delta heap administrado7073792bytes; PCM nativo estimado71106408bytes. No son picos. |
| WAV por bloques |PASS forzando presupuesto nativo16MiB; sin cargar toda la canción en PCM nativo. Puede diferir del PCM importado; registra lector y hash distintos. |
| Lote |12seeds x2modos=24casos;5MusicAware reparados,0fallidos;12/12diferencias entre modos,12MusicAware únicos. Repetición con otro objeto del mismo perfil idéntica. Certificados de final/todas NOVAS/vallas. |
| Contraste sintético |Peligros/s alta0.3745/baja0.2308; densidad planificada alta>1.5x baja en todas seeds. Lote4.793s. |
| Fallback/v7 |10escenarios idénticos a BPMOnly con motivo; receta v7 guardada válida. |
| Herramienta |UI Toolkit, timeline/listas/controles instanciados y datos comprobados; corrección manual nueva/idempotente, originales intactos. Apariencia de ventana no revisada manualmente. |
| Comparación real misma seed |BPMOnly15obstáculos/53NOVAS;MusicAware12/51. Densidad planificada tranquila0.2351/activa0.4265. Ambos certificados. |
| Generación real |Plan147.195ms; bake1371.638ms; delta administrado47005696bytes, no pico. |
| Play MusicAware |51/51NOVAS,4giros,muerte/reintento,pausa,salto,victoria100%,resultados/reinicio,receta invariable,sin errores.41.984s frente42s;95beats. Editor mediana16.66ms/p9517.04ms. |
| Play BPMOnly |53/53NOVAS,muerte/reintento,pausa,victoria,sin errores. Editor mediana16.66ms/p9517.05ms. |
| Play fijo |Countdown3s,muerte/reintento,pausa,giros derecha/izquierda,8cambios A/D,saltos durante ambos giros,cámara,llegada. Tras muerte real se desactivaron otros peligros sólo en runtime para recorrido controlado. |

Frames son del Editor, **no** benchmark standalone1080p ni garantía60FPS. Automatización verifica estados/colisiones, no percepción humana musical/visual. Validador certifica testigos bajo modelo discretizado y barridos: no demostración matemática de toda la física Unity. Cambios físicos requieren revalidación.

Revisión manual: jugar ambos modos y otra seed; escuchar cadencia/continuidad, pausar/morir y revisar lectura de peligros, cámara/fondos y contraste entre pasajes. No exigir que cada etiqueta heurística sea musicológicamente correcta. Visualizadores anteriores conservados; no se agregó interpretación visual nueva de secciones.

## Archivos y entrega

Nuevos Scripts/Data: MusicAnalysisSettings.cs, MusicAnalysisProfile.cs, MusicAnalysisProfileAsset.cs. Scripts/Audio: MusicAnalysisService.cs, MusicSectionDetection.cs. Scripts/Procedural: MusicGameplayMapper.cs.

Nuevos Editor: AnalysisPcmSources.cs, MusicAnalysisEditor.cs, MusicAnalysisDebugWindow.cs, MusicAnalysisValidation.cs, MusicAwareValidation.cs, MusicAnalysisToolValidation.cs, MusicAwareFinalValidation.cs, AutomatedAudioSilence.cs. Perfiles/JSON en MusicAnalysis; recetas/meshes por hash y reportes en TestResults.

Modificados: ProceduralLevelConfig.cs, ProceduralRecipe.cs, ProceduralPlanner.cs, NovaPatterns.cs, ProceduralLevelMode.cs, ProceduralLevelBaker.cs, ProceduralLevelModeEditor.cs, ProceduralPlayCheck.cs, configasset, ambas escenas vía Editor y README_PROCEDURAL_GENERATION.md. El test Play audita hash periódicamente/al finalizar para evitar serializar2.2MB cada frame. Se conservan respaldos de escenas y borrador de perfil inválido; no se borraron assets del usuario.

Commit: `feat: add offline music analysis and deterministic music-aware generation`

## Resultado de la corrección de canción completa

Generación v9, seed 1880298261, hash 79B4302414E49F2E18470E2D: 185.170 s, 2962.720 m, 38 segmentos, 13 curvas, 47 obstáculos y 262 NOVAS. La misma seed repite hash. Seeds adicionales 4101 y 2026 certificadas con 264 y 260 NOVAS. Regresión de generación de 42 s aprobada. Integración: 8889 sondeos de suelo, meta centrada, señales orientadas y modo fijo conservado.

Play Mode real completo: victoria/100% a 185.173 s, 262/262 NOVAS, 13 giros, salto rítmico, muerte/reintento, pausa/reanudación y reinicio desde resultados. Sin errores de ejecución ni cambios de receta/geometría. 415 eventos de beat; frames Editor mediana 16.66 ms/p95 17.32 ms, no benchmark standalone. Audio automatizado silenciado temporalmente sin alterar audio normal.

Archivos de corrección: ProceduralPlanner.cs (respaldo determinista de curvas alternadas), ProceduralRecipe.cs (v9), ProceduralLevelMode.cs (diagnóstico de duraciones), MusicAnalysisDebugWindow.cs (botón de duración completa) y nuevo Editor/FullSongGenerationValidation.cs; escenas/assets publicados por el baker con respaldo, documentación e informes FullSongGeneration.txt/FullSongPlay.txt. No se cambiaron salto, velocidad, música ni validadores.

Commit de corrección sugerido: `fix: support full-song routes with deterministic non-crossing fallback`
