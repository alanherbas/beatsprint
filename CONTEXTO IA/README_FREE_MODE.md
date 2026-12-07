# Free / Mi música — Fase 08.1

Mi música → Añadir canción → seleccionar MP3, WAV, OGG o FLAC → revisar título, artista y BPM → Guardar canción → Jugar.

La biblioteca muestra duración y BPM, y utiliza portada compatible o placeholder. Puedes editar metadata, localizar un archivo movido o pedir un nuevo recorrido con confirmación. Seed y offset están en Opciones avanzadas y sus campos no pierden lo escrito al desplegarse.

El análisis y la generación siguen siendo reales; Jugar los prepara con mensajes y progreso. Reintentar no regenera, y volver a jugar conserva la receta compatible. Un archivo añadido dos veces por hash reutiliza su entrada.

El audio permanece local y no se incorpora al repositorio. El PCM derivado se guarda en una caché acotada y los clips temporales se liberan al salir. Practice y Free no conceden moneda Legacy ni desbloqueos oficiales.

[Formatos, decodificación, límites y licencias](README_AUDIO_FORMAT_SUPPORT.md).
[Flujo y pruebas standalone](README_PHASE_081.md).

Actualización 08.2: [BPM automático](README_AUTO_BPM.md), [playlists](README_PLAYLISTS.md) y [biblioteca por carpetas/ZIP](README_FREE_LIBRARY.md) amplían este flujo. M4A/AAC siguen fuera de soporte. La extensión inicial del recorrido continúa limitada a 180 segundos estimados; no se promete cubrir íntegramente cualquier canción larga.
