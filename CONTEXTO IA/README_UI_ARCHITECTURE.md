Actualización vigente: [Fase 09.3](README_PHASE_093.md). Biblioteca con scroll reciclado; cola incremental independiente de Busy; metadata validada y ritmo diferido; extensión aditiva del esquema 3. El contenido anterior se conserva como historial.

# Interfaz provisional y puntos de sustitución

La presentación continúa en uGUI/TMP y conserva el New Input System. No se añade una ruleta final, carrusel animado ni arte definitivo.

`MainMenuUI.Navigate(MenuDestination)` sigue siendo la entrada para Tutorial, Legacy, Practice, Free, Customize, Options, Credits y Main. La presentación está separada en parciales: núcleo de navegación, modos, biblioteca, playlists, preferencias y portada. `GameUI` crea componentes visuales provisionales; no contiene generación ni persistencia.

La lógica reutilizable permanece en `GameFlowController`, `ProgressionService`, `SaveService`, `LevelCatalog`, `LevelLaunchContext`, `PlaylistService`, `LibraryOperations` y `LibraryPackageService`. Una ruleta futura puede elegir el mismo `MenuDestination`; un carrusel de personajes puede llamar las mismas compras/equipamientos. No necesita reescribir guardado o gameplay.

La composición actual reserva el lado izquierdo del menú para identidad/personaje y el derecho para selector de modos. Legacy mantiene grid y detalle. Free tiene tabs Canciones/Playlists, búsqueda/orden, panel de detalle y acciones diferenciadas. La biblioteca tiene paginación y controles normales de teclado/ratón; no depende de un menú de desarrollo para mostrar playlists.

La terminología visible utiliza NOVAS, Biblioteca, Playlists, Recorrido, Jugar y Reintentar. BPM está permitido en edición musical. Seed/offset y diagnósticos permanecen en opciones avanzadas o herramientas de desarrollo. El HUD técnico sigue oculto en Release; no se altera el HUD de parkour ni la física.

`TutorialPopup` y sus diagramas pueden sustituirse por prefabs ilustrados sin cambiar las acciones requeridas. La pausa didáctica tiene dueño explícito para evitar abrir a la vez la pausa de juego o consumir Music Deadline.

La validación visual se documenta con capturas del Player en las resoluciones realmente ejecutadas. No se declara accesibilidad completa, gamepad completo ni pruebas humanas de todos los flujos cuando no se realizaron. El reordenado accesible usa botones; drag & drop y acabados finales quedan para otra fase.
