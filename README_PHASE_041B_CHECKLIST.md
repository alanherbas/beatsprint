> Vigente: repetición mantenida en beats completos y vuelo adaptado al BPM. Ver README_BEAT_CADENCE.md; las cifras históricas anteriores al cambio no describen el vuelo actual.

# Fase 04.1b — comprobación manual completa

Abrir `Assets/_Beatsprint/Scenes/Procedural_Prototype.unity`. Esta escena ya contiene el nivel nuevo; no hay que ejecutar herramientas de configuración para verlo. `Prototype_01` conserva el nivel fijo y el selector de modo.

| # | Acción | Resultado esperado |
|---|---|---|
| 1 | Iniciar Play | Countdown de tres segundos, música y avance sincronizados; una sola velocidad sin W. |
| 2 | Tocar Espacio brevemente en distintos momentos | Un salto por toque en el siguiente cuarto de beat (incluido un toque que ya soltaste), altura útil, sin vuelo lento ni micro-salto. |
| 3 | Mantener Espacio diez segundos | Tras el salto inicial, un salto por beat completo dentro del rango físico viable; sin doble impulso aéreo. |
| 4 | Soltar Espacio en el aire | Termina el salto actual y no inicia otro automáticamente. |
| 5 | Saltar cerca de medios, cuartos y octavos | Aterrizajes musicalmente alineados cuando caben; no aparecen vuelos prolongados para esperar otro beat. |
| 6 | Recorrer todos los tramos con A/D | Hay frases repartidas entre carriles y enlaces de NOVAS; no hay vacíos mayores de 1.5 s en la zona coleccionable del recorrido certificado. |
| 7 | Seguir arcos elevados y grupos laterales | Las NOVAS se pueden recoger con salto y cambios razonables; permanecen legibles frente a peligros. |
| 8 | Saltar antes/durante/después de giros | Movimiento vertical estable, carriles locales correctos, cámara y música continuas. |
| 9 | Chocar con un obstáculo | Muerte, countdown, restauración de NOVAS y exactamente el mismo diseño al reintentar. |
| 10 | Pausar en suelo y en el aire; reanudar | Música/reloj congelados durante pausa; sin impulso extra ni entrada mantenida activada accidentalmente. Soltar y volver a pulsar rearma. |
| 11 | Llegar a la meta | Meta centrada, progreso 100%, total de NOVAS dinámico, victoria y resultados correctos. |
| 12 | Regenerar SAME seed desde Level generation mode | Mismo diseño; se conservan las propiedades de cobertura y jugabilidad. |
| 13 | Generar varias NEW seeds | Pistas diferentes, grupos variados, densidad continua y validación exitosa; reintentos de generación acotados. |
| 14 | Cambiar MusicTrackData a 90 o 180 BPM y regenerar | Saltos estables, visuales musicales y NOVAS alcanzables. Restaurar 134 y regenerar al terminar. |
| 15 | Probar FixedPrototype | Nivel fijo anterior, controles, HUD, peligros, NOVAS y victoria conservados. |

Los grupos principales siguen limitados a cuatro NOVAS por carril. Los enlaces pueden permanecer en el centro por seguridad, especialmente al atravesar curvas. Las zonas inicial/final de tres segundos quedan fuera del límite de huecos. Una ejecución que cambia carril dentro de curvas puede llegar a las posiciones en otro momento: el certificado usa la métrica real y vuelve al centro antes del giro.

La prolongación especial se conserva mediante `SetExtendedJumpSection(true)`: mantener Espacio allí permite el descenso prolongado. Fuera de esas secciones, mantener solo solicita saltos normales repetidos. La prueba aislada de Unity comprueba esa API; el generador no crea nuevas secciones de parkour.

Configuración: Bunnybot > Runner Motor > Landing Subdivision = Eighth Beat; Rhythm Subdivision = Quarter Beat (repetición automática). Velocidad base vigente: 16 m/s, con influencia BPM de 6%. El despegue usa cuartos y el aterrizaje octavos. Normal Jump Timing > Match Beat Cadence está activado: vuelo calculado por BPM, mínimo 0.22 s, máximo previsto 0.56 s y antelación de aterrizaje 0.035 s. Gravedad máxima 220 m/s². Los campos antiguos corresponden al modo anterior. Altura deseada 1.8 m, protegida 1.2 m. Los límites físicos y las colisiones reales prevalecen sobre una alineación imposible. Tras cambiar capacidades físicas, regenerar para actualizar el certificado.

## Evidencia automatizada del cierre

Unity compiló sin errores. Pasaron 300 casos de generación (dos lotes de 120/180), 5.040 integraciones de vuelo y 2.000 fases arbitrarias a 134 BPM. El recorrido procedural real recogió 54/54 NOVAS, atravesó cuatro giros y ganó; mantuvo la receta tras muerte/reintento y restauró los coleccionables. La prueba aislada verificó 58 vuelos normales (0.512–0.555 s observados), repetición diez segundos, pausas, liberación y prolongación especial. El nivel fijo también completó su regresión.

Informes: TestResults/Refinement041b.txt, ProceduralBatch.txt, ProceduralIntegration.txt, ProceduralPlay.txt, FlowJumpPlay.txt y TrackTurnsPlay.txt. La aceptación manual anterior evalúa lo que una simulación o un recorrido automatizado no puede decidir por ti: legibilidad, variedad percibida y sensación musical.


Actualización vigente tras aceptación de NOVAS: despegue cuantizado a cuartos, carrera base 16 m/s. Se revalidaron 300 casos de generación y la escena nueva de 672 m; Play Mode obtuvo 53/53 NOVAS. Los saltos aislados y la regresión fija terminaron con código 0. Para comparar la respuesta, tocar Espacio entre subdivisiones: ahora espera a la siguiente frontera en vez de salir fuera de ritmo. Conservar la tecla produce nuevas salidas rítmicas solo estando en suelo.

