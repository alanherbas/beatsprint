# Fase 07.1 — tirolinas eléctricas

`ParkourZipline` conserva sus anchors y el controlador existente. `ZiplineDirectionMode.OneWay` sólo ofrece entrada A→B. `Bidirectional` con Allow Return habilitado permite A→B y B→A, mediante `ZiplineEndpoint` en el extremo B. No se permite enganchar desde cualquier punto del cable.

**E** agarra desde el extremo cercano. Espacio/C suelta cuando Allow Early Release está activo. Cada viaje requiere una nueva pulsación y respeta cooldown; al salir se borra la oferta anterior. El retorno utiliza Reverse Speed y dirección inversa para el impulso de salida. Mirar alrededor no cambia el sentido del cable. Música y Chase Zone continúan; el cable no pausa ni reinicia sus relojes.

Inspector: Direction Mode, Forward Speed (antes Travel Speed, migrado mediante FormerlySerializedAs), Reverse Speed=8 m/s, Attach Radius=1.5 m, End Point Interaction Radius=2 m, Allow Return, Cooldown=0.7 s, Minimum Height, anchors y Dismount Zone. Dismount Safety reserva un margen de autoría; la ocupación real y el barrido del CharacterController siguen decidiendo si el cuerpo puede moverse. No se afirma que cualquier cable arbitrario sea seguro.

`ZiplineOneWay` y `ZiplineBidirectional` se añaden al catálogo; `ZiplineCrossing` anterior permanece. Los módulos nuevos tienen apoyos en ambos extremos, corredor despejado y tiempos forward/reverse registrados. El grafo de planificación continúa siendo acíclico: el retorno físico es una opción, no una arista que obligue a visitar un bucle. Todas las NOVAS necesarias están sobre aproximación/llegada; no se obliga a volver desde un punto irreversible. El tiempo de ida cuenta en la ruta de Mastered; un retorno voluntario consume tiempo adicional real.

El validador comprueba corredor, apoyos, ocupación del destino inverso y tiempo mínimo de retorno. El informe `TestResults/Phase071/TraversalPlay.txt` distingue viajes reales por E de la comprobación negativa de OneWay.
