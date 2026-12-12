# Audio local — Fase 08.1

Actualización 09.3b: [políticas y estado vigente](README_PHASE_093B.md). Se conserva debajo el informe histórico de esta fase; las pruebas y límites nuevos se documentan por separado.

Free acepta **MP3, WAV PCM/float, Ogg Vorbis y FLAC**. M4A y AAC no se anuncian ni aceptan en esta fase. Los cuatro formatos prioritarios se verifican en Windows con señales originales de 45 segundos: importación desde la UI, metadata, PCM no silencioso, reproducción nativa programada a pitch 1, BPM manual, análisis offline, generación, pausa, reinicio y JSON. Los informes finales distinguen Development y Release Test.

## Decodificación

- WAV: lector por bloques existente, PCM 16/24/32 o float32, mono/estéreo.
- MP3 / OGG: `UnityWebRequestMultimedia.GetAudioClip` sobre un URI **file:// local**; no se sube audio ni se llama a servicios remotos. El resultado se pasa por bloques a una caché PCM.
- FLAC: `CSCore.Codecs.FLAC.FlacFile`, versión 1.2.1.2, biblioteca administrada de 531456 bytes; decodificación en un worker a PCM por bloques. No se incluye CSCore.Ffmpeg ni FFmpeg en el juego.
- `WavePcmSource` sigue alimentando el analizador musical existente para todos los formatos. `MusicConductor` / BeatClock conserva PlayScheduled, reloj DSP, BPM y offset. No se altera el tempo ni el volumen del archivo original.

Referencias primarias: [Unity GetAudioClip](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/networking/unitywebrequestmultimedia/getaudioclip), [CSCore](https://github.com/filoe/cscore), [licencia MS-PL](https://github.com/filoe/cscore/blob/master/license.md). CSCore es una dependencia antigua: su compatibilidad se certifica aquí para Windows x64/Mono, no para IL2CPP, WebGL o móviles. El DLL y la licencia están en `Assets/_Beatsprint/ThirdParty/CSCore`; la licencia se copia a `Licenses/CSCore.txt` junto a cada build y es accesible desde Créditos.

## Uso y límites

Mi música → Añadir canción → escoger archivo → revisar título, artista y BPM → Guardar canción → Jugar. Offset y seed permanecen en Opciones avanzadas. Cambiar su visibilidad conserva los campos ya editados. Nuevo recorrido pide confirmación y conserva recetas anteriores. Duplicados por hash reutilizan la entrada existente. Localizar archivo repara el vínculo conservando ID y configuración.

Metadata básica: ID3v2.3/2.4, Vorbis comments, FLAC comments y RIFF INFO. Sin etiquetas se usa el nombre de archivo y «Artista desconocido». Se pueden editar título/artista. Las portadas JPEG/PNG embebidas compatibles se cargan bajo demanda, con límites de 2 MiB y 2048×2048; otras usan el placeholder. No se promete un lector universal de etiquetas.

Se carga una canción seleccionada, no toda la biblioteca. Límites: mono/estéreo, 8–192 kHz, hasta 900 s y 128 MiB de PCM decodificado por canción. El generador necesita al menos 30 segundos. La extensión jugable inicial sigue limitada a 180 segundos estimados, no a toda canción larga. Se muestran pasos y porcentajes; la decodificación FLAC y el análisis trabajan fuera del hilo principal, mientras AudioClip se rellena en bloques con yields.

La caché derivada está en `persistentDataPath/BeatsprintGameV1/audio-cache`, con un presupuesto aproximado de 512 MiB y eliminación de entradas antiguas. No se borra el original. Los clips temporales se liberan al volver al menú. No se copian canciones del jugador al repositorio.

El selector Windows ofrece los cuatro formatos y Todos los archivos. Se comprueban firma, formato, existencia y permisos; errores esperables muestran mensajes breves. Una corrupción interna no detectada por la firma todavía puede producir un diagnóstico del decodificador; no se oculta una excepción inesperada del código.

FFmpeg sólo se utilizó como herramienta externa para crear fixtures originales de prueba; está fuera de Assets y no se distribuye. Nunca se reprodujeron las pruebas automáticamente por altavoces.

## BPM y biblioteca 08.2
Los mismos cuatro decodificadores alimentan ahora el [detector de tempo offline](README_AUTO_BPM.md). No se agregan codecs ni formatos. La biblioteca permite carpetas y playlists; los informes nuevos distinguen importación, reproducción nativa, análisis, reintento y persistencia: [Fase 08.2](README_PHASE_082.md).
