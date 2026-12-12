# Fase 12 — decisiones para el autor (2026-12-10)

No modifica ni sustituye el GDD. Revisión artística y aceptación humana pendientes.

- Original blanco/azul con lazo azul y rostro claro, siguiendo referencias aportadas; manos redondeadas sin púas por instrucción explícita. Skins de 12.1 no producidas ni activadas.
- Nueva fuente Blender propia y reproducible, distinta del intento del autor. Rig mecánico Generic, 14 clips, Blink y materiales URP; las animaciones son candidatas a revisión, no acabado final certificado.
- Presentación Original en gameplay y retratos 3D; conserva registros de compras anteriores sin activar sus tintes provisionales durante esta revisión.
- Intro inicial anterior al reloj/countdown, omitida en reintentos y al reducir movimiento. Skip Espacio/Enter.
- Preview central con propietario único compartido con Tap BPM; nunca altera el reloj de partida.
- Carga con etapas reales y cancelación cooperativa. La construcción final de geometría sigue siendo síncrona; es una limitación pendiente de medir, no un porcentaje ficticio.
- Capas visuales independientes de la física: seis familias musicales, culling/budgets, acabado de superficies, retratos UI y trails de sprint. No cambia la versión ni el hash de las recetas.
- UI más rica manteniendo acciones y retorno contextual. Media ruleta y carrusel de skins siguen pendientes de implementación/revisión; no se presentan como realizados.
- Accesibilidad visual se añade al guardado mediante campos opcionales; sin migración destructiva.
- Conservar el manifest y audio de la demo anterior mantiene su espacio de guardado. La build nueva reutiliza el contenido local ya elegido; no crea nuevas importaciones en Assets ni incorpora música al repositorio.
- Regresiones encontradas y corregidas: caché de orejas al sustituir modelo; actualización de colores en materiales de acabado; selección demasiado amplia que incluía textos de meta. El test de audio se ajustó para seleccionar su archivo sintético por ruta, sin suponer una biblioteca vacía de una sola entrada.

Tras aprobar, trasladar las decisiones confirmadas a la siguiente versión del GDD **solo por el autor**. Revisar también proporciones/poses y nivel de intensidad del mundo antes de considerar el personaje definitivo.
