# Changelog técnico — 09.4 (09/12/2026)

- Cola persistente: retirada la suspensión por preparación, preview, gameplay, pausa y resultados; conservado gate explícito para ZIP. Pendientes incluyen análisis diferido; finalización limpia su identificador de trabajo.
- Trabajo de importación: presupuesto pequeño también durante countdown/pausa/resultados, sin búsqueda de sesión por frame; cancelación/staging/commit y preferencias manuales existentes preservados.
- Mi música: progreso compacto limitado a la biblioteca y sus subpantallas; completar cambia Cancelar por Cerrar; ninguna canción pendiente se habilita prematuramente.
- Menú: modelo de selección persistente desacoplado, cuatro tarjetas, Jugar único, retrato provisional y acciones secundarias. Historial con identidad de pantalla para no duplicar Volver tras cancelar.
- Tutorial: solo cambia el nombre visible; se conservan IDs, pop-ups, recorrido y progreso.
- Pausa: reutilización de opciones, prioridad de foco e instrucciones; regresar a pausa y continuar conservan el control de cámara.
- HUD: progreso real de jugador/frontera, NOVAS/tiempo/STYLE y checkpoint temporal; diagnósticos fuera del HUD público. Sin cuadrado de aviso en el suelo del modo principal.
- Tirolinas: cable/extremos visuales más claros, prompts vinculados al alcance real y decoraciones sin colliders activos; ninguna modificación de trayectoria o velocidad.
- Demo: define de compilación separado; Legacy 01 usa freak_it provisional, 02–15 Próximamente incluso después de ganar. Sin migración del guardado ni alteración de la progresión normal.
- QA: reforzado el dispositivo sintético del fixture histórico; no se alteró ParkourInput ni el motor. Nuevas suites/perfiles, capturas a dos resoluciones y revisión de logs.

Resultados: **84 demo, 129 normal, 7 reapertura y 30 Editor**, todos aprobados en las ejecuciones finales. Límites, evidencia y aceptación humana pendiente: [README_PHASE_094.md](README_PHASE_094.md). Inventario exacto: [TaskFiles.txt](../TestResults/Phase094/TaskFiles.txt).

Sin commit/push automático, ruleta final, distribución 09.5, canciones personales empaquetadas ni modificación del GDD.
