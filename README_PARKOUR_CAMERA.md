# Beatsprint — cámara de parkour

ParkourOrbitCamera pertenece sólo a Parkour_Prototype. FollowCamera del runner no se modificó. Ratón mueve yaw360° y pitch limitado; el movimiento WASD usa su orientación horizontal, nunca carriles. Se puede mirar atrás, detenerse o retroceder mirando en cualquier dirección. No hay orientación forzada hacia la ruta.

## Inspector

`ParkourSettings.asset`, sección Camera:

| Campo | Inicial |
|---|---:|
| Sensitivity X/Y |0.12 /0.10 grados por pixel |
| Invert Y |false |
| Pitch mínimo/máximo |−25° /70° |
| Follow Smoothness |0.08s |
| Rotation Smoothness |0.04s |
| Camera Distance |5m, rueda permite2..10m |
| Camera FOV / Sprint FOV |65° /71° |
| Camera Tilt Intensity |1.3° |
| Landing Camera Impulse |0.08m |
| Enable Auto-Recenter |false |

Recenter opcional sólo tras2s sin ratón, mientras hay movimiento; dejar false para control libre. El delta del ratón no se multiplica por deltaTime, evitando sensibilidad dependiente del FPS. FOV/roll/impulso son moderados y acotados.

## Seguimiento y colisiones

LateUpdate sigue un pivot separado del VisualRoot, ajustado a altura de cápsula al agacharse. Suavizado de posición y ángulos independiente. SphereCast con buffer cacheado y radio0.22m contra EnvironmentMask; el jugador está en layer2 y se excluye. Ante obstáculo la cámara se acerca de inmediato para evitar penetración y recupera distancia suavemente en0.15s. Se comprueba que pivot no haya quedado dentro de un obstáculo al seguir y que el impulso de aterrizaje no empuje la cámara al suelo.

La escena usa Default(0) para entorno e Ignore Raycast(2) para cápsula/modelo; EnvironmentMask=1. La pared Chase y decoración no tienen collider. No se modificaron las capas o matriz global del proyecto. Si se cambian capas, ajustar máscara del nuevo modo y comprobar suelo, stand-up, borde y cámara.

Durante pausa no se lee rotación; ESC libera cursor y reanudar vuelve a capturarlo. Cuenta regresiva y muerte bloquean control. Checkpoint restaura orientación segura y Snap reinicia suavizados. Resultados libera cursor. No hay menú definitivo ni efectos de cámara fuertes.

Prueba automática real: delta de Mouse virtual, movimiento relativo a yaw90°, vista trasera180° y SphereCast ante pared sólida sin cámara dentro del collider. El test del obby fija headings por API para guiar WASD; no equivale a una evaluación humana de comodidad del ratón. Capturas de cámara son1920×1080; mediciones de frame corresponden al Editor, no a un Player1080p.

Revisión manual: girar360°, mirar arriba/abajo, caminarS mirando atrás, acercarse a pared y pasar por túnel agachado. Ajustar suavizados/sensibilidad para preferencia personal. Casos extremadamente estrechos pueden acercar bastante la cámara; requieren revisión artística posterior.
