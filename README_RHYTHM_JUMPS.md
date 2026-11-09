> Actualización vigente: despegues en beats enteros, medios y cuartos; un beat de vuelo conservando la fase. Consulta [README_QUARTER_BEAT_FLOW.md](README_QUARTER_BEAT_FLOW.md). Las reglas anteriores de esta guía quedan como historial.

> Regla vigente: despegue y aterrizaje en beats completos, con salto repetido por beat. La explicación anterior de despegue libre/octavos queda como historial. Consulta [README_BEAT_OVERDRIVE.md](README_BEAT_OVERDRIVE.md).

> Actualización vigente: la Fase 03.4 unifica vuelos normales, usa octavos de beat, elimina W y cambia el countdown a tres segundos. Consulta [README_FLOW_TUNING.md](README_FLOW_TUNING.md). El texto siguiente documenta el comportamiento histórico anterior.

# Saltos equilibrados: altura minima y aterrizaje musical

## Regla de balance
El salto normal despega inmediatamente. Antes de elegir la subdivision de aterrizaje, calcula el tiempo necesario para alcanzar una altura minima util sin exceder la gravedad ni la velocidad configuradas.
Si la subdivision mas cercana produciria un salto demasiado bajo, utiliza una posterior. No reduce el salto por debajo del minimo para forzar un aterrizaje temprano.

Valores predeterminados en Bunnybot > Runner Motor:
- Minimum Jump Height: 1.2 m sobre el punto de despegue.
- Jump Height: 1.8 m deseados.
- Landing Subdivision: Quarter Beat (1/4); disponibles 1/2 y 1/8.
- Minimum Air Time: 0.15 s adicionales como limite inferior. La proteccion de altura tiene prioridad y exige al menos unos 0.283 s con los ajustes actuales.
- Maximum Jump Gravity: 120 m/s2.
- Maximum Fall Speed: 30 m/s.
- Enable Auto Jump On Hold: true.

Las vallas bajas del generador actual miden 0.65 m; 1.2 m deja margen vertical respecto a ellas. Los bloqueadores altos siguen requiriendo cambiar de carril. Alcanzar esa altura no sustituye el contacto real ni garantiza superar un obstaculo si se pulsa demasiado tarde.

## Ejemplos a 134 BPM
Con Quarter Beat y los limites predeterminados:
- Pulsar en 1.1: despega inmediatamente y aterriza aproximadamente en 1.75, con una altura prevista de unos 1.27 m. Ya no fuerza el salto bajo 1.1 -> 1.5.
- Pulsar en 2.3: despega inmediatamente y aterriza en 3.0, con una altura prevista de unos 1.47 m.
- Mantener desde 1.1: aterrizajes 1.75 -> 2.75 -> 3.75..., sin reposo programado.
- Un toque suelto hace un solo salto; mantener genera las repeticiones.

La altura deseada de 1.8 m se conserva cuando cabe dentro de los limites fisicos. El minimo de 1.2 m se protege en vuelo libre; un techo, muerte o una plataforma elevada pueden interrumpir fisicamente la trayectoria.
Al subir Minimum Jump Height por encima de Jump Height, Inspector eleva tambien la altura deseada. No hay impulsos extra en el aire.

## Como se calcula
MinimumFlightTime(H,g,v) = max(sqrt(8*H/g), 4*H/v).
Se toma el mayor entre ese tiempo y Minimum Air Time ANTES de elegir la subdivision.
El primer aterrizaje usa QuantizedLanding; las repeticiones usan RepeatLanding y mantienen el plazo musical absoluto.
La altura puede variar entre el minimo y la deseada, pero no se convierte en un micro-salto por pulsar a destiempo.
Con el limite predeterminado de gravedad 120 se mantiene un beat por repeticion a 90, 134 y 180 BPM en las pruebas. Si se configura una altura mayor, gravedad menor o velocidad extremadamente baja que lo haga imposible, gana la altura minima y se utilizan mas beats. No se encoge el salto para ocultar esa incompatibilidad.
El limite habitual de duracion de 1.5 s tampoco puede recortar el tiempo fisico necesario para el minimo. En tempos extremos puede prevalecer la seguridad fisica sobre la alineacion exacta.

## Configuracion y controles
Salir de Play, ejecutar Assets > Refresh y esperar compilacion.
Abrir Assets/_Beatsprint/Scenes/Prototype_01.unity y seleccionar Bunnybot > Runner Motor.
Ajustar Minimum Jump Height para futuras trampas. No hace falta reconstruir la escena.
Espacio: toque = salto; mantener = repetir; soltar = no iniciar otro.
A/D, W, S, Escape y R se conservan.
Pausa, muerte, reinicio, final y desactivacion cancelan solicitudes. No hay saltos durante countdown ni doble salto en aire.
El buffer de 0.125 s sigue siendo para una pulsacion aerea poco antes de aterrizar.
Las secciones especiales siguen utilizando SetExtendedJumpSection(true/false); se conserva el salto prolongado sin aumentar la altura mediante impulsos.

## Cambios
- RunnerMotor.cs: Minimum Jump Height, validacion de altura deseada y tiempo fisico previo a elegir aterrizaje.
- JumpFlight.cs: MinimumFlightTime.
- Tools/RhythmJumpTests.cs: altura minima en pulsaciones a destiempo, integracion de trayectorias y regresion de cadencia.
- RhythmJumpPlayValidation.cs: comprobacion de altura observada durante la prueba aislada.
- Esta guia.
Sin cambios a escenas, musica, BPM, prefabs ni otros controles.

## Resultados reales
- Runtime y Editor compilados sin errores con las referencias de Unity 6000.5.5f1.
- 1.800 perfiles: 100 fases de pulsacion por cada combinacion de BPM 90/134/180, subdivision 1/2-1/4-1/8 y gravedad maxima 60/120.
- Todos conservan altura prevista >=1.2 m y <=1.8 m, aterrizaje musical y limites de gravedad/velocidad.
- Integracion del vuelo real de esos perfiles a 120 Hz: pico >=1.2 m con tolerancia de muestreo de 2 mm.
- 54 simulaciones de mantenimiento a 30/60/120 FPS, BPM 90/134/180, tres subdivisiones y offsets 0/0.137: un beat entre repeticiones con valores predeterminados, sin reposo y sin saltos posteriores a soltar.
- Siguen pasando entrada inmediata, un toque/un salto, buffer aereo, cancelacion, rearme, techo y prolongacion especial.
No se ejecuto esta revision en Play Mode. Estas son pruebas de los modulos y compilacion, no una afirmacion de haber jugado el nivel.

Repetir:
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/VerifyRhythmJumps.ps1

Prueba real preparada:
Tools > Beatsprint > Validate Rhythm Jumps in Play Mode
Resultados en Temp/RhythmJumpPlay.result. Crea un entorno temporal con CharacterController y teclado virtual, sin guardar escenas.

## Checklist pendiente en Unity
- Tocar Espacio en distintas fases: no debe haber saltos casi nulos ni espera antes del despegue.
- Mantener diez segundos a 134 BPM: misma cadencia y ausencia de reposo entre aterrizaje y relanzamiento.
- Probar vallas bajas con margen de entrada; observar altura y anchura del obstaculo, no solo el pico del salto.
- Soltar, pausar, morir y reiniciar: comprobar cancelacion.
- Regresion de carriles, sprint, NOVAS, camara, HUD, resultados y audio.

Checkpoint: checkpoint/before-minimum-jump-height; copias en Temp/*before-minimum-height*.
Commit sugerido: fix: guarantee minimum jump height before quantizing landings

