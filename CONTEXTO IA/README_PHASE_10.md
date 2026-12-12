# Fase 10 — Pulido jugable y UX

Alcance autorizado: pantalla, HUD base, navegación y regresión de importación/checkpoints. Fases 11 (overhaul visual) y 12 (modelos, escenarios y cierre) no se implementan aquí. GDD completo vigente leído sin modificar: secciones 6, 8–9, 11, 13–14, 16–20; la reorganización posterior del autor delimita esta fase.

## Auditoría y cambios pequeños

`GameFlowController.ApplyDisplay` solicitaba la resolución guardada de ventana también en fullscreen sin bordes. El perfil de Opciones solo ofrecía tres tamaños 16:9 y el ajuste no distinguía el tamaño físico del monitor. Esto deja una discrepancia de aspecto en monitores 16:10/4:3. Las cámaras de parkour no incorporaban letterboxing explícito; el Canvas común ya usaba Scale With Screen Size / Expand desde 09.5. No se atribuyen a ese Canvas todos los casos de barras observados en otros equipos.

`ScreenPresentation` separa las dos decisiones: fullscreen sin bordes usa el tamaño físico del monitor de la ventana mediante GetMonitorInfo en Windows; ventana conserva su resolución elegida. Reenfocar fullscreen ajusta al monitor actual, excepto durante un diálogo nativo que conserva su propia sesión. Los cambios de superficie/escena mantienen el viewport completo y el aspecto automático de la cámara principal, sin alterar FOV, seguimiento, movimiento o físicas. El Canvas se actualiza cuando cambia la superficie, no se reconstruye continuamente. Opciones muestra resolución automática en fullscreen y permite 1920×1080, 1600×900, 1366×768 y 1280×720 en ventana. No se cambia el esquema ni se borran preferencias.

La auditoría del HUD encontró bordes de proximidad y una franja anclados a 1920×1080 fijos. Se anclan a los bordes reales del Canvas; estilo queda arriba a la derecha, progreso centrado y prompt de tirolina cerca del borde inferior. No se agregan botones de gameplay ni información técnica. Se conserva repetir explicación exclusivamente desde pausa. Se simplifican tres textos de Tutorial: nombres visibles Tutorial/Práctica/Mi música, fin de canción y cable de doble sentido.

Navegación, cola, checkpoints, tiempo musical, deadline, desbloqueos y geometría se conservan; cualquier resultado de regresión nuevo se registra como evidencia, no como una reimplementación de lo aprobado.

## Archivos

- Producción: `Assets/_Beatsprint/Scripts/Game/ScreenPresentation.cs` (nuevo), GameFlowController.cs, MainMenuPreferences.cs, PlayerGameHud.cs, RouteProgressBar.cs y TutorialStep.cs.
- QA: Phase10PresentationCases.cs y extensión opt-in de Phase095Verification.cs para reutilizar los casos de diálogos/tutorial aprobados; `Assets/_Beatsprint/Editor/Phase10Build.cs` genera Windows Release DEMO, ventana redimensionable y restaura los settings previos tras construir.
- Documentación: este informe, checklist y [notas para GDD v2.1](NOTAS_GDD_V21_FASE_10.md). Fuentes modificadas adicionales a esta fase: ver `TestResults/Phase10/ChangedFiles.txt` al cierre.
- Escenas, prefabs, clips, recetas y archivos de usuario: sin edición intencional.

## Validación

Resultados de esta fase bajo `TestResults/Phase10/`. Build Windows Release DEMO: compilación correcta, cero errores y siete warnings de build, con logs completos conservados localmente. Las pruebas Windows reutilizan perfiles QA aislados y audio silenciado. No se sustituye escucha humana por un cursor AudioSource ni se presentan resultados antiguos como pruebas nuevas.

| Evidencia nueva | Resultado y cobertura |
|---|---|
| [Presentation](../TestResults/Phase10/Presentation/Verification.txt) | 132 comprobaciones aprobadas, cero errores críticos. Monitor físico detectado 2560×1600 / DPI 144 (150 %). Cuatro resoluciones de ventana, fullscreen nativo y retorno, aspecto adicional 1280×800, 1600×1200 y 1680×720; 20 capturas; muestras RGB de bordes superior e inferior sin bandas negras. Diálogos Windows reales de audio/carpeta/ZIP cancelados conservando resolución, biblioteca y scroll; Unity continúa actualizando; explicación del Tutorial solo desde pausa. |
| [AudioVerified](../TestResults/Phase10/AudioVerified/Verification.txt) | 60 comprobaciones aprobadas, cero errores críticos. Tres muertes con el mismo checkpoint, segundo checkpoint, sin checkpoint, reinicio completo, pausa, countdown congelado, muestras reales MP3 y M4A, reloj DSP, beat y deadline. Preparación temporal acelerada explícita; no se declara una espera nueva de tres minutos en esta fase. |
| [Integration](../TestResults/Phase10/Integration/Integration.txt) | 84 comprobaciones aprobadas, cero errores críticos. Navegación contextual, selección de modos, M4A/Tap, importación de doce archivos durante recorrido físico completo, pausa/resultados, cancelación, Legacy 01/02–15, cinco segundos de gracia y timeout, Practice, progreso reversible y tirolinas. Algunas victorias Legacy/deadline usan fixtures explícitos; no constituyen partidas humanas completas. |

Total: **276 comprobaciones automáticas aprobadas** en las baterías finales. Los Player.log de las tres baterías finales no muestran NullReferenceException ni otras excepciones críticas buscadas. El primer intento de audio (`AudioFast`) queda conservado como fallo del test: comparaba el deadline contra un tiempo DSP anterior a varias escrituras de informe, con tolerancia de 1 ms. La prueba corregida captura un intervalo antes/después de las lecturas y comprueba que beat y tiempo restante corresponden a ese intervalo; el reloj y la física no se modificaron para aprobarla. La build posterior solo cambia esa medición QA; los cambios de presentación probados son los mismos.

Medición acotada de integración: 1920×1080, Intel Core Ultra 9 275HX, RTX 5080 Laptop GPU; un solo Player durante la medición. Recorrido 37.505 s / 2246 frames, media 16.690 ms, p95 16.795 ms y máximo 28.774 ms. La cola pasó de 1 a 7 importadas durante preparación/recorrido, sobre doce encontradas. Esto respalda aproximadamente 60 FPS en esa prueba concreta; no es un benchmark universal ni un resultado a resolución nativa 2560×1600. Tiempo real de gracia observado en el mismo informe.

Build para aceptación manual, copia independiente de 09.5 con el mismo manifiesto y contenido local: `../Builds/Beatsprint_Fase10/Beatsprint.exe`. Cerrar la versión anterior antes de ejecutarla. Conserva el perfil de demo existente, BPM y biblioteca; no se borra progreso. Por indicación posterior del autor, se verificó la copia completa dentro de Builds/. La revisión automática bloqueó el borrado de las builds anteriores y el ZIP 09.5; esa limpieza continúa pendiente. DLL de código del ejecutable de prueba contrastada con la build validada. No se publica audio en Git.

Para construir: `Unity.exe -batchmode -quit -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.Phase10Build.Corrections -logFile "<log>"`. Salida QA: `Builds/Beatsprint_Fase10/Beatsprint.exe (última copia jugable conservada)`. No instala paquetes ni cambia la versión de Unity.

## Riesgos y límites

El tamaño nativo fullscreen puede exigir más GPU en monitores de alta resolución: no se garantiza 60 FPS en hardware no medido. Pantalla completa aquí significa sin bordes cubriendo el monitor; no se fuerza un cambio exclusivo del modo físico del monitor. Multimonitor, DPI 125 %, Alt-Tab/resize manual, selección aceptada en diálogos, drivers con escalado propio y escucha humana requieren comprobación del usuario. DPI 150 % y cancelación de los diálogos sí fueron probados. No se ejecutó Play Mode interactivo dentro del Editor; se compiló en Editor y se probaron Players Windows. Escenas y metadatos de escenas comparados con el respaldo: cero cambios. No se cambia la dirección artística ni se crean nuevos niveles o modelos.

[Checklist manual listo para rellenar](CHECKLIST_MANUAL_FASE_10.md). No se marcan casillas de aceptación del usuario automáticamente.

Respaldo local: `Backups/Phase10_Before/`. Checkpoint Git: `checkpoint/before-phase10` apunta al cierre 09.5 (`a140ecb`); los cambios actuales adicionales quedan protegidos por el respaldo de scripts, escenas, documentos y settings. El índice de trabajo del autor se conserva.

Commit sugerido: `fix: pulir pantalla adaptable, anclajes HUD y UX con regresión Fase 10`.

Política permanente posterior del autor: toda compilación, carpeta portable o ZIP se genera dentro de Builds/ del proyecto. Solo se conserva la última build verificada; las rutas de salidas históricas en informes previos son referencias de archivo, no ubicaciones actuales.
