# Fase 10.1b — Corrección del tutorial

Estado: **IMPLEMENTADO PARA ACEPTACIÓN / NO APROBADO**; validación manual pendiente. Fuente: GDD v2.2, §§26.1–26.5 y 26.7; conservación de §§9, 10, 25.4. No se modifica ningún DOCX.

## Causas y correcciones

**Audio.** La implementación 10.1 detenía el transporte principal y arrancaba `Tutorial background listening` con el mismo clip en otro AudioSource. Al volver, reanudaba el original desde el tiempo congelado: había una repetición audible del pasaje, y un fundido podía superponer ambas fuentes. Esa alternativa de 10.1 queda sustituida expresamente por §26.1. `TutorialModalAudio` ahora controla únicamente una ganancia transitoria de la fuente original; no crea AudioSources, no llama Play/Stop y no modifica muestras ni posición. La música y el BeatClock DSP continúan durante la lectura. No se cambian los métodos del BeatClock ni su sistema de checkpoints/seek.

`ParkourSession.BeginTutorialReading` inmoviliza el gameplay y conserva el cursor libre sin pausar el transporte. Acumula una compensación de lectura; el deadline consulta `RunTime = MusicTime - TutorialTimeCredit`. Lectura congela el plazo, incluida la gracia, pero los beats y los visuales siguen la canción real. Cerrar solo devuelve control y volumen: no busca otro instante ni emite beats atrasados. El bucle musical ya existente del Tutorial amplía su límite por esa compensación; no cambia el pitch, la pista original ni la reproducción de otros modos. Una pausa ordinaria conserva su comportamiento anterior; abrir consejo desde pausa reanuda legítimamente ese transporte pausado y cerrar vuelve a pausa.

El snapshot temporal del checkpoint añade `tutorialTimeCredit`, con cero como valor compatible. Al morir se restauran tanto el punto exacto del clip como su compensación. Sin checkpoint/reinicio completo, ambos vuelven a cero. La comparación de llegada, muerte y timeout se hace en el mismo tiempo efectivo del deadline. Legacy, Práctica y Free mantienen compensación cero y cinco segundos de gracia según su política vigente.

**Presentación.** Se conserva la tarjeta oscura, borde cian, ilustración y Canvas existente. Entrada/salida duran 0.28 s, con alpha, escala 96–100 % y recorrido de 20 unidades; el volumen transiciona durante 0.4 s al 30 % del ajuste musical del usuario. Una nueva transición parte de la ganancia real actual. No se crean corutinas. Las opciones de movimiento reducido conservan prioridad sobre la animación. La seguridad de suelo/cápsula y el aplazamiento de maniobras de 10.1 se mantienen.

**Barrera.** Antes se activaba por etapa y se reiniciaba a 35–40 metros, con la gracia inicial del grafo, aunque la explicación anunciase una persecución inmediata. `TutorialProgress.PrepareChase` ahora introduce la amenaza una sola vez, al abrir la tarjeta correspondiente: ventaja inicial 14 m, búsqueda de tramo cercano visible y arranque progresivo desde velocidad cero. Solo esa introducción omite la gracia inicial ya transcurrida. Mientras se lee no avanza. TAB no vuelve a colocar la frontera. El renderer contextual, las colisiones y la letalidad topológica se conservan. Una pared o curva real puede ocluir la barrera; no se dibuja a través de ella.

**NOVAS.** El objetivo anterior consultaba directamente el inventario global. Ahora comienza al aceptar el consejo, registra IDs previos y cuenta únicamente IDs distintos recogidos después. Repetir TAB no reinicia el contador. Una muerte normal conserva esos IDs de aprendizaje: recoger otra vez la misma NOVA no suma; reiniciar el Tutorial limpia el intento. Se reservan cinco NOVAS de suelo en los cuatro módulos posteriores al de enseñanza hasta aceptar el consejo, evitando que una exploración anticipada agote la tarea. No se trasladan NOVAS ni se modifica el recorrido validado, su total, economía o Mastered. Por ello aún puede haber NOVAS recogibles antes del consejo: no cuentan retrospectivamente. La reserva es una política exclusiva de Tutorial, retirada al activar el objetivo.

**Textos.** Se mantienen quince lecciones y tres etapas. Se simplifican los consejos de barrera, plazo, NOVAS y estilo. Los detalles temporales y de implementación quedan en este informe.

## Archivos de producción

- [TutorialModalAudio.cs](../Assets/_Beatsprint/Scripts/Game/TutorialModalAudio.cs): envolvente de volumen, sin reproductor secundario.
- [TutorialPopup.cs](../Assets/_Beatsprint/Scripts/Game/TutorialPopup.cs): propiedad de lectura, contador local/reserva, duración de animación.
- [TutorialLessonView.cs](../Assets/_Beatsprint/Scripts/Game/TutorialLessonView.cs): desplazamiento suave de tarjeta.
- [TutorialProgress.cs](../Assets/_Beatsprint/Scripts/Game/TutorialProgress.cs): inicio tutorial de persecución.
- [TutorialStep.cs](../Assets/_Beatsprint/Scripts/Game/TutorialStep.cs): redacción.
- [ParkourSession.cs](../Assets/_Beatsprint/Scripts/Parkour/ParkourSession.cs): lectura continua y snapshot de compensación.
- [MusicDeadlineController.cs](../Assets/_Beatsprint/Scripts/Parkour/MusicDeadlineController.cs): tiempo efectivo y arbitraje coherente.
- [ChaseContextualVisual.cs](../Assets/_Beatsprint/Scripts/Parkour/ChaseContextualVisual.cs): fundido visual durante lectura, sin avanzar la frontera.
- [ParkourMusicFeedback.cs](../Assets/_Beatsprint/Scripts/Parkour/ParkourMusicFeedback.cs): evita acumular el intervalo de lectura en el primer frame de movimiento visual.
- [ChaseZoneController.cs](../Assets/_Beatsprint/Scripts/Parkour/ChaseZoneController.cs): preparación específica de introducción.
- [ParkourNovaInventory.cs](../Assets/_Beatsprint/Scripts/Parkour/Generation/ParkourNovaInventory.cs): evento de recogida exitosa y filtro opcional exclusivo del tutorial.

QA separado: `Phase101bCases.cs`, selector opt-in en `Phase095Verification.cs` y `Editor/Phase101bBuild.cs`. No hay cambios intencionales en escenas, prefabs, geometría, generador, bibliotecas ni guardados persistentes.

## Parámetros de Inspector

`TutorialModalAudio`: `readingVolume=0.30`, `fadeSeconds=0.4`. Multiplica el volumen musical configurado; no cambia volumen global ni SFX.

`TutorialPopup`: `transitionSeconds=0.28`, `stableGroundSeconds=0.18`, `safeLeadMargin=3`, `novaGoal=5`, `completionSound`. `TutorialProgress`: `introductionLead=14`, `tutorialChaseBlend=0.15` (el balance temporal existente conserva prioridad cuando está configurado). La velocidad progresiva usa la aceleración ya existente del perfil; no se modifica la configuración global de persecución.

## Evidencia y reproducción

Resultados reales en [TestResults/Phase101b](../TestResults/Phase101b/). Los tests de audio son silenciados y verifican fuentes, cursores, DSP y estados; **no sustituyen escuchar la build**. Los montajes de inventario, checkpoints y posición se identifican como fixtures; no se presentan como recorrido humano completo. La certificación del tutorial completo y su claridad quedan pendientes del autor.

| Ejecución final en Windows | Resultado |
|---|---|
| [CoreFinal](../TestResults/Phase101b/CoreFinal/Verification.txt) | **71/71**: diez ciclos mediante API de explicación, misma fuente y generación de conductor, beats continuos sin duplicación, fundidos intermedios, cero avance físico/frontier/plazo, contador local y deduplicación tras muerte, checkpoint con compensación, introducción de barrera y fundido completo mientras se lee, salto físico que difiere el consejo, retorno a pausa y gracia congelada. Los demás estados inseguros son fixtures negativos explícitos; no equivalen a ejecutar cada maniobra físicamente. |
| [AudioRegression](../TestResults/Phase101b/AudioRegression/Verification.txt) | **60/60**: tres muertes desde checkpoint, segundo checkpoint, sin checkpoint, reinicio, countdown y cursores reales de MP3/M4A. Preparación temporal acelerada declarada; no se esperó nuevamente 65→90 segundos de forma ininterrumpida. |
| [IntegrationFinal](../TestResults/Phase101b/IntegrationFinal/Integration.txt) | **84/84**: menús, Legacy DEMO, importación de doce archivos durante recorrido físico breve de prueba, cancelación, Free/M4A/Tap, navegación, pausa/opciones, gracia/victoria/timeout, Práctica y tirolinas. La ruta de QA es simple y no sustituye el Tutorial completo. Las victorias aisladas de Legacy/deadline son fixtures de llegada. |

**Total final: 215 comprobaciones automatizadas aprobadas; cero excepciones críticas detectadas en los tres Player.log finales.** Compilación mediante Unity Editor batch y ejecución en Windows; no se realizó una sesión interactiva de Editor Play Mode. Build: `Succeeded errors=0 warnings=7`, 49.03 s. El BeatClock y las escenas no tienen diferencias respecto al checkpoint previo a esta corrección.

Medida de transporte tras diez ciclos: fuente 11.293354 s frente a conductor 11.293333 s, con tolerancia de buffer DSP 0.125333 s. Es una observación puntual, no una garantía de precisión audible universal. La gracia configurada sigue siendo 5 s; el test registró GameOver a los 5.035 s de observación de pared, con cuantización por frames. En la ruta breve con importación: 37.492 s, 2247 frames, media 16.677 ms, p95 16.801 ms y máximo 20.996 ms, cola de 1 a 7 completadas. Equipo: Intel Core Ultra 9 275HX / RTX 5080 Laptop GPU, 1920×1080, un Player y altavoces silenciados. No es benchmark del Tutorial completo ni promesa de 60 FPS en otros equipos.

Intentos previos retenidos: `Core/` verificó 50 condiciones antes de fallar una preparación de QA que esperaba crédito de lectura después de reiniciar sin checkpoint (el cero era correcto); se corrigió el montaje y se repitió. `AudioFinal/` lanzó el protocolo histórico sobre el paquete con tres precargas: falló la suposición de biblioteca vacía de `.Single()`, sin excepción de gameplay en Player.log. `AudioRegression/` repite ese protocolo sobre la salida QA sin precargas, con el mismo DLL que la candidata portable. Su perfil aislado confirmó además las tres precargas CSIRAC/145, anthems/150 y BEAT UP CHANEL$/134, conservadas sin modificar audio. Un intento de recompilación falló la comprobación de ruta del respaldo del propio build tool; la raíz fue corregida a `Builds/Phase101b` y las compilaciones posteriores finalizaron correctamente. Ninguno de estos intentos se cuenta como batería aprobada.

Build candidata: **[Builds/Beatsprint_Fase101b/Beatsprint.exe](../Builds/Beatsprint_Fase101b/Beatsprint.exe)**. DLL idéntico a la salida QA verificada, SHA-256 `3BD80D84D2EB213E86561156598654335F10769A2B111B387D401FF32C7A06FD`. Conserva manifiesto, música, formulario y perfiles existentes. Todos los outputs permanecen en Builds; no se entrega ZIP nuevo ni se cambia la distribución musical. Las copias anteriores no se han eliminado: sigue pendiente la limpieza bloqueada anteriormente, sin volver a intentar el borrado por otro mecanismo.

Compilar desde raíz: `Unity.exe -batchmode -quit -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.Phase101bBuild.Corrections -logFile "<log>"`. QA: `Beatsprint.exe --bs-selftest --bs-phase095 --bs-phase101b`, con `BEATSPRINT_TEST_SAVE` y `BEATSPRINT_TEST_OUTPUT` en carpetas nuevas y aisladas. No borrar el guardado personal para hacer pruebas.

Checklist del autor: [CHECKLIST_MANUAL_PHASE_101B.md](CHECKLIST_MANUAL_PHASE_101B.md). Rollback de código disponible en `checkpoint/before-phase101b`, commit `71da87e2`; archivo de respaldo en `Backups/Phase101b_Before/CodeContext.zip` (Unity limpia Temp al arrancar). No se ha creado commit de entrega ni push.

Para validación humana: cerrar otras versiones, abrir la candidata y seleccionar **Tutorial → empezar/reiniciar** para probar desde cero. En Editor, abrir la escena de arranque configurada y usar el mismo flujo; no llamar al harness de QA para aceptar el recorrido. Escuchar diez aperturas TAB, recoger NOVAS antes/después, mirar atrás en la lección de barrera y morir tras un checkpoint. Completar las quince lecciones, llegar a la meta y revisar Player.log. La aprobación sigue correspondiendo al autor. Lista precisa: [ChangedFiles.txt](../TestResults/Phase101b/ChangedFiles.txt).

## Notas para GDD y límites

Se implementan correcciones ya autorizadas en §26; no hay una decisión de diseño que requiera editar el maestro. La reserva de cinco IDs, compensación del plazo y tratamiento de pausa son detalles técnicos documentados para revisión del autor. El tiempo musical audible sigue avanzando mientras la duración jugable queda protegida, exclusivamente dentro del Tutorial.

Pendientes manuales: audición sin eco al repetir TAB, comodidad de animación, visibilidad al mirar atrás y recorrido completo con reintentos. No se inicia fase visual ni se rediseñan resultados. Commit sugerido: `fix: tutorial con música continua, NOVAS locales y persecución inmediata 10.1b`.
