# Beatsprint 2.0 — movimiento libre, Fase 05

Actualización Fase 07: `ParkourAdvancedTraversal` añade estados opcionales WallRunning/Ziplining y lanzamientos externos al mismo CharacterController. El salto corto normal y el runner anterior permanecen desacoplados. E agarra cable, Espacio impulsa desde pared o suelta cable; C cancela. Sólo la escena procedural lleva estas referencias. Ver [parkour avanzado](README_ADVANCED_PARKOUR.md) y [límite musical](README_MUSIC_DEADLINE.md). La animación visual no bloquea entradas.

Actualización Fase 06: `Parkour_Procedural` reutiliza exactamente este ParkourMotor, sus perfiles corto/mantenido, cámara y sesión. El nuevo grafo captura las capacidades físicas para validar módulos; no añade auto-run, carriles ni cuantización obligatoria. Ver [generación 3D](README_PROCEDURAL_PARKOUR_3D.md). Las afirmaciones de alcance de Fase 05 que siguen son históricas.

Abrir `Assets/_Beatsprint/Scenes/Parkour_Prototype.unity` en Unity6000.5.5f1 y pulsar Play. Esta escena es independiente del runner. Esperar countdown3s; WASD mueve respecto a la orientación horizontal de cámara, S retrocede y soltar detiene. Shift acelera, Espacio salta, Ctrl izquierdo/C inicia slide si hay velocidad o agacha; ESC pausa. R inicia otra partida desde la llegada.

## Auditoría y arquitectura

PrototypeRun, PrototypeHud, FollowCamera, FinishGate y NovaPickup antiguos tienen referencias concretas a RunnerMotor. El validador procedural certifica una trayectoria de tres carriles y vuelos musicales; no certifica parkour libre. Se conservaron esos componentes/escenas/recetas. Se creó una sesión sólo para la escena nueva, sin un segundo controlador de partida en la misma escena.

La escena reutiliza BeatClock, MusicTrackData, visualizadores, temas/materiales Frutiger Metro y prefabs decorativos anteriores. No se modificaron RunnerMotor, RhythmJumpGate, su física, FollowCamera, PrototypeRun ni ProceduralValidator. No hay generación procedural 3D en esta fase.

Componentes bajo `Scripts/Parkour`:

- ParkourInput: única lectura de Keyboard/Mouse del New Input System, antes del motor.
- ParkourMotor: CharacterController, velocidad, gravedad, estado, cápsula y eventos Jumped/Landed/SlideStarted.
- ParkourLedgeTraversal / ParkourClimbable: detección de bordes autorizados, agarre, subida barrida y cancelación.
- ParkourSession: countdown, pausa, muerte única, checkpoint, audio de reintento y victoria física.
- ParkourRoute / ParkourProgress: ruta 3D por nodos, distancia acumulada y proyección local continua.
- ChaseZoneController: persecución y comprobación espacial, documentada aparte.
- ParkourOrbitCamera, ParkourBouncyVisual, ParkourHud y RhythmActionEvaluator: presentación/datos opcionales, sin autoridad musical sobre las acciones.

## Parámetros

> Fase05.1b: el tap libre incorpora un perfil corto de0.410s objetivo/gravedad40 y liberación≤150ms, compatible con repetición voluntaria a134BPM. Mantener conserva gravedad28/altura1.7m. Buffer/coyote permanecen0.14/0.12s. El aterrizaje visual no bloquea otro salto. Las cifras anteriores del corte por0.5 quedan como descripción del perfil mantenido/historial. Ver [README_PHASE_051B.md](README_PHASE_051B.md) para mediciones reales, límites a180BPM y nuevas pruebas.

Asset: `Assets/_Beatsprint/Parkour/ParkourSettings.asset`. Cambiar configuración física fuera de Play y volver a entrar para actualizar cápsula/radio/pendiente. Las referencias de escena quedan expuestas en sus componentes.

| Parámetro | Inicial | Unidad/efecto |
|---|---:|---|
| Run / Sprint |6 /9|m/s; no se heredaron los16m/s del runner |
| Acceleration / Deceleration |42 /48|m/s²; frenado explícito, diagonal normalizada |
| Air Control |0.45|Control de velocidad horizontal en aire |
| Jump Height |1.7|m de altura objetivo con pulsación mantenida |
| Gravity / Maximum Fall Speed |28 /25|m/s² y m/s |
| Coyote / Buffer |0.12 /0.14|s, no tiempos musicales |
| Jump Release Multiplier |0.5|Reduce velocidad ascendente al soltar; no añade impulsos |
| Standing / Crouching Height |1.75 /0.95|m, centro a media altura manteniendo pies |
| Radius / Skin |0.32 /0.035|m; skin configurado en CharacterController |
| Step Offset / Slope Limit |0.25 /48|m y grados |
| Slide Duration / Speed / Drag |0.65 /8.5 /4|s, m/s, m/s²; arranque requiere4m/s |
| Ledge Reach / Max Height |0.75 /2.4|m; superficie debe tener ParkourClimbable |
| Climb Duration |0.6|s, recorrido exterior ascendente y luego horizontal |

CharacterController se mueve desde Update, con subpasos de hasta1/120s. No es un Rigidbody y no recibe una segunda integración de gravedad en FixedUpdate. Se limita a0.1s de integración por frame extremo para evitar desplazamientos enormes; esto no garantiza respuesta idéntica durante bloqueos prolongados del hilo. Grounding usa contacto de cápsula y SphereCast con pendiente válida. No se escala el root físico para animar.

## Salto y estados

Espacio inicia cuando hay suelo/coyote y espacio superior. No espera beat, medio beat ni cuarto. Un tap aéreo puede almacenarse hasta aterrizar; mantener prolonga únicamente el ascenso del salto actual al evitar el corte temprano. **En parkour mantener Espacio no genera saltos automáticos al aterrizar.** No hay doble salto convencional. El runner antiguo conserva su repetición musical.

Estados: Grounded, Running, Jumping, Falling, Crouching, Sliding, LedgeHanging, Climbing, Dead y Respawning. La sesión impide entradas durante countdown, pausa, muerte y resultados. Al morir o pausar se cancelan solicitudes. Collider bajo: siempre comprobar volumen de cápsula completo antes de levantarse; si hay techo permanece agachado. Slide sólo empieza en suelo, mantiene inercia y termina por duración. CC impide atravesar paredes.

Para agarrar: acercarse saltando a la plataforma marcada y mantener dirección hacia su cara. Durante descenso se buscan cara frontal, borde superior, normal transitable y espacio para hang/landing. Sólo ParkourClimbable permite agarrar; una pared alta sin borde accesible o sin marcador no funciona. W/Espacio sube desde agarre; S/Ctrl suelta con cooldown. Subida: cápsula por fuera del borde primero, luego sobre la superficie, con Move y comprobaciones de espacio; se aborta si se bloquea. No hay escalada libre ni adhesión a plataformas móviles.

## Obby y controles

El recorrido manual mide aproximadamente129.668m: inicio ancho, curva de ocho piezas, rampa0→3m, descenso3→1m, checkpoint1, brechas2.4m y2m con plataformas elevadas, túnel de techo bajo, checkpoint2, borde obligatorio2.2m por encima del deck y llegada a4.2m. No hay líneas de tres carriles. Se permiten diagonales y atajos físicamente posibles; la ruta es una referencia de progreso/persecución, no una guía que encarrila al personaje.

La herramienta **Tools > Beatsprint > Phase 05 > Create or Open Parkour Prototype** crea sólo si falta la escena. Si existe, abre y conserva los cambios; rechaza escenas con cambios sin guardar. No reconstruye escenas del usuario. Los parches de autoría de esta implementación conservaron un respaldo de Parkour_Prototype antes del ajuste de cámara/legibilidad.

## Blender y jerarquía

```text
PlayerRoot                 (escala1, ParkourInput)
  PhysicsRoot              (pies; CC + ParkourMotor + ledges/evaluador/visual)
    VisualRoot             (squash/stretch/lean; nunca collider)
      BunnybotPlaceholder  (sustituir por FBX original)
    CameraTarget           (altura1.35m, independiente del squash)
    GroundCheck            (referencia visual a0.08m)
    LedgeChecks            (referencia para animación futura)
    Landing particles      (pool local, simulación en espacio mundial)
```

1unidad=1metro; frente local+Z, arriba+Y, apoyo en(0,0,0). Cápsula física1.75m/radio0.32; placeholder visual≈2.12m incluyendo orejas. Las orejas son cosméticas. Ajustar VisualStandingHeight al modelo importado para que la pose agachada quepa bajo techo. Anchors GroundCheck/LedgeChecks documentan referencias; las consultas físicas actuales se calculan desde la cápsula y ajustes, no requieren rig/Animator. Exportar Blender aplicando escala y ejes compatibles; insertar modelo bajo VisualRoot y mantener PhysicsRoot/anchors. Desactivar root motion translacional del Animator hasta integrarlo explícitamente.

ParkourBouncyVisual aplica stretch al salto, squash proporcional al aterrizaje, anticipación leve de inclinación al acelerar, lean lateral y partículas reutilizadas. Ninguno cambia dimensiones físicas ni añade rebote automático. La altura de collider sólo cambia por crouch/slide.

## Música

La Fase05.1 añade clasificación PERFECT/GOOD/FREE y feedback visual/SFX opcional sobre eventos reales, sin cambiar la física ni restringir entradas. Ver [README_PARKOUR_RHYTHM_FEEL.md](README_PARKOUR_RHYTHM_FEEL.md) para configurar efectos, orejas, plataformas y visualizadores continuos. Las descripciones iniciales de Fase05 se conservan como referencia de base.

Un BeatClock existente por escena. La canción avanza aunque Bunnybot pare o retroceda. RhythmActionEvaluator calcula error al beat y precisión de jump/landing/slide sólo para debug; no cambia entrada, física, velocidad ni dificultad.

Política actual al terminar clip: continuar timeline DSP en silencio hasta meta física. Política de reintento seleccionable en ParkourSession: RestartSong o ResumeCheckpointTime (inicial). Si el tiempo de checkpoint ya supera el clip, se retira sólo la referencia del reloj de esa instancia y se continúa desde ese segundo en silencio, conservando BPM/offset. El asset de canción no se toca. Volver al inicio recupera el clip. No hay loop automático, playlists, victoria por último beat ni resincronización de canción con posición.

## Archivos y límites

Nuevos: los15 scripts de `Scripts/Parkour` (incluidos Settings y triggers), `ParkourSettings.asset`, escena, material transparente/barra, `Editor/ParkourPrototypeBuilder.cs`, `ParkourValidation.cs`, `ParkourCoursePlayValidation.cs`, `ParkourFinalChecks.cs`, `Tests/ParkourTestDriver.cs` y cuatro README. Se actualizaron índices/documentación; los archivos antiguos de gameplay y escenas se verifican por SHA256 contra `Backups/Phase05_20261119/SHA256.txt`.

No se construyó generador 3D, biblioteca musical, menú final, guardado persistente, wall-run, tirolina, enemigos ni bifurcaciones. La siguiente integración recomendada es un modelo de capacidades/validación 3D para módulos de parkour y anotaciones de ruta, antes de conectar el generador musical; no se implementó Fase06.

Resultados reales y límites de percepción/rendimiento: [README_PHASE_05_CHECKLIST.md](README_PHASE_05_CHECKLIST.md).
