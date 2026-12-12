# Fase 09.3b — revisión 2

Solicitud del autor: 2026-12-08. Unity 6000.5.5f1, URP, Windows. Referencias: GDD maestro completo vigente en `GDD/`, §§6–9, 11.3–11.4, 13.3–14.3, 17–20. El DOCX es solo lectura; las decisiones posteriores se registran en [GDD_CHANGE_REQUEST_093B.md](GDD_CHANGE_REQUEST_093B.md). No se comienza 09.4.

## Auditoría y requisitos

La planificación anterior limitaba Free a 180 s, reducía nuevamente el objetivo por un presupuesto musical conservador y estimaba caminar con `runSpeed * .85`, más tolerancias por módulo. El movimiento real de sprint usa otra velocidad. El resultado podía finalizar mucho antes aunque las certificaciones conservadoras fueran válidas. El presupuesto anterior certificaba un límite superior; no buscaba ocupar una fracción mínima de la canción.

La cola 09.3 suspendía todos los jobs durante gameplay/resultados. El panel concatenaba estados con nombres de canciones, confusos al cambiar de etapa. El regreso de Free individual abría Main, y el contexto de biblioteca no sobrevivía al cambio de escena. El HUD tenía un botón de pausa difícil de utilizar con ratón bloqueado. M4A no tenía decoder; añadir su extensión no habría resuelto esa carencia.

| Requisito | Archivos/sistemas | Evidencia prevista y límites |
|---|---|---|
| Tiempos rápido/habitual/Mastered | ParkourCalibratedTiming, ParkourGraphPlanner, ParkourTimePlanning | Matriz de seeds y audios; comparar con travesías físicas registradas |
| Atajos | ParkourShortcutAudit | Cortes transitables comprobados con soporte/cápsula y arcos; no búsqueda exhaustiva de toda maniobra humana |
| Presión justa | ChaseRunBalance, ParkourChaseBalanceModel, ParkourRunPressurePlanning | Caminar, sprint, detenerse, retroceder y maniobras físicas aisladas |
| Deadline/Practice | ParkourSession, RuntimeParkourWorld | EOF/gracia, pausa, timeout, retry; Practice sin deadline musical |
| Retorno y HUD | GameSessionBridge, MusicLibraryReturnState, MainMenuNavigation/UI | ESC, cursor, resultados a Free; contexto por ID |
| Importar durante partida | MusicImportQueue, ImportGameplayBudget, ImportWorkGate, AudioFileLoader | Publicación real durante juego y cancelación; muestras de frames |
| M4A AAC | WindowsAacDecoder, AudioFileLoader, PreviewAudioLoader, selector | PCM, BPM, preview y partida reales en Windows; sin sonido por altavoces en automatización |

## Versionado y duración

Solo las nuevas generaciones usan receta **v6**. Las recetas v1–v5 conservan su estructura serializada y hash: no se añaden campos a sus DTO de movimiento o presupuesto. El nuevo informe y sus parámetros viajan en el snapshot `timing-v6`, incluido en el hash. Se preservan cachés/recetas anteriores: para probar la política nueva en una canción ya generada, utilizar **Nuevo recorrido** explícitamente. Reintentar no regenera.

`ParkourTimingTuning` expone objetivos por dificultad (.86/.89/.92/.93 inicialmente), intervalo admisible (.85–.95), velocidad habitual relativa, reacción, transición, giro y recuperación de persecución. El snapshot captura capacidades reales del motor; no se cambia la velocidad física. La aceleración inicial se cuenta una vez, no se inventa una parada en cada unión de plataformas.

El cálculo distingue:

- Ruta rápida: mínimo entre ambas ramas de cada módulo y cortes geométricos comprobados.
- Ruta habitual: ruta principal con velocidad y margen de maniobras configurados.
- Mastered: ruta de todas las NOVAS, incluyendo la rama que contiene recompensas y distancias de colección.

Se consideran vuelo balístico, salto corto/largo, climb, curvas, frenadas/cambios de velocidad, slide y fricción, wall-run/chain/pad y aceleración de cable. La geometría vertical genera esos costos por sus conexiones reales. Los datos físicos medidos y sus límites deben consultarse en el reporte de resultados; una fórmula no certifica la habilidad de una persona.

El generador compone módulos hasta el objetivo, valida ambas rutas y reintenta de forma determinista/acotada si el intervalo musical o el presupuesto no se cumple. No añade puertas, esperas, auto-run ni cambios de tempo. Para audio corto se reduce la exigencia de composición; no se elimina validación. Free admite generar desde 20 s dentro de los límites de PCM del loader; archivos aún menores se rechazan con mensaje claro. Configuración hasta 900 s y 320 módulos no implica soporte de cualquier archivo de ese tamaño: los límites de muestras/canales/memoria siguen vigentes.

Las NOVAS visuales no cambian. En recetas nuevas se acota la amplitud lateral del patrón sobre corredores para no convertir la colección completa en grandes desvíos incompatibles con el plazo. Las recompensas de ramas mutuamente excluyentes no se duplican. Mastered mantiene validación separada.

`ParkourShortcutAudit` comprueba cortes rectos sobre suelo continuo y saltos balísticos entre salidas/entradas de módulos no adyacentes, con cápsula y soporte. No afirma encontrar todos los atajos desde cualquier punto, wall-jump o salto humano excepcional. Es una limitación explícita de la estimación de ruta más rápida.

## Persecución y reloj

El frontier irreversible, las comprobaciones de travesía, la oclusión y las advertencias no se reemplazan. La política v6 define crucero entre caminar y sprint y recupera ventaja excesiva suavemente; puede superar ligeramente sprint cuando el jugador ya está muy lejos, con límite y aceleración. Al acercarse vuelve al crucero. No teletransporta la frontera ni la hace retroceder.

La protección de maniobra sigue siendo un presupuesto finito por conexión. No se recarga por saltar repetidamente sobre el mismo sitio. El modelo puro se comparte con la evaluación de persecución; esa evaluación sigue siendo aproximada, no simulación PhysX absoluta. Versiones anteriores conservan su política de presión.

La música utiliza el reloj DSP existente y cinco segundos de gracia. La muerte normal restaura posición/checkpoint pero conserva como mínimo el tiempo musical ya gastado, también antes de la gracia. Repetir la muerte no regala más canción. El countdown no consume tiempo activo. Timeout y reinicio completo vuelven al comienzo con la misma receta.

Practice usa la extensión solicitada, música en bucle y ningún deadline musical inapropiado, incluso si se restaura su receta histórica. Es una práctica finita configurable con el generador existente; no se implementa aquí un mundo infinito nuevo. Tutorial y Legacy mantienen sus reglas y contenido anterior.

## Importación, HUD y navegación

Se conserva la cola persistente, el staging, el commit atómico y la protección de BPM manual de 09.3. Durante gameplay una única cadena pesada avanza con gate cooperativo de menor presupuesto; se pausa al preparar reproducción/recorrido, preview o ZIP. `ImportGameplayBudget` observa tiempo de frame y memoria; si falta margen, muestra pausa real y reintenta automáticamente. Los workers no acceden a Unity objects. La exportación PCM desde Unity limita trabajo por frame durante gameplay.

Los estados del panel son generales y los contadores reales; no utiliza el nombre de la canción como mensaje de estado. Cancelar conserva registros confirmados y retira staging incompleto. No hay otro AudioSource o servicio de importación por escena.

Se retira el botón de pausa del HUD. ESC mantiene el sistema de pausa/cursor existente. Los resultados de Free ofrecen volver a biblioteca/playlist y una acción explícita Menú principal. `MusicLibraryReturnState` conserva IDs, búsqueda, orden y posiciones de scroll solo durante la sesión; no cambia el JSON de guardado. El orden lineal/shuffle de reproducción permanece separado del estado visual. No se hace el rediseño de HUD 09.4.

## M4A/AAC y dependencias

Se reutiliza **CSCore.dll**, ya distribuido bajo **Ms-PL**, y el componente Media Foundation de Windows. No se instala codec ni ejecutable externo, no se envía audio a Internet y no se modifica el original. Se incluye la licencia existente en la build.

La primera prueba descubrió que el lector genérico de CSCore devuelve cero al recibir una notificación de formato inicial. El wrapper ahora usa el SourceReader y distingue negociación inicial, muestra, tick y fin real; acepta el formato inicial negociado antes de publicar muestras y rechaza cambios incompatibles a mitad del stream. Hay límites de memoria/duración, cancelación, cierre de COM y temporales propios.

El soporte anunciado es **M4A con AAC compatible sin protección en Windows**. No se promete cualquier codec dentro de M4A, DRM, extensiones renombradas, AAC bruto `.aac` ni sistemas Windows sin componentes multimedia. La ausencia del backend produce un error recuperable. WAV, MP3, OGG y FLAC mantienen sus loaders.

Fuentes: [Microsoft: formatos soportados](https://learn.microsoft.com/en-us/windows/win32/medfound/supported-media-formats-in-media-foundation), [MPEG-4](https://learn.microsoft.com/en-us/windows/win32/medfound/mpeg-4-support-in-media-foundation), [CSCore y licencia](https://github.com/filoe/cscore), [lector y flags](https://github.com/filoe/cscore/blob/master/CSCore/MediaFoundation/MediaFoundationDecoder.cs). La compatibilidad efectiva se determina con pruebas de la build, no solamente con estas referencias.

## Herramientas y verificación

Editor: **Beatsprint → QA → 09.3b → Export current duration and chase report**. Exporta snapshot, módulos/costos, seed/hash, validación, tiempo medido cuando hay resultados y margen/velocidad de persecución. `-1` indica que no existe medición; no se sustituye por una estimación inventada.

Los harness se activan únicamente por flags QA o herramienta Editor, utilizan perfiles aislados y silencian el listener. Los fixtures AAC/WAV son originales/sintéticos. No se importó música personal al repositorio. Las pruebas físicas indican cuándo se aísla persecución o se usa un fixture de posición; no equivalen a validación manual del autor.

### Mediciones físicas observadas (2026-12-09)

Windows Release, motor/CharacterController/colliders reales. Los recorridos de esta tabla son de geometría sencilla y persecución desactivada para aislar el costo temporal; no certifican el intervalo en todas las torres o combinaciones.

| Audio | Seed | Módulos | Estimación rápida | Medido | Fracción musical |
|---|---:|---:|---:|---:|---:|
| 45 s | 45 | 23 | 41.528 s | 41.271 s | 91.713 % |
| 90 s | 90 | 45 | 80.984 s | 80.737 s | 89.708 % |
| 185 s | 185 | 92 | 165.284 s | 165.037 s | 89.209 % |

[CSV](../TestResults/Phase093b/MeasuredDuration.csv). La diferencia de unos 0.25 s incluye la llegada válida dentro del volumen final antes del último punto central; no se impone una espera para igualar estimación y medida.

En Editor, una ruta completa de NOVAS con seed 45 ganó con **93/93 NOVAS en 43.763 s**, canción de 45 s y persecución activa; ventaja final 37.591 m. Es evidencia para ese recorrido, no garantía de Mastered humano en todos los layouts.

Velocidades observadas: W 6.002 m/s; sprint 9.000; slide al inicio 9.251 (límite configurado 14, no implica que se midiera el máximo en todas las pendientes); wall-run 7.009; cable 10.000. Cable de 12 m: 1.367 s; estado Climbing: 0.617 s frente a 0.6 configurado. El fixture de pared empieza en el aire junto a una pared marcada; el de cable utiliza agarre y traversal reales; el de escalada utiliza salto mantenido hacia una superficie marcada.

Caminar en el recorrido de presión fue capturado a los **32.054 s**, en 191.798/338.810 m. Sprintar con una parada y retroceso breves ganó con ventaja final 48.418 m; velocidad media de barrera 7.815 m/s. El `songTime=0` del log después de victoria es el reset existente de BeatClock.Stop, no el tiempo de la travesía; no se usa como métrica.

La cola publicó durante gameplay en una muestra de 39 frames: media 16.842 ms, P95 16.852 ms, 175804416 bytes managed observados. Es una muestra corta sobre plataforma inicial, no un benchmark global de 60 FPS. Se corrigió la posibilidad de prolongar continuamente una pausa por frames lentos: ahora hay ventanas acotadas de trabajo/revisión para no dejar la validación sin avanzar.

La automatización física final suministra estados de entrada controlados al motor, sin cambiar su código ni colisiones; el binding de teclado humano permanece pendiente. Los primeros intentos con teclado virtual fueron intermitentes, y no se presentan como aprobaciones manuales. Se conservan los reportes intermedios fallidos.

Evidencia y estado final: [Results.txt](../TestResults/Phase093b/Results.txt). Inventario: [TaskFiles.txt](../TestResults/Phase093b/TaskFiles.txt). Protección: [Protection.txt](../TestResults/Phase093b/Protection.txt).

## Checklist del autor

### Cierre automatizado

Build Windows Release Test: compilación correcta, cero errores y seis advertencias; detalle en [Build_ReleaseTest.txt](../TestResults/Phase093b/Build_ReleaseTest.txt). Matriz final [Rechecked.csv](../TestResults/Phase093b/Rechecked.csv): **18/18 recetas aceptadas** con 45/134/300 s, dificultades .2/.55/.9, seeds 251106/42 y BPM 90/134/180 asociados a esas duraciones. La estimación rápida quedó entre **85.79 % y 93.09 %** del audio. Esto valida estimaciones y geometría, no una ejecución humana de las 18 rutas.

Windows físico: **41 comprobaciones, cero errores críticos** en [Physics/Integration.txt](../TestResults/Phase093b/Physics/Integration.txt). Editor Play Mode: **30 comprobaciones, cero errores críticos** en [EditorFinal/Integration.txt](../TestResults/Phase093b/EditorFinal/Integration.txt). Las tres mediciones de recorrido y el caso Mastered anteriores pertenecen a estas suites. El reporte general separa la regresión adicional y la aceptación manual.

La revisión final corrigió un caso corto Expert que agotaba la reparación temporal y podía dejar una composición vacía. El objetivo y la reparación ahora quedan acotados al intervalo válido y el recorrido calibrado exige un primer módulo; la combinación 45 s/.9/251106 se volvió a ejecutar satisfactoriamente. Los intentos fallidos anteriores permanecen como evidencia histórica y no se contabilizan como aprobaciones.

### Cierre de los pendientes (2026-12-09)

La regresión anterior se detenía tras 49 comprobaciones porque su fixture enviaba un único delta de ratón inmediatamente después de recuperar el cursor. El test dependía de que ese delta sobreviviera al cambio de foco/cursor y de completar ambas acciones en 0.65 s. Se corrigió **el fixture**, sin cambiar `TutorialPopup`, `ParkourInput`, la cámara ni el motor: ahora envía movimiento/ratón durante varios frames, espera la confirmación real durante un máximo de 2 s y registra distancia/ángulo. No escribe directamente el aprendizaje ni omite su detector.

Resultado Windows: **129/129 comprobaciones**, [Closure/Phase082.txt](../TestResults/Phase093b/Closure/Phase082.txt). El detector del tutorial reconoció **2.028 m de movimiento y 24.424° de cámara**, además del salto corto con aterrizaje real. Pasaron cuatro formatos, reproducción y reintento, BPM manual/automático, playlists CRUD/lineal/shuffle, ZIP, duplicados/cancelación, pausa didáctica y las **15 entradas Legacy provisionales**. Las victorias Legacy utilizan un fixture explícito de llegada para verificar flujo, resultados y progresión; no se presentan como quince travesías humanas completas ni como contenido musical oficial.

Reapertura en proceso nuevo: **7/7**, [Closure/Reopen.txt](../TestResults/Phase093b/Closure/Reopen.txt). Conservó biblioteca, pertenencia/orden/modo de playlists, BPM manual, quince victorias provisionales y acciones aprendidas. Los [logs de ejecución](../TestResults/Phase093b/Closure/Player.log) y [reapertura](../TestResults/Phase093b/Closure/ReopenPlayer.log) no contienen excepciones críticas ni el aviso JobTempAlloc observado al abortar el intento anterior. Se conservan los reportes fallidos históricos, sustituidos por este cierre; no se atribuye sin evidencia una fuga de producción al aviso anterior.

Determinismo adicional: seeds **42 y 251106**, audio sintético de 90 s/134 BPM, dificultad .55 y catálogo completo. Dos generaciones por seed, roundtrip JSON y repetición en **dos procesos de Editor independientes** conservaron exactamente los hashes. [Evidencia](../TestResults/Phase093b/Closure/Determinism.txt). Es una comprobación específica, no búsqueda exhaustiva de todas las configuraciones.

Build Release Test actual: cero errores, seis advertencias, 43.37 s de construcción. [Ejecutable](../Builds/Phase093b/ReleaseTest/Beatsprint.exe). El inventario incluye `Phase082StandaloneVerification.cs` y la ampliación de `Phase093bAudit.cs`; los controles de producción y contratos de guardado no cambian en este cierre. No quedan fallos automatizados abiertos en las suites ejecutadas. La aceptación humana y los límites de cobertura que siguen no se convierten en aprobaciones automáticas.

Pendiente de aceptación humana: usar la build final indicada en Results.txt, sin flags QA.

1. En una canción existente, Nuevo recorrido; comparar duración real y tiempo sobrante. No esperar cambios en una receta histórica sin esa acción.
2. Caminar, sprintar, detenerse brevemente y retroceder por NOVAS; verificar presión y advertencias en torres/rutas alternativas.
3. Probar una ruta completa de NOVAS y contrastar tiempo real contra la estimación.
4. Verificar ESC/Continuar, gracia, victoria, muerte normal y timeout/reinicio completo.
5. Importar una carpeta durante gameplay; comprobar avance, audio/FPS, cancelación y reapertura.
6. Probar M4A propios compatibles, preview/Tap, BPM manual/auto, playlist y archivo corrupto.
7. Volver desde resultados Free/playlist con búsqueda y scroll; probar la acción explícita Menú principal.
8. Regresión habitual de First Flow, Legacy, Practice, movimientos, NOVAS, SFX y visualizadores.

No se declara aprobado ningún punto manual sin intervención del autor. Commit sugerido: `feat: calibrate music-length parkour and chase pressure with AAC and library integration`.
