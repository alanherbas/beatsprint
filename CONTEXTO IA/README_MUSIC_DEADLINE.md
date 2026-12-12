# Fase 07 — Music Deadline

Actualización 09.3b: [políticas y estado vigente](README_PHASE_093B.md). Se conserva debajo el informe histórico de esta fase; las pruebas y límites nuevos se documentan por separado.

Actualización 07.1: las muertes durante gracia conservan un mínimo de tiempo musical para no rebobinar y regalar una gracia nueva. Se añade un harness de desarrollo que usa la canción real cerca del final, sin barrera sólo durante el test. Ver [pasos de prueba](README_DEADLINE_TESTING.md).

`Parkour_Procedural` conserva WASD libre. `MusicDeadlineController` arbitra el final de partida sobre `BeatClock.MusicTime`, tiempo relativo al archivo calculado desde DSP. No añade un reloj ni consume los tres segundos de preparación.

## Política

- Waiting → MusicPlaying al iniciar reproducción y controles.
- Al terminar naturalmente el clip: GracePeriod, cinco segundos adicionales. El reloj lógico continúa; el audio no vuelve a reproducirse. Física, persecución y recolección continúan.
- Una llegada válida produce Victory; agotar el límite produce GameOver, causa `MUSIC TIME EXPIRED`.
- GameOver bloquea movimiento, recolección y recuperación desde checkpoint. **R** reinicia desde el comienzo, misma receta/seed, NOVAS y estilo reiniciados, countdown de tres segundos.
- Muerte física/persecución mantiene el checkpoint y su tiempo musical guardado. Con deadline activo, la preferencia antigua RestartSong no puede regalar una canción nueva en cada checkpoint.
- Pausa congela música y gracia. La preparación DSP al reanudar no se interpreta como Stop.
- Stop manual durante reproducción produce `MUSIC PLAYBACK STOPPED`; clip inválido produce `MUSIC SOURCE INVALID`. El deadline no se desactiva silenciosamente.
- No existe menú principal: se ofrece R, sin botón de retorno ficticio.

`ParkourSession` sigue siendo la única autoridad de partida. Recibe peticiones de llegada/muerte; el árbitro las resuelve en LateUpdate. La llegada registrada antes de la muerte en el mismo frame gana si su tiempo no excede el límite. Empate temporal favorece llegada. Se acepta el límite exacto con tolerancia numérica de 0.0000001 s; +1 ms se rechaza. Una llegada posterior no gana por el orden de Update. Deshabilitar/cambiar escena descarta peticiones pendientes.

## Inspector y generación

En la sesión: Enable Music Deadline, Grace Period Seconds (5), Show Music Time Remaining, Allow Finish During Grace Period, Full Restart On Timeout. Desactivar la victoria durante gracia hace que el límite sea el final del clip. Desactivar FullRestartOnTimeout no habilita checkpoints: R sigue siendo reinicio completo.

Antes de generar, configurar `ParkourWorldConfig`: Enable Music Deadline, Deadline Grace Seconds, Skill Profile y Deadline Reserve Seconds. Si cambia la duración musical o el presupuesto tras hornear, regenerar explícitamente. No editar JSON ni assets de recetas históricos.

`ParkourTimePlanning` estima cada testigo de ruta: caminar/crouch con velocidad conservadora, distancias de desvíos de NOVAS, tiempos de vuelo, climb, pads, paredes, cable y márgenes de entrada. Skilled=1, Normal=1.1, Beginner=1.25, más reserva por defecto de 5 s. Se usa el mayor entre estimación del testigo y planificación conservadora. Se certifican por separado finalización y todas las NOVAS. Recetas demasiado largas reducen duración objetivo en intentos deterministas acotados; no se acelera música ni personaje.

Son estimaciones de una ejecución competente, no garantías de habilidad humana. No se fuerza llegada en el último beat.

## Evidencia

`TestResults/Phase07/DeadlinePlay.txt`: Play real con clip sintético silencioso, EOF natural, gracia real de 5 s, pausa/reanudación, timeout, bloqueo de colección, recuperación física desde checkpoint, reinicio total y prioridad de llegada. Los casos de llegada límite son fixtures de eventos/API; la llegada física está probada por separado en el recorrido continuo. No se modificó freak_it.wav.
