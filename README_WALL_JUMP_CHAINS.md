# Fase 07.1 — cadenas de paredes

La causa anterior era doble: `usedWalls` retenía cada collider hasta aterrizar y `maximumWallsPerFlight=2` impedía un tercer contacto. No era un cooldown del salto normal. Además la búsqueda lateral se orientaba sólo por la dirección deseada relativa a cámara, dificultando el contacto opuesto cuando cambiaba el ratón.

`ParkourAdvancedTraversal` ahora permite A→B→A→B cuando `Enable Alternating Wall Chains` está activo. Cada impulso bloquea la última superficie; se rearma al contactar una pared distinta con normal suficientemente opuesta (producto escalar <=0.2). Un segundo collider coplanar tampoco rearma. La misma pared permanece bloqueada hasta otro contacto válido o aterrizaje. El límite antiguo de dos paredes sólo aplica al modo antiguo desactivando esta opción. No existe un botón de salto infinito.

Se mantienen velocidad mínima, pared explícita `ParkourWallSurface`, ángulo válido, duración máxima de cada wall-run, bloqueo de 0.28 s entre contactos y físicas del salto normal. Una salida por duración/contacto también bloquea esa pared; no se reinicia el wall-run eternamente en la misma superficie. El impulso conserva arriba 8/fuera 5/adelante 6 m/s por defecto.

Detección: usa momento horizontal real y última dirección tangente de pared; la cámara no dicta la continuidad física. Durante wall-run mantiene dirección/contacto y deja mirar atrás. El roll se calcula respecto a la dirección física, suavizado por la cámara existente. Contact Grace=0.12 s tolera pérdidas breves; Detection Assistance=0.12 m amplía el alcance; Jump Buffer=0.12 s permite una pulsación inmediatamente anterior al contacto. No se teletransporta ni mueve PhysicsRoot por animación.

## Configuración

`Assets/_Beatsprint/ParkourProcedural/AdvancedParkourSettings.asset`: Enable Alternating Wall Chains, Wall Contact Grace, Wall Jump Buffer, Wall Detection Assistance, velocidades, impulso y cooldown. Cambiar capacidades exige regenerar con la herramienta de Fase 07.1. El salto libre conserva coyote, buffer y perfiles corto/largo propios.

`WallJumpChain` añade dos paredes largas y un vacío que exige maniobras alternas antes de aterrizar. La receta v3 registra número previsto de impulsos, desplazamiento entre posiciones de contacto, tiempo y extremos. No confundir distancia entre centros de paredes con desplazamiento real entre las cápsulas al tocar cada lado. La validación comprueba tiempo de cruce frente al cooldown, alcance balístico y presupuesto. Sigue siendo una aproximación: las entradas humanas no se prueban matemáticamente.

## Pruebas

Resultados concretos de cadenas y orientación de cámara: `TestResults/Phase071/TraversalPlay.txt`. El circuito automatizado se crea sólo en memoria, lejos del nivel, con dos paredes y distancia configurable. Reposicionar entre casos es preparación de fixture; durante cada cadena se utilizan entradas reales y colisiones del motor. No confundir esta prueba aislada con el recorrido procedural continuo, cuyo informe separado exige cero teletransportes durante la partida.

Práctica manual: **Tools → Beatsprint → Phase 07.1 → Wall Chain Practice**, durante Play. Permite ajustar separación de centros y longitud, con dos paredes autorizadas y plataformas inicial/final. Desactiva barrera/deadline sólo en el fixture en memoria; salir de Play restaura el nivel de producción.
