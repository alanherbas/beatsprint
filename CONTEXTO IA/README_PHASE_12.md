# Fase 12 — presentación musical y Bunnybot Original

Estado: **integración para revisión; aprobación artística y pruebas humanas pendientes**. No se han generado ni habilitado las skins de 12.1. El GDD y los archivos Blender del autor permanecen intactos.

## Diseño aplicado y límites

Referencias: GDD v2.2, secciones 4–5 (identidad/personaje), 8–9 (música y reloj), 12–13 (interfaz), 15–16 (audio/accesibilidad), 25.3/25.5 y 26.1. El prompt de Fase 12 autoriza construir el modelo ahora. Se conserva el lazo azul de las referencias, rostro blanco con ojos/boca azules y proporción humanoide amable. Las manos redondeadas cumplen la instrucción posterior de no usar púas. No se modifica el diseño canónico mediante el DOCX.

## Modelo editable y rig

- Fuente propia: [BunnybotOriginal.blend](../ArtSource/BunnybotOriginal/BunnybotOriginal.blend).
- Generador reproducible: [build_bunnybot_original.py](../Tools/Art/build_bunnybot_original.py).
- Exportación: [FBX](../Assets/_Beatsprint/Art/BunnybotOriginal/Models/BunnybotOriginal.fbx).
- Prefab: [BunnybotOriginal](../Assets/_Beatsprint/Resources/Characters/BunnybotOriginal.prefab).
- Materiales URP y Animator Controller: `Assets/_Beatsprint/Art/BunnybotOriginal/`.
- Evidencia: [reporte Blender](../TestResults/Phase12/BlenderModelReport.json), [importación Unity](../TestResults/Phase12/UnityModelImport.txt), vistas [frontal](../TestResults/Phase12/Bunnybot_Front.png), [lateral](../TestResults/Phase12/Bunnybot_Side.png), [tres cuartos](../TestResults/Phase12/Bunnybot_ThreeQuarter.png).

La malla tiene 30.109 triángulos, cuatro materiales y 19 huesos. Todas las piezas tienen pesos; las articulaciones usan pesos rígidos de robot, no deformación orgánica. Hay UV simples y un blendshape Blink. Clips exportados: Idle, Walk, Sprint, Jump, Air, Land, Slide, WallRunLeft/Right, WallJump, Zipline, Climb, Victory y Defeat. Son una primera tanda de animaciones robóticas; requieren revisar apoyos, penetraciones y lectura durante todas las maniobras. No hay retargeting humanoide, IK de pies ni animación facial compleja. Root motion desactivado. El rebote previo sigue en VisualRoot, separado del CharacterController.

Walk/Sprint/Idle contienen ciclos; varias acciones avanzadas usan poses sostenidas con mezcla entre estados, no secuencias artísticas terminadas. La revisión de renders corrigió el plegado de piernas del slide y separó las manos de la cabeza en Zipline. Renders de poses: [slide](../TestResults/Phase12/Pose_Slide.png), [tirolina](../TestResults/Phase12/Pose_Zipline.png), [victoria](../TestResults/Phase12/Pose_Victory.png).

`BunnybotPresentation` asigna estados del motor a clips sin controlar movimiento. `ParkourMusicFeedback.RebindCharacter` reconstruye la caché de pose al sustituir el placeholder: una primera prueba encontró que conservar la caché de orejas antigua causaba IndexOutOfRangeException; se corrigió y se repitió el ensayo. El placeholder se desactiva, no se elimina de las escenas históricas.

Para regenerar desde PowerShell en la raíz:

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe' -b --python Tools/Art/build_bunnybot_original.py -- .
```

En Unity: `Beatsprint > Art > 12 Import Original Bunnybot`. Para editar a mano, abrir la fuente propia, no `CONTEXTO IA/REFERENCIA VISUAL BUNNYBOT/Untitled.blend`. Volver a ejecutar el generador reemplaza **la fuente generada**, por lo que una edición manual propia debe guardarse aparte antes de regenerar.

En Blender: seleccionar `BunnybotOriginal` en el Outliner, activar **In Front** en la visualización del armature y usar `Ctrl+Tab` para Pose Mode. Seleccionar un hueso y `R` permite comprobar su articulación. En Dope Sheet > Action Editor se eligen los clips; Espacio reproduce. La cámara de revisión queda preparada en la fuente. El FBX se exporta con armature+malla seleccionados, escala 1, forward −Z/up Y, sin leaf bones y con todas las acciones; el script reproduce estos ajustes.

Original es gratuito y es la presentación activa. No se borran compras ni selección histórica de los saves; los tintes provisionales quedan en reserva hasta la revisión de skins. Personalizar muestra Original y el aviso de futuras apariencias. 12.1 requiere aprobación explícita del modelo y decisiones de precios; no hay nuevos precios.

## Audio, carga e intro

La selección de una canción lista en Mi música o de Legacy jugable solicita una muestra central. Usa el mismo AudioSource/propietario de preview que Tap BPM y el cargador/caché ya existente. Hay debounce, fades y duración limitada; la selección no analiza ni genera el nivel. Los clips compartidos de Legacy no se destruyen al cerrar la muestra. Tap BPM toma propiedad; salida, foco y cambio de escena limpian el preview. Ningún preview modifica el reloj de gameplay.

`LevelLoadingPresentation` muestra las etapas reales del flujo y una animación indeterminada, sin porcentaje inventado. La cancelación se confirma en un punto seguro; la decodificación o análisis en curso puede terminar antes de liberar el contexto. La generación y construcción final de mundo todavía contienen trabajo síncrono: no se afirma que toda la carga sea asíncrona ni que su animación sea continua durante ese trabajo. La cola de importación conserva su servicio y política existentes.

`LevelArrivalPresentation` revela a Bunnybot antes del primer countdown. Puede saltarse con Espacio/Enter y se omite al reducir movimiento. No inicia el reloj ni el audio, y no se ejecuta desde BeginAttempt ni en reintentos a checkpoint. Usa comprobación de obstáculos de cámara; mantiene el countdown y scheduling musical existentes.

## Mundo e interfaz

Seis familias originales de decoración: órbitas, ecualizadores, burbujas, ondas Metro, arquitectura suspendida y constelaciones. Se construyen una vez, con presupuesto, semilla visual independiente, materiales compartidos, MPB y culling por distancia/calidad. No tienen colliders. Usan el reloj, pulso y paleta existentes, incluida la lectura de explicaciones del tutorial. No se cambian la receta, superficies físicas ni rutas.

`Aero Surface` añade acabado brillante, panelado e iluminación URP a las superficies existentes mediante materiales temporales; conserva transformaciones y colliders. El color del personaje no recibe las paletas del mundo. Los efectos de acciones previos se conservan; se añaden dos trails visuales de sprint, con limpieza en pausa/reaparición.

La regresión de paletas detectó que clonar materiales después del registro del tema rompía su actualización. `AeroSurfaceBinding` ahora replica los colores de los materiales vivos del tema en orden 300, antes del pulso musical en 350. Solo selecciona sólidos `M<número>` con BoxCollider y propiedades URP; excluye textos de meta. Se conservaron los informes fallidos para distinguirlos de las repeticiones correctas.

Menú: retrato 3D del Original, símbolos nativos de modos, fondo Aero/Metro animado, botones con relieve/hover/pulsación y un clic sintetizado original. Biblioteca, Legacy, opciones y demás pantallas reutilizan los mismos componentes y sus controladores actuales. Resultados separa NOVAS, estilo, tiempo y estadísticas en tarjetas. No se ha creado todavía la media ruleta definitiva ni un carrusel de skins.

## Parámetros

Asset `Resources/ArtPresentation`: BPM decorativo del menú, intensidad, reducción de destellos, debounce/fade/fracción/duración de preview, duración de intro, presupuesto y distancia de decoración. `BunnybotPresentation`: blendSeconds y earElasticity. Opciones > Accesibilidad conserva reducir movimiento y añade intensidad visual/reducir destellos con campos aditivos retrocompatibles; no cambia el esquema 3 ni borra progreso.

## Verificación y build

Resultados y logs: [TestResults/Phase12](../TestResults/Phase12/). La primera ejecución con fallos se conserva como evidencia; no cuenta como aprobada. El informe final de pruebas debe indicar qué ejecución corresponde al DLL entregado. Las capturas y comprobaciones automáticas no equivalen a aprobación del modelo ni escucha humana.

Última versión: **196 comprobaciones standalone aprobadas, cero errores críticos registrados en estas seis tandas**:

| Tanda final | Comprobaciones | Evidencia |
| --- | ---: | --- |
| Presentación, rig, preview, intro, cancelación y seis resoluciones | 41 | [ReadyPresentation](../TestResults/Phase12/ReadyPresentation/Verification.txt) |
| Tutorial, suelo seguro, tirolina, seis rebotes físicos y perfiles Easy/Hard | 36 | [ReadyTutorial](../TestResults/Phase12/ReadyTutorial/Verification.txt) |
| Checkpoints, countdown, cursor real de AudioSource, MP3/M4A y callbacks | 60 | [ReadyAudio](../TestResults/Phase12/ReadyAudio/Verification.txt) |
| Paletas durante lectura y reaperturas sin duplicar música | 13 | [ReadyPalette](../TestResults/Phase12/ReadyPalette/Verification.txt) |
| Paquete real: tres canciones, Legacy 01, modos e importación de dos pistas | 32 | [PortableSmoke](../TestResults/Phase12/PortableSmoke/Package.txt) |
| Cuatro modos, Jugar contextual, teclado/EventSystem y Volver | 14 | [MenuSmoke](../TestResults/Phase12/MenuSmoke/UiReview.txt) |

Compilación Windows: 0 errores, 7 warnings; [reporte](../TestResults/Phase12/Build.txt). Resumen y hash exacto del DLL: [Summary.json](../TestResults/Phase12/Summary.json). Editor: importación real, canal Blink accesible y [compatibilidad de esquema 3](../TestResults/Phase12/EditorCompatibility/Report.txt) aprobados. **No se ejecutó una sesión de Editor Play Mode ni una prueba humana**. Las pruebas de meta usan fixtures identificados y las de checkpoints adelantan explícitamente el reloj para preparar las condiciones; no son recorridos humanos completos ni escucha audible, pues la automatización está silenciada. El final de canción + cinco segundos no cambió, pero su expiración completa no se repitió en esta batería; queda en checklist manual.

Seeds de perfiles: 1, 42 y 251106 con dificultades .15/.8, más el Tutorial fijo. La prueba física de cadena registra seis contactos alternados y salida segura. Resoluciones reales comprobadas: 1920×1080, 1600×900, 1366×768, 1280×720, 1920×1200 y 2560×1080. Ver [captura principal](../TestResults/Phase12/ReadyPresentation/Main_1920x1080.png), [gameplay](../TestResults/Phase12/ReadyPresentation/Gameplay_Original.png) y [resultados](../TestResults/Phase12/ReadyPresentation/Victory_results.png).

Muestra de rendimiento: Intel Core Ultra 9 275HX / RTX 5080 Laptop, Windows 1080p, 120 frames por calidad; media 16.679 ms / p95 16.811 ms en calidad 0 y media 16.683 ms / p95 16.785 ms en calidad 2. Es un fixture breve en reposo, limitado al entorno medido; **no demuestra 60 FPS durante una canción completa ni en otros equipos**. Importación durante un recorrido completo, OGG en esta nueva presentación, prueba novel, diálogos DPI/Alt-Tab y escucha humana siguen pendientes de revisión.

Autoevaluación visual orientativa de las capturas, no aprobación del autor:

```text
Palette discipline: 4/5 — Original blanco/azul; NOVAS doradas; mundo pastel diferenciado.
Style uniformity: 3/5 — acabado glossy y UI coherentes, geometría histórica aún de blockout.
Lighting depth: 3/5 — PBR, sombras y brillos; iluminación artística final pendiente.
Silhouette: 4/5 — orejas largas y proporción legible en cámara de juego y perfil.
UI intentionality: 3/5 — símbolos, retrato y tarjetas; faltan la ruleta y ajustes artísticos finales.
Feedback visibility: 3/5 — progreso/NOVAS y capas musicales visibles sin cambiar obstáculos.
```

Inventario exacto de scripts de esta fase respecto al respaldo: [SourceChanges.json](../TestResults/Phase12/SourceChanges.json). Además: `Tools/Art/`, `ArtSource/BunnybotOriginal/`, los FBX/materiales/controller/prefab indicados arriba, `Resources/AeroSurface.shader`, `Resources/ArtPresentation.asset`, `.gitignore` y esta documentación/índice. No se editaron escenas ni el GDD. ProjectSettings se verificó idéntico al respaldo inicial tras cerrar Unity. No se realizó commit global ni push.

Build Windows de revisión: [Beatsprint.exe](../Builds/Phase12/WindowsReview/Beatsprint.exe). Reproducir con `Beatsprint > Build > 12 Windows review` o `-executeMethod Beatsprint.Editor.Phase12Build.Windows`. Todo output permanece en Builds. La build de revisión no añade música privada nueva al proyecto ni al repositorio.

Comando recomendado: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/build_phase12.ps1`. Restaura ProjectSettings después de que Unity cierre completamente y conserva el DemoContent ya autorizado de la build de Fase 11, sus dos archivos de importación y sus TXT. Mantener el manifest evita cambiar el espacio de guardado de la demo; no se copian perfiles del desarrollador. Para repetir QA usar `Tools/Art/verify_phase12.ps1 -RunPrefix NombreNuevo` en un proceso PowerShell; exige una carpeta nueva para no reemplazar evidencia. Los audios de prueba sintéticos deben existir en las rutas indicadas por ese script.

Límites restantes: revisión humana de estética/poses; las acciones avanzadas todavía usan poses de transición; la animación de carga puede detenerse durante construcción síncrona; el consejo de carga es fijo; no hay música de menú definitiva ni detección infalible de drops nuevos. La reactividad reutiliza la información existente, sin afirmar identificación musical adicional. Las opciones nuevas afectan principalmente a las capas artísticas nuevas; no se declara una certificación de fotosensibilidad de todos los efectos históricos.

APIs contrastadas: [Animator.CrossFadeInFixedTime](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/animator/crossfadeinfixedtime) y [ModelImporter](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityeditor/modelimporter), además de las fuentes locales de URP instaladas. Se usó la guía Unity de animación/presentación y uGUI; no se instalaron paquetes ni servicios.

## Checklist humano — pendiente

- [ ] Aprobar proporciones, lazo, cara y materiales del Original en frontal/lateral/3/4.
- [ ] Revisar silueta y contraste en tercera persona con bloom desactivado.
- [ ] Idle, caminar y sprint: apoyos y transición sin deslizamientos molestos.
- [ ] Salto corto/largo, caída y aterrizaje: poses legibles.
- [ ] Slide: cabeza/orejas/manos no dificultan leer el paso.
- [ ] Wall-run izquierdo/derecho y rebotes alternados.
- [ ] Ledge grab y climb: brazos/pies y salida.
- [ ] Agarrar, recorrer y soltar tirolina.
- [ ] NOVAS, PERFECT/GOOD, checkpoint y Mastered.
- [ ] Tutorial desde cero, TAB y audio único durante lectura.
- [ ] Cambios de paleta suaves también con explicación abierta.
- [ ] Escuchar selección de Mi música y Legacy 01.
- [ ] Cambiar rápidamente canción, abrir Tap y cerrar: sin solapamientos.
- [ ] Salir de biblioteca o iniciar partida: preview detenido.
- [ ] Carga, cancelación y errores: navegación recuperable.
- [ ] Intro, skip y countdown: canción no empieza antes de jugar.
- [ ] Muerte normal: checkpoint y tiempo exacto; no repetir intro.
- [ ] Final de canción y cinco segundos de gracia.
- [ ] Victoria, derrota, resultados y retorno contextual.
- [ ] Playlists, importación paralela y cancelación conservan datos.
- [ ] Legacy demo: 01 jugable, 02–15 Próximamente.
- [ ] Easy/Hard y varias seeds: efectos no ocultan peligro ni NOVAS.
- [ ] 1920×1080, 1600×900, 1366×768 y 1280×720.
- [ ] Ventana/fullscreen, diálogo nativo y Alt-Tab.
- [ ] Intensidad visual, reducir movimiento y reducir destellos.
- [ ] Usuario nuevo: orientación y lectura de UI.

Commit sugerido, cuando se revise el diff: `feat(phase12): add Original Bunnybot rig and musical presentation`. No se hace commit global sobre el árbol que ya contenía cambios ajenos.
