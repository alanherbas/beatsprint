# Fase 09.2c — experiencia musical, carga y navegación

Fecha: 2026-12-08. Alcance: correcciones sobre 09.2 aprobada. GDD completo leído en `GDD/Beatsprint_GDD_Maestro_v2_2026-12-06.docx`, §§11.4, 13.3–14.3, 15 y 17–20. El DOCX no se modificó. [Solicitud para próxima revisión del autor](GDD_CHANGE_REQUEST_092C.md).

## IMPLEMENTADO

### Tap BPM: una sesión con dueño

Free → Canciones → seleccionar → Editar canción → **Marcar ritmo**. El modal «Marca el ritmo» comienza a escuchar automáticamente. «Pulsa Espacio o haz clic siguiendo la música», resultado visible y «Usar este BPM». Mitad/doble, reiniciar y selección secundaria entre inicio/parte central conservan la accesibilidad sin requerir otro botón para empezar.

El algoritmo `TapTempoEstimator` permanece intacto. Se captura foco, se bloquean los controles de la página inferior mediante CanvasGroup y el modal mantiene sus propios controles activos. La guardia por frame evita duplicar clic/atajo. Solo una confirmación explícita cambia el BPM; cancelar descarta los taps. En canciones existentes, confirmar guarda inmediatamente BPM/procedencia; Guardar canción sigue guardando título/artista/offset. Para una nueva entrada, el BPM queda preparado hasta Guardar canción, igual que antes.

`GameFlowRhythm` usa propietario de edición, generación de petición y CancellationToken por preview. Cerrar, cancelar, aplicar, Escape, cambiar página/escena, desactivar el editor o perder foco detiene la fuente, retira su clip y libera el AudioClip. Pausa de aplicación y destrucción también limpian. Las tareas canceladas no pueden publicar un clip después de salir. Solo se reutiliza una AudioSource de preview; no hay nuevos AudioListeners. La preescucha previa se interrumpe al entrar en Tap y queda detenida al salir: no se restaura ni se reproduce en segundo plano. «Escuchar canción» permite iniciar otra sesión explícitamente.

### Tres caminos separados

- Preview: `PreviewAudioLoader`, sin BPM, MusicAware ni receta. No requiere `Busy` global; el modal continúa disponible durante la preparación.
- BPM: detector v2 ya aprobado, caché anterior conservada y recomendación separada del BPM confirmado. `AudioFileLoader.Load(..., preparePlayback:false)` prepara/valida PCM para reanalizar sin construir otro clip completo.
- Jugar: cargador completo, MusicAware y receta existentes. La música de gameplay continúa bajo MusicConductor. No se cambió el generador ni la política musical.

El preview usa identidad persistente basada en ruta normalizada, tamaño, fecha UTC y hash de contenido calculado cuando cambia esa identidad. Se guarda en `preview-cache`, separado del JSON de progreso. Al editar una canción existente se utiliza su metadata guardada, evitando volver a leer cabeceras por abrir la página. No se modifica el esquema de guardado.

WAV y PCM previamente decodificado: se leen hasta **20 s**, en worker; AudioClip.Create/SetData/Play quedan en el hilo principal. FLAC sin PCM: CSCore decodifica un fragmento acotado, cancelable por bloques, a caché propia con temporal y publicación final; las siguientes escuchas reutilizan ese fragmento. MP3/OGG sin PCM: UnityWebRequest con `streamAudio=true`, sin exportar toda la canción a float WAV para escucharla. Con caché PCM de una importación válida se utiliza el fragmento acotado, evitando el decodificador nativo. Las peticiones nativas se abortan al cancelar.

No se promete que Unity descargue solo los primeros bytes: el fallback espera la petición local completa y el buffering del codec es interno. M4A/AAC continúan sin soporte en este repositorio; la fase no añadió codecs ni paquetes. No se tocó el tempo original.

`AudioPipelineTimings` y `PreviewTimings` son evidencias de desarrollo: lectura/hash, consulta a caché, lectura/decodificación, preparación de clip, BPM, MusicAware y receta. Las cifras no aparecen en la UI normal. Disco/hash, decode y sus transferencias pueden compartir una etapa cuando la API nativa no los separa; no se inventan tiempos internos.

### Volver contextual

`MainMenuNavigation` conserva contexto de biblioteca: búsqueda, orden, página (la lista usa paginación, no ScrollRect), selección, tab y playlist con su página de canciones. Volver/Escape resuelven primero el modal, después la subpantalla y finalmente el menú. Un ID/objeto ya ausente tiene fallback seguro. El foco se devuelve al control previo cuando sigue disponible.

Editar desde una fila de playlist vuelve a esa playlist. Guardar persiste y vuelve al contexto esperado; Volver descarta metadata no guardada. Añadir/renombrar/borrar playlist, selección de canciones, ZIP y sus confirmaciones, opciones y compra de apariencia mantienen retornos locales. Los accesos raíz de Tutorial/Legacy/Practice/Customize/Opciones/Créditos vuelven al menú de forma intencionada. No se cambió Escape de gameplay.

## PROBADO AUTOMÁTICAMENTE

Resultados y cifras definitivas: [Results.txt](../TestResults/Phase092c/Results.txt), [inventario](../TestResults/Phase092c/TaskFiles.txt), [protección](../TestResults/Phase092c/Protection.txt), [latencia](../TestResults/Phase092c/LatencySummary.md).

Windows final: **137/137**, reapertura **4/4**, regresión **129/129** y su reapertura **7/7**, cero errores críticos en los logs revisados. Editor: **115/115** con el adaptador descrito abajo. Build: cero errores y seis advertencias heredadas.

Se realizaron ciclos de abrir/cancelar/reabrir/aplicar, puntero y teclado en Player, metadata descartada/guardada, playlist y ZIP, invalidación por modificación del archivo, fuentes/clips liberados, redetección conservadora, Free real con MusicAware y ruta validada, pausa del reloj y transición a gameplay. Capturas a 1920×1080 y 1280×720. Los audios se silenciaron solo en los harnesses: la build normal conserva audio.

La regresión general Windows utiliza los fixtures existentes de 08.2: WAV/MP3/OGG/FLAC, biblioteca, playlists, ZIP, importación/cancelación, tutorial, 15 entradas Legacy provisionales y resultados. Las victorias Legacy son fixtures de llegada; no equivalen a quince recorridos humanos completos.

La primera simulación del teclado virtual en el Editor no pasó. El harness de Editor se adaptó a eventos de puntero y al comando real de regreso; Space/Escape se verifican en Windows. No se modificó el algoritmo Tap ni la física para hacer pasar esa prueba. Los informes intermedios se conservan separados de los aceptados.

## PENDIENTE DE PRUEBA MANUAL

Build: `Builds/Phase092c/ReleaseTest/Beatsprint.exe` (conservar toda su carpeta). No necesita flags de prueba.

- Free → seleccionar una canción → Editar → Marcar ritmo: debe escuchar sin otro clic.
- Marcar con Espacio y clic; verificar resultado, Mitad/Doble y Usar este BPM. Cerrar/reabrir el ejecutable y comprobar persistencia.
- Probar Cancelar, Escape, Volver, cambio de canción/página y pérdida de foco: no debe quedar música oculta.
- Probar inicio/parte central, volumen y latencia audible real del equipo. La automatización mide fuente preparada/reproduciendo, no el instante acústico de los altavoces.
- Buscar/ordenar, ir a otra página, seleccionar y editar; Volver debe conservar contexto. Repetir desde una playlist; cancelar un título nuevo no debe guardarlo.
- Guardar metadata y comprobar biblioteca; recorrer opciones, personalización, ZIP y modos.
- Jugar normalmente y revisar SFX, ritmo, visualizadores, Chase, Deadline, NOVAS y resultados; la preservación por hashes y fixtures no sustituye la percepción humana.

## NO ABORDADO y límites

Sin ruleta final, HUD nuevo, cambios de parkour, geometría, Chase Zone o Deadline. Sin codec M4A/AAC nuevo, migración JSON, importador general nuevo ni análisis musical distinto. El hash rápido depende de tamaño/fecha; una modificación externa que preserve ambos puede requerir reimportar/forzar regeneración de la caché de preview. No se promete reproducción instantánea, soporte universal, cancelación instantánea de cada operación nativa ni 60 FPS medidos. La caché de fragmentos es bajo demanda; no se precarga el catálogo. No se implementó una política nueva de cuota de disco para esos fragmentos.

No se borraron saves, playlists ni originales; los perfiles de tests son privados e ignorados por Git. No se hizo commit/push ni se comenzó otra fase. Commit sugerido: `fix: streamline Tap BPM previews, reduce audio preparation latency and preserve menu context`.