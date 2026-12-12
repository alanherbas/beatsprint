# Fase 09.3 — Biblioteca e importación progresiva

Actualización 09.3b: [políticas y estado vigente](README_PHASE_093B.md). Se conserva debajo el informe histórico de esta fase; las pruebas y límites nuevos se documentan por separado.

2026-12-08. Proyecto Unity 6000.5.5f1, URP, Windows. GDD vigente leído completo: `GDD/Beatsprint_GDD_Maestro_v2_2026-12-06.docx`, §§11.4, 13.3, 14.1–14.3, 17–20. No se modificó el DOCX. Se conserva la experiencia de preview/Tap y retorno aprobada en 09.2c. No se empezó 09.4 ni 10.

## Requisitos, implementación y evidencia

| Requisito | Implementación real | Evidencia |
|---|---|---|
| Scroll continuo, filas limitadas | RecycledMusicList + MainMenuLibrary | Rueda, scrollbar, drag y foco; 10/100/1000 registros sin música |
| Posición y contexto | MainMenuNavigation, estado por vista y ancla de canción | Volver desde edición; filtro, selección, playlists |
| Cola independiente de UI | MusicImportQueue, MusicImportDiscovery/Processing | Primer archivo visible y uso de otras pantallas durante lote |
| Cancelación y atomicidad | ImportWorkGate, ImportStaging, guardia de SaveService | Enumeración, decoder, BeforeCommit, BPM y guardado cancelado |
| Análisis diferido | DeferredSongTempo + detector/caché v2 existentes | Override manual, recomendación por ID/hash y fuente cambiada |
| Prioridad a juego/preview | Gate cooperativo y lease para ZIP | Preescucha simultánea; partida real con cola pausada y reanudación |
| Persistencia y regresión | Campos opcionales esquema 3; servicios anteriores | Reapertura, JSON antiguo, ZIP, suite de modos/Legacy |

[Resultados definitivos](../TestResults/Phase093/Results.txt), [métricas](../TestResults/Phase093/Performance.md), [inventario de archivos](../TestResults/Phase093/TaskFiles.txt), [protección](../TestResults/Phase093/Protection.txt).

## Auditoría inicial

El lote anterior utilizaba `GameFlowController.Busy` para toda su duración. MainMenuUI vinculaba ese indicador a la interactuabilidad de toda la página; cancelar/navegar y usar otras canciones quedaban limitados. Además, se enumeraba la carpeta entera antes de procesar, se creaba un AudioClip completo y se esperaba BPM antes de publicar. `LocalMusicLibrary.Add` guardaba una entrada antes de completar los demás campos de ImportOne.

La lista era de cinco canciones con Anterior/Siguiente. Playlists, selección múltiple y exportación también paginaban. La nueva fase mantiene la presentación provisional y reemplaza esas listas por scroll; no rediseña los modos.

## Scroll y presentación

`RecycledMusicList` construye un ScrollRect, viewport con Image/RectMask2D, content de altura explícita y scrollbar. Las filas se posicionan manualmente: no se mezclan ContentSizeFitter/LayoutGroup con la virtualización. En Canciones hay **ocho filas físicas** para los tamaños ensayados, independientemente de que existan 10, 100 o 1000 registros.

Rueda, arrastre y barra modifican el mismo content. El handle tiene tamaño mínimo para poder agarrarlo en catálogos largos. Eventos Move de uGUI permiten subir/bajar y pasar entre controles de una fila sin depender de vecinos que ya fueron reciclados. Los botones usan el Input System/event system existente. El foco y la selección de canción son estados distintos: desplazar la lista no carga música ni genera un nivel.

Buscar modifica solo los datos de la lista, sin destruir el input ni su foco. Ordenar conserva el panel y reinicia razonablemente el scroll. Las inserciones en vivo conservan el ID visible superior y su desplazamiento parcial; las actualizaciones de BPM no fuerzan volver al inicio. Editar/Volver conserva el offset y recupera entidades por ID estable, incluso si una operación reconstruyó sus objetos.

Se usa el mismo componente en catálogo de playlists, canciones de una playlist, selección múltiple y selección de audio para ZIP. Se mantienen ↑/↓/Quitar, orden lineal/shuffle y distinción entre quitar pertenencia y eliminar de biblioteca. Los selectores se actualizan al publicarse canciones; no se crean miles de botones. Los datos de la consulta sí existen en memoria: virtualizar filas no significa una base de datos sin coste.

## Cola y límites

El componente `MusicImportQueue` pertenece al GameFlow persistente; cambiar de página/escena no destruye el lote. No ocupa `Busy`. Hay un productor de descubrimiento en Task, buffer de **64 rutas**, hasta **32 solicitudes de carpeta**, máximo **5000 archivos/10000 carpetas por lote**, y una sola cadena pesada por vez (inspección, decoder, validación o BPM). No se siguen reparse points/junctions; un error de carpeta se registra y el resto continúa.

El panel superior muestra archivo/estado, importadas, pendientes, duplicadas y fallidas. No inventa porcentajes. Cancelar importación permanece fuera del CanvasGroup que bloquea operaciones puntuales como preparar una partida. El resumen puede cerrarse y no genera toasts por archivo.

Cada archivo pasa por:

1. Inspección en worker: ruta canónica, SHA-256 cancelable por bloques, metadata básica, tamaño/fecha. Los metadatos nuevos se acotan a 256 caracteres; reimportar no modifica los ya guardados.
2. Duplicados por ruta o hash: se conserva el registro completo, sus ediciones, BPM, estadísticas, playlists y receta. Un cambio de archivo no reemplaza silenciosamente una entrada conocida; la reparación/edición explícita sigue disponible.
3. Decodificación bajo demanda: reutiliza PCM existente o escribe exclusivamente en un job propio bajo `import-staging/{guid}`. WAV conserva su original; MP3/OGG utilizan Unity, FLAC CSCore ya incorporado.
4. Validación completa de muestras en worker, respetando límites previos (mono/estéreo, 8–192 kHz, 1–900 s, 128 MiB de PCM). No se valida solo una cabecera o un fragmento de preview.
5. Punto `BeforeCommit`: vuelve a comprobar cancelación, suspensión e identidad del archivo. Promueve solo PCM completo a la caché y crea el registro con metadata válida y estado de ritmo pendiente.
6. Un único guardado final para la canción nueva; el reemplazo atómico de SaveService puede rechazarse antes de publicar el temporal. Si guardar falla se retira la entrada de memoria. Solo entonces se incrementa la revisión de biblioteca.
7. BPM diferido con el detector v2 y caché por hash/algoritmo. Después se procesa el siguiente archivo. La primera canción puede usarse sin esperar al resto del lote.

La entrada publicada ya tiene audio validado, duración, canales, frecuencia, metadata e identidad. **Ritmo pendiente no significa Listo**: puede escucharse y editarse; Mientras el ritmo está Pending/Deferred, Jugar espera el BPM calculado o una confirmación manual/Tap. Si el detector falla, se conserva la corrección manual y el fallback explícito del flujo individual existente; no se presenta como detección válida. El botón Analizar ritmo permite reactivar un análisis diferido tras cancelar. No se presenta 134 provisional como tempo detectado en la fila.

## Cancelar, cerrar y recuperar

Cancelar corta descubrimiento y pendientes, solicita aborto de requests y detiene cómputo entre puntos seguros. Los writers/lectores se cierran y se elimina solo el job dentro del límite verificado de staging. No se borran archivos de música originales. Un decoder nativo ya iniciado puede tardar en retornar; no se promete interrupción instantánea.

Una canción cuyo audio todavía no pasó el commit no se publica. Una canción que ya se confirmó permanece, aunque su BPM esté en curso: se etiqueta Deferred/Ritmo pendiente, nunca Listo falso. Los temporales cancelados no son entradas válidas. Si llega una cancelación después del reemplazo atómico, esa canción ya está completada y se conserva.

`import-session.pending` es un marcador independiente del JSON del perfil, sin rutas musicales. Tras cierre inesperado se informa que la sesión se interrumpió, se conserva lo confirmado y se limpian jobs huérfanos. Las rutas de carpetas pendientes no se reanudan automáticamente: añadir otra vez la carpeta continúa de forma idempotente gracias a duplicados. El BPM pendiente de entradas válidas puede reanudarse al abrir la aplicación. El test de reapertura simula un job huérfano y el marcador; no pretende ser un ensayo de corte eléctrico real.

## Análisis y concurrencia

El resultado se aplica al ID/hash/ruta que lo originó, comprobando tamaño/fecha. Una canción eliminada o cambiada no recibe un resultado obsoleto. La recomendación automática se puede almacenar, pero no reemplaza BPM manual/Tap ni título/artista editados durante el proceso.

La cola se suspende mientras hay preparación de partida, gameplay/resultados, preview o una operación de biblioteca incompatible. Excepción controlada: al solicitar Siguiente canción desde resultados, puede resolver el BPM pendiente antes de preparar esa partida; el gameplay activo sigue suspendiendo la cola. Gate puro con variables volátiles y cancelación; las tareas esperan sin usar Unity objects/APIs de gameplay. AudioClip/GetData y UnityWebRequest permanecen en main thread. Al volver al menú la cola continúa. Durante ZIP se adquiere una pausa explícita para impedir commits concurrentes con su importación/exportación.

El loader de partida sigue siendo el existente; el modo del loader sin crear clip se reutiliza para importación/análisis. No se cambió el tempo ni se añadió otro reloj. La caché PCM tiene presupuesto suave de 512 MiB y preview 256 MiB; se evicta lo antiguo no fijado, respetando readers activos y rechazando enlaces de raíz en las rutas de limpieza. Los archivos activos/protegidos pueden posponer la reducción: no es una cuota absoluta garantizada.

GameFlowPendingPlayback protege también las llamadas directas y playlists: una entrada con ritmo pendiente no genera un nivel con BPM provisional. La espera es cancelable al navegar. Siguiente conserva la sesión y clip de resultados hasta que la próxima canción esté lista; Reintentar cancela esa espera y restaura la posición de playlist, y las pulsaciones repetidas de Siguiente no saltan pistas.

## Datos y compatibilidad

Esquema de perfil **3**, sin migración destructiva: se añaden campos opcionales `analysisState`, `sourceLength`, `sourceTicks`. Un JSON anterior los omite y sigue siendo legible. Los IDs, BPM, offsets, seed/receta, opciones, economía y playlists no cambian. El envelope/checksum/backup anterior continúa; SaveService incorpora un predicado opcional antes del reemplazo final. El flujo de archivo individual también evita publicar antes de completar sus datos y revierte sus cambios si guardar falla.

Los paquetes ZIP mantienen su versión y validaciones. Los campos adicionales viajan como metadata de canción; no se incluyen clips, PCM o música original por defecto. Los originales del usuario y los perfiles reales no se utilizaron como destinos de prueba.

## Formatos

Se preservan WAV PCM/float, MP3, OGG Vorbis y FLAC. **M4A/AAC no están soportados por este backend**, igual que en 09.2c: no se anunciaron en el selector ni se instaló otro codec. El objetivo del GDD sigue pendiente; esta fase no elimina ese requisito ni finge cumplirlo.

## Verificación y límites

Los informes distinguen Editor, Windows y aceptación humana. Los tests cubren rueda/barra/drag, listas sintéticas, retorno contextual, cancelación durante enumeración/decodificación/pre-commit/BPM, ruta de staging bloqueada, metadata en vivo, override manual, duplicados, Tap durante importación, ZIP, partida real con cola suspendida y reanudación. La regresión anterior se conserva; solo su espera de carpeta se adapta a `Imports.Active` porque el lote ya no usa Busy.

Las mediciones tienen hardware, dataset, framerate, caché y etapas en [Performance.md](../TestResults/Phase093/Performance.md). Los samples de frames son cortos y sobre plataforma inicial, no un benchmark exhaustivo de parkour. El comparador secuencial es una copia aislada del camino real de 09.2c para medir PCM, FFT y guardado, no una simulación de tiempo; se instancia solo con el flag de benchmark.

No se certificaron todos los discos/códecs, miles de audios reales, permisos ACL de todas las combinaciones ni terminación forzada en cada instrucción del filesystem. La enumeración no ordena toda una carpeta gigantesca antes de publicar: el orden de incorporación puede depender del filesystem. Las playlists conservan su orden explícito. La compatibilidad se comprueba con un JSON auténtico del esquema 3 anterior sin los campos nuevos, en un perfil aislado. Las victorias de las suites usan fixtures explícitos de llegada, no recorridos humanos completos.

## Aceptación manual

Build: `Builds/Phase093/ReleaseTest/Beatsprint.exe`; conservar la carpeta completa, sin flags de test.

- Free → Canciones: rueda, arrastre y barra; buscar/ordenar; seleccionar y Editar → Volver manteniendo posición.
- Añadir carpeta con varios archivos: usar la biblioteca mientras aparecen; comprobar estados de ritmo y cancelar conservando completadas.
- Editar título/artista o confirmar BPM manual durante el lote; reimportar sin perder esos datos.
- Abrir Tap mientras importa: escuchar/marcar/cancelar y comprobar que no queda audio oculto.
- Playlists: selección múltiple con scroll, ↑/↓, quitar, editar y volver; probar lineal/shuffle y ZIP.
- Jugar una canción preparada: cola en pausa; Home reanuda. Revisar sensación de FPS durante parkour real y audio en el equipo del autor.
- Cerrar/reabrir durante una importación: confirmar conservación del índice y mensaje de recuperación; reañadir carpeta para pendientes.
- Probar un archivo movido/corrupto y una carpeta con ACL restrictiva. Verificar que los originales siguen en disco.
- Probar Tutorial, Legacy, Practice, Free, NOVAS, Chase y Deadline normalmente. No se marcarán pruebas humanas como aprobadas por automatización.

Sin cambios de física, cámara, geometría, Chase Zone, Deadline, NOVAS ni catálogo Legacy. GDD y escenas preservados por hash. No hay commit/push automático. Commit sugerido: `feat: add virtual music library and cancellable progressive audio imports`.