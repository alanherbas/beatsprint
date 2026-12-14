# CONTEXTO IA — Beatsprint

Esta carpeta reúne el contexto de trabajo del proyecto: diseño de referencia, documentación técnica, historial de fases y resultados. Las nuevas guías e informes deben crearse aquí para conservar ordenada la raíz.

## Lectura obligatoria antes de trabajar

1. Leer [AGENTS.md](../AGENTS.md).
2. Leer COMPLETO el [GDD maestro vigente v2.2 del autor](GDD/Beatsprint_GDD_Maestro_v2_2_2026-12-10.docx). Verificar si el autor adjuntó una versión posterior en `GDD/`; no reutilizar una lectura antigua como si siguiera vigente.
3. Consultar el [índice técnico e histórico](INDICE_TECNICO.md), los informes relevantes y el código/configuración real antes de proponer cambios.

**El GDD es solo de lectura para los agentes.** No se edita, renombra, convierte, reemplaza ni se guarda sobre él; tampoco se cambia su metadata interna. Únicamente el autor lo actualiza. Esta regla prevalece sobre cualquier indicación de mantenimiento del propio documento.

El GDD describe el diseño deseado; los informes y el código describen el estado de implementación. Distinguir requisitos confirmados, contenido provisional, pruebas realmente ejecutadas y pendientes. Leer el diseño no autoriza nuevas fases: trabajar únicamente en el prompt vigente. Registrar decisiones e informes fuera de `GDD/` y no modificar silenciosamente el diseño para ajustarlo al código.

## Organización

- [Aceptación, pruebas, calibración y build final](ACCEPTANCE_DELIVERY_20261214.md).
- [Estabilización de entrega 14.12.2026](DELIVERY_20261214.md).
- [Cambios pendientes para el GDD, sin editar DOCX](CHANGELOG_GDD_PENDING.md).

- [QA del pulido, ajustes y checklist manual](QA_PULIDO_20261213.md).
- [Calibrador musical: abrir, ajustar, guardar y aprobar](CALIBRADOR_MUSICAL.md).

- [Punto de reanudación del pulido](RETOMAR_PULIDO_20261213.md).
- [Pulido final 13.12.2026: etapas, QA y calibración pendiente](PULIDO_20261213.md).

- [Cierre maestro 12.12.2026: subfases, Git y QA](CIERRE_MAESTRO_20261212.md).
- [QA del cierre: evidencia, límites y checklist del autor](QA_CIERRE_20261212.md).

- [Cierre integrado: implementación, evidencia y checklist manual](README_CIERRE_FINAL.md).
- [Historial del punto de reanudación](RETOMAR_CIERRE_FINAL.md).

- [Bunnybot Original: revisión 02, codos, orejas y acabado glossy](CHANGELOG_BUNNYBOT_REVISION_02.md). Diseño Original aprobado posteriormente por el autor; conservarlo.

- [Fase 12: Bunnybot y presentación musical](README_PHASE_12.md) · [decisiones para el autor](CHANGELOG_PHASE_12.md).

- `GDD/`: documento DOCX del autor, referencia base inalterable para los agentes.
- `INDICE_TECNICO.md`: antiguo README extenso de la raíz, conservado con su historial.
- `README_*.md`: guías, entregas de fase, arquitectura, pruebas y limitaciones existentes.
- Raíz del repositorio: README breve de navegación y AGENTS.md para descubrimiento automático.
- Licencias y documentación de terceros: permanecen junto a sus dependencias.

Los enlaces Markdown desde esta carpeta a recursos del proyecto usan rutas como `../Assets/`, `../TestResults/` y `../Builds/`. Las rutas de Unity y comandos citadas dentro del texto siguen siendo relativas a la raíz del proyecto, salvo indicación expresa. Algunos informes históricos apuntan a evidencias locales o cambios todavía pendientes de publicación; no convertir esas referencias en pruebas nuevas ni subir datos de usuario.

## Catálogo de guías

- [Fase 10.1 — Tutorial interactivo y objetivos](README_PHASE_101.md)
- [Changelog técnico Fase 10.1](CHANGELOG_PHASE_101.md)
- [Checklist manual Fase 10.1](CHECKLIST_MANUAL_PHASE_101.md)
- [Fase 10 — pulido jugable y UX](README_PHASE_10.md)
- [Checklist manual Fase 10](CHECKLIST_MANUAL_FASE_10.md)
- [Notas para GDD v2.1 — Fase 10](NOTAS_GDD_V21_FASE_10.md)
- [Fase 09.5 — correcciones y preparación de demo](README_PHASE_095.md)
- [Decisiones y changelog 09.5](CHANGELOG_09_5.txt)
- [INDICE_TECNICO.md](INDICE_TECNICO.md)
- [README_ADVANCED_PARKOUR.md](README_ADVANCED_PARKOUR.md)
- [README_AUDIO_FORMAT_SUPPORT.md](README_AUDIO_FORMAT_SUPPORT.md)
- [README_AUTO_BPM.md](README_AUTO_BPM.md)
- [README_BEAT_CADENCE.md](README_BEAT_CADENCE.md)
- [README_BEAT_OVERDRIVE.md](README_BEAT_OVERDRIVE.md)
- [README_CHASE_PROCEDURAL_INTEGRATION.md](README_CHASE_PROCEDURAL_INTEGRATION.md)
- [README_CHASE_ZONE.md](README_CHASE_ZONE.md)
- [README_DEADLINE_TESTING.md](README_DEADLINE_TESTING.md)
- [README_ELECTRIC_ZIPLINES.md](README_ELECTRIC_ZIPLINES.md)
- [README_FLOW_TUNING.md](README_FLOW_TUNING.md)
- [README_FREE_LIBRARY.md](README_FREE_LIBRARY.md)
- [README_FREE_MODE.md](README_FREE_MODE.md)
- [README_GAME_FLOW.md](README_GAME_FLOW.md)
- [README_GAMEPLAY_AUDIO.md](README_GAMEPLAY_AUDIO.md)
- [README_LEGACY_DEV_CONTENT.md](README_LEGACY_DEV_CONTENT.md)
- [README_LEGACY_LEVELS.md](README_LEGACY_LEVELS.md)
- [README_MUSIC_AWARE_GENERATION.md](README_MUSIC_AWARE_GENERATION.md)
- [README_MUSIC_DEADLINE.md](README_MUSIC_DEADLINE.md)
- [README_MUSICAL_INTENSITY.md](README_MUSICAL_INTENSITY.md)
- [README_PARKOUR_CAMERA.md](README_PARKOUR_CAMERA.md)
- [README_PARKOUR_GRAPH_VALIDATION.md](README_PARKOUR_GRAPH_VALIDATION.md)
- [README_PARKOUR_MOVEMENT.md](README_PARKOUR_MOVEMENT.md)
- [README_PARKOUR_RHYTHM_FEEL.md](README_PARKOUR_RHYTHM_FEEL.md)
- [README_PHASE_041B_CHECKLIST.md](README_PHASE_041B_CHECKLIST.md)
- [README_PHASE_05_CHECKLIST.md](README_PHASE_05_CHECKLIST.md)
- [README_PHASE_051B.md](README_PHASE_051B.md)
- [README_PHASE_06_CHECKLIST.md](README_PHASE_06_CHECKLIST.md)
- [README_PHASE_061.md](README_PHASE_061.md)
- [README_PHASE_07_CHECKLIST.md](README_PHASE_07_CHECKLIST.md)
- [README_PHASE_071.md](README_PHASE_071.md)
- [README_PHASE_08.md](README_PHASE_08.md)
- [README_PHASE_081.md](README_PHASE_081.md)
- [README_PHASE_082.md](README_PHASE_082.md)
- [README_PLAYLISTS.md](README_PLAYLISTS.md)
- [README_PROCEDURAL_GENERATION.md](README_PROCEDURAL_GENERATION.md)
- [README_PROCEDURAL_PARKOUR_3D.md](README_PROCEDURAL_PARKOUR_3D.md)
- [README_PROTOTYPE.md](README_PROTOTYPE.md)
- [README_PROVISIONAL_UX.md](README_PROVISIONAL_UX.md)
- [README_QUARTER_BEAT_FLOW.md](README_QUARTER_BEAT_FLOW.md)
- [README_REACTIVE_SKY.md](README_REACTIVE_SKY.md)
- [README_RHYTHM.md](README_RHYTHM.md)
- [README_RHYTHM_JUMPS.md](README_RHYTHM_JUMPS.md)
- [README_RHYTHMIC_HURDLES.md](README_RHYTHMIC_HURDLES.md)
- [README_SAVE_SYSTEM.md](README_SAVE_SYSTEM.md)
- [README_SLOPE_SLIDING.md](README_SLOPE_SLIDING.md)
- [README_STANDALONE_STABILITY.md](README_STANDALONE_STABILITY.md)
- [README_TRACK_TURNS.md](README_TRACK_TURNS.md)
- [README_TUTORIAL_POPUPS.md](README_TUTORIAL_POPUPS.md)
- [README_UI_ARCHITECTURE.md](README_UI_ARCHITECTURE.md)
- [README_UNIFIED_TUTORIAL.md](README_UNIFIED_TUTORIAL.md)
- [README_VISUAL_SYSTEM.md](README_VISUAL_SYSTEM.md)
- [README_WALL_JUMP_CHAINS.md](README_WALL_JUMP_CHAINS.md)

## Fase 09.1

- [Informe y pruebas](README_PHASE_091.md)
- [Módulos verticales](README_VERTICAL_MODULES.md)
- [Dificultad procedural](README_PROCEDURAL_DIFFICULTY.md)
- [Validación geométrica](README_GEOMETRY_VALIDATION.md)

- [Fase 09.1b — integridad de gameplay](README_PHASE_091B.md)
- [Registro de decisiones técnicas](DECISION-LOG.md)

- [Fase 09.2 — música y persecución](README_PHASE_092.md)
- [Detección BPM vigente](README_BPM_DETECTION.md)
- [Tap BPM](README_TAP_BPM.md)

- [Fase 09.2c — preview, carga y navegación](README_PHASE_092C.md)
- [Changelog 09.2c](CHANGELOG_PHASE_092C.md)
- [Trazabilidad GDD 09.2c](GDD_CHANGE_REQUEST_092C.md)

- [Fase 09.3 — biblioteca e importación progresiva](README_PHASE_093.md)
- [Changelog técnico 09.3](CHANGELOG_PHASE_093.md)

## Fase 09.3b — revisión 2

- [Implementación, uso y aceptación](README_PHASE_093B.md)
- [Cierre de regresión Windows, reapertura y determinismo](../TestResults/Phase093b/Closure/Phase082.txt)
- [Decisiones para próxima revisión del GDD](GDD_CHANGE_REQUEST_093B.md)

## Fase 09.4 — Demo de clase

- [Implementación, perfiles y checklist](README_PHASE_094.md)
- [Changelog técnico](CHANGELOG_PHASE_094.md)
- [Decisiones para futura revisión GDD 2.1](GDD_CHANGE_REQUEST_094.md)
- [Resultados, métricas y límites](../TestResults/Phase094/Results.txt)

- Fase 10.1b: [informe](README_PHASE_101B.md), [registro](CHANGELOG_PHASE_101B.md), [checklist manual](CHECKLIST_MANUAL_PHASE_101B.md). GDD vigente: v2.2 (10/12/2026).

- [Fase 11 — correcciones de gameplay y Tutorial](CHANGELOG_PHASE_11.md).
