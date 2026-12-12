Actualización vigente: [09.2c](README_PHASE_092C.md). Tap inicia la escucha automáticamente y detiene su audio al salir; Volver conserva el contexto. Las instrucciones anteriores de escucha previa o Escape al menú se conservan debajo como historial.

# Beatsprint — flujo de juego (Fase 08)

Actualización 08.1: el acceso Tutorial pasa a **FIRST FLOW**, continuo y con tres etapas. Free admite MP3/WAV/OGG/FLAC y su interfaz se llama Mi música. Datos internos y previews Legacy quedan en opciones avanzadas/desarrollo; el HUD del jugador se separa del diagnóstico. Véase [README_PHASE_081.md](README_PHASE_081.md). La descripción de cuatro lecciones más abajo documenta la estructura histórica conservada como recursos de desarrollo.

Abre `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity` y pulsa Play. Es la primera escena de Build Settings. `Beatsprint_Game` es el contenedor compartido de gameplay; no hace falta abrir los prototipos manualmente.

Flujo: título → menú → Tutorial / Legacy / Practice / Free / Customize / Opciones / Créditos. Escape vuelve al menú dentro de sus páginas; en partida abre la pausa. Los botones usan uGUI y el New Input System, con navegación de teclado y ratón. El mando usa la navegación UI predeterminada; no se ha certificado todo el juego con mando.

`GameFlowController` conserva exclusivamente el contexto entre escenas. `LevelLaunchContext` distingue modo, seed, canción, receta y carácter provisional. `ParkourSession`, `MusicConductor` y los controladores existentes siguen siendo las autoridades de partida, música y movimiento. `GameLevelBootstrap` construye el mundo y enlaza sus sistemas antes del countdown de tres segundos. No introduce auto-run.

Controles: WASD, ratón, Shift para sprint, Espacio para salto libre, C/Ctrl para slide/crouch, E para cables, Escape pausa y R tras victoria/Game Over para reinicio completo. Las indicaciones contextuales explican la maniobra del módulo. PERFECT/GOOD, SFX, checkpoints, Music Deadline y visualizadores se reutilizan.

Hay cuatro lecciones encadenadas: movimiento/NOVAS; slide/rampas/bordes; paredes/impulsos; cables/persecución/deadline. Son secuencias breves de módulos reales, con inicio, meta, reinicio y progreso persistente. Las tres primeras no tienen persecución; la cuarta la introduce. El tutorial no exige acciones al beat.

Practice permite seed, nueva seed, dificultad, extensión estimada y persecución opcional. Free permite WAV local, metadata y BPM manual. Ninguno desbloquea Legacy ni genera moneda gastable. Resultados muestran tiempo activo, intentos, muertes, NOVAS y estilo. Mastered exige victoria, todas las NOVAS y cero muertes en la ejecución. Los rangos de estilo son opcionales y están desactivados hasta definir su diseño definitivo.

Customize ofrece Bunnybot y tintes provisionales comprables. No modifica collider, movimiento ni capacidades. Los modelos definitivos de Blender siguen pendientes. Opciones persiste música/SFX, sensibilidad, resolución, pantalla completa y calidad. Español es el idioma disponible; otras traducciones y escala UI manual están señaladas Soon.

Herramienta idempotente: `Tools → Beatsprint → Phase 08 → Create Game Structure`. Crea las escenas nuevas sólo si faltan. No guarda ni sobrescribe los cuatro prototipos protegidos. Los datos editables están en `Assets/_Beatsprint/GameData` y `Assets/_Beatsprint/Resources/GameContent.asset`.

## Extensión 08.2
Free incorpora Canciones/Playlists, búsqueda/orden, carpetas, BPM automático y datos ZIP. Una sesión de playlist avanza únicamente tras resultados. FIRST FLOW usa explicaciones con pausa sincronizada y acciones verificadas; la meta comprueba las habilidades pendientes. [Flujo actualizado](README_PHASE_082.md).
