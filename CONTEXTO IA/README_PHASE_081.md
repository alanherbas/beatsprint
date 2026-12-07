# Fase 08.1 — estabilidad, audio, First Flow y UX provisional

La entrada sigue siendo `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity`. No se ha comenzado Fase 09 ni realizado el diseño visual definitivo.

## Entrega

- [Diagnóstico y builds standalone](README_STANDALONE_STABILITY.md)
- [Formatos y licencias de audio](README_AUDIO_FORMAT_SUPPORT.md)
- [Tutorial continuo y migración](README_UNIFIED_TUTORIAL.md)
- [Pantallas provisionales y HUD](README_PROVISIONAL_UX.md)

Se conservan GameFlowController, ProgressionService, SaveService, catálogo, contexto, generador 3D, físicas y reloj musical. Se amplían sus interfaces puntualmente; no se crea otro gameplay ni reloj.

## Archivos principales

Nuevos: AudioFileLoader, LocalSongMetadata, MainMenuModes, MainMenuLibrary, MainMenuPreferences, MainMenuCover, PlayerGameHud, TutorialProgress, DeveloperPresentation y StandaloneVerification. Editor: Phase081Build, Phase081Setup, Phase081Checks y Phase081FirstFlowPlay. Nuevo asset FirstFlow y dependencia CSCore con licencia MS-PL.

Modificados: MainMenuUI, GameFlowController, GameLevel, LevelCatalog/LevelLaunchContext, LocalMusicLibrary, SaveService, ProgressionService, TutorialRecipePlanner, RuntimeParkourWorld, GameLevelBootstrap y GameSessionBridge. Integración mínima en BeatClock, MusicDeadlineController, ParkourSession, ParkourNovaInventory y MusicFeatureLookup para política musical de tutorial, continuidad y snapshots. `.gitignore` excluye perfiles privados de diagnóstico y herramientas externas.

Se crearon respaldo de código/assets/escenas y referencia `checkpoint/before-phase081`. Los datos previos de Fase08 no estaban todos comprometidos en Git: también se conserva su patch y copia de archivos. No se borran ni sobrescriben los cuatro prototipos protegidos. Las builds de esta fase usan carpetas separadas y conservan sus anteriores.

## Pruebas

Los resultados reales están en `TestResults/Phase081`: migración y regresión de guardado, plan First Flow, recorrido físico, informes standalone por configuración/resolución, capturas y resumen de cada build. El apartado final de resultados se completa con las ejecuciones terminadas; no se consideran aprobadas pruebas sólo por existir un script.

El contraste musical completo de los quince Legacy con sus canciones definitivas sigue pendiente de contenido. El catálogo de quince entradas se conserva; no se asigna freak_it silenciosamente como quince canciones oficiales. M4A/AAC no están soportados. Los metadatos y portadas tienen límites explícitos. No se promete soporte de cualquier variante de cada contenedor ni de plataformas distintas de Windows x64/Mono.

### Resultados terminados

| Ejecución | Resultado real |
|---|---|
| Development Windows, 1920×1080 | `DevelopmentPassed/Standalone.txt`: flujo, campos, cuatro formatos, reproducción programada, pausa/reinicio, resultados, compras, opciones y recarga JSON; sin errores ni excepciones. |
| Release Test Windows, 1280×720 | `Release1280/Standalone.txt`: mismas comprobaciones, `development=False`, usando copia aislada del guardado anterior. Sin errores ni excepciones. Se cerró/reabrió el player conservando el perfil de prueba. |
| Compilación Release | `Build_ReleaseTest.txt`: Succeeded, 0 errores y 6 advertencias existentes; 201859631 bytes de build. No es un benchmark. |
| First Flow físico | `FirstFlowPhysical.txt`: 60 módulos, 288/288 NOVAS, 16 checkpoints, victoria, cero muertes y cero errores; teclado real, sin teletransportes en ese recorrido. El agente con sprint tardó aproximadamente 200 s. |
| Regresión del circuito anterior | `OriginalParkourRegression.txt`: WASD mediante teclado de prueba, rampas, gaps, slide, hang/climb, checkpoints, persecución y victoria; cero muertes y errores. Cámara orientada por API: no certifica sensación humana del ratón. |
| Migración | `SaveMigration.txt`: esquema 1→2, desbloqueos, saldo, apariencia, créditos previos, idempotencia, repetición sin recompensa duplicada, rechazo de entradas nulas y regresión PCM. |
| Preservación | `ScenePreservation.txt` y `UserSavePreservation.txt`: cuatro prototipos sin cambios de escena y perfil real sin modificaciones por los tests aislados. |

Las pruebas standalone de navegación usan fixtures explícitos para victoria, posicionamiento ante checkpoint y avance hacia gracia/timeout; no se presentan como un recorrido humano completo del EXE. La evidencia física del tutorial se obtuvo antes del ajuste posterior del bucle musical y cierre de navegación; esos ajustes se verificaron por separado en el player con seek posterior al primer bucle, continuación de etapa y salida durante deadline activo. La geometría y las físicas de ese recorrido no cambiaron después de la prueba física.

Las capturas de ambas resoluciones están junto a sus informes. Primera revisión: simplificación de menú, biblioteca y datos Legacy; segunda revisión: contraste del HUD sobre escenario claro y ocultación del contador/persecución antes de introducirlos en First Flow. El selector nativo Windows devolvió un archivo existente en Development; el auxiliar Win32 no confirmó automáticamente su pulsación, por lo que no se declara un test desatendido perfecto del diálogo. Las adiciones y juegos de los cuatro formatos sí se ejecutaron mediante los botones y cargadores reales.

### Builds entregadas

- `Builds/Phase081/Development/Beatsprint.exe`: diagnóstico, Script Debugging y F3 disponible; existe una modificación posterior sólo en el harness para contemplar apariencias ya compradas. El código de gameplay y UI probado coincide con Release Test.
- `Builds/Phase081/ReleaseTest/Beatsprint.exe`: sin Development Build ni Script Debugging, HUD técnico oculto. La licencia acompaña ambas builds. Las anteriores y Phase08 se conservan.

La causa reproducida del NullReferenceException y sus métodos corregidos están descritos en README_STANDALONE_STABILITY. Los intentos anteriores fallidos se conservan y no se cuentan como pruebas aprobadas. El inventario de código/assets de esta fase, comparado contra su respaldo previo, está en `TestResults/Phase081/ChangedFiles.txt`; incluye TutorialMusic, el estado Leaving y la propiedad explícita de clips/perfiles temporales.

Pendiente de validación humana: sensación del ratón y duración 4–6 minutos para principiantes, todos los contenidos Legacy con sus pistas finales y combinaciones/archivos no incluidos en las señales sintéticas. No se midió un benchmark standalone de 60 FPS. La interfaz continúa siendo provisional.

## Uso

1. Abrir Beatsprint_Main o el EXE Release Test.
2. Jugar → First Flow; continuar una etapa guardada o comenzar desde cero.
3. Mi música → Añadir canción → revisar BPM → Guardar → Jugar.
4. Práctica permite ajustar reto sin términos internos; avanzado conserva seed.
5. En Development, F3 permite ver diagnóstico; permanece oculto en Release.

Guías consultadas: unity:using-unity, unity-cli/build-run-test y create-ui/ugui-skill; documentación local de uGUI y solicitudes de render URP. Se mantuvo el framework uGUI existente.

Commit sugerido: `feat(phase081): stabilize standalone flow, add multiformat audio and unify First Flow tutorial`
