# Legacy — contenido de desarrollo

Se conservan las 15 entradas, la cuadrícula 3×5 y las configuraciones existentes. Ninguna se anuncia como canción oficial terminada: faltan los títulos/artistas y audios finales definidos por el usuario.

En Editor o Development Build aparece **Probar audio provisional**, con identificación explícita. Utiliza `freak_it.wav` a sus 134 BPM y el perfil autorizado existente. Release normal mantiene Jugar deshabilitado cuando falta audio oficial. El test harness standalone puede solicitar previews explícitos con perfil aislado; no desbloquea contenido en el guardado del jugador.

Cada entrada conserva semilla, duración objetivo, dificultad, conjunto de mecánicas, tema configurable y reglas de persecución/checkpoints. Los primeros niveles tienen módulos básicos; los posteriores incorporan escalada, paredes, impulsores, ramas y combinaciones avanzadas. No se declara que quince semillas equivalgan a quince niveles artísticos terminados.

FIRST FLOW desbloquea Legacy 01. La victoria provisional desbloquea la siguiente prueba provisional y guarda sus mejores datos por separado. No marca victoria oficial ni concede moneda oficial. La incorporación posterior de audio final conserva esa separación.

[Legacy.csv](../TestResults/Phase082/Legacy.csv) contiene un informe individual con seed, módulos, NOVAS, tiempo estimado, margen musical y duración de generación. Se generan dos recetas por entrada para comprobar determinismo. El validador existente mantiene certificados separados de finalización, todas las NOVAS, ramas, geometría y persecución estimada.

Las pruebas standalone adicionales cargan cada entrada, construyen el mundo, verifican sus bindings y guardan una victoria mediante un **fixture de meta explícito** para probar resultados/desbloqueos. Esto no equivale a recorrer físicamente los quince niveles ni a certificar habilidad humana. La prueba manual de todos los recorridos y su identidad musical final sigue pendiente del contenido oficial.

Fase 08.2: las previews guardan además sus NOVAS máximas, intentos y mejor tiempo en su registro `.preview`. La cuadrícula Development consulta esos datos y su Mastered provisional; el registro oficial sigue separado y no concede recompensas oficiales.
