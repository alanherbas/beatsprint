# Fase 10.1 — Tutorial interactivo y objetivos

Estado: **IMPLEMENTADO PARA PRUEBA / NO APROBADO**, pendiente del recorrido completo y validación manual del autor. Base vigente: GDD 2.1 completo, especialmente §§9, 11.1, 15, 25.2 y 25.4–25.6. No se modifica el DOCX ni se inicia Fase 11.

## Arquitectura

Se conserva el componente/GUID `TutorialPopup` y los quince IDs de `TutorialStep.FirstFlow()`. El recorrido sigue siendo único y de tres etapas. El controlador separa una explicación pendiente, una activa y los estados de presentación: cerrado, entrando, lectura y saliendo. El logro requiere una acción real; cerrar la tarjeta solo acredita las dos lecciones de lectura, no saltos, movimiento ni NOVAS.

`TutorialLessonView` construye una tarjeta uGUI de 1000×620 unidades de referencia, borde redondeado, fondo azul oscuro semitransparente, ilustración nativa, dos o tres frases, controles y Entendido. Solo el velo oscuro ocupa la pantalla. El Canvas utiliza el escalado existente; los contenedores se ajustan a `Screen.safeArea` y la tarjeta reduce su escala si falta espacio. La animación usa tiempo no escalado. El objetivo queda arriba a la derecha, por debajo de STYLE y fuera de la barra de progreso; no es un botón. TAB reabre la explicación, TAB/ESC/Enter o Entendido la cierran con prioridad sobre la pausa.

La apertura automática requiere estado de pie/corriendo, suelo bajo la huella de Bunnybot, inclinación moderada, ausencia de salto pendiente y margen ante la Chase Zone y el deadline. Salto, caída, slide, climb, pared y tirolina difieren el aviso. Una petición manual desde pausa conserva la propiedad de esa pausa: cerrar la explicación vuelve a pausa, no reanuda por sorpresa. La cola tiene una sola entrada y no acumula triggers. Al morir normalmente se conserva lo aprendido y lo ya explicado; un reinicio completo limpia esos estados del intento. Las etapas no se adelantan mientras falten acciones de la etapa anterior.

El objetivo NOVAS requiere cinco IDs recogidos en el inventario real, o menos si una configuración excepcional tiene menos disponibles. El contador global es la fuente de progreso; no se otorgan NOVAS adicionales por explicar o repetir. Movimiento exige desplazamiento y giro de cámara; saltos exigen despegue y aterrizaje; slide, climb, pared, impulsor, cable y checkpoint escuchan sus eventos/estados reales. La confirmación breve reutiliza un SFX existente de volumen moderado. Los guardados mantienen su esquema y los aprendizajes antiguos se respetan al continuar desde una etapa guardada.

## Solución musical elegida

No se deja avanzar el reloj jugable para descontarlo después. `ParkourSession.SetPaused` conserva el punto exacto del `BeatClock` y detiene su fuente principal. `TutorialModalAudio` reproduce de fondo el clip del Tutorial mediante **otro AudioSource de escucha, sin BeatClock ni eventos de gameplay**. Esa fuente comienza en la sección guardada, baja suavemente hasta −8 dB configurables y puede continuar mientras se lee. No altera pitch ni velocidad de ninguna pista.

Al cerrar, el conductor original reanuda desde su tiempo guardado con el DSP scheduling existente. La escucha de fondo cubre la preparación y se funde con la fuente principal; luego se detiene y suelta la referencia al clip. La grabación audible puede volver a una sección anterior al regresar del fondo: es la alternativa explícitamente permitida por el GDD, no una continuación del reloj de partida. El deadline y la gracia permanecen congelados durante la lectura; no hay beats acumulados del fondo.

La ganancia transitoria `ParkourActionAudio.MusicPresentationGain` vale uno por defecto; solo el componente del Tutorial la modifica durante el fundido. Se restaura al cancelar, reaparecer, desactivar o navegar. La salida de escena cancela la escucha antes de liberar el clip. Los otros modos no reciben este componente ni tiempo adicional. No se usa `Time.timeScale=0`, por lo que renderización, interfaz y cola de importación continúan trabajando.

## Archivos y pruebas

Producción: TutorialPopup.cs, TutorialLessonView.cs (nuevo), TutorialModalAudio.cs (nuevo), TutorialStep.cs, TutorialDiagram.cs, TutorialProgress.cs, GameSessionBridge.cs y ParkourActionAudio.cs. Todos bajo `Assets/_Beatsprint/Scripts/`; no se edita YAML de escenas/prefabs. El runtime existente genera la jerarquía reproducible al iniciar Tutorial.

QA: Phase101Cases.cs, Phase101Tour.cs, adaptación opt-in de Phase095Verification.cs y de los drivers de entradas/ruta de pruebas; Editor/Phase101Build.cs genera Windows Release DEMO dentro de `Builds/Phase101/`. Las evidencias de esta fase se guardan en `TestResults/Phase101/`. La aceptación se rellena en [checklist manual](CHECKLIST_MANUAL_PHASE_101.md).

## Evidencia ejecutada

| Batería | Resultado nuevo de esta fase |
|---|---|
| [CoreReady](../TestResults/Phase101/CoreReady/Verification.txt) | **51 comprobaciones aprobadas, cero errores críticos**: tarjeta real en 1920×1080, 1600×900, 1366×768, 1280×720, 1280×800 y 1600×1200; borde sin relleno opaco; duck −8 dB; cuerpo, conductor, beat, deadline y frontera congelados; reapertura TAB, cierre ESC, propiedad de pausa, seis ciclos sin nuevas fuentes, salto físico con aviso diferido, objetivo persistente, cinco NOVAS, muerte/reinicio, gracia, salida de escena y limpieza idempotente incluso tras destruir primero el Canvas. Las clasificaciones negativas de slide/climb/pared/tirolina son fixtures de estado explícitos; las cinco NOVAS se comprueban mediante llamadas reales al inventario, no se presentan como cinco contactos físicos caminados en esta batería. |
| [AudioReady](../TestResults/Phase101/AudioReady/Verification.txt) | **60 comprobaciones aprobadas, cero errores críticos**: checkpoints repetidos, segundo checkpoint, reinicio/sin checkpoint, countdown, pausa, MP3 y M4A reales en el decodificador y cursores AudioSource alineados con DSP. Preparación temporal acelerada explícita; no se declara una espera nueva de 65→90 segundos reales en esta fase. |
| [IntegrationReady](../TestResults/Phase101/IntegrationReady/Integration.txt) | **84 comprobaciones aprobadas, cero errores críticos**: importación de doce archivos durante recorrido físico completo de prueba, navegación, M4A/Tap, audio, cancelación, Legacy DEMO 01/02–15, deadline, Practice y tirolinas. Gracia medida 5.001 segundos. Las victorias aisladas Legacy/deadline son fixtures identificados; no equivalen a partidas humanas completas. |

Total de las baterías finales: **195 comprobaciones automáticas aprobadas**. Los tres Player.log finales no presentan las excepciones críticas buscadas. Build Release Windows: cero errores de compilación, siete warnings de build. Audio silenciado durante automatización: pendiente escuchar el resultado real de ducking/fundidos. Se compiló mediante Editor batch y se ejecutaron Players Windows; no se hizo una sesión interactiva de Play Mode en el Editor.

### Recorrido completo: NO certificado

Se intentaron tres recorridos con el piloto físico de QA. El mejor acreditó **8/15 lecciones** (movimiento/cámara, sprint, ambos saltos, NOVAS, slide, climb y wall-run), duró 134.41 s y sufrió una muerte antes de atascarse en la maniobra de pared. Otra pasada acreditó 5/15 y reveló una excepción real al descargar la UI; esa excepción fue corregida. La posterior pasada acreditó 6/15, conservó una limitación del piloto al ejecutar las maniobras del recorrido y terminó sin excepciones. Ninguna se marca como Tutorial completado ni como prueba de que el jugador humano pueda terminarlo. Se conservan [primer intento](../TestResults/Phase101/PhysicalTour/Verification.txt), [fallo de descarga](../TestResults/Phase101/PhysicalTourRetry/Verification.txt) y [pasada posterior](../TestResults/Phase101/PhysicalTourCandidate/Verification.txt). No se alteró la física para lograr un aprobado.

Por tanto, **recorrido completo, las quince lecciones, recuperación de acciones omitidas y victoria del Tutorial siguen pendientes de prueba humana**, en particular la interacción con climb y wall-jump. El piloto no sustituye esa aceptación; si aparece un bloqueo reproducible para el autor debe corregirse antes de aprobar 10.1.

Medición acotada de integración: Intel Core Ultra 9 275HX / RTX 5080 Laptop GPU, 1920×1080, 37.490 s y 2248 frames; media 16.669 ms, p95 16.785 ms, máximo 20.122 ms. La cola pasó de 1 a 7 archivos importados durante preparación/recorrido. Aproximadamente 60 FPS en ese caso, no una garantía para otros equipos o para todo el Tutorial.

## Build y uso

Última candidata de esta fase: `Builds/Beatsprint_Fase101/Beatsprint.exe`. Conserva los archivos de música y el manifiesto de demo existentes, las tres precargas y el perfil de guardado; no modifica sus originales. Cerrar otra versión del juego antes de abrirla. Entrar en **Tutorial** y elegir empezar/reiniciar para evaluar las quince lecciones desde cero. TAB revisa la tarjeta; Entendido, Enter, TAB o ESC cierran; ESC fuera de tarjeta sigue siendo pausa.

Reproducción técnica: `Unity.exe -batchmode -quit -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.Phase101Build.Corrections -logFile "<log>"`. Para Core: ejecutar la salida QA con `--bs-selftest --bs-phase095 --bs-phase101` y `BEATSPRINT_TEST_OUTPUT` apuntando a una carpeta de evidencia nueva. `--bs-tutorial-tour` activa el intento de recorrido físico documentado. Los tests usan perfiles separados; no borrar el guardado del autor para probar. Fuente y lista de cambios: `TestResults/Phase101/ChangedFiles.txt`.

Respaldo local: `Backups/Phase101_Before/`. Checkpoint de código/documentación previo: `checkpoint/before-phase101`, commit `9bfd05c9`. No incluye audio, builds ni archivos de usuario. El índice normal de Git no se modifica.

## Riesgos y límites de aceptación

La escucha humana de fundidos y la claridad para jugadores nuevos requieren prueba manual. No se garantiza ausencia absoluta de discontinuidad audible entre fondo y punto restaurado; el crossfade la suaviza, conservando el tiempo exacto de partida. El piloto automático no sustituye la física ni la habilidad humana: un recorrido de prueba fallido se reportará como tal, sin certificarlo por la validación de receta. El aprendizaje guardado previo conserva compatibilidad, aunque la antigua lección NOVAS exigiese menos colecciones. No se redistribuyen nuevas canciones ni se alteran las originales.

La fase no queda aprobada hasta completar el checklist del autor. Las builds anteriores se conservan por el bloqueo de limpieza automática ya informado; las nuevas salidas permanecen dentro de Builds. Commit sugerido: `feat: tutorial con tarjetas seguras, objetivos reales y escucha musical pausada 10.1`.
