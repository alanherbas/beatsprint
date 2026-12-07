# Fase 07 — Evidencia y revisión

## Pruebas ejecutadas

- Unity6000.5.5f1 compiló y horneó la escena mediante APIs de Editor.
- `Phase07Checks.Batch`: nueve casos (seeds 1, 2, 251106; objetivos 60, 120, 185.173 s), cada uno generado dos veces con hash idéntico. Nueve válidos, cero fallidos y cero reparaciones de receta completa en ese lote. Todos pasan certificados separados de llegada y todas las NOVAS. Casos inválidos de margen temporal y cooldown se rechazan. Dos recetas finales v1 conservan hash/certificado. Un asset intermedio de autoría v1 se excluye explícitamente del lote por preceder al esquema final.
- BPMOnly y MusicAware producen recetas distintas y válidas. El perfil de análisis existente se reutiliza sin nuevo analizador.
- Caso adicional Beginner: aceptado en el intento 3, después de dos reducciones deterministas del presupuesto; 19 módulos y margen de 14.11 s. Se rechazan también presupuestos NaN y gravedad de pared fuera del margen validado.
- Regresión real de `Parkour_Prototype`: circuito original completado con teclado, cámara orientada por API, 3 saltos, slide, agarre/subida, ambos checkpoints y persecución, cero muertes y errores. 8 efectos y 15 reproducciones SFX. Informes en `TestResults/Phase07/LegacyParkour`. Los tres archivos de escena antiguos conservan sus bytes; no se volvió a ejecutar todo el juego de pruebas de los runners en esta fase.
- Play continuo con teclado virtual real y orientación de cámara asistida por test: 22 módulos, **101/101 NOVAS** (95 obligatorias y 6 bonus), victoria, cero muertes y cero errores. 13 saltos, 4 slides, 1 climb, 5 checkpoints, 5 entradas en wall-run, 6 rebotes de pads y 1 recorrido en cable. Incluye wall-jump y secuencia entre dos paredes con Espacio. No hubo teletransportes, desactivación de collider ni alteración del motor para recorrerlo.
- En la repetición final (receta `A99679B6A61437FC`): 181 reproducciones SFX, 47 efectos de acción, 2150 puntos de estilo. Pausa congeló reloj/persecución y el snapshot de análisis visual coincidió. El estilo depende del instante real de las entradas; no es parte del determinismo del diseño.
- Frame del Editor: mediana 16.66 ms, P95 17.02 ms, limitado a 60 FPS. **No es benchmark de build a 1080p**.
- `MusicDeadlinePlayChecks.Batch`: EOF de clip sintético, gracia real de 5 s, pausa/reanudación, timeout, bloqueo de controles/NOVAS, checkpoint físico con tiempo guardado y reinicio completo tras timeout. Prioridad llegada/muerte mediante fixture de eventos. Límite exacto admitido; +1 ms rechazado. Stop manual durante reproducción o countdown y clip inválido producen GameOver explícito. No se reprodujo audio por altavoces durante automatización.

Informes: `TestResults/Phase07/Generation.txt`, `DeadlinePlay.txt`, `AdvancedCourse/FullCoursePlay.txt`, `AdvancedCourse/PlayTrace.txt` y capturas. La escena de referencia estima 155.56 s de llegada segura y 182.13 s con todas las NOVAS; canción 185.17 s + 5 s, margen 8.04 s. El recorrido real fue más rápido que la estimación conservadora.

## Revisión manual pendiente

No se declaran pruebas humanas aprobadas. Probar en Play:

1. WASD, ratón libre, sprint, salto corto/largo, slide y ledge originales.
2. Saltar junto a cada pared verde; Espacio para salir, alternar paredes en WallToWall. Comprobar legibilidad, cámara e impulso.
3. Entrar al centro de pads; comprobar salto/llegada y cadena. E al inicio del cable, mirar libremente, soltar y volver a recorrerlo.
4. NOVAS con forma/tamaño originales, checkpoints, Chase Zone y victoria. Reiniciar conserva el diseño.
5. Ver tiempo musical; dejar pasar canción + gracia para ver GameOver; R vuelve al comienzo, no al checkpoint. Pausar durante gracia y reanudar.
6. Revisar sensación audiovisual y rendimiento en build. Ejecutar también los tres prototipos previos según sus controles.

## Cambios y límites

Nuevos scripts: MusicDeadlineController/Hud; AdvancedParkourSettings; ParkourAdvancedTraversal; ParkourWallSurface; JumpPad; ParkourZipline; AdvancedParkourRecipe/Validation; ParkourAdvancedModuleGeometry; ParkourTimePlanning; LegacyParkourGraphRecipeV1; herramientas Phase07Setup/Checks y MusicDeadlinePlayChecks. Assets: configuración avanzada, ocho definiciones de módulo, recetas v2 y escena procedural horneada.

Modificados: ParkourMotor/Input/Session/Hud/OrbitCamera/BouncyVisual/ActionAudio/ActionFeedback; clases de definición, planificación, geometría, testigos, ruta, mundo, selección musical y validación del grafo; baker y piloto de Play; configuración y documentación. El listado exacto se obtiene con Git; no se cambian RunnerMotor ni su reloj/salto rítmico.

La validación avanzada aproxima la física. No hay menú final, animaciones definitivas, wall-run arbitrario ni prueba exhaustiva de todas las combinaciones de parámetros. El catálogo de demostración garantiza presencia de tipos y no demuestra por sí solo reconocimiento musical perfecto. No se empezó Fase 08.

Commit sugerido: `feat: completar Fase 07 con parkour avanzado procedural y límite musical`
