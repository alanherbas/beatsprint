# Interfaz provisional — Fase 08.1

Se mantiene uGUI, la paleta cyan/rosa/lima/blanco y la factoría GameUI. No se ha creado la ruleta final, un carrusel de personajes, arte definitivo ni animación cinematográfica.

`MainMenuUI.Navigate(MenuDestination)` concentra la navegación. Sus vistas parciales construyen widgets; GameFlowController, ProgressionService, SaveService y catálogo conservan la lógica de negocio. Una futura ruleta puede llamar a esa navegación sin modificar generación, guardados o reglas de partida.

- Principal: Jugar destacado y modos con nombres breves.
- First Flow: un acceso, tres etapas descritas, empezar/continuar/repetir.
- Legacy: grid 3×5, bloqueo, NOVAS, rango configurado y Mastered; panel de canción/dificultad/duración. Contenido pendiente se indica discretamente. El preview técnico queda en desarrollo.
- Práctica: dificultad, duración, persecución y Jugar. Seed en Opciones avanzadas.
- Mi música: título, artista, duración, BPM, portada/placeholder y Jugar. Edición separada; offset/seed en avanzado. «Crear recorrido» sustituye la terminología de recetas.
- Personalizar: saldo, precios, confirmación, selección y errores breves.
- Opciones: Audio / Gráficos / Controles / Accesibilidad; reutiliza las preferencias existentes y añade ayuda contextual.
- Créditos: desarrollo/diseño, arte, música pendiente y atribuciones/licencias reales; sin listas de scripts.
- Resultados: tiempo, intentos, muertes, NOVAS, estilo, mejor resultado y Mastered; sin diagnósticos ni fórmulas de rango inventadas.

## HUD

`PlayerGameHud` muestra una fila compacta con NOVAS, progreso, tiempo, presión y estilo; un único juicio PERFECT/GOOD transitorio, countdown y mensajes urgentes. Los paneles antiguos de depuración se desactivan sólo en las escenas nuevas del juego. Los prototipos conservan sus HUD.

F3 alterna el panel técnico **sólo en Development Build/Editor**, oculto inicialmente. En Release Test no habilita datos físicos, seed ni BPM debug. La ayuda de tutorial es temporal y queda en una franja inferior sin tapar la zona central.

La navegación conserva ratón, teclado, Escape y Volver. Antes de destruir una página se limpia la selección para no mantener un InputField enfocado de una página descartada. Se restaura foco en las páginas nuevas, pausa y resultados. Durante carga/análisis se impide modificar la ficha que se está preparando.

Se verifican capturas nuevas a 1920×1080 y a una resolución menor en las builds. Los informes finales explican cualquier limitación; una imagen no sustituye las comprobaciones de avance del juego y logs.
