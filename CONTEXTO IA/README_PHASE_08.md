# Fase 08 — estructura de juego y contenido Legacy

## Entrada y alcance

La entrada real es `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity`; `Beatsprint_Game` reutiliza el gameplay de parkour y construye la receta seleccionada antes del countdown. Los cuatro prototipos anteriores permanecen sin cambios de escena (comparación SHA-256 en `TestResults/Phase08/ScenePreservation.txt`). Se creó respaldo previo en `Backups/Phase08_Before` y referencia Git `checkpoint/before-phase08`.

No se ha empezado Fase 09. No hay modelos definitivos, editor final, playlists ni canciones Legacy inventadas.

## Bloques implementados

| Bloque | Implementación |
|---|---|
| A | ChaseRunBalance optativo: 6 m/s normal < 7.2 m/s de crucero < 9 m/s sprint, con aceleración suave y asistencia acotada por módulo. |
| B–C | Flujo persistente, contexto de lanzamiento, título, menú uGUI/Input System, navegación, créditos y salida. |
| D | Cuatro lecciones de módulos reales, instrucciones contextuales, meta, reinicio y desbloqueo secuencial. |
| E–F | 15 definiciones Legacy, seeds fijas, pools de mecánicas progresivos, grid 3×5 y estado/requisitos. Audio oficial pendiente; pruebas provisionales separadas. |
| G | Practice con seed, dificultad, duración estimada y persecución configurable; conserva receta al repetir. |
| H | Free WAV local, metadata, BPM/offset manuales, análisis offline existente, generación y reparación de vínculos. |
| I | JSON versionado, checksum, escritura atómica, backup y recuperación sin sobrescribir perfiles corruptos. |
| J | Resultados, tiempo activo, intentos, muertes, NOVAS, estilo, Mastered y recompensas protegidas contra duplicación. |
| K | Bunnybot y tintes provisionales, compra confirmada y equipamiento persistente sin ventajas físicas. |
| L | Música/SFX, sensibilidad, resolución, pantalla completa y calidad persistentes. Español disponible. |
| M | Escenas nuevas, configuración de arranque, herramientas de Editor y pruebas integradas. |

## Persecución

La causa medida era el límite previo de 5 m/s frente al movimiento normal de 6 m/s. La política de juego calcula crucero entre las velocidades reales: `Lerp(6,9,0.4)=7.2`. No cambia ParkourMotor ni aplica otro porcentaje fijo al ajuste anterior. Aceleración 2.8 m/s² y desaceleración 6 m/s².

La asistencia de maniobra tiene presupuesto por módulo: máximo 3.5 s y máximo 45% de su tiempo previsto. Permite progresar en saltos, slide, paredes, escaladas y cables sin congelar indefinidamente la barrera; volver al mismo módulo no reinicia su gasto. Las muertes siguen usando frontera del grafo y comprobación física existentes. Los prototipos conservan su política anterior; el nuevo balance se aplica a los modos del juego.

Evidencia física: mismo recorrido de referencia seed 251106, caminando fue alcanzado; corriendo completó 22 módulos y 96/96 NOVAS con cero muertes, pausa correcta y cero errores. Además, Legacy 01 seed 81000 fue capturado caminando a los **23.39 s de escena** (incluye countdown), en 82.69/164.35 m. El rendimiento del Editor no constituye benchmark de build a 1080p.

## Pruebas y límites de evidencia

- `Save.txt`: recarga, compras/equipamiento, checksum, recompensas repetidas, recuperación desde backup y modo seguro ante corrupción doble. Perfil Temp aislado.
- `Catalog.txt`: 4 tutoriales y 15 configuraciones Legacy provisionales validadas; dos generaciones por seed Legacy coinciden. Validación constructiva de finalización y todas las NOVAS; no certifica PhysX ni habilidad humana.
- `FlowPlay.txt`: título/menú; Tutorial 1 recorrido con teclado real, curva, gap, todas las NOVAS, meta y desbloqueo; tutoriales 2–4 construidos y comprobados mediante fixtures de colección/meta, **no recorridos físicamente en esa prueba**; preview Legacy, Practice, pausa, compras y opciones; Free WAV sintético original a 90 BPM, análisis, repetición idéntica, vínculo ausente y reparación.
- `Sprint.txt`, `Walk.txt`, `Legacy1Physical.txt`: pruebas físicas de persecución y ruta con entradas reales. El controlador automático usa orientación de cámara por API; no evalúa sensación humana del ratón.
- `UI/`: capturas de menú, selector y resultados revisadas a 1920×1080.
- `ScenePreservation.txt`: las cuatro escenas protegidas conservan el hash previo.

- `Legacy15Physical.txt`: ejecución física del preview Legacy 15, seed 191866: 21 módulos, 96/96 NOVAS, 19 saltos, 2 slides, 1 climb, 10 entradas de wall-run, 2 viajes en cable y 4 rebotes; victoria con cero muertes y cero errores. Margen final de persecución 51.34 m. No certifica las otras catorce ejecuciones humanas.
- `Media.txt`: ocho combinaciones de PCM/float y canales; lectura, conversión, intercalado y final del clip correctos, WAV truncado y NaN rechazados. Sin reproducción por altavoces.
- `WindowsBuild.txt`: build Windows x64 realizada, cero errores; advertencias existentes de compilación no se ocultaron. Ejecutable en `Builds/Phase08/Beatsprint.exe`. No se ha realizado un benchmark ni recorrido interactivo del ejecutable; las pruebas físicas anteriores son Play Mode del Editor.

No se declara que las 15 canciones estén terminadas, que se hayan recorrido físicamente los 19 niveles, que el diálogo Windows haya sido probado manualmente o que exista un benchmark de 60 FPS. Queda revisión humana del balance de pausas/retrocesos y de todas las lecciones/niveles, especialmente al incorporar sus audios definitivos.

## Configuración y recorrido de prueba manual

1. Abrir Beatsprint_Main y Play; completar lecciones en orden. Reiniciar una lección y volver al menú.
2. Legacy: comprobar grid, bloqueos y preview explícito; ganar y comprobar desbloqueo de la siguiente prueba. No debe aparecer una victoria oficial ni moneda de compra por ese preview.
3. Comparar caminar/Shift, parar brevemente y retroceder por NOVAS. Revisar maniobras y Mastered con Music Deadline.
4. Practice: seed fija, nueva seed, distinta dificultad/extensión, persecución opcional; R conserva diseño.
5. Free: WAV propio compatible, metadata/BPM manual; jugar/repetir. Mover el archivo y reparar vínculo. La biblioteca no añade audio al repositorio.
6. Comprar/equipar tinte, cambiar opciones, cerrar/reabrir y verificar persistencia. Conservar copia del perfil antes de experimentar con corrupción.
7. Muerte/checkpoint, pausa, victoria y timeout: el último obliga al reinicio desde el comienzo. Revisar SFX, PERFECT/GOOD y visualizadores.

## Archivos

Nuevos componentes en `Assets/_Beatsprint/Scripts/Game`: ChaseRunBalance, SaveService (modelos persistentes), GameLevel, LevelCatalog/LevelLaunchContext, ProgressionService, LocalMusicLibrary/WavePcmSource, GameContent, GameFlowController, TutorialRecipePlanner, RuntimeParkourWorld, GameLevelBootstrap, GameUI, MainMenuUI y GameSessionBridge.

Editor: Phase08Setup, Phase08SaveChecks, Phase08ContentChecks, Phase08ChaseChecks, Phase08FlowPlayChecks, Phase08LegacyBake, Phase08LegacyPhysicalChecks y Phase08WindowsBuild. Assets: GameContent, LevelCatalog, GameGenerator, 4 tutoriales, 15 Legacy y sus recetas explícitas de desarrollo. Escenas nuevas: Beatsprint_Main y Beatsprint_Game. Todos conservan sus meta GUID.

Phase08MediaChecks comprueba formatos y datos PCM; Phase08FinalChecks reúne guardado, audio, catálogo, build y flujo. La navegación de páginas y de pausa/resultados restablece foco de teclado. Durante el análisis se bloquea la edición de la página para evitar modificar metadata a mitad de preparación. Las instancias de settings/receta runtime se liberan al salir de la escena.

Cambios de integración mínimos: ChaseZoneController (política opcional), MusicTrackData (configuración de clip dinámico), ParkourMusicPlanning (validación de clip dinámico), ParkourMusicFeedback (rebind seguro de superficies), VisualThemeController (targets de mundo runtime), ParkourGraphPlayChecks (adaptadores de pruebas) y EditorBuildSettings. No se reescribe el motor ni los relojes.

Documentación: README_GAME_FLOW, README_LEGACY_LEVELS, README_FREE_MODE, README_SAVE_SYSTEM y este informe. README principal enlaza el nuevo arranque.

Commit sugerido: `feat(phase08): add game flow, Legacy catalog, local Free mode, persistence and balanced chase`
