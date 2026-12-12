# Validación geométrica — Fase 09.1

Se conserva `ParkourGraphValidator` y sus certificados separados de victoria y todas las NOVAS. `ParkourVerticalValidation` añade comprobaciones para recetas v4; no desactiva controles antiguos.

- Conectividad, entrada/salida, progresión, ramas reunidas y grafo acíclico.
- Apoyo, altura, pendientes, cápsula de pie/agachada y margen de aterrizaje.
- Trayectorias con parámetros capturados del motor y comprobación del extremo balístico.
- Inicio del salto sobre superficie con margen de cápsula.
- SAT de cajas orientadas para volúmenes no adyacentes, incluyendo distintas alturas.
- Techos sin intersección volumétrica con otros sólidos.
- Slide obligatorio con clearance válido y techo visible superior al alcance trivial del salto.
- NOVAS fuera del interior de sólidos y sobre un witness continuo de recogida.
- Presupuesto de canción + gracia y simulación aproximada de persecución.

Las uniones de suelos adyacentes, las piezas de curvas y algunos empalmes internos de rampas comparten una costura constructiva. No se consideran intersecciones mortales por el hecho de compartir apoyo. Una modificación arbitraria de prefabs requiere volver a validar y ejecutar física real.

El planner conserva sus límites: 20 candidatos por módulo y `maximumAttempts` para la receta; revierte todos los datos de un candidato fallido antes de probar otro. Los fallos no producen un recorrido a medio construir. Los reintentos de partida jamás regeneran.

`ParkourGraphRoute` restringe la búsqueda a aristas incidentes y usa una ventana local menor en v4 para no confundir niveles cercanos. El soporte físico se consulta antes de una muerte por persecución. No se persigue por distancia euclidiana entre dos plataformas vecinas del mundo.

## Límites

La cápsula y los arcos se muestrean; no son un teorema de PhysX ni de habilidad humana. No se certifica que cualquier velocidad de sprint, salto adelantado o trayectoria improvisada resulte segura. La colisión real de cámara sigue a cargo de ParkourOrbitCamera; el recorrido no garantiza cualquier orientación de cámara en cualquier hueco. Las rutas inversas solo se ofrecen donde existe geometría/mecánica declarada.

Evidencias: [módulos aislados](../TestResults/Phase091/Modules.csv), [lote de recorridos](../TestResults/Phase091/Seeds.csv), [prueba física del showcase](../TestResults/Phase091/FullCoursePlay.txt). Consultar el informe de fase para distinguir pruebas realizadas y pendientes.

## Presión v4 y pisos superpuestos

Además de la simulación anterior, `ParkourRunPressurePlanning` comprueba ambos witnesses con un modelo del crucero entre carrera y sprint, aceleración/deceleración y ayudas agotables por maniobra. Blend y presupuesto se guardan en el snapshot; GameFlow los copia de la configuración real de la partida. Se asume una ejecución competente con sprint en tramos transitables y velocidad de salto capturada del motor. Sigue siendo una estimación, no un piloto humano garantizado.

La aproximación a una maniobra necesita movimiento y cercanía al conector. Quedarse quieto no habilita esa ayuda; repetir saltos sobre la misma arista no recarga su presupuesto. Los estados se reinician según la política existente de reintento/checkpoint, con sus tiempos musicales coherentes.

Al caer sobre un piso certificado anterior, la proyección puede volver hacia atrás al apoyo real; no puede usar esta recuperación para adelantar progreso. La frontera de persecución sigue siendo monotónica. Esto evita conservar progreso alto e invulnerabilidad al aterrizar en una planta inferior.