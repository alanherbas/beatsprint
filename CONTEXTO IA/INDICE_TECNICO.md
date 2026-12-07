# Beatsprint

## Fase 08.1 — ejecutable y usabilidad

Entrada: `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity`.
First Flow continuo, biblioteca MP3/WAV/OGG/FLAC y pantallas provisionales simplificadas.

- [Entrega y resultados](README_PHASE_081.md)
- [Estabilidad standalone](README_STANDALONE_STABILITY.md)
- [Audio multiformato y licencias](README_AUDIO_FORMAT_SUPPORT.md)
- [First Flow y migración](README_UNIFIED_TUTORIAL.md)
- [UX provisional y HUD](README_PROVISIONAL_UX.md)


# Inicio de juego — Fase 08

Abre `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity` y pulsa Play. Es la escena de arranque configurada; ofrece Tutorial, catálogo Legacy de 15 entradas, Practice, Free WAV local, tintes, opciones y resultados con guardado persistente. Las canciones oficiales Legacy todavía están pendientes y sus pruebas con freak_it se identifican como provisionales.

- [Entrega y pruebas de Fase 08](README_PHASE_08.md)
- [Flujo y controles](README_GAME_FLOW.md)
- [Configuración del catálogo Legacy](README_LEGACY_LEVELS.md)
- [Biblioteca Free y formatos compatibles](README_FREE_MODE.md)
- [Guardado, recuperación y recompensas](README_SAVE_SYSTEM.md)

Fase 07.1: [presión de persecución y resultados](README_PHASE_071.md), [cadenas de wall-jump](README_WALL_JUMP_CHAINS.md), [tirolinas eléctricas](README_ELECTRIC_ZIPLINES.md), [prueba manual del deadline cerca del final](README_DEADLINE_TESTING.md). Usar el menú **Phase 07.1** para regenerar.

Fase 07: abrir `Parkour_Procedural` para wall-run/wall-jump, pads y tirolina, con límite musical y cinco segundos de gracia. WASD libre; E agarra cable. [Controles y configuración](README_ADVANCED_PARKOUR.md), [reglas de tiempo y checkpoints](README_MUSIC_DEADLINE.md), [pruebas y límites](README_PHASE_07_CHECKLIST.md).

Fase 06: el nuevo recorrido procedural libre está en `Assets/_Beatsprint/Scenes/Parkour_Procedural.unity`. Abrir y pulsar Play. Configuración y regeneración explícita: `Assets/_Beatsprint/ParkourProcedural/ParkourWorldConfig.asset` o **Tools → Beatsprint → Phase 06**. El nivel fijo y los runners anteriores se conservan.

- [Generación de parkour 3D y configuración](README_PROCEDURAL_PARKOUR_3D.md)
- [Validación del grafo y límites](README_PARKOUR_GRAPH_VALIDATION.md)
- [Chase Zone procedural y checkpoints](README_CHASE_PROCEDURAL_INTEGRATION.md)
- [Resultados reales y checklist Fase 06](README_PHASE_06_CHECKLIST.md)
- [NOVAS originales, slide por pendiente y verificación musical — Fase 06.1](README_PHASE_061.md)

Unity 6000.5.5f1 / URP / Windows. El nuevo prototipo de parkour libre está en `Assets/_Beatsprint/Scenes/Parkour_Prototype.unity`: abrir esa escena y pulsar Play; countdown de 3 segundos.

- [Movimiento, arquitectura y preparación de modelos](README_PARKOUR_MOVEMENT.md)
- [Cámara libre](README_PARKOUR_CAMERA.md)
- [Persecución y checkpoints](README_CHASE_ZONE.md)
- [Pruebas reales y checklist de Fase 05](README_PHASE_05_CHECKLIST.md)
- [Feedback musical libre y visualizadores continuos — Fase 05.1](README_PARKOUR_RHYTHM_FEEL.md)
- [Cadencia, aterrizajes elásticos, juicios y SFX — Fase 05.1b](README_PHASE_051B.md)
- [Clips y mezcla de gameplay](README_GAMEPLAY_AUDIO.md)

WASD mueve, ratón orienta cámara, Espacio salta, Shift corre, Ctrl/C agacha o desliza, ESC pausa. Los prototipos anteriores `Prototype_01` y `Procedural_Prototype` conservan sus controles y sistemas de runner musical. El generador y validador de tres carriles no certifican el nuevo parkour libre.

## Fase 08.2
BPM automático offline, biblioteca por carpetas, playlists y enseñanza activa de FIRST FLOW: [documentación y pruebas](README_PHASE_082.md). La presentación sigue siendo provisional y los quince Legacy conservan su estado de contenido musical pendiente.
