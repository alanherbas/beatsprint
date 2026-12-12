# Cierre maestro — 12.12.2026

## Subfase 0: repositorio y recuperación

Repositorio real: `https://github.com/alanherbas/beatsprint.git`; raíz Unity Beatsprint, rama original `main`, HEAD inicial `53511e6`. Fetch comprobado: main y origin/main sin divergencia. Rama de trabajo: `closure/2026-12-12-final`. Se conservan las ramas y commits de checkpoints locales; no se reescribe historia ni se hace force push.

Respaldo local ignorado por Git: `Backups/Closure_20261212_Before/`, con bundle completo verificado, diff binario, inventario de estado y copia de Assets, Packages, ProjectSettings, ArtSource, Tools y CONTEXTO IA antes de cambios. No se borra ni reemplaza ningún save o asset del autor.

Había 9836 archivos de caché Unity rastreados y 456 archivos de backups rastreados. Se retiran **solo del índice**, conservándolos en disco. Se excluyen también proyectos IDE generados y el WAV comercial de Freak It, que ya existía en el historial anterior; su copia local permanece. Ese historial antiguo no se puede eliminar sin una operación de reescritura, que no está autorizada. No se suben nuevos audios comerciales, builds, perfiles QA, capturas masivas o herramientas locales de decodificación. Git LFS instalado, sin archivos LFS actuales; los nuevos assets fuente revisados no superan el límite de archivo de GitHub. No se añade una migración LFS ni servicios de pago.

Consolidación: fuentes Unity, .meta, Packages/ProjectSettings, código y herramientas, Blender editable aprobado, dependencias CSCore/Kenney con licencias y documentación técnica del autor. La biblioteca/música externa de distribución permanece fuera del repositorio. Una copia nueva del proyecto necesitará suministrar audio autorizado al track de desarrollo; no se anuncia que el WAV privado esté incluido.

## Requisitos → sistemas → aceptación

| Subfase | Sistemas reales | Evidencia requerida |
|---|---|---|
| 0 | Git, .gitignore, fuentes y documentación | Bundle, diff revisado, commit y SHA remoto |
| 1 | GameFlowController, PackagedLegacy, LevelLaunchContext, LevelLoadingPresentation, BunnybotAppearance, GameSessionBridge, ProgressionService | N→N+1, ninguna órbita adherida, compra/guardado, pausa→Legacy |
| 2 | BeatClock, previews existentes, ArtPresentationSettings, RhythmActionEvaluator | Una reproducción, cambio de BPM visual, offset por pista, ventana PERFECT acotada |
| 3 | SculptedWorldPresentation, PlayerGameHud, GameSessionBridge, ProgressionService/SaveService | Franja de checkpoint, mini reproductor real, Mastered/historial y migración |
| 4 | PremiumUi, MainMenuPreferences, MainMenuLibrary, MainMenuDemoLegacy, tutorial y resultados | Layout 720p/1080p/1440p/16:10 y retorno contextual |
| 5 | FinalWorldPresentation, MusicalArtDirection, MusicalArchitecture, ReactiveSkyController, URP | Day/Night/Club en Windows, luces incidiendo, fog y frames medidos |
| 6 | Audio local y paquete de fábrica existente | Archivos/licencias confirmados, fades y seed idempotente |
| 7 | Build/QA existente y rama de cierre | Release versionada dentro de Builds, logs, evidencia y pushes verificados |

GDD afectado: §§4–6, 8–20, 25–26. Se leyó el maestro v2.2; no se modifica. SHA256 inicial: `53E4B4F1A2961B5E450B11DEDF6F147187713B506043FDFBB8E85EF268078C1B`.

Discrepancias del encargo nuevo: Acid estaba incluida a precio0 en la pasada anterior, no existe precio definitivo superior a Aero45/Bubblegum30; se solicita al autor. El aro está creado por BunnybotAppearance como hijo de Hand_L, que hereda la escala del rig importado: se debe retirar ese adorno sin modificar la malla. La carga Legacy comienza antes de resolver Current al destino, lo que permite mostrar el tema anterior. Se mantendrá el gameplay aprobado y se corregirán estas integraciones.

Los nuevos audios de menú/resultados y las autorizaciones de contenido distribuible están pendientes de respuesta del autor. Se prepara lo independiente sin inventar canciones ni permisos. El GDD conserva estados históricos desactualizados; las instrucciones posteriores del autor delimitan este cierre. No se reconstruye Bunnybot ni se utiliza Tripo.

Riesgos: cachés previamente rastreadas, publicación accidental de audio, referencias de audio que no existen en un clone limpio, migración de compras legítimas frente a concesiones gratuitas antiguas, ownership de preview/resultados, y oscurecer plataformas con Night/Club. Se verifica cada bloque antes de su commit/push. Las pruebas previas no equivalen a aprobación manual del nuevo cierre.

Validación subfase0: Unity6000.5.5f1 batch cerró con código0, sin errores de compilación; log local en TestResults/Closure20261212/Sub0Compile.log. Diff staged --check limpio. Se conservaron textos de licencia byte a byte y YAML generado por Unity; los espacios al final de propiedades vacías se declaran en .gitattributes y se normalizaron únicamente líneas vacías finales de fuentes propias. No se anuncian nuevas pruebas manuales. Los cambios locales de capturas/TestResults anteriores no se descartan ni se incluyen masivamente en la consolidación.

## Subfase 1 — correcciones verificadas
Consolidación publicada: beae2cbe7c9c2f3eb67f88a05904c1d6b73b7ef0, upstream closure/2026-12-12-final verificado con ls-remote.

Se resuelve LevelDestination inmutable antes de abrir loading; carga, intro, reproductor y conductor comparten la misma referencia. Se retira Cosmetic orbit del rig (escala heredada de hueso), sin modificar la malla aprobada. Cambiar apariencia es idempotente y Original restaura sus materiales. Acid tiene base perlada clara y acentos lime; nuevas adquisiciones a precio cero se deniegan. El precio definitivo sigue pendiente del autor: no se inventa. Los saves antiguos no distinguen concesión gratuita de compra histórica; se conserva la propiedad existente para no retirar compras legítimas sin evidencia.

Pausa vuelve al selector del modo y conserva nivel; Menú principal queda explícito. PremiumUi sobrescribía Bloqueado con Próximamente: ahora diferencia contenido pendiente y contenido asignado bloqueado. Siguiente nivel comprueba disponibilidad/desbloqueo.

Windows QA: 38 comprobaciones PASS, errors=0, Player exit=0. Incluye meta física como fixture terminal (no recorrido humano completo), siguiente Legacy con título/artista/portada del destino, identidad de contexto, pausa/selector, etiquetas bloqueadas, las cuatro apariencias, mesh compartida, compra insuficiente, débito único y persistencia. Precio120 usado solo en fixture, NO precio de producto. Evidencia local: TestResults/Closure20261212/Sub1WindowsR2/Verification.txt y Next_Level_Destination.png. Build QA local en Builds/Release_20261212/, ruta exacta en LatestBuildPath.txt; contiene contenido local de prueba, no se presenta como paquete redistribuible autorizado. Build Succeeded, errors0, warnings7; revisión manual visual/gameplay completa pendiente. Se conservan builds anteriores.

## Subfase 2 — infraestructura musical y diagnóstico
Se amplía GameFlowController existente: una fuente persistente para menú/resultados, ownership exclusivo de la preview existente, fade de salida antes de reproducir muestra y retorno al cursor del menú suspendido. Audio ausente produce silencio correcto; los clips finales siguen pendientes de rutas/autorización. ShellAudio.asset permite menuBpm/offset, ganancias, fade y loop por cue. AeroMenuBackdrop toma PresentationBeat desde timeSamples/frecuencia de la fuente audible: BPM/offset de la preview o del menú; solo usa pulso decorativo si no hay audio.

LegacyRhythm.asset contiene 15 ajustes desactivados hasta calibración explícita: BPM, offsetMs (positivo = primer beat después del inicio), subdivisión de diagnóstico y verificación manual. Al habilitar un ajuste, destino/caché de clip/análisis/receta usan el nuevo grid. No se cambiaron offsets por adivinación. LegacyBeatProbe se puede añadir a una sesión Editor/QA para tick original y logs; no se activa en Release normal. El tick de diagnóstico por frame no es certificación de latencia audible; revisión manual por pista pendiente.

PERFECT: base50ms x escala configurable1.12 =56ms; GOOD120ms permanece. Fallback estático original conservado. La escala se limita antes de GOOD. No cambia movimiento ni velocidad musical.

Validación: build Windows Succeeded; 11 comprobaciones PASS, errors0, Player exit0, en TestResults/Closure20261212/Sub2AudioWindowsR2/. Se probaron source real/timeSamples, loop, transición menú→preview137BPM, offset, ocho selecciones rápidas, retorno, ausencia de assets y límites PERFECT/GOOD usando PCM original generado. Listener QA silenciado: esto NO acredita escucha humana ni calidad audible de loops/fades. Banco Legacy comercial y offsets manuales aún pendientes. No hay nuevos audios privados en Git.

## Subfase 3 — checkpoint, reproductor e historial
CheckpointScanPresentation sustituye la órbita como señal principal por línea transversal, extremos y barrido. Su anchura se limita al BoxCollider real y a soporte de suelo comprobado con raycasts; no modifica trigger ni añade colisiones. Activación real cambia etiqueta/color. MusicPlayerHud muestra canción/artista, portada opcional/fallback, tiempo reproducido/restante, progreso y beat del conductor. NOVAS tiene estrella de cuatro puntas. El panel ocupa esquina inferior izquierda y no reemplaza la barra de ruta.

GameResult incorpora token de intento y artista. LevelProgress añade lastRun de forma compatible con esquema3 (campos opcionales; ningún borrado/migración destructiva). Se registran derrotas e intentos separadamente de mejores marcas y Mastered; el mismo token no repite estadísticas/recompensas. Mastered conserva victoria sin muertes y todas NOVAS, sin asistencia. A+ identifica victoria sin muertes; otros umbrales normalizados por duración no están definidos canónicamente y NO se inventan: permanecen pendientes de diseño, manteniendo el rank histórico/configuración existente.

Windows: 15 PASS, errors0, exit0, TestResults/Closure20261212/Sub3HudWindowsR2/. Pruebas de persistencia/historial, derrota después de Mastered, recompensa incremental/idempotencia, Practice generado, ancho/ausencia de collider, HUD y activación real del checkpoint. Primera ronda QA falló por intentar activar durante countdown de reanudación; se corrigió el fixture para esperar ControlsAllowed, sin tocar gameplay. Captura Compact_Music_HUD revisada. La captura inicial de checkpoint quedó mal encuadrada tras teletransporte QA: no acredita presentación visual y se recapturará en QA integrado. Revisión humana de legibilidad/posición del escáner pendiente.

## Subfase 4 — layout y presentación
Opciones usa un contenedor único para controles de ancho completo; Créditos conserva dos columnas con títulos/texto/botón dentro de sus límites. Biblioteca separa título en negrita, artista y metadatos con espacios propios; estado Sin jugar antes de tener historial. Legacy reorganiza cover/título/artista/preview/estado/acción y elimina instrucciones duplicadas. Preview usa Reproduciendo muestra. Objetivo tutorial gana altura para texto y ayuda TAB sin recorte. Intro mantiene duración2.6s, añade cover si existe y no permite saltar antes de2s; resultados muestran artista.

Windows QA Sub4UiWindows: 94 PASS, errors0, exit0; resoluciones reales1280x720,1366x768,1600x900,1920x1080,2560x1440,1600x1000. Se recorren Opciones, Créditos, Tutorial, Legacy, Práctica, Mi música, Personalizar; límites de rectángulos de texto y foco. Capturas Options1280, Credits1920 y Legacy1280 revisadas. El catálogo de este fixture no contiene DemoContent: Próximamente en02–15 en esas capturas indica ausencia real de contenido del fixture, no el catálogo completo final. Se comprobará catálogo asignado en el paquete. Intro real >=2s y <3.5s, reloj <1s al habilitar control. El test no equivale a lectura humana completa, cambio DPI Windows o interacción física del explorador. Se conservaron los controladores y navegación aprobados.

## Subfase 5 — estados, iluminación real y calidad
Causas comprobadas de la escasa respuesta visual: AeroSurface/BunnybotPearl no tenían variantes de luces adicionales; Windows solo incluía PC en índice0, que los scripts trataban como Low. Se añaden variantes URP según Lit.shader del paquete instalado (_ADDITIONAL_LIGHTS, _CLUSTER_LIGHT_LOOP) y ocho luces por objeto. ClosureQuality configura mediante Editor serializado los perfiles Windows Low/Medium/High/Ultra, conservando Mobile excluido de Standalone y pipeline PC existente; no hay edición manual de YAML.

MusicalArtDirection amplía el sistema existente con Day Aero, Sunset Pop, Night Neon, Club Rush y Dream Haze, cielo/ambiente/sol/exposición/fog reales y transición configurable. La secuencia usa bloques deterministas de compases: NO se presenta como detección exacta de drops. FinalWorldPresentation reutiliza ocho moving heads en cuatro grupos acotados, spotlights que iluminan superficie y conos transparentes baratos sin colisiones/sombras. Se redistribuyen por anclas topológicas, evitan fuentes dentro de sólidos y se reducen con calidad; Low conserva emisivos sin coste de spots. Reducir movimiento detiene sweep y reducir destellos limita pulsos. Niebla exponencial y tres capas inferiores se sitúan bajo la geometría caminable mínima; Bunnybot conserva malla y obtiene rebote lumínico suave para no desaparecer de noche.

Windows Sub5VisualWindowsR4: 11 PASS, errors0, exit0; ocho spots Ultra, diferencia RGB media central al apagar SOLO luces reales0.148936 (conos permanecen), movimiento musical, Night oscuro, fog, Low y accesibilidad, fingerprint de receta idéntico. Capturas Day/Night/Club desde MISMA cámara revisadas. Muestra estacionaria120frames a1080p Ultra: media16.668ms/p95 16.710ms en Ultra9 275HX + RTX5080 Laptop. No es benchmark de recorrido completo ni prueba de hardware modesto; drawcalls no medidos. Revisar manualmente verticales, campos de fog y claridad a velocidad real en QA integrado. Primera ronda detectó índice de calidad0 y falló; se conserva evidencia del fallo, no se rebajó la condición del test.
