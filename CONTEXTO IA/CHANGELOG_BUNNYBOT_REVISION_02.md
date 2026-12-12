# Bunnybot Original — revisión 02

Fecha: 11/12/2026. Alcance: corrección del Original tras revisión visual del autor; no autoriza skins. La aprobación elegida accidentalmente fue anulada. Esta revisión necesita una nueva aprobación explícita.

## Cambios

- Referencias: lámina original y referencia frontal blanca/azul de `REFERENCIA VISUAL BUNNYBOT/`; GDD §§4, 5 y 25.5. DOCX y modelos del autor intactos.
- Orejas: base más ancha, interior cyan más amplio, corona redondeada y transición continua; conservada la altura total del personaje.
- Silueta: cabeza menos ancha y ligeramente más alta, pelvis perfilada, brazos de contorno longitudinal y botas algo más anchas. Sigue siendo humanoide blanco/azul.
- Codos: antes las carcasas eran óvalos verticales sobre huesos oblicuos. Ahora la geometría sigue el eje hombro–codo–muñeca; se alineó el roll y el plano de flexión. La carrera utiliza objetivos de manos con codos sobre un plano de bisagra compartido.
- Boca: interior triangular con el material `Original_Face`, exactamente el mismo usado dentro de los ojos. Se mantiene como boca debajo de los ojos.
- Acabado: menor rugosidad, capa exterior pulida, bordes acrílicos azules y gradientes más marcados. El shader anterior asignaba parámetros clearcoat sin activar su variante; ahora activa `_CLEARCOAT`. Reflectores rectangulares en Blender para reflejos amplios.
- Sin cambios a colisiones, movimiento, economía, música, checkpoints, generación o guardados. Los nombres de los clips de gameplay se conservan; `ElbowCheck` es un clip adicional de inspección.

## Archivos

- [Modelo editable Blender](../ArtSource/BunnybotOriginal/Reconstruction/BunnybotOriginal_Faithful.blend).
- [Generador reproducible](../Tools/Art/rebuild_bunnybot_faithful.py).
- [FBX Unity](../Assets/_Beatsprint/Art/BunnybotOriginal/Models/BunnybotOriginal.fbx).
- Prefab `Assets/_Beatsprint/Resources/Characters/BunnybotOriginal.prefab`, controlador y cuatro materiales en `Assets/_Beatsprint/Art/BunnybotOriginal/`.
- [Importador](../Assets/_Beatsprint/Editor/Phase12Assets.cs), [shader](../Assets/_Beatsprint/Resources/BunnybotPearl.shader), [prueba de articulación exportada](../Assets/_Beatsprint/Scripts/Game/Phase12Cases.cs).
- `.gitignore`: excluye el respaldo local `Backups/BunnybotRevision02_Before/`. El árbol ya contenía cambios anteriores; no se hizo un commit global que los mezclara.

## Revisar

- [Frente](../TestResults/Phase12Reconstruction/Bunnybot_Front.png), [lateral](../TestResults/Phase12Reconstruction/Bunnybot_Side.png), [tres cuartos](../TestResults/Phase12Reconstruction/Bunnybot_ThreeQuarter.png).
- [Carrera animada](../TestResults/Phase12Reconstruction/Bunnybot_Sprint.gif), [flexión de codos](../TestResults/Phase12Reconstruction/Bunnybot_Elbows.gif).
- [Captura real en menú Windows](../TestResults/Phase12Reconstruction/Bunnybot02Presentation/Main_1920x1080.png), [gameplay](../TestResults/Phase12Reconstruction/Bunnybot02Presentation/Gameplay_Original.png).
- Build de revisión: `Builds/Phase12/Reconstruction/Beatsprint.exe`. No equivale a aprobación artística o cierre de toda la Fase 12.

## Evidencia técnica

Blender: 30 huesos, 4 materiales, 15 clips, 76.561 triángulos. Máxima separación entre pivotes de codo: 0,000000249 m; diferencia máxima entre ejes de bisagra: 0° en las secuencias comprobadas. [Informe](../TestResults/Phase12Reconstruction/BunnybotReport.json).

Unity/Windows: importación con 47.079 vértices (duplicados de UV/normales), sin colliders ni root motion. El clip exportado `ElbowCheck` recorre 95°; producto escalar entre ejes de codo/hombro 0,999999. Compilación Release correcta, 0 errores y 7 warnings del proyecto. [Build](../TestResults/Phase12Reconstruction/Build.txt), [importación](../TestResults/Phase12Reconstruction/UnityModelImport.txt).

Regresión automatizada: 201/201 comprobaciones aprobadas (presentación 46, tutorial 36, audio 60, paleta 13, paquete portable 32 y navegación 14), sin excepciones críticas en los logs. [Resumen de QA](../TestResults/Phase12Reconstruction/BunnybotRevision02_QA_Summary.txt). Resultados finales en `TestResults/Phase12Reconstruction/Bunnybot02*/`. El listener está silenciado en QA: verificar cursores musicales no equivale a escucha humana. El ensayo de resultados usa una llegada preparada, no una partida humana completa. No se ejecutó revisión manual de Play Mode por el autor en esta revisión.

## Ajustes y reproducción

En Blender abrir el `.blend`, seleccionar `BunnybotOriginal` y usar Pose Mode / Action Editor: `Idle`, `Walk`, `Sprint` o `ElbowCheck`. La superficie tiene grupos por hueso; el objeto `BunnybotOriginal_Surface` conserva UV y atributos de color. El generador reconstruye el archivo: conservar por separado cualquier edición manual antes de volver a ejecutarlo.

En Unity: materiales `Original_*`, controles `Gloss`, `Metal`, `Acrylic edge tint` y `Blue depth gradient`. El importador fija los valores base; para cambios permanentes editar sus parámetros también.

Desde la raíz del proyecto:

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe' --background --python Tools/Art/rebuild_bunnybot_faithful.py -- "$PWD"
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/build_visual_reconstruction.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/verify_visual_reconstruction.ps1 -RunPrefix Revision02Repeat
```

El prefijo de QA debe ser nuevo; no sobrescribe evidencia anterior. Todo build permanece dentro de `Builds/`. Tras validar la nueva copia se eliminaron 20 carpetas de builds anteriores; se conserva únicamente `Builds/Phase12/Reconstruction/`. No se eliminaron fuentes, guardados ni evidencia de pruebas.

## Validación manual pendiente

- [PENDIENTE] Frente, perfil y tres cuartos comparados con la referencia original.
- [PENDIENTE] Orejas suficientemente anchas, sin lectura de antenas.
- [PENDIENTE] Proporciones humanoides, manos y pies satisfactorios.
- [PENDIENTE] Boca triangular azul a juego con ojos; lectura claramente de boca.
- [PENDIENTE] Brillos y reflejos de estilo Frutiger satisfactorios en Blender y Unity.
- [PENDIENTE] Ver `Bunnybot_Elbows.gif`: sin torsión ni desplazamiento aparente del codo.
- [PENDIENTE] Carrera, salto, aterrizaje, slide, wall-run, escalada y tirolina en gameplay.
- [PENDIENTE] Transiciones entre animaciones sin saltos visuales.
- [PENDIENTE] Aprobación explícita del Original antes de Aero, Bubblegum o Acid.

Limitaciones: cuatro materiales opacos con ilusión acrílica y capa pulida, no refracción volumétrica. No hay una afirmación de copia geométrica exacta de una imagen 2D; la fidelidad final la determina el autor. Las pruebas de ejes no sustituyen esa revisión estética.

Nota para GDD: concreciones visuales de los requisitos vigentes y correcciones solicitadas por el autor; no se cambia el canon ni se edita el maestro.

Commit sugerido tras revisar el diff: `fix(bunnybot): align elbow rig and refine Original silhouette and glossy finish`.


## Corrección posterior — sentido de flexión de brazos, 11/12/2026

El autor indicó que el aspecto le gustaba pero veía los brazos invertidos en el GIF. Se conserva exactamente la geometría (SHA256 `15fa5719fc37760cb3b583aacb0e1fc7e87b8acbf06e7980d3c4ce49eb7c4f74`), materiales, proporciones y rig de reposo de revisión 02. Solo se corrigen poses/animaciones; el Original todavía requiere revisar esta corrección antes de las skins.

Causa: `arm_target` elegía el codo delante de la línea hombro–muñeca, produciendo flexión negativa: Walk −56,27° a −16,64°; Sprint −101,05° a −55,86°. Los ejes eran paralelos, por lo que la prueba anterior de alineación aprobaba incluso la flexión invertida.

Solución: elegir el codo detrás de dicha línea y orientar la normal de la bisagra conservando el roll del rig de reposo. La flexión pasa a ser positiva en Walk, Sprint, tirolina y celebración. El comprobador Blender ahora rechaza flexión negativa; la prueba Windows compara ambos brazos de Walk/Sprint con el sentido de `ElbowCheck`, además de la alineación de ejes.

Archivos adicionales tocados: generador Blender, `.blend`, FBX/clips/controlador/prefab regenerados, `Phase12Cases.cs`, filtro opcional `-CharacterOnly` del script de QA, `.gitignore` para el respaldo local. Sin cambios al shader/materiales, física, música, guardados o reglas de juego.

Revisar [carrera corregida](../TestResults/Phase12Reconstruction/Bunnybot_Sprint_ArmFix.gif) y [vista lateral animada](../TestResults/Phase12Reconstruction/Bunnybot_Arms_Side.gif). El clip de flexión aislada conserva su sentido correcto; el fallo estaba en las poses resueltas para gameplay.

Verificación técnica: build Windows correcta, cero errores y siete warnings del proyecto. La revisión actual pasó 83/83 comprobaciones automatizadas (personaje/presentación 47, tutorial físico 36), sin excepciones críticas. Los resultados actuales de personaje están en `TestResults/Phase12Reconstruction/ArmDirectionPresentation/` y `ArmDirectionTutorial/`; las 201 comprobaciones anteriores pertenecen a la revisión 02, no se presentan como una nueva ejecución completa. Comparación de geometría y métricas en `ArmDirection_Before.json` y `BunnybotReport.json`.

Pendiente manual: observar ambos brazos durante carrera de frente/perfil y transición a salto/tirolina; aprobar la animación. GDD sin cambios. Commit sugerido: `fix(bunnybot): correct IK elbow bend direction and prevent inverted flexion`.
