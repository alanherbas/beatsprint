# Solicitud de trazabilidad GDD — 09.2c

2026-12-08. El autor es el único que modifica el DOCX. No se propone cambiar movimiento, economía, progresión, NOVAS ni reglas musicales.

Son correcciones de requisitos existentes (§§11.4, 13.3–14.3, 15, 17–20): preescucha usable, BPM confirmado/manual preservado, carga bajo demanda sin análisis redundante, retorno contextual y limpieza al navegar.

Detalles confirmados por el autor en el prompt 09.2c que conviene incorporar a su próxima revisión:

1. «Marca el ritmo» inicia escucha automáticamente. Espacio/clic y «Usar este BPM»; cancelar no aplica nada.
2. El modal es dueño de su audio. Salir, cambiar escena o perder foco lo detiene. La preescucha previa queda detenida y requiere una nueva acción para escuchar; no hay restauración automática ni fuentes simultáneas.
3. Biblioteca/playlist recupera búsqueda, orden, página, selección y foco al volver de edición. Volver descarta borradores; Guardar persiste.

El límite de 20 s, identidad de caché y token de cancelación son decisiones técnicas de esta implementación, no cambios de diseño del producto. M4A/AAC sigue pendiente del GDD, sin afirmar soporte. No se implementaron ruleta, HUD futuro ni otras fases.

El hash del DOCX se verifica al cerrar esta fase y consta en `TestResults/Phase092c/Protection.txt`.