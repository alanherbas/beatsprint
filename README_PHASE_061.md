# Fase 06.1 — NOVAS originales, slide y verificación musical

## Uso

Abrir `Assets/_Beatsprint/Scenes/Parkour_Procedural.unity` y pulsar Play. Se conserva la seed 251106, el diseño y la receta de Fase 06. No se creó otro recorrido completo ni se amplió su duración para aprobar el contraste musical.

Configuración visual: `Assets/_Beatsprint/ParkourProcedural/NovaVisualSettings.asset`. Slide: `ParkourProceduralSettings.asset`, sección Slope Slide. Controles sin cambios: WASD, ratón, Shift, Espacio y C/Ctrl; ESC pausa.

**La validación perceptiva del contraste musical con una canción completa sigue pendiente de los niveles Legacy y de la integración futura del generador 3D completo.** Los resultados de esta fase son técnicos, no una declaración de reconocimiento correcto de drops, coros o breakdowns.

## NOVAS restauradas

La causa de las X verdes era explícita: ParkourWorldBaker creaba dos cubos rotados 45°/135° y usaba Lime Accent/Pop Pink. No faltaba el diseño original. Se recuperó **`Assets/_Beatsprint/Prefabs/NovaStar.asset`**, el mesh original de cuatro puntas con centro compacto. El prefab runner `Procedural/NOVA.prefab` se inspeccionó pero no se instanció porque contiene NovaPickup dependiente de PrototypeRun/RunnerMotor. Se reutiliza su mesh, no su lógica de runner.

El material `NOVA Gold.mat` deriva del `Materials/Nova_Yellow.mat` original, sin editarlo. El color dorado se mantiene incluso al cambiar las paletas del entorno. El modelo es un hijo visual; su escala inicial .62 con proporciones .9/1.15/1 produce una altura aproximada de .685 m frente al personaje de 1.75 m. Las puntas verticales quedan algo más largas sin cambiar el mesh original.

Parámetros actuales tras el ajuste adicional: Nova Visual Scale (.62), Hover Amplitude (.035 m), Rotation Speed (45°/s), Emission Intensity (.65), Ground Clearance (.16 m) y Camera Facing Mode (**SpinYaw**). La moneda gira horizontalmente sobre su eje vertical; ya no gira sobre el plano de la estrella. Scale Breath Amplitude (.065) y Scale Breath Period Seconds (2.8 s) añaden una variación de tamaño lenta de ±6.5%, solo en el modelo. Las fases varían por id sin consumir aleatoriedad de gameplay. Fixed y FaceCamera siguen disponibles. La flotación, respiración y emisión utilizan el reloj musical existente y se congelan en pausa. Se usa un material compartido y MaterialPropertyBlock; no se crean materiales por frame ni objetos por beat.

La separación del suelo solo ajusta el hijo visual. En rampas usa la altura ya registrada en la receta; en arcos de salto respeta la posición aérea. El root, trigger de .55 m, id, condición optional y posición de gameplay permanecen intactos. Giro/hover/emisión no alteran la recogida, SFX, contador ni restauración de checkpoint. Las NOVAS de ambas categorías recuperan la identidad dorada; Required/Bonus siguen separados en datos y HUD.

La herramienta idempotente **Tools → Beatsprint → Phase 06.1 → Restore NOVAS and Enable Slope Slide** actualiza la escena existente, guarda respaldo y no regenera el grafo. Las nuevas generaciones también utilizan el mesh restaurado.

## Slide

La versión anterior solo acercaba la velocidad al crouchSpeed con slideDrag. Se añadió una integración tangencial acotada y optativa dentro del motor existente: impulso distribuido, fricción por sentido, gravedad proyectada, steering limitado, cooldown y salida suave. Los prototipos previos conservan Enable Slope Sliding=false. No se cambió la gravedad global ni el salto.

Ver [README_SLOPE_SLIDING.md](README_SLOPE_SLIDING.md) para ecuaciones, parámetros y resultados reales en rampas. El certificado de la receta sigue usando paso agachado válido bajo túneles; no depende de un slide acelerado obligatorio. Las capacidades requeridas de caminar, salto y crouch no cambiaron, por lo que no fue necesario alterar snapshots históricos.

## Ajuste adicional: persecución y moneda planetaria

Sigue siendo Fase 06.1. `Chase Difficulty Multiplier` pasa de 1 a **1.25** solo en los ajustes de Parkour_Procedural: la barrera avanza un 25% más rápido a igual punto de la ruta. El tope efectivo pasa de 2.8 a 3.5 m/s; los presupuestos de velocidad de tramos difíciles también reciben ese factor, conservando su adaptación. No se reduce la ventaja inicial ni la gracia, ni cambia la velocidad del jugador. Puede ajustarse en ParkourProceduralSettings.asset.

No se regenera la geometría ni se modifica la receta histórica. La herramienta valida una copia con velocidad y presión efectivas multiplicadas por 1.25; también se aplica esa comprobación a futuras reconstrucciones antes de escribir la escena. Los perfiles que no permitan esa persecución se rechazan con diagnóstico. `Phase061Polish.cs` contiene la aplicación idempotente y el sondeo automatizado del giro, respiración, pausa y collider. Menú: Tools → Beatsprint → Phase 06.1 → Apply Coin and Chase Polish.

Los nuevos valores visuales se editan en NovaVisualSettings.asset. El giro vertical puede mostrar brevemente el canto del mesh plano original, como una moneda; no se reemplazó la silueta por otra geometría. La respiración es independiente del pulso rápido del beat y conserva la holgura del suelo usando el tamaño visual actual.

**Comprobación real del ajuste:** se volvió a completar el mismo recorrido con la barrera a 1.25: 160/160 NOVAS, 0 muertes y 0 errores, con 19 saltos, 3 slides, 2 climbs y 6 checkpoints. El sondeo verificó el eje vertical de giro, escala X entre .5217 y .5943 (±6.5%), congelación durante pausa y root/collider intactos. La validación conservadora con persecución efectiva mantuvo un mínimo de 22 m de ventaja. Informes: PolishSetup.txt, PolishPlay.txt y PolishCourseResults/FullCoursePlay.txt bajo TestResults/Phase061. Mediana/P95 del Editor: 16.67/17.17 ms con límite de 60 FPS, no benchmark standalone.

## Auditoría musical y contraste sintético

Se comprobaron las rutas reales de selección: frase musical → energía/tipo de sección → peso por módulo → selección con PRNG local → restricciones de orientación/altura/conectividad → geometría y validador → receta. La señal no solo se consulta: modifica efectivamente los tipos seleccionados. La regla de variedad del catálogo fuerza ejemplos de módulos al principio y limita el contraste en recorridos cortos; no es un error de lectura del perfil.

Se compararon Low constante, Rising, High constante y alternancia Low/High con las mismas **tres seeds (101, 251106 y 2026), duración objetivo de 185.173 s, dificultad, catálogo y capacidades**, sin crear escenas nuevas. Son perfiles de características sintéticas, no canciones analizadas ni detección demostrada de estructuras reales.

| Perfil | Maniobras por minuto estimado, media de tres seeds |
|---|---:|
| Low | 4.107 |
| Rising | 8.345 |
| High | 8.818 |
| Alternating | 5.817 |

High produjo **2.147 veces** las maniobras de Low. En la seed 251106: Low tuvo 9 plataformas anchas, 1 secuencia escalonada y 1 túnel; High tuvo 2 plataformas anchas, 5 secuencias escalonadas y 3 túneles. Rising tuvo 5 rampas ascendentes y 4 secuencias escalonadas. En alternancia, esa seed tuvo 16 módulos Low con 5 maniobras frente a 12 módulos High con 13 maniobras. No todos los indicadores deben crecer: por ejemplo, High puede sustituir gaps aislados por escalones o climbs.

Los 12 casos pasaron el validador con una sola receta intentada por caso: no hubo regeneraciones completas por rechazo del validador. Los descartes internos de candidatos geométricos no tienen un contador independiente; no se presentan como una medición de cero reparaciones de colocación. Se registran conteos por tipo, gaps, climbs, rampas, variación vertical, dificultad, duración estimada, tiempos de generación y número de intentos en `TestResults/Phase061/EditorAndMusic.txt`. El escalar de dificultad permanece ligado a la progresión global; el contraste musical entra por los pesos de selección. No se aumentaron pesos ni peligrosidad porque la medición ya mostró un cambio significativo. Se conserva el algoritmo v1, su determinismo y las recetas anteriores.

## Archivos

Nuevos:

- `Scripts/Parkour/ParkourSlideDynamics.cs`.
- `Scripts/Parkour/Generation/ParkourNovaVisual.cs` y `ParkourNovaVisualSettings.cs`.
- `Editor/ParkourNovaVisualAuthor.cs`, `Phase061Checks.cs`, `SlopeSlidePlayChecks.cs`.
- `Editor/Phase061Polish.cs`: ajuste adicional y verificación de moneda planetaria/barrera.
- `ParkourProcedural/NovaVisualSettings.asset` y `NOVA Gold.mat`, más sus .meta.
- Este documento y README_SLOPE_SLIDING.md; informes bajo TestResults/Phase061.

Modificados:

- ParkourMotor.cs y ParkourSettings.cs: opción de slide por pendiente, preservando la rama antigua.
- ParkourOrbitCamera.cs, ParkourActionFeedback.cs y ParkourActionAudio.cs: respuesta moderada del slide.
- ParkourWorldBaker.cs: restauración visual en futuras generaciones, sin cambiar planificación.
- ParkourGraphPlayChecks.cs: opción exclusiva del piloto de prueba para alinear una aproximación de salto sobre el suelo; no cambia el motor ni la receta.
- Parkour_Procedural.unity y su asset ParkourProceduralSettings: configuración aplicada.
- README_PROCEDURAL_PARKOUR_3D.md: enlace a esta actualización.

No se modificaron MusicConductor/BeatClock, análisis, perfil musical real, MusicGameplayMapper, selección de módulos, validador, receta, posiciones de NOVAS, prefabs originales ni escenas antiguas. Respaldos en Backups/Phase061_20261125 y Phase061_Editor; la rama checkpoint/before-phase061 referencia HEAD y el respaldo de archivos conserva el trabajo de Fase 06 todavía sin commit.

## Evidencia y límites

- Compilación y setup ejecutados en Unity 6000.5.5f1; 160 meshes originales y collider/posiciones/receta verificados. Setup repetido dos veces sin duplicación.
- 17 fixtures de física reales aprobados: 30/60/120/144 FPS simulados, plano, subida, bajada, límite, spam, steering, salto y techo. Informe SlopePlay.txt.
- 12 casos sintéticos musicales aprobados, sin escenas/canciones adicionales ni cambios en freak_it.wav.
- Recorrido real completo con el motor actualizado y las NOVAS restauradas: **136/136 obligatorias y 24/24 bonus**, 28 módulos, 19 saltos, 3 slides, 2 agarres/climbs, 6 checkpoints, victoria, Chase activo, pausa correcta, 0 muertes y 0 errores. Se registraron 233 reproducciones SFX, 43 efectos de acción y STYLE 1700. Informe y capturas en `TestResults/Phase061/GeneratedCourseResults`. Mediana de frame del Editor 16.66 ms y P95 17.11 ms con límite de 60 FPS: no es un benchmark standalone a 1080p.
- El primer intento del piloto llegó a meta con 136/136 obligatorias y 23/24 bonus: perdió la NOVA aérea id 48 al despegar con deriva lateral. Se conserva ese resultado fallido en FullCourseFirstAttempt.txt. La segunda prueba añade una aproximación alineada de .9 m mediante movimiento real antes del despegue; no teletransporta, no modifica colisiones y no mueve NOVAS. Esto verifica que existe una ejecución de recogida completa, no que cualquier trayectoria diagonal recoja todas las monedas.
- Regresión real de Parkour_Prototype: victoria con 3 saltos, slide, agarre/climb, ambos checkpoints y Chase activo; sin muertes ni errores. Informe LegacyParkourPlay.txt. Se verificaron también sus efectos de acción y SFX en LegacyFeedback.txt. Los archivos de las tres escenas anteriores y los assets originales de NOVA conservaron sus hashes; no se repitió una partida completa de cada runner antiguo en esta fase.
- Reintento real en Parkour_Procedural: muerte deliberada, rechazo de muerte duplicada, countdown de 3 s, restauración exacta de pose/progreso/barrera/monedas, reanudación musical desde checkpoint y reinicio completo sin cambiar receta. Después, quedarse quieto produjo muerte por la barrera real. Sin errores; informe CheckpointRetryPlay.txt.
- Las pruebas automatizadas se ejecutan con listener silenciado solo en ese proceso; no constituyen una prueba humana de mezcla audible.

Para aceptar manualmente: observar que las NOVAS son destellos dorados pequeños; recogerlas en rampas y saltos; probar C en plano, bajada y subida en ambos sentidos; encadenar slide/salto y comprobar un techo; comprobar Chase Zone, checkpoint, reintento, PERFECT/GOOD y escuchar SFX. Revisar ambas escenas anteriores de parkour/runner según su checklist. No se declaran aprobadas estas pruebas humanas.

El validador 3D sigue siendo aproximado y no certifica cualquier entrada de sprint/slide del usuario. Los ajustes visuales extremos pueden requerir revisar holgura bajo techos; los defaults están pensados para la geometría existente. La comprobación musical técnica no equivale a contraste perceptivo sincronizado en un nivel completo: el tiempo de recorrido libre y el reloj musical son independientes.

Commit sugerido: `feat: restore original golden NOVAS and add slope-aware parkour sliding with musical contrast verification`
