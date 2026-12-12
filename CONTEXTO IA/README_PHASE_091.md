# Fase 09.1 — revolución vertical del parkour

Fecha: 2026-12-07. Referencia: GDD maestro completo, especialmente §7.2, §7.3, §8.1, §9, §10, §17–20. El DOCX no se modificó. El arte sigue siendo blockout; las referencias aportadas orientan la composición espacial.

## Auditoría y causa

El planner anterior impedía encadenar giros hacia atrás, los módulos usaban plataformas amplias y la dificultad alteraba principalmente probabilidades. La elevación se concentraba en rampas pequeñas y escalones aislados. El slide tenía un techo de 0,8 m de grosor con cara superior alcanzable. Además, GameGenerator y ParkourWorldConfig son assets distintos: ampliar solo el prototipo no incorporaría los nuevos módulos a Practice/Free.

Se reutilizaron ParkourMotor, cámara, acciones avanzadas, MusicConductor/BeatClock, MusicAnalysisProfile, grafo, snapshots físicos, witnesses de NOVAS, checkpoints, deadline, materiales y ambos bakers. No se creó un manager ni un reloj adicional. La física de Bunnybot permanece intacta.

| GDD | Implementación | Evidencia |
|---|---|---|
| §7.2 verticalidad | Constructor parcial vertical y 11 tipos añadidos al enum/catálogo | Modules.csv, showcase, Practice |
| §7.3 seguridad | Apoyos/cápsula/arcos existentes + extremos balísticos, techos y NOVAS en sólidos | NegativeAndRouteChecks.txt |
| §8.1 dificultad | Perfiles Easy/Normal/Hard/Expert de anchura, cadena, subida y selección | Seeds.csv |
| §8 música | Mapper de frases existente, cuota vertical musical y pesos de cadenas | SyntheticMusic.csv, Comparison.csv |
| §9 persecución/tiempo | Progreso local, recuperación hacia atrás al caer, presupuesto finito por maniobra y simulación adicional | Pruebas físicas y budgets de recetas |
| §10 Mastered | Witness continuo distinto del de victoria; NOVAS en una sola rama por bifurcación | Recolecciones completas reales y validador |
| §17–20 preservación | Recetas nuevas v4, escena aparte, snapshots y hashes históricos | SceneProtection.json, Historical.txt |

## Cambios

- Catálogo vertical: islas directas/diagonales/zigzag, escaleras cuadradas L/R, torres, descenso, rampas y puente multinivel, azoteas, espiral cuadrada, gauntlet, bifurcación elevada y combinación con climb. Ver [módulos](README_VERTICAL_MODULES.md).
- El planner permite nuevos rumbos, limita repeticiones consecutivas, ajusta composición/dimensiones y mantiene reparación acotada. No fuerza acciones al beat.
- Nuevas recetas usan v4. Se mantienen los campos de las estructuras anteriores; los enum históricos conservan sus valores. Las recetas guardadas no se regeneran al reintentar.
- Se conectó el catálogo al generador del prototipo y al asset utilizado realmente por Practice/Free.
- “Nuevo recorrido” en Free ahora invalida la referencia anterior al cambiar seed; conserva el archivo antiguo. Editar la seed también invalida la referencia dependiente.
- El nuevo recorrido inicial de Practice utiliza seed 910134. Elegir una seed histórica permite recuperar su receta guardada. First Flow continúa con su autoría v3.
- Slide nuevo: techo visible más alto, laterales hasta su base sin penetración volumétrica y clearance de crouch. No se modificó el motor para compensar la geometría.
- Progreso: las búsquedas son locales al grafo; una caída sobre una superficie anterior puede perder progreso, sin obtener un salto ficticio hacia delante. Se comprueba soporte físico para la persecución.
- Chase: las cadenas v4 disponen de un presupuesto agotable por arista/maniobra, incluyendo aproximación en movimiento. Estar quieto no habilita esa preparación. La velocidad de crucero y su suavizado permanecen configurables; no se aumentó globalmente la velocidad para compensar el diseño.
- Se corrigió una transición prematura de Music Deadline cuando el bootstrap todavía no había iniciado ParkourSession. No se evalúa una sesión deshabilitada o sin primer intento.
- Nueva escena independiente `Parkour_Vertical_Demo`. Los seis archivos de escena anteriores permanecen idénticos al respaldo.

## Uso

1. Abrir `Assets/_Beatsprint/Scenes/Parkour_Vertical_Demo.unity` para el circuito de demostración.
2. Para generaciones reales, iniciar Beatsprint_Main > Practice, elegir dificultad y un recorrido nuevo. Las recetas previas se conservan. Free incorpora la geometría al pedir “Nuevo recorrido”.
3. `Tools > Beatsprint > Phase 09.1 > Open generator and individual modules` permite generar misma/nueva seed, elegir dificultad/música y probar un módulo aislado entre superficies seguras.
4. Los pesos/tipos están en los assets del catálogo; `WorldConfig.vertical` expone las dimensiones. Ver [dificultad](README_PROCEDURAL_DIFFICULTY.md).
5. WASD, ratón, Shift, Espacio, Ctrl/C y E mantienen sus funciones anteriores. No hay auto-run.

## Pruebas verificadas

- [36 módulos/perfiles aislados](../TestResults/Phase091/Modules.csv): validación analítica de tres dificultades, incluyendo slide y los once tipos nuevos.
- [32 casos](../TestResults/Phase091/Seeds.csv): seeds 91, 134, 2026 y 910134; dificultades 0,15/0,45/0,70/0,95; objetivos 60/125 s. Cada caso válido se generó dos veces. [Resumen](../TestResults/Phase091/Summary.txt). `ms` incluye las dos generaciones para comprobar determinismo.
- [48 perfiles sintéticos](../TestResults/Phase091/SyntheticMusic.csv): Low/High/Rising/Alternating, 90/134/180 BPM, dos seeds y dos dificultades. Cero fallos; tasa agregada de acciones High/Low = 2,793x. No equivale a reconocer drops reales con certeza.
- [Comparación misma seed y música](../TestResults/Phase091/Comparison.csv): geometría anterior 3 saltos y 10,90 m de ascenso acumulado; BPMOnly nuevo 15 saltos/28,06 m; MusicAware nuevo 35 saltos/44,40 m. Son recetas comparables de planificación, no grabaciones de ejecución humana sincronizada.
- [Rechazos y progreso](../TestResults/Phase091/NegativeAndRouteChecks.txt): arcos, roof bypass, NOVAS dentro de sólidos, solape, deadline y progreso corruptos; caída hacia piso anterior y rechazo de piso ajeno.
- [Regresión](../TestResults/Phase091/Regression/Checks.txt): 143 assertions, incluida generación determinista de 15 entradas Legacy, guardados, BPM, playlists y ZIP. No son quince recorridos físicos completos.
- [Showcase final en Play Mode](../TestResults/Phase091/FullCoursePlay.txt): 13 módulos, 95/95 NOVAS, 29 saltos, un slide, una escalada, wall-run, pad y cable; victoria, cero muertes y cero errores. Pausa musical/persecución congeladas. No se teletransportó el jugador ni se desactivaron colliders.
- [Practice real inicial](../TestResults/Phase091/PracticeHard/FullCoursePlay.txt): recorrido generado desde el flujo de juego, 104/104 NOVAS, 37 saltos, una escalada y dos wall-runs; victoria y cero muertes/errores. Es una receta intermedia conservada durante el desarrollo. La ejecución de la receta final se informa separadamente.

- [Practice final v4](../TestResults/Phase091/PracticeHardCurrent/FullCoursePlay.txt): seed 910134, Hard, objetivo 125 s, 16 módulos, 109/109 NOVAS, 38 despegues físicos, una escalada, dos wall-runs, tres checkpoints; victoria, cero muertes/errores, margen final de persecución 60,79 m. La ruta supera 41 m de elevación.
- [Misma receta sin sprint](../TestResults/Phase091/PracticeHardWalk/Walk.txt): alcanzado a los 102,21 s de escena (incluye countdown), en 396,88/445,12 m. La configuración y geometría coinciden con la ejecución con sprint. No se cambió la persecución entre ambas.
- [Build Windows Release Test](../TestResults/Phase091/Build_ReleaseTest.txt): `Builds/Phase091/ReleaseTest/Beatsprint.exe`, sin Development Build, 0 errores y 6 advertencias: cinco campos antiguos sin uso en RunnerMotor y una advertencia de módulo entero en AeroSky. No se retocaron esos sistemas históricos para ocultarlas.
- [Standalone 1920×1080](../TestResults/Phase091/StandaloneRelease/Phase082.txt): 129 assertions, importación/reproducción/análisis/generación WAV/MP3/OGG/FLAC, escenas, tutorial, resultados, biblioteca/playlists, guardado y 15 Legacy provisionales. Cero errores/excepciones reportados por el Player. Las victorias Legacy usan fixtures de meta; no son quince recorridos físicos.
- [Reapertura en otro proceso](../TestResults/Phase091/StandaloneRelease/Reopen.txt): 7 assertions a 1280×720; biblioteca, playlists, BPM manual, progreso provisional y aprendizaje persistidos. No certifica la presentación de todas las pantallas a esa resolución.

El lote final tuvo 32 casos válidos, cinco recetas que necesitaron más de un intento y cero casos rechazados/fallidos. No se instrumentó un contador de todos los candidatos internos descartados; no confundir esos cinco casos con el total de reparaciones geométricas.

Promedios del lote (corredores de aristas): Easy 6,17 m / 15,5 saltos exigidos / 21,64 m de ascenso acumulado; Expert 4,39 m / 26,13 saltos / 31,26 m. Las duraciones estimadas varían por composición. El tiempo de generación de Seeds.csv incluye generar dos veces; SyntheticMusic.csv mide una generación.

No se marcan pruebas manuales del autor como aprobadas. Las mediciones de frame de Editor no constituyen un benchmark standalone de 60 FPS/1080p. Todos los perfiles de prueba se aislaron del guardado del usuario. La build estable de Phase082 permanece disponible.

## Compatibilidad y límites

[Historical.txt](../TestResults/Phase091/Historical.txt) distingue hashes válidos de una discrepancia preexistente en `Parkour_v1_251106_6CE33C400174822E`. Sus bytes originales se conservaron; no se reescribió ni se fingió reparar ese asset antiguo. No se encontraron referencias a su GUID en las escenas o assets actuales de _Beatsprint. Las recetas activas válidas siguen siendo inmutables.

Los certificados son aproximaciones constructivas, con muestreo de cápsula y trayectoria; no garantizan todas las acciones humanas ni toda condición de PhysX. Los empalmes internos de pisos/rampas comparten costuras de apoyo. La cámara mantiene su colisión real; falta evaluar visualmente todas las miradas posibles en todas las variantes. La comparación perceptiva de una canción completa sigue requiriendo prueba humana; música y llegada al punto espacial continúan desacopladas.

Legacy conserva sus recetas/editorial previos. Añadir nuevos módulos a un Legacy concreto requiere una sustitución editorial explícita, no alterar una receta histórica en silencio. Las quince entradas no se declaran contenido musical final. M4A/cola de importación y UI definitiva del GDD continúan fuera del alcance autorizado de 09.1.

## Checklist manual pendiente

- [ ] Comparar Easy/Hard/Expert con la misma seed y canción.
- [ ] Recorrer islas, giros cuadrados, torre, rampas cruzadas y descenso con cámara libre.
- [ ] Fallar un salto hacia un piso inferior: progreso coherente y persecución sin protección infinita.
- [ ] Probar slide obligatorio caminando, saltando y agachado; comprobar visión de cámara.
- [ ] Verificar wall-jumps, retorno por cable, pads y climb con distintos ángulos de cámara.
- [ ] Completar Mastered y comprobar resultado, checkpoint, muerte, reintento y seed estable.
- [ ] Escuchar contraste musical en un recorrido largo y observar reactividad visual.
- [ ] Abrir los prototipos históricos y probar controles anteriores.
- [ ] Comprobar rendimiento nativo a 1080p y una resolución menor; no inferir FPS de los tests Editor.

## Archivos

[Lista de archivos creados/modificados](../TestResults/Phase091/ChangedFiles.csv), comparada contra el respaldo de inicio (excluye metas asociadas y artefactos de pruebas).

Nuevos scripts de runtime: `ParkourVerticalTuning`, `ParkourVerticalModuleGeometry`, `ParkourVerticalValidation`, `ParkourRunPressurePlanning`. Nuevas herramientas Editor: `Phase091Setup`, `Phase091Batch`, `Phase091Demo`, `Phase091GamePlay`, `Phase091MusicChecks`, `Phase091FinalVerification`, `Phase091Build`.

Se ampliaron planner, recipe/version, catálogo/enum, geometría y validador existentes, proyección de ruta, baker, harness físico, ChaseRunBalance, arranque de deadline, configuración de GameFlow, invalidación de recorridos Free y presentación/default de Practice. Se fijó explícitamente v3 para el tutorial editorial anterior.

Assets nuevos: once definiciones bajo `Assets/_Beatsprint/ParkourVertical/Modules`, configuración de demostración, escena independiente con settings propios y recetas inmutables. Se ampliaron los dos catálogos existentes; las escenas históricas no se guardaron. Se añadieron cuatro guías de esta fase y se actualizaron el índice de contexto y la guía procedural. Los `.meta` nuevos deben acompañar sus assets en un futuro commit.

Durante las pruebas aparecieron una inicialización prematura de deadline y una conexión demasiado temprana del harness al bootstrap; se corrigieron sus condiciones de inicio. La primera prueba con persecución sobre cadenas largas también detectó una captura: motivó el presupuesto finito por maniobra/aproximación y su validación adicional. Las ejecuciones finales citadas arriba corresponden a esas correcciones.

## Protección y commit

Respaldo local: `Backups/Phase091_Before`; referencia Git: `checkpoint/before-phase091`. No usar `git restore` global: había cambios de fases previas y ajustes del autor sin commit. Para rollback usar únicamente los archivos de esta fase comparados con el respaldo. Los backups, builds y perfiles de pruebas privados están excluidos del commit. No se hizo commit ni push de esta fase automáticamente.

Mensaje sugerido: `feat(parkour): add v4 vertical circuits, geometry difficulty and collision-safe traversal`
