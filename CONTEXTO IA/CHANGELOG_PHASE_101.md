# Changelog técnico — Fase 10.1

Base: GDD 2.1 del 09/12/2026; fuente solo de lectura. Las decisiones siguientes implementan su §25.2 y el prompt del autor; no declaran aceptación manual ni modifican diseño de otros modos.

- Separación de controlador, vista uGUI y audio del Tutorial; conserva GUIDs de componentes y IDs de aprendizaje.
- Tarjeta modal centrada, ilustraciones nativas por acción, velo ligero, entrada/salida con fundidos, Safe Area y objetivo contextual sin botones de gameplay.
- TAB permite revisión; ESC de modal se consume antes que pausa. La pausa previa conserva su dueño y se recupera al cerrar.
- Aviso único pendiente; suelo estable y margen de peligro antes de abrir. Se conservan explicaciones vistas tras muerte normal; reinicio completo inicia aprendizaje nuevo.
- Cinco NOVAS según inventario, acciones de movimiento/salto y eventos de parkour reales. Acreditar una explicación no simula una acción física. Etapas condicionadas a aprendizaje previo.
- Reloj maestro congelado y fondo de escucha separado del mismo clip; ducking configurable −8 dB, crossfade y restauración exacta de conductor/deadline. No existe un segundo reloj de gameplay. Fuera del Tutorial la ganancia temporal permanece en uno.
- Navegación detiene la escucha antes de destruir audio; reaparecer y desactivar limpian estado y ganancia. La importación no se pausa globalmente.
- Corrección encontrada en pruebas: el objetivo podía quedar oculto durante la preparación de reanudación por una caché de texto; se invalida al ocultar y se conserva durante preparación del transporte.
- Corrección de descarga: el Canvas independiente podía destruirse antes de TutorialPopup.OnDisable, que intentaba acceder otra vez a sus objetos. La vista ahora tiene liberación explícita e idempotente, navegación la libera antes del clip y la cancelación no repite la operación. Se probó destruir primero el Canvas y cancelar dos veces sin excepciones.
- Al quedar las quince lecciones aprendidas, el objetivo pasa a «Alcanza la meta». Si hay una explicación pendiente por falta de suelo seguro, se indica de forma contextual; TAB prioriza esa explicación cuando el objetivo anterior ya está completado.
- Evidencia final: 51 pruebas de UI/tutorial/audio de modal, 60 de audio/checkpoints y 84 de integración aprobadas. Tres intentos físicos del recorrido no lo completaron: mejor resultado 8/15 lecciones; no se marca el Tutorial completo como aprobado. La aprobación manual sigue pendiente.
- No se cambia el esquema JSON ni se borra progreso previo. No se modifica el GDD, la generación del recorrido ni los controles de otros modos.

Pendiente para el autor: percepción de los fundidos, comprensión de tarjetas, circuito completo con las tres etapas y comportamiento de todas las mecánicas; ver checklist. Si la prueba humana exige cambiar las reglas anteriores, registrar propuesta para GDD 2.2 antes de alterar el DOCX.
