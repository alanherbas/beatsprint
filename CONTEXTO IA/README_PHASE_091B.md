# Fase 09.1b — Critical Gameplay Integrity Fix

Referencia: GDD maestro leído completo, §7.3, §9 y §18–20. El DOCX permanece de solo lectura. Decisiones nuevas en [DECISION-LOG](DECISION-LOG.md).

## Diagnóstico reproducido

Antes de modificar la producción se creó un respaldo `Backups/Phase091B_Before` y la rama local `checkpoint/before-phase091b`. Se conservaron los cambios previos del repositorio. [Reproducción física inicial](../TestResults/Phase091B/Before.txt):

- Una sección consumida podía atravesarse lateralmente o a cuatro metros de altura sin morir. `PhysicallyReached` subordinaba la muerte a `PhysicallyOnCursor`, que exigía cercanía y soporte espacial.
- Una entrada aérea por el final permaneció en `Active`: dependía de Enter/Stay y de un cursor próximo a `Length-3`, sin barrido de llegada.
- La regresión del circuito fijo aisló otro defecto de inicialización: configurar su meta antes de `route.Rebuild()` obtenía altura 0 en lugar del suelo terminal de 4,2 m. [Diagnóstico físico](../TestResults/Phase091B/LegacyFinishDiagnosticBefore.txt). Ahora se reconstruye la ruta antes de derivar la llegada. El adaptador de proyección histórico se conserva sin cambios.
- El plano de persecución heredado medía 14 m de altura y su contorno se dibujaba a través de la geometría.
- El túnel individual ya tenía laterales, pero el techo del módulo avanzado combinado no compartía ese ensamblado y carecía de soportes.

## Modelo de persecución

`ParkourMotor.MoveBody` observa cada desplazamiento real resuelto por CharacterController; incluye la integración normal, movimientos avanzados y climb. `ParkourProgress` publica el barrido, las conexiones anterior/posterior y tiempos relativos del reloj musical existente. No altera la física.

`ParkourRouteOccupancy` conserva la conexión topológica durante el vuelo, examina vecinos conectados dentro del desplazamiento permitido y puede recuperar una superficie anterior tras un contacto real. El contacto válido puede recuperar una sección posterior después de una maniobra: se corrigió un cursor bloqueado tras wall-run que una primera ejecución completa detectó. No elige libremente el piso más cercano en XYZ. Las ramas usan su intervalo de progreso común; ambas quedan consumidas al avanzar la frontera.

`ChaseZoneController` mata si el progreso ocupado es menor o igual a la frontera más 2 cm. Comprueba los desplazamientos observados y también al jugador detenido. Cruzar por arriba, abajo o lateralmente no desactiva esta regla. La frontera solo avanza durante gameplay; los resets explícitos restauran la ventaja coherente del checkpoint. Pausa, muerte, countdown y resultados conservan sus reglas.

### Presentación contextual

`ChaseContextualVisual` es exclusivamente visual: ocultarlo no impide morir. Usa la rama del jugador, proximidad de módulo, diferencia vertical menor de 2,2 m y distancia máxima de 36 m. El plano se limita a 4 m de ancho y 1,8 m de alto, se recorta por techo/laterales y se oculta en otro piso. El contorno respeta profundidad. La transición entre conexiones desvanece en 0,12/0,18 s; el HUD conserva la amenaza aunque el plano no sea visible. El aviso sonoro reutiliza una señal existente con separación de dos segundos musicales.

## Meta y resultados

`ParkourFinishVolume` deriva un volumen orientado sobre el último suelo estable. Valida sus esquinas, la conexión final y el ancho. El inicio del volumen queda después de la última oportunidad de recoger NOVAS, para no quitar Mastered al llegar. Su altura admite aproximaciones aéreas legítimas.

`ParkourFinishDetector` combina Enter/Stay, posición y barridos de los desplazamientos reales. Comprueba que la superficie superior bajo el cruce sea el suelo terminal; incluye techos al descartar otros pisos. Un cursor atrasado por sí solo no invalida una llegada física correcta. La escena fija reconstruye la ruta antes de consultar su altura terminal y usa el suelo final real. La presentación común añade arco y texto META sin colliders decorativos.

La solicitud de llegada se entrega una sola vez al árbitro existente. No exige todas las NOVAS. Una victoria confirmada no se transforma en muerte posterior. Una llegada dentro de los cinco segundos de gracia es válida; después del límite se rechaza. El Game Over por tiempo reinicia desde el principio, conservando seed y recorrido. Los contadores del detector permiten inspeccionar triggers, barridos, solicitudes aceptadas, origen, tiempo y progreso; no representan por sí solos una partida ganada.

## Slide y compatibilidad

Los dos pasajes obligatorios actuales, `SlideTunnel` y `AdvancedParkourCombination`, usan el constructor común: techo de 3 m y soportes laterales de 0,25 m. Se valida altura agachada/frente a altura de pie, techo no trivialmente saltable, apoyos y solapes OBB. Los soportes quedan fuera del paso central.

Las nuevas recetas usan versión 5. Las históricas se conservan y reciben solo la capa estructural explícita documentada en DECISION-LOG. No se convierte todo obstáculo opcional en slide obligatorio ni se modifica la física para tapar errores de geometría.

## Escena de demostración

Nueva [Parkour_Integrity_Test](../Assets/_Beatsprint/Scenes/Parkour_Integrity_Test.unity), separada de los prototipos. Se reconstruye con `Beatsprint.Editor.Phase091BSetup.Bake` desde Editor. Incluye torre, escaleras, capas, ramas, ambos slides, wall-run, jump pad y tirolina. Controles existentes: WASD, ratón, Shift, Espacio, Ctrl/C y E para cable; Escape pausa.

## Evidencias y límites

Resultados ya verificados: [44 comprobaciones físicas](../TestResults/Phase091B/Physical.txt) con cero errores; [32 pares deterministas](../TestResults/Phase091B/Seeds.txt) en seeds 91, 134, 2026 y 910134, dificultades 0,15/0,45/0,70/0,95 y duraciones 60/125 s; [48 módulos posados válidos + 48 soportes alterados rechazados](../TestResults/Phase091B/Geometry.txt). Cinco casos precisaron más de un intento completo; no es un contador de todos los candidatos internos descartados. Los certificados analíticos no son una garantía matemática de PhysX ni de toda seed posible. Las pruebas físicas controladas reposicionan al jugador para preparar cada caso; se distinguen de los recorridos completos por teclado y de las pruebas de navegación del ejecutable.

## Checklist manual del autor

- Intentar rodear, saltar sobre y pasar debajo de la frontera; volver por cable y desde una torre.
- Permanecer en un piso superior legítimo por delante del frente: no debe morir por el piso inferior.
- Comprobar visual y HUD mirando atrás, entre pisos y en ramas.
- Entrar en META caminando, corriendo, en diagonal y saltando, con/sin todas las NOVAS y durante gracia.
- Acercarse por fuera del volumen: no debe ganar por proximidad.
- Morir y reaparecer en checkpoint; agotar deadline y reiniciar desde inicio.
- Atravesar ambos túneles con slide/crouch y revisar laterales en variantes giradas.
- Revisar Legacy, Practice, Free, playlist y First Flow; guardar y reabrir.

Commit sugerido: `fix(parkour): enforce irreversible chase frontier, reliable finish and supported slide geometry`
## Archivos de esta fase

Inventario comparado con el respaldo del comienzo: [TaskFiles.txt](../TestResults/Phase091B/TaskFiles.txt). No debe confundirse con todo el Git diff, que incluye trabajo previo sin commit.

Nuevos scripts runtime:
- `Parkour/ChaseContextualVisual.cs`, `ParkourFinishDetector.cs`, `ParkourFinishPresentation.cs`.
- `Parkour/Generation/ParkourFinishVolume.cs`, `ParkourRouteOccupancy.cs`, `ParkourSlideGeometry.cs`, `ParkourLegacySlideSupports.cs`.

Scripts runtime modificados:
- `Game/RuntimeParkourWorld.cs`.
- `Parkour/ChaseZoneController.cs`, `ParkourMotor.cs`, `ParkourProgress.cs`, `ParkourSession.cs`, `ParkourTrigger.cs`.
- `Parkour/Generation/ParkourGraphRoute.cs`, `ParkourGraphGeometry.cs`, `ParkourGraphRecipe.cs`, `ParkourGraphValidator.cs`, `ParkourGraphWorld.cs`, `ParkourModuleGeometry.cs`, `ParkourAdvancedModuleGeometry.cs`, `ParkourVerticalValidation.cs`.

Herramientas y pruebas:
- Modificado `Editor/ParkourWorldBaker.cs`.
- Nuevos `Editor/Phase091BRepro.cs`, `Phase091BSetup.cs`, `Phase091BPhysical.cs`, `Phase091BChecks.cs`, `Phase091BGamePlay.cs`, `Phase091BBuild.cs`, `Phase091BLegacyFinish.cs`; `Tests/ParkourIntegrityProbe.cs`.
- Nueva escena `Parkour_Integrity_Test`, configuración en `ParkourIntegrity` y receta v5 generada, con sus metadatos Unity.
- `.gitignore` excluye el respaldo local, perfiles privados de prueba y paquetes exportados de esta fase.
- Documentos: este informe, DECISION-LOG e índice de CONTEXTO IA.

Las rutas de scripts anteriores son relativas a `Assets/_Beatsprint/`. Las escenas anteriores permanecen byte a byte intactas: [SceneProtection.txt](../TestResults/Phase091B/SceneProtection.txt).

### Compatibilidad archivada

[ArchivedRecipes.txt](../TestResults/Phase091B/ArchivedRecipes.txt) registra 24 entradas sin mutación del hash calculado al derivar soportes. Una receta v1, `Parkour_v1_251106_6CE33C400174822E`, ya tenía un fingerprint discordante antes de esta fase, según el informe 09.1. No se oculta, reescribe ni se presenta como válida. Las recetas nuevas sí deben superar la validación completa. La capa archivada no engrosa ni recoloca techos históricos.

### Compilación

[Release Test Windows](../TestResults/Phase091B/Build_ReleaseTest.txt): compilación correcta, cero errores, seis advertencias. Se conserva la build anterior; esta salida está en `Builds/Phase091B/ReleaseTest/Beatsprint.exe`. Las advertencias heredadas no se silenciaron. La ejecución standalone pasó 129 comprobaciones y la reapertura en otro proceso pasó 7.
## Resultados finales de recorridos y ejecutable

| Prueba | Resultado real |
|---|---|
| [Practice seed 910134](../TestResults/Phase091B/Practice_910134/FullCoursePlay.txt) | Victoria, 109/109 NOVAS, 38 saltos, 1 climb y 2 wall-runs; 0 muertes y 0 errores. |
| [Practice seed 91](../TestResults/Phase091B/Practice_91/FullCoursePlay.txt) | Victoria, 107/107 NOVAS, 37 saltos, 2 climbs y 2 viajes en tirolina; 0 muertes y 0 errores. |
| [Practice seed 2026](../TestResults/Phase091B/Practice_2026/FullCoursePlay.txt) | Victoria, 112/112 NOVAS obligatorias + 12/12 bonus, 35 saltos y 1 climb; 0 muertes y 0 errores. |
| [Circuito fijo histórico](../TestResults/Phase091B/HistoricalParkourCourse.txt) | Recorrido completo con teclado: rampas, 3 saltos, slide, ledge/climb, ambos checkpoints y victoria; 0 muertes y 0 errores. Adaptador histórico original intacto. |
| [Windows Release 1920×1080](../TestResults/Phase091B/StandaloneFinal/Phase082.txt) | 129 assertions: menús, importación y reproducción WAV/MP3/OGG/FLAC, análisis, generación, pausa/retry, biblioteca, playlists, First Flow, 15 Legacy provisionales y resultados; sin errores/excepciones del Player. |
| [Reapertura Windows 1280×720](../TestResults/Phase091B/StandaloneFinal/Reopen.txt) | 7 assertions: carga de biblioteca, playlists, BPM manual, progreso Legacy provisional y acciones aprendidas; sin errores de inicialización. |

Los tres recorridos completos usan entradas reales del New Input System y la física normal, con Chase Zone activa, pausa y perfil musical. No se teletransporta al personaje ni se desactivan colliders durante esos recorridos. La dirección de cámara del piloto es programática: no evalúa sensaciones humanas del ratón. Los 15 Legacy del ejecutable comprueban generación/carga/desbloqueo/resultados con fixtures explícitos de llegada; no equivalen a quince partidas completas.

Los Player.log se redirigieron a `Logs/Phase091B-standalone-final.log` y `Logs/Phase091B-standalone-final-reopen.log`; se revisaron junto con los informes. El listener se silenció solo en automatización. El audio normal del juego y `freak_it.wav` no se alteraron. Todos los perfiles de prueba están aislados del guardado del usuario.

No se ha medido un benchmark Windows de 60 FPS. Las métricas de frame del Editor están en los informes y no sustituyen esa medición. La inspección humana del acabado visual y de todas las combinaciones posibles permanece en el checklist manual. No se certifican todas las seeds posibles ni se afirma una garantía absoluta de PhysX.

No se aplicó rollback de producción. Los cambios permanecen revisables en el working tree con su respaldo local; no se creó commit ni se hizo push en esta fase. No se inició otra fase.
Para variar escala se cambian las dimensiones del módulo y se regenera: se probaron anchuras de 4/8/12 m, yaw 0/90/180/270° y elevación 0/12 m. No se certifica escalar arbitrariamente el transform raíz después de validar una receta.

Revisión final: la build actualizada pasó 129/129 assertions y su proceso nuevo 7/7; [revisión de logs](../TestResults/Phase091B/PlayerLogReview.txt). El circuito histórico se volvió a ejecutar con el adaptador original restaurado y volvió a pasar. Se conservaron las configuraciones de proyecto originales del respaldo; el DOCX conserva SHA-256 C6C2975CD0CE2BFFF213B10BE396F06D94246D490A62409FE489E992E8769CF0.
