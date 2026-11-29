# Fase 07.1 — prueba manual de Music Deadline

No hace falta esperar toda la canción ni dejarse alcanzar por la barrera.

1. Abrir `Parkour_Procedural` y entrar en Play.
2. Abrir **Tools → Beatsprint → Phase 07.1 → Music Deadline Harness**.

   Si el cursor está capturado, pulsar ESC primero para pausar y acceder al menú; Prepare reanuda la sesión para el ensayo.
3. Dejar Seconds Before Song End=3 y pulsar **Prepare: near EOF + before real finish + chase OFF**.
4. La herramienta coloca al personaje siete metros antes de la meta física, usa la canción real cerca de su final y ejecuta el countdown normal. La barrera se desactiva sólo en una copia de configuración en memoria.
5. Quedarse quieto: al terminar el clip aparece la gracia de cinco segundos y luego GAME OVER / MUSIC TIME EXPIRED. No se repite la canción.
6. Repetir Prepare y, durante gracia, avanzar a la meta: debe ganar. La llegada usa el trigger y el árbitro reales, no un botón que finja victoria.
7. Repetir y pausar con ESC o el botón Pause/Resume: el tiempo musical y la gracia quedan congelados.
8. Tras GameOver pulsar **R**: inicio real del nivel, cero progreso/NOVAS/estilo, misma seed y countdown de tres segundos. El harness no vuelve a mandar al final automáticamente.
9. Salir de Play descarta el fixture y devuelve la dificultad/configuración originales. No guardar cambios durante el test.

Corrección de restauración: el próximo reinicio o respawn también devuelve automáticamente los ajustes originales de Chase Zone. R tras GameOver ya no deja la barrera desactivada para la nueva partida. Para repetir el ensayo sin barrera, volver a pulsar Prepare.

La herramienta no edita el WAV ni su velocidad, no guarda la escena y no modifica el perfil de producción. Se puede usar el botón Restart From Beginning como equivalente de la API del reinicio real; R sigue disponible en GameOver.

## Checkpoints durante gracia

Muerte normal antes del final mantiene la política de checkpoint. Si se muere durante gracia, `ParkourSession` guarda un mínimo de tiempo de reintento: restaurar una posición anterior no puede rebobinar la canción ni otorgar una gracia nueva. El countdown de respawn no consume tiempo musical, pero la próxima fase activa continúa desde al menos el instante de la muerte. Reinicio completo limpia este mínimo.

El límite exacto conserva tolerancia numérica de 1e-7 s; +1 ms no admite victoria. Una llegada registrada a tiempo se arbitra antes de un timeout del mismo frame. Pausa, Stop manual, clip inválido y reinicio siguen las reglas de [Music Deadline](README_MUSIC_DEADLINE.md).

Automatización: `MusicDeadlinePlayChecks.Batch` procesa un clip sintético silencioso con los sistemas reales. Resultados anteriores están en Phase07; resultados reejecutados para esta fase se guardan en Phase071. La comprobación visual humana con este harness queda a cargo del usuario; no se declara completada por proporcionar la herramienta.
