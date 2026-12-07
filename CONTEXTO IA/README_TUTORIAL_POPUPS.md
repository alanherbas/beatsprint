# FIRST FLOW — enseñanza activa

Se conserva el mismo recorrido continuo y sus tres etapas. No se han sustituido los módulos ni creado cuatro lecciones separadas.

`TutorialStep` define 15 explicaciones con ID estable, título, texto, controles, punto de presentación y acción requerida. Cubren movimiento/cámara, sprint, salto corto, salto largo, NOVAS, slide/pendientes, borde/climb, wall-run, wall-jump, impulsor, persecución, tirolina, deadline, checkpoint y ritmo opcional.

`TutorialPopup` presenta una explicación antes de su oportunidad de práctica. `TutorialDiagram` dibuja ilustraciones provisionales con geometría uGUI; la NOVA ilustrada es una estrella de cuatro puntas. Enter/Escape o Continuar cierra la explicación. **Repetir explicación** vuelve a mostrar la ayuda actual. Las instrucciones breves permanecen durante la práctica y se confirma la acción cuando ocurre.

Los saltos se comprueban al aterrizar mediante el perfil corto/largo real. Slide, climb, wall-run, wall-jump, rebote y cable usan eventos o transiciones reales del motor/evaluador existentes. Movimiento requiere desplazamiento y giro de cámara; sprint, velocidad real con la entrada correspondiente; NOVAS, incremento de colección; checkpoint, su evento real. Los conceptos de deadline y precisión opcional requieren lectura, no provocar una derrota ni un PERFECT obligatorio.

Pasar por un trigger o cerrar el texto **no certifica una habilidad física**. El guardado de etapa requiere aprendizaje de las anteriores. La meta comprueba las explicaciones/acciones pendientes y ofrece **Volver a practicar** desde un checkpoint seguro anterior. Ese traslado de práctica marca la ejecución asistida y no concede Mastered de una ejecución limpia.

La pausa didáctica utiliza `ParkourSession.SetPaused` y el mismo reloj. No consume música, gracia ni persecución, no abre además el menú de pausa y no agrega otro temporizador. Al cerrar solo se reanuda una pausa que poseía la explicación. Los saltos siguen siendo libres e inmediatos.

Se guarda aprendizaje por ID, además del progreso anterior de etapas. La migración honra las etapas ya completadas. Continuar recupera aprendizaje guardado; repetir desde el comienzo vuelve a enseñar sin borrar la progresión permanente. Los checkpoints normales conservan sus reglas y las recompensas siguen utilizando máximos ya acreditados, sin granja de NOVAS.

La explicación utiliza siempre **NOVAS**. Se describe su apariencia, utilidad para apariencias/personajes y relación con Mastered, aclarando que Free/Practice no conceden moneda gastable y que las recompensas tutorial/Legacy se confirman al ganar.

La evidencia standalone distingue pausa real y detección física de movimiento/salto de la validación por inspección/eventos de las demás habilidades. No se presenta el circuito completo como una nueva prueba humana realizada automáticamente. La lectura añade tiempo real a una primera partida; el objetivo histórico de 4–6 minutos necesita reajuste con usuarios después de incorporar todas las explicaciones.
