Actualización vigente: [09.2c](README_PHASE_092C.md). Tap inicia la escucha automáticamente y detiene su audio al salir; Volver conserva el contexto. Las instrucciones anteriores de escucha previa o Escape al menú se conservan debajo como historial.

# Tap BPM — marcar el ritmo

## Uso

1. Free > Canciones > Editar canción.
2. «Escuchar canción» reproduce una vista previa al tempo original; el mismo control permite pausar/reanudar.
3. «Marcar ritmo» abre la medición. Haz clic en el botón grande o pulsa **Espacio** siguiendo el pulso. Se muestran BPM, pulsaciones y estabilidad.
4. Se puede aplicar tras cuatro pulsaciones válidas; es preferible marcar 8–16. «Reiniciar» descarta la secuencia. «Mitad» y «Doble» son correcciones explícitas, acotadas a 30–300 BPM.
5. **Aplicar BPM** confirma y guarda el ritmo de una canción existente. Para una canción aún no importada prepara el valor: «Guardar canción» completa su incorporación. Título, artista y offset continúan guardándose mediante «Guardar canción».
6. «Cancelar» o Escape cierra la medición sin cambiar el BPM previamente aplicado. Cerrar la edición o cambiar de página detiene la vista previa y libera el clip temporal.

La pantalla distingue recomendación automática, valor actual/aplicado y origen automático/manual/marcado. Las alternativas técnicas permanecen en Opciones avanzadas y se actualizan al reanalizar.

**Tap BPM estima tempo; no detecta la fase ni el offset de la canción.** El ajuste inicial continúa en Opciones avanzadas y no cambia al aplicar un BPM marcado. No se fuerza ninguna acción de parkour al beat.

## Implementación

- `TapTempoEstimator`: timestamps monotónicos de alta precisión con `Stopwatch.GetTimestamp/Frequency`, sin usar Time.time como reloj del ritmo ni crear otro MusicConductor.
- Buffer de hasta 24 intervalos. Mediana, descarte de valores alejados más del 20 % y media ponderada; confianza por dispersión/MAD y cantidad de datos.
- Debounce para pulsaciones demasiado próximas; detección de intervalos aproximadamente dobles por un toque omitido. Los toques anómalos no deben desplazar fuertemente la estimación.
- Tras más de tres segundos sin pulsar, **el siguiente toque** inicia otra secuencia. El resultado anterior puede confirmarse mientras no se empiece otra. Si cambias de cadencia intencionadamente, pulsa Reiniciar.
- Aplicación marcada redondeada a dos decimales; el cálculo interno mantiene precisión mayor. Rango aplicado 30–300 BPM, como el editor existente.
- `SongRhythmEditor` limita clic/atajo al modal activo y evita procesar dos veces la misma acción en un frame. Usa New Input System y uGUI existentes.
- `GameFlowRhythm` comparte cargador, PCM y detector; mantiene una sola fuente de preview reutilizable. El audio se carga bajo demanda, con volumen de música y pitch 1. El análisis es offline en Task; cerrar/cancelar invalida su propietario y evita callbacks sobre páginas destruidas.
- `ApplyConfirmedBpm` utiliza SaveService y restaura los valores previos en memoria si guardar falla. `manualBpm=true` protege tanto el ajuste tecleado como el marcado; `bpmSource` distingue sus orígenes.

La cancelación conserva las limitaciones del cargador existente: una operación nativa de decodificación ya iniciada puede terminar antes de liberar sus recursos. No se afirma cancelación instantánea de todo codec.

## Evidencia

[Prueba Windows de interfaz](../TestResults/Phase092/StandaloneAccepted/RhythmUI.txt): 26 comprobaciones correctas, incluyendo eventos de puntero uGUI, teclado virtual New Input System, cadencia real de 134 BPM, mitad/doble, cancelar, confirmar, JSON nuevo, preview, limpieza, alternativas actualizadas, generación y MusicConductor.

[Reapertura](../TestResults/Phase092/StandaloneAccepted/Reopen.txt): 6 comprobaciones en otro proceso; BPM marcado, origen, recomendación v2, accesibilidad y valor editado persisten. Preview no arranca por sí sola.

[Captura 1080p](../TestResults/Phase092/StandaloneAccepted/Edit_1920.png), [medición](../TestResults/Phase092/StandaloneAccepted/Tap_1920.png), [captura 720p](../TestResults/Phase092/StandaloneAccepted/Edit_1280.png): revisadas; botones dentro de pantalla y sin superposiciones en esas configuraciones. Son interfaces provisionales, no el diseño final.

El banco puro también prueba timestamps exactos y con ±15 ms en 90/110/120/134/137/145/180 BPM, toques accidentales e inactividad. El test automatizado no sustituye probar el oído, el ratón físico y la mezcla de SFX en el equipo del autor.