> Actualización vigente: despegues en beats enteros, medios y cuartos; un beat de vuelo conservando la fase. Consulta [README_QUARTER_BEAT_FLOW.md](README_QUARTER_BEAT_FLOW.md). Las reglas anteriores de esta guía quedan como historial.

> Regla vigente: despegue y aterrizaje en beats completos, con salto repetido por beat. La explicación anterior de despegue libre/octavos queda como historial. Consulta [README_BEAT_OVERDRIVE.md](README_BEAT_OVERDRIVE.md).

# Beatsprint — Fase 03.4: Backdrop y fluidez

Esta fase sustituye las reglas anteriores de trote/W, countdown de cinco segundos y cadencia de un beat completo por repetición. No modifica la ruta, los colliders, los obstáculos, las NOVAS, el seguimiento de cámara ni la lógica de progreso/victoria.

## Fondo real, no solo props

`AeroSky.shader` ahora dibuja tres ondas/ribbons panorámicas grandes, bandas de color, ecos circulares y un gradiente diagonal animado en la esfera del cielo. Se renderiza detrás de la geometría, también en el hemisferio inferior que ve la cámara inclinada. No es un plano colocado delante de Bunnybot ni añade colliders.

`ReactiveSkyBackdrop` reutiliza el material de ejecución del cielo que ya administra VisualThemeController. Recibe MusicTime, Pulse y señal real de los componentes de la fase 03.3. El tiempo absoluto musical mueve las capas; 64 muestras reutilizadas deforman una onda; el pulso varía moderadamente el grosor. No hay otro reloj, otro AudioSource ni materiales por frame. Las paletas existentes cambian los colores del backdrop.

Capas: skybox panorámico al fondo, visualizadores lejanos, paneles intermedios y decoración cercana. Los visualizadores de los seis modos anteriores se conservan. Se añaden 24 burbujas candidatas, 16 visibles inicialmente, usando malla/material compartidos. Los adornos ahora alternan desplazamiento lateral, flotado vertical, órbitas suaves y rotación oscilante con frecuencias distintas. Los movimientos tienen límites de amplitud; no se desplazan indefinidamente hacia la pista.

## Carrera y countdown

En **Bunnybot / Runner Motor**:

- **Base Run Speed = 10 m/s**. Se eliminó la selección de trotSpeed/sprintSpeed y la lectura de W. El valor antiguo de sprint se migra mediante FormerlySerializedAs para conservar los assets.
- **BPM Speed Influence = 0.06**. Fórmula: `base * (1 + influence * clamp((BPM - 134) / 44, -1, 1))`. Valores predeterminados: 9.4 m/s a 90 BPM, 10 a 134 BPM y 10.6 a 180 BPM. El cambio queda limitado incluso en tempos extremos; cero desactiva esta influencia.

En **Prototype Run / Countdown Seconds = 3**. La misma cuenta se usa al iniciar y al reintentar. Sigue delegando a BeatClock.RestartFrom(0, countdown), con PlayScheduled y su margen de preparación; IsRunning sigue bloqueado hasta Playing. No se añadió otro contador ni se cambió el tempo de la canción. El HUD obtiene el número de run.Timer y las ayudas ahora muestran AUTO RUN.

Controles: **A/D** carriles, **Espacio** toque/salto repetido, **Escape** pausa, **R** reinicio tras victoria y **S** feedback existente. W no tiene función de velocidad.

## Salto consistente

Problemas encontrados:

1. El primer salto elegía el primer aterrizaje físicamente posible, mientras la repetición añadía beats completos. A 90 BPM podía pasar de un salto corto a vuelos de aproximadamente 0.667 s.
2. El integrador recortaba el tiempo musical de cada frame a 0.1 s. Un frame más lento descartaba tiempo y alargaba visualmente el vuelo respecto al reloj.

Ahora toques y mantenimiento usan **JumpFlight.StableLanding**. Se elige la subdivisión más cercana a una duración objetivo y dentro del intervalo permitido. Se consume todo el tiempo musical transcurrido; el integrador balístico existente sigue manejando el movimiento vertical.

Valores iniciales en Runner Motor:

| Campo | Valor |
|---|---:|
| Landing Subdivision | Eighth Beat (1/8) |
| Normal Jump Duration | 0.44 s |
| Minimum Normal Flight | 0.36 s |
| Maximum Normal Flight | 0.50 s |
| Normal BPM Influence | 0.35 |
| Jump Height | 1.8 m |
| Minimum Jump Height | 1.2 m |
| Maximum Jump Gravity | 120 m/s² |
| Maximum Fall Speed | 30 m/s |

El objetivo mezcla 0.44 s con la duración del beat acotada a 0.36..0.50 s. El aterrizaje se redondea al octavo de beat más cercano que cumple los límites. La altura deseada se protege calculando el mínimo físico antes de cuantizar, en vez de encoger el primer salto. Con los valores iniciales, los perfiles de 90/134/180 BPM quedan dentro de 0.36..0.50 s y mantienen 1.8 m de ápice previsto. La variación por fase no supera una subdivisión.

Mantener Espacio relanza al volver al suelo sin reposo programado. La cadencia puede usar fracciones de beat: no se fuerza un beat completo si eso alarga innecesariamente el salto. El despegue sigue siendo inmediato, con buffer aéreo, cancelación tras pausa/muerte y protección contra doble salto. La prolongación continúa reservada a `SetExtendedJumpSection(true)` y a sus límites anteriores.

Si una altura/gravedad personalizada exige más tiempo que Maximum Normal Flight, gana la seguridad física: se escoge el primer punto musical viable. Techos, plataformas, caída por huecos o muerte pueden interrumpir la parábola. Las cifras describen vuelo libre, no garantizan superar obstáculos pulsando tarde.

## Ajustar el fondo en Inspector

En **Aero Pop Visual System / Reactive Sky - Multi Visualizer / Reactive Sky Backdrop**:

- Enable Backdrop: activa las capas del skybox.
- Backdrop Intensity: 0.72; controla contraste/composición.
- Layer Movement Speed: 0.18; velocidad de las capas sobre tiempo musical.
- Large Wave Amplitude: 0.16; amplitud angular de las ondas gigantes.
- Audio Influence: 0.5; deformación por señal y energía.

En **Reactive Sky Controller**, Decoration Drift Amplitude/Speed controlan el movimiento variado de adornos; se conservan los parámetros de modos y beat de 03.3. En **Flow bubbles - density / Visual Decoration Set / Visible Count** se ajusta la cantidad, inicialmente 16, sin recrear objetos. Para el resto de paletas y modos consultar README_REACTIVE_SKY.md.

## Configuración y archivos

La herramienta **Tools > Beatsprint > Phase 03.4 > Apply Backdrop and Flow** modifica la escena mediante Unity y es idempotente. Respaldo: `Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreFlow.unity`, más copias previas de scripts/Editor/escena/shader en `Backups/Phase03_4`. No ejecuta el generador del prototipo.

Creados: ReactiveSkyBackdrop.cs, FlowTuningSetup.cs, Tools/FlowPolicyTests.cs, esta guía y el respaldo de escena.

Modificados: RunnerMotor.cs, JumpFlight.cs, PrototypeRun.cs, ReactiveSkyController.cs, VisualThemeController.cs, AeroSky.shader, Aero Sky.mat, Prototype_01.unity. Las pruebas TrackTurnPlayValidation.cs, RhythmJumpPlayValidation.cs y ReactiveSkyValidation.cs se adaptaron a las reglas actuales. PrototypeSceneBuilder.cs solo actualiza las ayudas/nombre; no se reconstruyó la escena. README_RHYTHM_JUMPS.md y README_REACTIVE_SKY.md enlazan esta revisión.

## Validación

- 600 perfiles matemáticos: 90/134/180 BPM, 100 fases por tempo y dos offsets. PASS: duración acotada, rejilla, altura de 1.8 m, límites físicos, variación de fase, integración con un frame de 0.18 s y fallback físico personalizado. Informe: TestResults/FlowPolicy.txt.
- Unity compiló sin errores. Regresión real de Prototype_01: PASS, countdown de tres segundos, muerte/reintento, pausa/reanudación, carriles, ambos giros, saltos en curvas, aterrizaje musical, NOVA después del giro, progreso, victoria y reinicio de resultados. Los demás peligros se desactivan únicamente durante el recorrido automatizado después de probar una muerte real; la escena guardada conserva los colliders.
- La prueba aislada usa CharacterController y teclado virtual: toque individual, mantener diez segundos, soltar, W presionada/liberada, BPM speed influence y cancelaciones a tres tempos. Resultado final en TestResults/FlowJumpPlay.txt.
- Se revisaron capturas reales desde la cámara de juego: bandas grandes en el cielo, burbujas visibles, pista y peligros legibles. TestResults/Visual contiene cuatro capturas de 1920x1080.
- Medición del Editor: 2796 frames, Game View 640x480, mediana 16.67 ms, p95 16.89 ms, CPU principal media 17.10 ms, máximo 234947 triángulos. El contador de draws devolvió cero y no se considera válido. No es un benchmark Windows 1080p ni una garantía de 60 FPS.

Pendientes: evaluación subjetiva del tacto con el jugador, escucha humana y benchmark del Player Windows a 1080p. No se avanzó a Fase 4.

Commit sugerido: `feat: add panoramic reactive backdrop and consistent runner flow`.

### Resultado físico final

| BPM | Saltos manteniendo 10 s | Máximo intervalo observado entre despegues |
|---|---:|---:|
| 90 | 20 | 0.5120 s |
| 134 | 23 | 0.4693 s |
| 180 | 25 | 0.4267 s |

Estos intervalos incluyen la resolución del frame/contacto; no deben confundirse con el intervalo planificado de vuelo (0.36..0.50 s). La prueba también exige que ningún vuelo normal observado permanezca activo más de 0.54 s en el suelo de prueba. Pasaron toque individual, liberación, velocidades con/sin W, pausa, muerte, countdown y rearme.

La prueba específica de fondo final pasó con 721 frames, 241 lecturas de audio, seis modos, cambios suaves, pausa/reanudación y reinicio; verificó también el parámetro activo del nuevo skybox y su tiempo musical. Se conservaron todos los identificadores serializados originales de la escena y no hubo modificaciones de runtime fuera del conjunto previsto.

Repetir perfiles matemáticos desde PowerShell en una sesión nueva:

```powershell
Add-Type -Path @('Assets/_Beatsprint/Scripts/Player/JumpFlight.cs','Tools/FlowPolicyTests.cs')
[FlowPolicyTests]::Run()
```

Prueba física en Unity: Tools > Beatsprint > Validate Rhythm Jumps in Play Mode. Prueba de recorrido completo: Tools > Beatsprint > Phase 03.2 > Run Visual and Gameplay Tests. Prueba de modos/backdrop: Tools > Beatsprint > Phase 03.3 > Test Six Modes and Audio. Guardar y salir de Play antes de iniciar; no guardar las escenas temporales de prueba durante Play.
