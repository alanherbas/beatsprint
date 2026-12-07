# Fase 06.1 — slide según pendiente

El slide sigue perteneciendo a `ParkourMotor`. `ParkourSlideDynamics` solo integra su velocidad tangencial: no crea otro controlador, reloj, Rigidbody ni estado de partida. El salto libre, coyote time, buffer, collider y movimiento WASD conservan sus reglas.

## Activación y compatibilidad

`Enable Slope Sliding` está activado en `ParkourProceduralSettings.asset`. El valor predeterminado es false: los assets de los prototipos anteriores conservan el slide original. La herramienta de reconstrucción mantiene la opción activa en el modo procedural; no retoca los parámetros físicos del asset original.

Mantener C/Ctrl inicia el slide al presionar si el personaje está en el suelo y supera el umbral de entrada existente. En plano dura el tiempo original de .65 s. En bajada, mantener la tecla permite prolongarlo hasta 2 s; al salir de la pendiente deja de prolongarse. Al terminar, mantener C sigue agachando. No es un auto-run.

## Modelo

Se obtiene la normal real del SphereCast del suelo. La gravedad tangencial es `ProjectOnPlane(Vector3.down * gravity, groundNormal)`. Su producto escalar con la dirección real de movimiento acelera o frena la velocidad: recorrer la misma rampa en sentido contrario invierte la contribución. No se usa el nombre, rotación local ni orientación global de la rampa.

La fricción frena en m/s². Se elige el perfil plano/bajada/subida según el descenso en la dirección de movimiento, y se multiplica por la fricción del PhysicsMaterial cuando existe (dynamicFriction/.6, limitada a .25–2). Sin material se usa factor 1. El impulso inicial se reparte durante .12 s; no se sustituye la velocidad inicial por 8.5 m/s. En subida se suprime ese impulso positivo.

La integración nunca permite velocidad negativa. Al perder impulso termina el slide y vuelve al movimiento agachado normal si se mantiene C. La dirección responde de forma limitada al input. El CharacterController ejecuta los movimientos en subpasos de hasta 1/120 s y conserva colisiones. Un impacto lateral que detiene físicamente al personaje termina el slide; no acumula fuerza contra una pared.

Salir del suelo termina el slide y deja actuar a la gravedad de caída. El salto desde slide mantiene impulso horizontal dentro del límite, descarta el componente vertical de la velocidad tangente y utiliza exactamente el salto normal. El blend de salida suaviza la desaceleración; no bloquea entradas, coyote time ni jump buffer. No se puede recuperar altura de collider bajo un techo.

## Inspector

En `Assets/_Beatsprint/ParkourProcedural/ParkourProceduralSettings.asset`:

| Parámetro | Valor inicial | Unidad/función |
|---|---:|---|
| Slide Entry Boost | .8 | incremento de velocidad distribuido al entrar |
| Slide Flat Friction | 3.5 | m/s² |
| Slide Downhill Friction | .7 | m/s² |
| Slide Uphill Friction | 5.5 | m/s² |
| Slide Gravity Influence | 1 | factor de la gravedad real del motor |
| Slide Max Speed | 14 | m/s sobre la superficie; límite, no velocidad forzada |
| Slide Minimum Speed | 2 | m/s para continuar deslizando |
| Minimum Slide Speed (existente) | 4 | m/s para iniciar |
| Slide Steering Strength | 1.8 | radianes/s de cambio de dirección |
| Slide Cooldown | 1 | segundos entre inicios, medidos por simulación activa |
| Slide Exit Blend Time | .18 | segundos |
| Slide Duration (existente) | .65 | duración en plano |
| Slide Downhill Maximum Duration | 2 | máximo manteniendo C en bajada |

El cooldown y el límite impiden acumular impulso indefinido por pulsaciones repetidas. Pausa no consume el cooldown; muerte/respawn limpian estados temporales. Ajustar fricciones a cero o impulso al máximo cambia deliberadamente el equilibrio, pero se conserva el límite de velocidad.

## Feedback

Se reutilizan las estelas, cámara y SFX de slide existentes. `SlideFeedback` combina velocidad real y aceleración positiva: amplía moderadamente la estela, añade hasta 1.5° al FOV y modula el SFX hasta +12% de ganancia y +8% de pitch mientras suena. No modifica el volumen/tempo de la canción ni genera sonidos continuos nuevos. En subida la respuesta cae con la velocidad. El comportamiento anterior recibe respuesta adicional cero cuando la opción está desactivada.

## Pruebas reales

`SlopeSlidePlayChecks.Batch`: 17 pruebas con el CharacterController y entradas del Input System sobre geometría aislada, incluyendo las tres direcciones a 30/60/120/144 FPS **simulados mediante captureDeltaTime**. No son benchmarks de renderizado ni un recorrido continuo: se restablece el personaje entre fixtures.

A 60 FPS simulados:

| Superficie | Entrada horizontal | A .16 s | A .5 s |
|---|---:|---:|---:|
| Plano | 6.000 | 6.173 | 5.006 |
| Bajada 20° (+Z) | 5.638 | 7.884 | 10.665 |
| Subida en la misma rampa (-Z) | 5.638 | 3.100 | 2.631 |

La velocidad de subida final corresponde al movimiento agachado después de terminar el slide por falta de impulso. El límite tangencial llegó a 14.000 m/s sin excederlo en la prueba de presión elevada. El spam produjo dos inicios permitidos, respetando el cooldown. Se comprobó giro lateral, un único salto desde slide pese a otra pulsación aérea, y agachado/recuperación de altura bajo un techo de 1.12 m.

Informe completo: `TestResults/Phase061/SlopePlay.txt`. La sensación humana de impulso, cámara y audio sigue requiriendo Play manual.
