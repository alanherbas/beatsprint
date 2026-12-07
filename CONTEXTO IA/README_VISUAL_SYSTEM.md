# Beatsprint — Fase 03.2: Frutiger Metro / Aero Pop

## Escena lista

Abrir `Assets/_Beatsprint/Scenes/Prototype_01.unity` y pulsar Play. El tema **Aero Pop — Cyan / Pink / Lime** ya está aplicado. No reconstruir el prototipo con las herramientas de Fase 01.

El entorno combina cielo celeste en gradiente, nubes suaves, plástico brillante, burbujas translúcidas y órbitas flotantes. La pista conserva tres carriles, con bordes emisivos continuos y un faldón visual en rectas y curvas. Los obstáculos son rosa intenso con remate azul oscuro; las NOVAS siguen siendo estrellas amarillas. La decoración circular está fuera del espacio de carrera y no tiene colliders.

Se crearon tres paletas de ejemplo, no quince escenarios:

- Aero Pop - Cyan Pink Lime: cian, rosa y lima.
- Citrus Pop - Lime Yellow: lima/amarillo con acento azul.
- Blue Orange: azul/naranja con acento rosa.

No se incorporaron imágenes generadas, logos, personajes externos, canciones, paquetes ni servicios. Los nuevos elementos se construyeron con geometría y materiales propios.

## Seguridad

Antes de editar se inspeccionaron AGENTS.md, Prototype_01, materiales, meshes, URP 17.5, BeatClock, BeatPulse, FollowCamera y la arquitectura de pistas de Fase 03.1.

- Respaldo de escena: `Assets/_Beatsprint/Scenes/Backups/Prototype_01_PreVisuals.unity`.
- Respaldo externo: `Backups/Phase03_2_20261106/Prototype_01.unity`.
- Checkpoint Git: `checkpoint/before-phase03-2-visuals`.
- La configuración comparó propiedades serializadas y transformaciones de colliders, rigidbodies, RunnerMotor, FollowCamera, PrototypeRun, BeatClock, AudioSource, TrackRoute, TrackSegment, Hazard, NovaPickup y FinishGate antes y después: sin cambios.
- No se modificaron los scripts previos de movimiento, salto, música, cámara, progreso, reinicio o HUD, ni freak_it.wav, su MusicTrackData o los paquetes.
- Los objetos antiguos se conservan. Los renderers de Metro pylon/Aero bubble y el pequeño Rhythm Beacon se desactivaron para dar paso a la nueva composición. El BeatPulse antiguo permanece desactivado, con sus referencias conservadas.
- La cámara conserva su seguimiento. Solo se habilitó el postprocesado/HDR y se cambió el fondo a Skybox.

## Arquitectura

| Componente | Responsabilidad e interfaces |
| --- | --- |
| VisualThemeData | ScriptableObject: paleta, colores de pista/bordes/cielo/emisión, intensidad de luz y pulso, curva, duración y Bloom. |
| VisualThemeController | Aplica la paleta y mantiene los materiales compartidos de runtime. Expone `TransitionTo`, `Current`, `AllowTransitions` y `ReactiveEmission`. |
| BeatReactiveVisual | Se suscribe a `BeatClock.Beat`; expone `Pulse`, `EffectsEnabled` y `SetEnvelope`. Controla escala y una luz opcional. |
| PaletteTransitionController | Solicita temas cada N beats. No introduce otro reloj ni estado de partida. |
| VisualDecorationSet | Activa una cantidad configurable de adornos ya colocados, distribuidos a lo largo de la ruta. |
| AeroSky.shader | Gradiente de cielo compatible con URP, sin texturas ni análisis musical. |

La envolvente usa la edad absoluta `MusicTime - (Offset + beatIndex * BeatDuration)`. Si el reloj recupera varios beats tras un frame lento, el efecto representa el último beat; no genera una ráfaga de destellos. Los índices duplicados se descartan. Los componentes se suscriben/desuscriben al habilitarse/deshabilitarse.

Pausa congela pulso y transición. La preparación musical de reanudación conserva ese estado. Un reintento restablece el tema inicial y las envolventes sin duplicar controladores o materiales. La transición interpola los colores desde la paleta actual, usando el tiempo del mismo BeatClock.

## Materiales y entorno

Los assets nuevos están en `Assets/_Beatsprint/Visual/`:

- Track Satin y Center Porcelain: dos acabados de pista con tres slots conservados.
- Luminous Edges: URP Lit con emisión moderada.
- Aero Cyan, Pop Pink y Lime Accent: plásticos brillantes.
- Bubble Glass: URP Lit transparente, alpha 0.26, sin escritura de profundidad ni sombras.
- Cloud Porcelain, Metro Ink, Hazard Candy y Bunnybot Pearl: funciones visuales fijas.
- Ribbon Fascia: faldón lateral visual sin collider.
- Aero Sky: material del gradiente.
- Aero Pop Volume: Bloom y Tonemapping Neutral.

Las paletas alternativas mantienen suelo/cielo coherentes por defecto; todos sus colores son editables. Obstáculos y NOVAS mantienen su significado al cambiar de paleta. Las nubes y la decoración no proyectan sombras; se conservan las sombras suaves existentes del personaje y los peligros.

## Ajustes del Inspector

En **Aero Pop Visual System**:

1. **Visual Theme Controller**: Initial Theme define el tema inicial. Allow Transitions detiene las transiciones en el color actual al desactivarse. Reactive Emission controla la pulsación compartida de bordes y luz. Materials relaciona materiales con funciones cromáticas; Targets contiene los renderers enlazados.
2. **Beat Reactive Visual** de la raíz: Effects Enabled controla la envolvente global. Scale Amount=0 evita escalar el entorno. Su curva y duración se toman del tema.
3. **Palette Transition Controller**: Automatic Transitions permite nuevas solicitudes automáticas. Beats Per Palette=64, aproximadamente 28.657 s a 134 BPM. Sequence contiene los temas en orden. La API manual `TransitionTo` sigue disponible al desactivar la secuencia automática.
4. **Volume**: Global, Priority=10. Perfil Aero Pop Volume. Bloom Threshold=1.05, Scatter=0.5 y Clamp=4. La intensidad inicial es 0.28 y se controla desde VisualThemeData.

En **Floating accents > Visual Decoration Set**:

- Visible Count=14, entre 22 posiciones preparadas.
- Los adornos activos se reparten entre inicio y final.
- El menú contextual **Apply Decoration Budget** actualiza la vista de edición tras cambiar la cantidad. En Play se aplica automáticamente.
- No se instancian/destruyen objetos al cambiar el número.

En cada **Aero satellite > Beat Reactive Visual**:

- Scale Amount=0.055: crecimiento máximo aproximado del 5.5%.
- Duration Beats=0.7, con curva suave de retorno.
- Effects Enabled desactiva ese componente.
- Skip Invisible evita actualizar escala fuera de vista; el tiempo absoluto recupera la fase al volver a entrar.
- Target Light es opcional. Light Amount está limitado y la intensidad total no supera 3.

Hay límites para escala (15%), amplitud, emisión, Bloom y duración. En el tema inicial, la luz principal tiene intensidad 1.1 y un aporte rítmico máximo de 0.07. No se cambia el tempo ni el pitch del AudioSource.

## Crear un nuevo tema

1. Project → clic derecho → **Create > Beatsprint > Visual Theme**.
2. Nombrarlo y editar Palette: Primary, Secondary, Accent, Track, Center Lane, Edge, Sky, Horizon y Emission.
3. Ajustar Base Light Intensity, Light Pulse, Base Emission, Pulse Emission, Transition Seconds, Pulse Duration Beats, Pulse Falloff y Bloom Intensity.
4. Asignarlo a Initial Theme o añadirlo a Sequence.
5. Entrar en Play para verlo. Para solicitarlo desde otro sistema: `visualThemeController.TransitionTo(theme)`.

Los valores del asset se toman al iniciar/reiniciar o solicitar un tema. La vista de edición no actualiza automáticamente todos los materiales al editar un asset. No hace falta modificar código, crear materiales por canción ni crear otro reloj.

## Reutilizar elementos

Prefab: `Visual/Prefabs/Aero Satellite.prefab`. Contiene dos órbitas, una burbuja, un pequeño acento esférico y BeatReactiveVisual.

Al colocarlo manualmente, asignar el BeatClock existente, mantenerlo fuera del recorrido/cámara e incluir sus renderers en Targets del controlador. Opcionalmente, añadir su raíz al array de VisualDecorationSet. No añadir colliders. Las recompensas siguen siendo exclusivamente las NOVAS con su componente.

Para piezas de pista creadas posteriormente, asignar Track Satin / Center Porcelain / Track Satin a Surface y Luminous Edges a Lane markings; incluir esos renderers en Targets. El faldón generado corresponde a las dimensiones actuales: si se modifica una pieza, revisar o reconstruir también su faldón. La configuración idempotente no sobrescribe cambios posteriores del diseñador.

## Optimización

- Ocho materiales de paleta y un skybox se copian una vez por activación en runtime y se comparten entre renderers. Cambiar de tema/reintentar no crea nuevos materiales.
- Los assets de material no se escriben durante Play. Al desactivar el controlador, se restauran referencias y se liberan sus copias.
- Se eligió un conjunto compartido en lugar de MaterialPropertyBlock por renderer para conservar la compatibilidad con **SRP Batcher**, habilitado en el pipeline PC existente.
- No hay búsquedas FindObjectsOfType en Update del sistema visual, instanciación continua de decoración, texturas generadas por frame, FFT o nuevas luces con sombras.
- Nubes, anillos y burbujas comparten meshes. La transparencia está limitada a las burbujas.
- Visible Count permite reducir decoración y overdraw. La omisión de actualización fuera de vista se aplica a la escala decorativa, no al reloj.

## Archivos creados y modificados

Nuevos:

- `Scripts/Data/VisualThemeData.cs`.
- `Scripts/Visual/BeatReactiveVisual.cs`, `VisualThemeController.cs`, `PaletteTransitionController.cs`, `VisualDecorationSet.cs`.
- `Editor/VisualGeometry.cs`, `VisualSystemSetup.cs`, `VisualSystemValidation.cs`, `VisualSystemAutomation.cs`, `VisualPlayValidation.cs`.
- `Tests/VisualPlayProbe.cs`, compilado solo para el Editor.
- `Visual/Shaders/AeroSky.shader`, tres temas, trece materiales, ocho meshes, un prefab, un VolumeProfile y sus metas.
- Respaldo PreVisuals, informes/capturas y esta documentación.

Modificado: **Prototype_01.unity**. También se actualizó la traza de la prueba de regresión existente. Unity regeneró csproj y cachés que ya estaban versionados; no incluir Library, Temp, Logs, UserSettings ni archivos de proyecto generados en el commit. No se realizó un commit automático.

## Pruebas realizadas — 2026-11-06

- **Compilación final Unity 6000.5.5f1: PASS**, sin errores ni advertencias C# en la última pasada; salida del Editor con código 0. Shaders sin errores.
- **Configuración idempotente: PASS**. Un controlador visual, una secuencia, un BeatClock, tres carriles conservados, cero colliders en la nueva decoración y cero scripts perdidos. Se conservan 21 obstáculos y 28 NOVAS.
- **Play Mode con gráficos: PASS**, 3.040 frames reales. Countdown de cinco segundos, colisión mortal, reaparición, pausa/reanudación, ambos giros, ocho cambios A/D, cuatro saltos durante cada curva, aterrizajes musicales, NOVA posterior al giro, victoria al final y reinicio desde resultados.
- **Efectos a 134 BPM: PASS**. Los 92 eventos observados coincidieron exactamente con las suscripciones del pulso. Variaron emisión y escala; la transición de paleta fue gradual. El conjunto de materiales permaneció en nueve a través del reintento. Sin errores durante la prueba final de Play.
- **90/134/180 BPM: PASS** en una prueba adicional. Nueve beats por tempo (índices 0..8), envolvente acotada y una sola suscripción tras deshabilitar/habilitar el componente. Pausa congeló pulso y paleta. Se usaron clones temporales sin clip; los assets musicales guardados no cambiaron.
- **Revisión visual de capturas reales:** carriles continuos en ambas curvas, obstáculos rosa separados del suelo, NOVAS amarillas, nubes y órbitas visibles, burbujas translúcidas y transición a lima/amarillo. Las capturas fueron renderizadas por URP a 1920×1080 desde la cámara del juego. El Canvas superpuesto no forma parte de esas imágenes.

La regresión desactiva los demás colliders de obstáculos durante el recorrido controlado después de comprobar una colisión mortal real. No equivale a una partida humana completa evitando todos los peligros. La primera prueba en el Editor abierto perdió cobertura de saltos por la baja frecuencia de frames en segundo plano; la pasada controlada final sí la completó. La medición de cámara se hizo después de LateUpdate para que las capturas no falsearan la comparación temporal.

Informes:

- [Escena](../TestResults/VisualScene.txt).
- [Play visual y rendimiento](../TestResults/VisualPlay.txt).
- [Regresión de jugabilidad](../TestResults/TrackTurnsPlay.txt).
- [Tempos y pausa](../TestResults/VisualTempo.txt): el encabezado conserva el texto de inicio; el resultado final PASS está al final del archivo.
- [Rendimiento](../TestResults/VisualPerformance.txt).

Capturas:

- [Recta inicial](../TestResults/Visual/01-straight.png).
- [Giro derecho](../TestResults/Visual/02-right-turn.png).
- [Giro izquierdo](../TestResults/Visual/03-left-turn.png).
- [Paleta lima/amarillo](../TestResults/Visual/04-palette.png).

### Rendimiento medido y sus límites

Editor con gráficos D3D11 en NVIDIA RTX 5080 Laptop GPU. El Game View registrado fue **640×480**, aunque las capturas independientes fueron 1920×1080:

| Medición | Resultado |
| --- | ---: |
| Frames observados | 3.040 |
| Intervalo mediano entre frames | 16,67 ms |
| Percentil 95 | 16,75 ms |
| Media de Main Thread | 16,84 ms |
| Máximo de triángulos registrado | 139.487 |
| Draw calls | No disponible: el contador devolvió 0 |

La medición incluye overhead del Editor y de las pruebas; Main Thread puede incluir espera del límite de frames. Los máximos pueden incluir renders de captura. **No demuestra 60 FPS estables en un Player a 1080p**. Falta ese benchmark y no se generó un ejecutable de Windows.

## Repetir pruebas

Guardar y salir de Play. Menú **Tools > Beatsprint > Phase 03.2**:

- Apply Aero Pop: configuración inicial con respaldo; si ya está configurada, valida sin duplicar ni sobrescribir valores.
- Validate Visual Scene: referencias, shaders, colliders y envolvente a tres BPM.
- Run Visual and Gameplay Tests: regresión, capturas y prueba temporal de BPM. Restaura la escena al salir.

Con el Editor cerrado:

```text
Unity.exe -batchmode -force-d3d11 -screen-width 1920 -screen-height 1080 -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.VisualPlayValidation.BeginBatch -logFile Logs/VisualPlay.log
```

No añadir `-quit`: la prueba sale al terminar. El tamaño pedido en la línea de comandos no garantiza el del Game View del Editor; consultar la resolución medida en el informe. La prueba restaura el teclado virtual y las políticas de entrada. `VisualSystemAutomation` es un puente local de comandos fijos para trabajar sin instalar Pipeline; no forma parte del Player.

## Revisión manual y límites pendientes

Abrir Prototype_01 y comprobar A/D, W, toque/mantenimiento de Espacio y Escape. Observar ambos giros y mantener la partida más de 64 beats para ver la transición. Probar reintentos, reducir Visible Count y crear otro VisualThemeData desde el Inspector. Escuchar freak_it.wav: no se realizó evaluación auditiva humana.

Quedan pendientes el benchmark del Player Windows a 1080p y una revisión subjetiva prolongada de comodidad visual. El comportamiento a FPS muy bajos depende del salto preexistente; no se modificó su integración. El arte es provisional. No hay reconstrucción automática de adornos al editar la ruta, detección de drops, quince escenarios, nueva interfaz completa, generador procedural ni fases posteriores.

Commit sugerido: `feat: add Aero Pop visual themes and beat-reactive scenery`.

## Fase 03.2B — Visual Punch Pass

La causa del resultado sutil era una combinación de paletas con cielo/suelo casi iguales, 14 adornos activos, emisión limitada a bordes y transiciones cada 64 beats. La herramienta nueva `Tools > Beatsprint > Phase 03.2B > Apply Punch Pass` prepara una composición por capas, conserva la geometría transitable y compara la huella de los componentes de jugabilidad antes/después. Crea `Prototype_01_PrePunch.unity` antes de aplicar. Es idempotente y no reconstruye el prototipo.

Se añaden `VisualPunchSettings.cs` y `Editor/VisualPunchSetup.cs`. Se extienden BeatReactiveVisual, VisualThemeController y la validación de temas. El prefab nuevo `Metro Wave Panel` combina una cinta sinusoidal de baja resolución, disco y órbita. Las posiciones se distribuyen por toda la ruta en capas a 18/32/46 metros laterales, con comprobación de distancia a otras partes del recorrido. No tienen colliders. Los conjuntos existentes y nuevos usan VisualDecorationSet, con cantidad configurable y reparto uniforme.

En `Aero Pop Visual System > Visual Punch Settings`:

- Enable Strong Beat Reaction: activa los multiplicadores.
- Beat Pulse Intensity: 1.4 inicialmente.
- Beat Pulse Duration: 0.55 beats; no es un temporizador independiente.
- Beat Scale Multiplier: 1.8; expansión final limitada al 20%.
- Beat Emission Multiplier: 2.2; emisión limitada a 0.85 en decoración y 1.8 en bordes, conservando los colores de cada rol.
- Environment Pulse Strength: 0.65; la variación de luz global sigue siendo pequeña.
- Manual Theme: asignar un tema y usar el menú contextual `Preview Selected Theme (Play Mode)`.

Los temas nuevos son Aero Pop Punch, Sky Blue Yellow Orange y Aqua Magenta White. Cambian pista central/laterales, emisiones, decoración, cielo y horizonte. La secuencia cambia cada 24 beats (10.75 s a 134 BPM), interpolando durante 2.5 s. Se puede cambiar el intervalo o desactivar la secuencia desde PaletteTransitionController. Los materiales se siguen compartiendo mediante el conjunto existente; no se crean objetos ni materiales en cada beat. Los obstáculos y NOVAS conservan sus colores semánticos.

Aplicado a Prototype_01 con respaldo de la escena guardada. Se activan los 22 adornos anteriores y 24 de los 36 paneles nuevos, distribuidos uniformemente. La revisión de capturas detectó normales opuestas compartidas en la cinta; se corrigieron separando los vértices de ambas caras. También se limitó la emisión de las superficies grandes y se conservó su color para evitar blanquearlas durante el pulso.

Commit sugerido para esta pasada: `feat: strengthen Metro palettes and layered beat-reactive scenery`.

### Verificación final de 03.2B

- Unity 6000.5.5f1 compiló y ejecutó la regresión con gráficos D3D11. Sin errores de scripts ni excepciones de gameplay en la prueba.
- 3053 frames reales de Play; 92 eventos musicales coincidieron exactamente con las suscripciones observadas a 134 BPM. Emisión y escala variables, interpolación de paletas y nueve materiales de ejecución estables tras reintentar.
- Pasaron countdown, muerte por obstáculo, reintento, pausa, ambos giros, ocho cambios de carril, saltos durante los giros, aterrizajes musicales, NOVA posterior al giro y victoria/reinicio de resultados. El recorrido automatizado desactiva otros peligros solo durante la prueba después de comprobar una muerte real.
- Se revisaron capturas reales de 1920x1080: pista despejada, colores diferenciados y cintas sin artefactos de normales. Las capturas están en TestResults/Visual.
- Medición del Editor: Game View 640x480, mediana 16.67 ms, p95 16.71 ms, CPU principal media 16.80 ms; máximo 228779 triángulos. El contador de draw calls devolvió cero y no es utilizable. No constituye un benchmark del Player a 1080p ni una promesa de 60 FPS.
- Se conservaron los 1976 identificadores serializados originales de la escena guardada; la herramienta también comprobó la huella de gameplay antes/después. Respaldo: Assets/_Beatsprint/Scenes/Backups/Prototype_01_PrePunch.unity.

### Personalización práctica

Abrir Prototype_01 y pulsar Play; ya está aplicado, no hace falta volver a ejecutar la herramienta. Los controles A/D, W, Espacio y Escape no cambiaron. Para comprobar las tres paletas, jugar al menos 25 segundos después del countdown.

Editar los tres ScriptableObjects en Assets/_Beatsprint/Visual/Themes. Duplicar uno para crear un tema nuevo y asignarlo a Sequence en PaletteTransitionController. Para una prueba manual estable, desactivar Automatic Transitions, asignar Manual Theme en VisualPunchSettings y ejecutar su menú contextual Preview Selected Theme (Play Mode).

Roles de materiales: Primary/Secondary/Accent controlan las superficies de los adornos; Track y CenterLane cambian suelo lateral y central; Edge controla bordes y líneas luminosas. La emisión de decoración conserva el color de su rol; los bordes usan el color Emission del tema. Sky y Horizon afectan cielo y niebla. Estos cambios se aplican a las copias compartidas de ejecución, no crean materiales en cada frame.

El prefab Assets/_Beatsprint/Visual/Prefabs/Metro Wave Panel.prefab contiene Ribbon, Disc y Orbit sin colliders. Los 36 puntos candidatos se reparten en tres distancias; Visible Count del conjunto Punch layered backdrop selecciona hasta 24. Se puede reutilizar el prefab manualmente y asignar el BeatClock existente al BeatReactiveVisual. No es generación procedural de niveles.

Pendientes: benchmark Windows 1080p, evaluación auditiva y revisión humana prolongada de comodidad del pulso. El arte sigue siendo provisional.

Prueba final adicional: PASS a 90, 134 y 180 BPM, nueve beats por tempo, sin suscripciones duplicadas al desactivar/reactivar; pausa congela pulso y paleta. Resultados en TestResults/VisualTempo.txt. Se utilizaron copias temporales silenciosas; freak_it.wav y su configuración guardada no fueron alterados.
