# Estado vigente — Fase 09.2

Desde 09.1b la letalidad depende de progreso topológico consumido, independientemente del renderer y de una cercanía XYZ. 09.2 conserva esa regla y añade advertencias anticipadas con oclusión real. Véanse [integridad 09.1b](README_PHASE_091B.md) y [presentación/configuración 09.2](README_PHASE_092.md). El resto conserva etapas históricas; sus valores iniciales y gates físicos no describen el sistema vigente.

---

# Beatsprint — Chase Zone y checkpoints

ChaseZoneController y ParkourProgress usan ParkourRoute (polilínea3D con distancias acumuladas). No se usa world Z para progreso, meta o barrera. Los nodos pueden editarse manualmente y la ruta se evalúa independientemente de cámara/motor.

## Progreso y comprobación física

El jugador puede aumentar o reducir su distancia actual. Furthest conserva máximo observado, pero no reemplaza la distancia actual para persecución. Proyección: sólo segmento actual y vecinos, acceso a vecino cerca de unión, límite de cambio por desplazamiento físico real. Moverse lateralmente sobre una recta no aumenta progreso. Este mecanismo evita saltar al tramo lejano más cercano por coordenadas; no es un buscador de rutas ramificadas.

La barrera avanza monótonamente durante Active con reloj listo. Se congela durante countdown, pausa, muerte y resultados. Puede iniciar en distancia negativa: Evaluate extrapola la primera dirección para dejar ventaja detrás del spawn. La representación se orienta con tangente horizontal y sigue elevación de la ruta.

No basta con comparar dos números: el jugador debe estar detrás de la distancia consumida y físicamente dentro del corredor de esa ruta, incluyendo altura. Un piso situado20m encima no recibe muerte por proyección a ese punto. La muerte se solicita a la única sesión, que sólo la acepta una vez en estado activo. La zona representa el corredor consumido detrás de la barrera, no sólo contacto con su plano visual; volver a territorio consumido puede matar.

La escena tiene un recorrido conectado sin cruces ambiguos. Rutas futuras con ramas, pasos paralelos superpuestos o conexiones entre pisos necesitan identificadores de rama/corredores y selección explícita de conexión; no deben habilitarse suponiendo que un nearest-point global sea suficiente. Esta fase prepara Evaluate/Project y snapshot de distancia, pero no implementa ese grafo.

## Configuración

En `ParkourSettings.asset`:

| Campo | Inicial | Efecto |
|---|---:|---|
| Enable Chase Zone |true|Detiene detección/avance y oculta pared al desactivar |
| Base Chase Speed |2.2m/s|Menor que caminar6m/s; permite parar y maniobrar |
| Initial Lead Distance |18m|Ventaja inicial; no avance en countdown |
| Chase Acceleration |0|Aumento opcional por segundo activo |
| Chase Difficulty Multiplier |1|Multiplicador acotado, nunca velocidad negativa |
| Warning / Danger Distance |9m /4m|Aviso HUD y colores |
| Checkpoint Lead Distance |20m|Cota de ventaja guardada |
| Corridor Width / Vertical Reach |16m /3m|Volumen físico de terreno consumido |
| Visual Opacity |0.14|Sólo aspecto; MaterialPropertyBlock cacheado en una pared sin collider |

HUD: ventaja en metros y segundos estimados según velocidad base, barra, aviso cercano, progreso, checkpoint e intentos. La barra se satura al doble de la ventaja inicial; el número sigue mostrando ventaja real. El tiempo de ventaja es aproximado si se configura aceleración. La opacidad no afecta muerte y la pared no participa en colisiones de cámara.

## Checkpoints

Dos checkpoints físicos antes de brechas y borde. Cada ParkourCheckpoint tiene índice, Safe feet pose (posición/orientación), distancia de ruta y sesión. Antes de aceptar se verifica cápsula de pie libre y soporte bajo el spawn. El pad visual no añade collider sólido.

Se guarda posición/orientación segura, distancia, tiempo musical, índice y ventaja. La ventaja se acota entre DangerDistance+1 y CheckpointLeadDistance; no se regala siempre la ventaja máxima si se llegó muy justo. Activar no reposiciona la barrera actual. En reintento: jugador a safe pose, velocidad/slide/ledge/solicitudes reiniciadas, barrera a progresoGuardado−ventajaGuardada, cámara restaurada y countdown3s sincronizado con audio.

Sólo se acepta cada índice una vez; índices anteriores/actual no actualizan snapshot. Morir no borra ese registro. No se puede farmear ventaja entrando/saliendo repetidamente. R desde victoria comienza otra partida y limpia checkpoints. El guardado es de sesión en memoria, no persistencia en disco.

Muerte: caída bajoY−10 o volumen mortal, o corredor de Chase consumido. Dead bloquea entradas, produce feedback provisional y reintenta tras0.65s más countdown. Peticiones simultáneas de muerte no duplican intentos/eventos.

## Pruebas

`TestResults/Parkour/EditMode.txt` y `Play.txt`: proyección lateral, retroceso, barrera avanzando con jugador quieto, rechazo por altura física, muerte única, captura única de checkpoint, respawn/posición/estado/cuenta y pausa de reloj/barrera. `CoursePlay.txt`: recorrido completo con persecución habilitada, ambas activaciones y meta. No prueba ramas complejas ni geometría móvil.
# Balance del flujo de juego — Fase 08

Las escenas nuevas `Beatsprint_Main` / `Beatsprint_Game` usan `ChaseRunBalance` como política optativa. En el perfil actual, WASD normal es 6 m/s y Shift sprint 9 m/s; el crucero se calcula entre ambos y resulta 7.2 m/s. La velocidad normal ya no supera por defecto a la barrera en estos modos. La asistencia durante maniobras tiene presupuesto limitado por módulo; volver atrás no lo renueva. Los prototipos y sus recetas históricas conservan la política previa. Métricas y límites de las pruebas: [README_PHASE_08.md](README_PHASE_08.md).
