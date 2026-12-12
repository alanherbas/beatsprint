# Fase 09.1 — módulos verticales

Referencia: GDD maestro §7.1–7.3, §8.1, §9, §10, §17–20. El DOCX es inalterable. Las imágenes aportadas se usan como referencia espacial, no como assets ni como arte final.

## Arquitectura

Se amplía el grafo existente, sin crear un segundo generador. `ParkourVerticalModuleGeometry` es otra parte de `ParkourModuleGeometry`: produce nodos, aristas de acciones reales y cajas orientadas que consumen tanto `RuntimeParkourWorld` como el baker de Editor. No modifica ParkourMotor ni el reloj musical.

| Módulo | Geometría / acción |
|---|---|
| PrecisionPlatformChain | Islas cuadradas, variantes directas/diagonales/zigzag y subida gradual |
| SquareStaircaseLeft / Right | Ascenso con cuatro cambios de dirección alrededor de un espacio central |
| TowerAscent | Dos vueltas ascendentes y núcleo estructural sólido visible |
| VerticalDescent | Saltos balísticos hacia islas inferiores, sin caída al vacío obligatoria |
| MultilevelStructure | Rampas y balcones con retorno superior, cambio de orientación y varios estratos |
| RooftopTransfer | Dos transferencias de azotea con distinta altura |
| SquareSpiral | Ascenso cuadrado de dos vueltas |
| PrecisionGauntlet | Cadena de islas más larga y estrecha según dificultad |
| VerticalBranch | Dos balcones a distintas alturas que se reúnen; NOVAS en una sola rama |
| CombinedVerticalParkour | Islas ascendentes seguidas de un borde marcado para climb |

Los módulos anteriores permanecen en el catálogo: curvas, rampas, gaps, slide, climb, paredes, pads y cables. Pueden preceder o seguir a los nuevos módulos mediante sus conectores. No todos los módulos nuevos tienen una mecánica distinta: staircase, tower y spiral comparten la construcción cuadrada, con distinta extensión y configuración.

## Dimensiones y puertos

Cada `ParkourSegmentPlan` conserva entrada/salida, transformaciones, distancia de progreso, dificultad, acciones y duración estimada. Los sólidos registran centro, tamaño y rotación; `ParkourVerticalValidation.Envelope` obtiene su volumen 3D y un margen configurable sin depender del eje Z global. Los conectores guardan anchura, velocidad requerida, vuelo y superficie de aterrizaje. El snapshot de capacidades procede de ParkourSettings.

En islas, el despegue y la llegada se calculan con la raíz descendente del salto mantenido real. El personaje debe llegar con velocidad normal de carrera; el sprint no es la trayectoria certificada de esos saltos. Las torres reservan 4,6 m entre vueltas para evitar que el salto golpee la losa de la siguiente planta. Los núcleos son geometría declarada y colisionable; los bordes y las NOVAS tienen presentación separada.

## Herramientas

`Tools > Beatsprint > Phase 09.1 > Open generator and individual modules` permite probar un módulo entre plataformas seguras, comparar dificultad, generar con la misma seed o una nueva y construir el showcase aparte. La escena de demostración es `Assets/_Beatsprint/Scenes/Parkour_Vertical_Demo.unity`. No sustituye los prototipos anteriores.

Configurar pesos/tipos en `Assets/_Beatsprint/ParkourVertical/Modules` y dimensiones globales en `ParkourWorldConfig.vertical`. Los visuales son blockout compartido; los futuros prefabs Blender deben conservar los sólidos y puertos certificados.

Las variantes de cadena se derivan de seed e identificador de módulo, sin usar Random global. Algunas islas alternan una reducción visual/física pequeña de anchura; el aterrizaje conserva su margen y se valida sobre el sólido real. La receta guarda las posiciones y tamaños finales.
