# Fase 06 — entrega y comprobaciones

## Abrir y jugar

Escena: `Assets/_Beatsprint/Scenes/Parkour_Procedural.unity`.

WASD mueve libremente; ratón controla la cámara; Shift corre; Espacio permite toque corto o salto mantenido; C/Ctrl agacha/desliza; ESC pausa; R reinicia tras ganar. Countdown: 3 segundos. Se conserva el motor de Fase 05 sin modificaciones.

Configuración: `Assets/_Beatsprint/ParkourProcedural/ParkourWorldConfig.asset`. Usar su Inspector o **Tools → Beatsprint → Phase 06** para generar explícitamente. Seed inicial: **251106**, MusicAware con el perfil expresivo existente de freak_it.wav (134 BPM). La escena ya está generada y no necesita ejecutar herramientas para jugar.

## Arquitectura y archivos

Nuevos scripts en `Assets/_Beatsprint/Scripts/Parkour/Generation/`:

- Datos: ParkourModuleDefinition, ParkourTraversalProfile, ParkourWorldConfig, ParkourGraphRecipe, ParkourGraphRecipeAsset.
- Planificación: ParkourMusicPlanning, ParkourGraphPlanner, ParkourModuleGeometry, ParkourGraphGeometry.
- Validación: ParkourGraphWitness, ParkourGraphValidator.
- Integración: ParkourGraphRoute, ParkourGraphWorld, ParkourNovaInventory, ParkourNovaPickup, ParkourSceneryAnchor.

Herramientas nuevas en `Editor/`: ParkourGraphBootstrap, ParkourWorldBaker, ParkourWorldConfigEditor, ParkourGraphChecks, ParkourGraphPlayChecks.

Assets nuevos: escena Parkour_Procedural; configuración; copia independiente de ParkourSettings; 11 definiciones de módulo; recetas inmutables y JSON bajo `ParkourProcedural/Recipes`, con sus metadatos Unity.

Scripts existentes modificados: **ParkourRoute** admite un adaptador opcional; **ChaseZoneController** delega progreso/posición física/presupuesto al grafo cuando existe; **MusicFeatureLookup.cs / MusicFeatureProvider** admite el snapshot musical inmutable. Sin adaptador/snapshot se conserva el comportamiento anterior. ParkourMotor, ParkourSession, ParkourProgress, cámara, BeatClock, música original y generador/validador runner permanecen sin cambios.

Documentos nuevos: este checklist, README_PROCEDURAL_PARKOUR_3D.md, README_PARKOUR_GRAPH_VALIDATION.md y README_CHASE_PROCEDURAL_INTEGRATION.md. Actualizados: índice README, documentación de movimiento, feedback rítmico, Fase 05.1b y generación runner para enlazar la arquitectura nueva.

Respaldo inicial: `Backups/Phase06_20261125`, manifiesto SHA256 y rama local `checkpoint/before-phase06`. Cada reconstrucción guarda además la escena destino en `Backups/Phase06_Editor`. No se hizo commit ni push de esta fase.

## Resultados reales

Los archivos de evidencia están en `TestResults/Phase06`. Los tests se ejecutan dentro de Unity 6000.5.5f1 en batch con D3D11. El AudioListener se silencia solo en ese proceso automatizado: no se modifica la mezcla guardada ni se reproduce audio por altavoces fuera de Unity.

- **Compilación:** Unity compiló y ejecutó las herramientas y las escenas. Persisten avisos antiguos de APIs obsoletas/campos runner sin uso; no se añadieron paquetes.
- **Generación:** 16/16 seeds válidas, 0 fallidas y 0 reintentos completos necesarios en el lote inicial. Todas incluyeron los 11 tipos de módulo. Se comparó JSON exacto para misma seed, hashes distintos entre seeds y roundtrip serializable. También se rechazaron conexiones rotas, salto imposible, NOVA imposible, recompensas obligatorias en ramas excluyentes e intersección no adyacente.
- **BPM:** perfiles sintéticos a 90, 134 y 180 BPM generaron grafos válidos. No se cambió el BPM de freak_it.wav para simular otras canciones. Falta de análisis produjo fallback explícito.
- **Recorrido real:** seed 251106, 28 módulos, 111 sólidos, 588.26 m de progreso equivalente, 6 checkpoints, 136 NOVAS obligatorias y 24 bonus. Un controlador de prueba usó teclado real del Input System y la API de orientación de cámara: victoria con **160/160 NOVAS, 19 saltos, 3 slides, 2 agarres y 2 climbs**, 0 muertes y 0 errores de ejecución. Sin teletransportes, sin desactivar colisiones y sin cambiar el motor. Se recorrió la rama bonus de cada bifurcación; la otra rama se verificó geométricamente, no mediante una segunda ejecución física completa.
- **Feedback conservado:** en el recorrido final se registraron 230 reproducciones SFX, 44 efectos de acción, STYLE 1500 y 102 contornos musicales. El proveedor visual utilizó el snapshot del análisis. Esto verifica reproducción/eventos, no una prueba humana de escucha o mezcla.
- **Pausa:** reloj y frontera permanecieron congelados durante una pausa real; luego continuó el recorrido.
- **Reintento y muerte real por persecución:** prueba con recorrido real hasta checkpoint, muerte deliberada y doble llamada de muerte: un solo evento, restauración exacta de pose/progreso/barrera/NOVAS, música desde checkpoint y countdown. La receta no cambió. Un reinicio completo vació las monedas y restableció el inicio; después el jugador permaneció quieto y la barrera real lo alcanzó y provocó la muerte, sin errores.
- **Idempotencia:** dos bakes consecutivos conservaron la misma receta, 111 sólidos, 160 pickups y un solo mundo/motor/sesión/reloj/AudioListener/contador. Las recetas históricas no se sobrescribieron.
- **Integridad y regresión:** los tres archivos de escena anteriores, ParkourMotor, ParkourSession y BeatClock conservaron su SHA256 inicial. Parkour_Prototype se completó otra vez en Play Mode: 3 saltos, slide, agarre/climb, 2 checkpoints, Chase activo y victoria, sin muertes ni errores; 9 efectos y 16 reproducciones SFX. Informes copiados a LegacyParkourPlay.txt y LegacyParkourFeedback.txt. Los runners anteriores se comprobaron por integridad de archivos, no se repitió una partida completa de cada uno en esta fase.
- **Capturas reales:** WideStraight, SteppingPlatforms, túneles, rampas, curvas, ledges, bifurcación y llegada en `TestResults/Phase06/*.png`. Son renders de cámara a 1920×1080; el Canvas Overlay no aparece en estas capturas.
- **Rendimiento observado:** recorrido final, mediana de frame del Editor 16.66 ms y P95 17.16 ms, con límite de 60 FPS. Generación/bake final medidos en BakedScene.txt; lote en GraphSuite.txt. **No es una medición de Player standalone a 1080p ni garantiza 60 FPS en otros equipos.**

## Contraste musical medido

Misma seed 251106: BPMOnly produjo 28 módulos, 17 saltos de grafo, 1 climb y 2 túneles; MusicAware produjo 28 módulos, 17 saltos de grafo, 2 climbs y 3 túneles. Los saltos de grafo incluyen la rama bonus; el número de despegues reales puede incluir el impulso de una escalada.

En MusicAware, las zonas HighEnergy tuvieron **1.286 maniobras/módulo**, frente a **0.143** en LowEnergy; intensidad media .696 frente a .185. HighEnergy incluyó 2 túneles, 2 climbs, plataformas elevadas, escalonadas y gap. LowEnergy tuvo 4 plataformas anchas, descenso, curva y una bifurcación. No se pretende reconocer drops/coros con certeza. Las asociaciones se hacen con tiempos de recorrido estimados: el jugador libre puede llegar antes o después de la sección que suena en directo.

Duración estimada: **195.773 s**, clip: **185.173 s**; ejecución automatizada experta: aproximadamente **127 s activos**. No hay una obligación de durar toda la canción. La meta física determina victoria; el audio conserva velocidad normal y, si acaba antes, continúa el reloj lógico en silencio. El presupuesto contiene márgenes de observación y maniobras, por eso no equivale a una predicción exacta de una ejecución rápida.

## Qué probar manualmente

No se realizaron pruebas humanas. Para aceptar los 28 puntos de Fase 06:

1. Abrir las escenas antiguas y confirmar que se ven/oyen como antes.
2. Jugar Parkour_Procedural: WASD, detenerse, retroceder, sprint, cámara libre y mirar atrás.
3. Superar rampas, curvas, gaps, plataformas elevadas/escalonadas, túneles y ledges; usar salto mantenido para gaps grandes/agarres. No hace falta saltar al beat.
4. Recorrer ambas ramas en reintentos distintos. La rama con NOVAS rosas contiene bonus; las obligatorias no están divididas entre ramas excluyentes.
5. Recoger NOVAS, activar checkpoint, caer y comprobar pose, barrera, música, contador y countdown; pausar durante juego y cuenta regresiva.
6. Detenerse para que la Chase Zone alcance al personaje; confirmar aviso, muerte y reinicio. Valorar si la presión es agradable: el ajuste inicial es conservador y configurable.
7. Llegar a FINISH, comprobar resultados, porcentaje y R. Ver PERFECT/GOOD/STYLE, escuchar SFX y observar fondos durante todo el recorrido.
8. Generar misma seed y otra seed; comparar MusicAware/BPMOnly. Comprobar legibilidad de superficies/gaps, cámara y contraste percibido entre tipos de desafío.

## Límites explícitos

El certificado es constructivo y aproximado; no demuestra matemáticamente PhysX. Solo una receta completa se recorrió físicamente recogiendo todo. Las 16 seeds tienen validación automatizada geométrica, no 16 pruebas humanas. El motor necesita velocidad/posición razonable de aproximación; sprintar sin controlar los saltos puede exceder el aterrizaje previsto.

La geometría es provisional de cajas y curvas por tramos; los colores distinguen climb/túnel/bonus. Los giros limitados evitan que el camino se pliegue sobre sí mismo. Solo hay bifurcación de dos ramas con reunión, sin grafos arbitrarios ni rutas que exijan volver atrás para Mastered. No hay generación dinámica, plataformas móviles, wall-run, enemigos, modelos finales ni Fase 07.

La aceptación de la sensación de cámara, presión de persecución, mezcla audible y contraste musical pertenece a la prueba manual. Los perfiles/recetas permiten inspección y repetición; no fuerzan música y posición a coincidir.

Commit sugerido: `feat: add deterministic music-aware 3D parkour graphs with traversal validation chase checkpoints and spatial NOVAS`
