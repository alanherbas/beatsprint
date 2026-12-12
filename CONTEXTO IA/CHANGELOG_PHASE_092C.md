# CHANGELOG técnico — 09.2c

2026-12-08

- Tap inicia preview automáticamente, simplifica textos y captura foco/modal.
- Cancelar/aplicar/cerrar y ciclo de vida detienen audio; tokens y propietarios impiden callbacks tardíos.
- Nuevo PreviewAudioLoader separa escucha, análisis y gameplay; fragmentos PCM/FLAC acotados y fallback nativo streaming MP3/OGG.
- Identidad persistente de preview por tamaño/fecha/hash, metadata existente reutilizada y decode PCM sin clip para BPM.
- Instrumentación de tiempos por pipeline, fuera de la UI del jugador.
- Retornos contextuales de biblioteca/playlists/ZIP; restauración de filtro, página, selección y foco. Confirmación de compra vuelve a Personalizar antes del menú.
- Harnesses de Editor y Windows aislados, comparaciones de latencia, reapertura y regresión anterior.
- Sin modificaciones de esquema JSON, algoritmo BPM/Tap, recetas ni geometría/física.

Inventario y evidencia: [reporte de fase](README_PHASE_092C.md). Los cambios anteriores del working tree permanecen preservados; el respaldo es `Backups/Phase092c_Before`.