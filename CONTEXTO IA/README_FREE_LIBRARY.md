Actualización vigente: [Fase 09.3](README_PHASE_093.md). Biblioteca con scroll reciclado; cola incremental independiente de Busy; metadata validada y ritmo diferido; extensión aditiva del esquema 3. El contenido anterior se conserva como historial.

Actualización 09.3b: [políticas y estado vigente](README_PHASE_093B.md). Se conserva debajo el informe histórico de esta fase; las pruebas y límites nuevos se documentan por separado.

Actualización vigente: [09.2c](README_PHASE_092C.md). Tap inicia la escucha automáticamente y detiene su audio al salir; Volver conserva el contexto. Las instrucciones anteriores de escucha previa o Escape al menú se conservan debajo como historial.

# Actualización 09.2

Editar canción incorpora vista previa, [BPM recomendado v2](README_BPM_DETECTION.md) separado del valor aplicado y [Tap BPM](README_TAP_BPM.md). Reanalizar preserva correcciones manuales/marcadas; confirmar otro BPM invalida solo la referencia de recorrido dependiente. Los formatos y políticas de biblioteca siguientes se conservan.

# Biblioteca Free

La biblioteca separa **Canciones** y **Playlists**. Canciones permite añadir archivos, importar una carpeta, buscar por título/artista y ordenar por título, artista, BPM o incorporación. La lista tiene páginas de cinco entradas y un panel de detalle con metadata, duración, ritmo, estadísticas, edición, nuevo recorrido y eliminación.

La importación de carpetas trabaja en una tarea de descubrimiento y procesa una canción a la vez mediante el cargador existente. No sigue junctions ni enlaces simbólicos; limita el descubrimiento a 5000 archivos y 10000 carpetas. Informa encontrados, añadidos, duplicados y fallidos. Cancelar conserva lo importado hasta ese momento. Los duplicados se identifican por hash del archivo y no sobrescriben correcciones manuales.

Se mantienen WAV PCM, MP3, Ogg Vorbis y FLAC. WAV usa el lector PCM existente; MPEG/Vorbis utilizan Unity y FLAC el decodificador CSCore ya incorporado. Los clips se cargan bajo demanda y se liberan al cambiar de canción o salir. Los límites anteriores siguen vigentes: mono/estéreo, 8–192 kHz, hasta 900 s y 128 MiB por PCM decodificado; la memoria máxima del proceso puede ser mayor durante una conversión. No se incorporan M4A/AAC.

**Editar canción** conserva título, artista, BPM y offset. **Localizar archivo** repara una referencia perdida. La seed permanece en Opciones avanzadas. Jugar ejecuta análisis y generación reales antes del countdown; repetir conserva una receta compatible. Free sigue usando la extensión estimada limitada a 180 s del flujo anterior: no promete cubrir todo el audio de una canción larga ni ajustar la velocidad musical al progreso.

## Paquetes ZIP

**Datos ZIP** permite exportar solo biblioteca/configuraciones o seleccionar canciones para incluir. El aviso recuerda que debes tener derecho a distribuir esos archivos. Exportar metadata no incluye rutas absolutas locales ni copia audio implícitamente. Se incluyen playlists, BPM manual/detectado, offsets, IDs, opciones y recetas disponibles.

Al importar eliges conservar tus opciones o restaurarlas. La biblioteca se combina por contenido y las referencias de playlist se remapean por ID. Conflictos no sobrescriben registros locales; las canciones sin audio quedan disponibles para localizar el archivo. Las playlists no dependen del nombre de sus canciones.

El manifiesto tiene versión propia. Se rechazan rutas absolutas, `..`, separadores alternativos, entradas duplicadas, symlinks, versiones desconocidas y datos inválidos. Límites: 10001 entradas, 256 MiB por entrada, 2 GiB en total, manifiesto de 8 MiB, 5000 canciones y 1000 playlists. Las recetas tienen límites estructurales, hash y validación del generador antes de aceptarse. La extracción se limita a un subdirectorio propio del guardado y no sobrescribe archivos existentes. Un fallo restaura metadata y elimina únicamente archivos creados por esa importación.

Los paquetes no son un formato de editor de niveles ni autorizan ejecutar código. No se borran originales ni se suben archivos. La importación/exportación usa tareas para conservar la interfaz responsive; la compresión de ZIP no tiene cancelación a mitad de escritura.

Consulta [BPM](README_AUTO_BPM.md), [playlists](README_PLAYLISTS.md) y [formato de audio previo](README_AUDIO_FORMAT_SUPPORT.md). Los informes standalone registran los formatos probados realmente. El padding/duración que entrega el decodificador nativo puede variar entre formatos; el reloj usa el AudioClip preparado.

El selector de carpetas Windows fue ejecutado en el Player: reserva buffer Unicode, mantiene COM en un hilo STA y devuelve la carpeta elegida. El importador posterior sigue en tareas/corutinas. No se utiliza un puntero entre procesos para seleccionar la carpeta.
