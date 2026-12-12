# Changelog técnico — Fase 09.3

2026-12-08

- ScrollRect y filas recicladas en Canciones, Playlists y selectores; búsqueda sin reconstruir el input, ancla de scroll y foco por ID.
- Cola con productor acotado, un pipeline pesado, progreso real, cancelación y staging propio por canción.
- Audio validado antes de publicar; escritura atómica condicionada y rollback de metadata en archivo individual.
- Espera cancelable de BPM para llamadas Free/playlists; Siguiente conserva resultados y Reintentar cancela la espera sin perder la pista actual.
- BPM diferido, caché versionada existente, protección de override manual, prioridad a juego/preview/ZIP.
- Marcador de sesión interrumpida, recuperación de huérfanos y campos opcionales retrocompatibles del esquema 3.
- Presupuestos suaves de caché y rechazo de enlaces en limpieza propia.
- Pruebas de Editor/Windows, 10/100/1000 entradas sintéticas, corpus de cuatro formatos y mediciones por etapa.

## Detalles para próxima revisión del GDD por el autor

El alcance cumple §§11.4, 13.3 y 14.2. Conviene reflejar las políticas concretas: publicación de audio validado con Ritmo pendiente; Jugar tras ritmo calculado o confirmación manual; cancelación conserva lo confirmado; cola suspendida durante gameplay/resultados y preview, salvo preparación de ritmo solicitada explícitamente para Siguiente desde resultados; al reiniciar se reañade la carpeta para continuar pendientes, sin reimportar completadas. No se cambia diseño de movimiento, progresión ni economía. M4A/AAC permanece pendiente.

El DOCX no se editó. Evidencia y límites: [README_PHASE_093.md](README_PHASE_093.md).