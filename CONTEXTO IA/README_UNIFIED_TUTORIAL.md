# FIRST FLOW — tutorial continuo

La entrada principal es FIRST FLOW, un único recorrido con tres etapas. Las cuatro lecciones anteriores y sus assets se conservan como recursos de desarrollo. No hay selección de lecciones entre etapas.

1. Movimiento: WASD, cámara, sprint, saltos y NOVAS; suelo ancho y curvas sencillas.
2. Parkour: rampas, slide, bordes, climb, paredes, wall-jump e impulsores introducidos mediante secuencias repetibles.
3. Desafío: cables, checkpoints, persecución gradual, límite musical y precisión opcional PERFECT/GOOD.

`GameData/FirstFlow.asset` contiene los módulos y los límites de etapa. El generador de geometría, perfiles físicos y validador existentes construyen la receta. No se añade otro motor ni otro reloj. El plan actual tiene 60 módulos y 16 checkpoints. El objetivo de primera partida es aproximadamente 4–6 minutos; el informe distingue la estimación conservadora del planificador y el tiempo del agente automatizado. No se atribuyen al jugador humano tiempos no medidos.

## Ayudas y seguridad

Las ayudas duran unos segundos, dependen del módulo y se ocultan tras acciones pertinentes. Reaparecen de forma controlada tras reintentar. La ayuda contextual se puede desactivar en Accesibilidad. Los efectos no bloquean controles y no se exige pulsar en beat.

La barrera está desactivada en las etapas 1 y 2. En la tercera se coloca con margen inicial de 35 metros y usa un balance de tutorial más permisivo. Durante muerte, pausa y countdown conserva las políticas de partida. Los checkpoints permiten reintentar sin repetir el recorrido completo.

## Persistencia y migración

El payload del guardado pasa a esquema 2. Los registros y compras antiguos no se borran. Tutorial 4 antiguo completado marca First Flow completado; Tutorial 3 permite continuar en etapa 3; Tutorial 1 o 2 permite continuar en etapa 2. Los créditos de NOVAS de las lecciones antiguas se suman al máximo ya acreditado para evitar duplicar recompensas al migrar.

Entre etapas se conserva progreso y colección. Continuar desde otra sesión restaura un checkpoint seguro de la etapa y las NOVAS guardadas; se considera continuación y no concede Mastered de una ejecución limpia. Reiniciar desde el comienzo restaura una ejecución completa. Los reintentos normales dentro de la partida siguen usando los snapshots de checkpoints existentes. Ganar desbloquea Legacy y permite repetir First Flow.

## Música del aprendizaje

La canción de desarrollo puede repetirse durante el tutorial, con una ventana musical suficiente para el presupuesto conservador de aprendizaje. El tiempo sigue procediendo del reloj DSP, no del progreso del jugador. Al agotar esa ventana se aplican los cinco segundos de gracia reales. Esta política especial de aprendizaje no cambia el deadline ni repite la canción en Legacy, Practice o Free. El archivo musical original permanece intacto.

`TutorialMusic` prepara una copia temporal hasta el último compás completo para no perder la fase al repetir. La duración del bucle y su seek se calculan con `samples / frequency`, no con la longitud redondeada de AudioClip. El archivo y el asset originales no se alteran. Se libera la copia al salir; los perfiles de análisis compartidos no se destruyen. La ventana conservadora del plan actual es de unos 553.4 s, más amplia que el tiempo objetivo de aprendizaje para admitir pausas y reintentos. El contador se presenta al introducir el desafío final.

La prueba física automatizada de la geometría recorrió 1181.6 m, 60 módulos y 16 checkpoints, con 288/288 NOVAS, cero muertes y cero errores. El agente usó sprint y completó el recorrido en aproximadamente 200 s; eso no equivale al tiempo de un principiante. La estimación conservadora del planificador es 395.5 s y queda pendiente afinar el objetivo de 4–6 minutos con primeras partidas humanas. La verificación del bucle alineado posterior se realiza separadamente en standalone.

`Tools → Beatsprint → Phase 08.1 → Configure First Flow` configura el asset de forma idempotente y comprueba geometría, capacidades, NOVAS y presupuesto. No sobrescribe los prototipos protegidos.

## Enseñanza activa 08.2
Se conserva esta geometría. [TutorialPopup y TutorialStep](README_TUTORIAL_POPUPS.md) añaden explicaciones con diagramas, pausa musical coherente y comprobación de acciones. La etapa ya no se da por aprendida solamente al cruzar un módulo. Repetir desde el comienzo vuelve a presentar las lecciones; continuar honra lo aprendido. Los tiempos físicos y pruebas descritos arriba pertenecen a 08.1; la lectura adicional requiere validación humana del nuevo tiempo total.
