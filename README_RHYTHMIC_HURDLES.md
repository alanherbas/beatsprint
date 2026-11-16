# Vallas sincronizadas con el salto mantenido — versión 7

## Auditoría antes de modificar

La receta revisada (04DF18E85B9031AEE1A0DF69, 134 BPM) contenía nueve vallas bajas. Cuatro ya estaban centradas en medios beats; otras cuatro estaban en beats enteros, justo al despegar, y una recompensa estaba en el beat 79.04334, fuera de la rejilla. Las filas normales usaban `Beat Subdivision=2`, pero admitían tanto fases 0 como 0.5. Las vallas de recompensa se colocaban mediante una resta temporal o el centro de un grupo de NOVAS, sin cuantización final.

Además, recorrer una curva por los carriles interior/exterior cambiaba el avance longitudinal por la métrica del arco. Aunque un obstáculo estuviera en un medio beat para el centro, el jugador podía llegar a otro tiempo tras girar en otro carril.

## Corrección

`RhythmHurdlePlacement` verifica la ventana completa de paso del collider, incluyendo profundidad de la valla, radio del CharacterController, margen vertical, incertidumbre de llegada de 50 ms y retrasos de observación de despegue de 0/16.7/33.3 ms. Usa exactamente `NormalJumpTiming.Plan`, con el BPM y offset guardados; no crea un reloj nuevo.

El generador ensaya posiciones cercanas sobre la rejilla configurada. Una posición solo se admite si el salto mantenido sobre beats completos supera toda la valla. No basta con que su centro tenga un índice de beat redondeado. Las filas que incluyen una valla se desplazan juntas para conservar sus combinaciones y se comprueban separaciones, zonas seguras y exclusión de curvas. Si no hay una posición segura, se omite la valla de manera determinista y se registra; no se fuerza un patrón imposible. Después se revalida la llegada y la recolección de todas las NOVAS.

`ProceduralLevelConfig.Hurdle Beat Subdivision` es 2 inicialmente (medios beats). También se probaron 4 y 8. El validador puede rechazar fases de esa rejilla que no tengan altura suficiente. En el nivel aplicado las nueve vallas quedaron en fase 0.5: el personaje despega en el beat entero y atraviesa la valla mientras está en el aire. Los bloques altos siguen exigiendo cambios de carril.

Las recetas nuevas guardan `centerlineTiming=true`. `ProceduralLevelMode` lo aplica únicamente al modo procedural de versión 7 o posterior: la distancia sobre la ruta avanza igual en los tres carriles, sin adelantar/retrasar las siguientes vallas por tomar una curva. No se modifica la transición lateral ni el salto. La velocidad física alrededor de la esquina varía según el radio del carril para conservar el tiempo longitudinal. El modo fijo y las recetas anteriores mantienen su métrica anterior.

Las recetas antiguas conservan sus datos; para obtener esta corrección hay que generar con la versión actual. Las escenas Prototype_01 y Procedural_Prototype ya se reconstruyeron mediante Editor con respaldo. Se conservó la seed 1880298261; receta activa 7FFA1FF02C8576F2F1AB9586, 672 m/42 s, 53 NOVAS, 15 obstáculos y tres giros. Se desplazaron cinco filas y no se eliminó ninguna de las nueve vallas bajas de este nivel.

## Pruebas reales

- Compilación de Unity completada sin errores.
- Refinamiento: 120 casos semilla/BPM; cero fallidos, 55 reparados. Se certificaron 678 vallas bajas; 306 filas se desplazaron y 55 vallas candidatas incompatibles se omitieron. Pasaron determinismo, cobertura de NOVAS y ambas rutas certificadas.
- Regresión: otros 180 casos, cero fallidos, 81 reparados y 180 geometrías distintas. Los nueve rechazos esperados incluyen el caso corto conservador ya documentado de 180 BPM.
- Rejillas: 18 casos adicionales a 90/134/180 BPM, subdivisiones 2/4/8, dos semillas y offsets 0/0.137 s. Se comprobaron 130 vallas bajas y certificados de recolección completa.
- Play Mode del nivel original generado: obstáculos activos, 53/53 NOVAS, tres giros, muerte/reintento, pausa y victoria al 100%. Duración observada 41.984 s; mediana de frame del Editor 16.66 ms y p95 17.11 ms (no benchmark standalone).
- Play Mode específico: tres recorridos completos manteniendo Espacio desde el inicio. En cada recorrido se recolocaron temporalmente todas las nueve vallas en el carril de prueba (-1, 0, +1), conservando sus distancias y dimensiones. Cero muertes, cadencia entera sin beats omitidos y victoria en los tres. Error máximo observado entre tiempo de ruta y reloj musical: 0.040018 s, dentro del margen del certificado.

La prueba específica desactiva los bloques altos solo durante esa prueba de vallas y descarta los cambios al salir. El nivel guardado conserva sus obstáculos en los carriles originales; el recorrido general anterior los mantuvo todos activos. La simulación es conservadora y cubre los márgenes indicados, no garantiza una sincronización física perfecta con cualquier caída extrema de FPS.

Informes: TestResults/Refinement041b.txt, ProceduralBatch.txt, RhythmHurdleGrid.txt, RhythmHurdlePlay.txt y ProceduralPlay.txt. Entrada de prueba batch: `Beatsprint.Editor.RhythmHurdlePlayCheck.GridAndBatch`.

## Archivos

Nuevos: Scripts/Procedural/RhythmHurdlePlacement.cs y Editor/RhythmHurdlePlayCheck.cs.
Modificados: ProceduralPlanner, ProceduralRecipe (versión 7 y diagnóstico), ProceduralLevelConfig (rejilla de vallas), ProceduralValidator (tiempo central de ruta), RunnerMotor y ProceduralLevelMode (avance procedural independiente del carril), RefinementValidation, escenas y receta generada. La física de salto, la velocidad base de 16 m/s y MusicConductor/BeatClock no cambiaron.

Prueba manual: abrir Procedural_Prototype, esperar countdown y mantener Espacio. Recorrer las vallas bajas manteniendo el salto rítmico; esquivar los bloques altos. Cambiar de carril durante un giro y comprobar que las siguientes vallas mantienen la fase. El nivel fijo no recibe la garantía de alineación procedural.

Commit sugerido: `fix: align procedural hurdles to held-jump clearance and preserve timing across lanes`

La regresión final del nivel fijo también pasó en Play Mode: ambos giros, ocho cambios A/D, saltos en las curvas (2/2), música continua, cámara, muerte/reintento y victoria. Las pruebas de vallas por carril y del nivel fijo finalizaron con código 0. No se detectaron errores de compilación/ejecución en los registros finales.
