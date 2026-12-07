# CONTEXTO IA — Beatsprint

Esta carpeta reúne el contexto de trabajo del proyecto: diseño de referencia, documentación técnica, historial de fases y resultados. Las nuevas guías e informes deben crearse aquí para conservar ordenada la raíz.

## Lectura obligatoria antes de trabajar

1. Leer [AGENTS.md](../AGENTS.md).
2. Leer COMPLETO el [GDD maestro del autor](GDD/Beatsprint_GDD_Maestro_v2_2026-12-06.docx), en su versión actual. El autor lo actualiza bajo el mismo nombre: no reutilizar una lectura antigua como si siguiera vigente.
3. Consultar el [índice técnico e histórico](INDICE_TECNICO.md), los informes relevantes y el código/configuración real antes de proponer cambios.

**El GDD es solo de lectura para los agentes.** No se edita, renombra, convierte, reemplaza ni se guarda sobre él; tampoco se cambia su metadata interna. Únicamente el autor lo actualiza. Esta regla prevalece sobre cualquier indicación de mantenimiento del propio documento.

El GDD describe el diseño deseado; los informes y el código describen el estado de implementación. Distinguir requisitos confirmados, contenido provisional, pruebas realmente ejecutadas y pendientes. Leer el diseño no autoriza nuevas fases: trabajar únicamente en el prompt vigente. Registrar decisiones e informes fuera de `GDD/` y no modificar silenciosamente el diseño para ajustarlo al código.

## Organización

- `GDD/`: documento DOCX del autor, referencia base inalterable para los agentes.
- `INDICE_TECNICO.md`: antiguo README extenso de la raíz, conservado con su historial.
- `README_*.md`: guías, entregas de fase, arquitectura, pruebas y limitaciones existentes.
- Raíz del repositorio: README breve de navegación y AGENTS.md para descubrimiento automático.
- Licencias y documentación de terceros: permanecen junto a sus dependencias.

Los enlaces Markdown desde esta carpeta a recursos del proyecto usan rutas como `../Assets/`, `../TestResults/` y `../Builds/`. Las rutas de Unity y comandos citadas dentro del texto siguen siendo relativas a la raíz del proyecto, salvo indicación expresa. Algunos informes históricos apuntan a evidencias locales o cambios todavía pendientes de publicación; no convertir esas referencias en pruebas nuevas ni subir datos de usuario.

## Catálogo de guías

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
