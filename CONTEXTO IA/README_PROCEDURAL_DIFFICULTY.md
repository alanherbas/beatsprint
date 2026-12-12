# Dificultad procedural — Fase 09.1

La dificultad afecta a geometría y composición; el BPM no cambia la física del jugador.

| Perfil | Valor normalizado | Efecto |
|---|---|---|
| Easy | < 0,30 | Islas más anchas, cadenas cortas, menor desnivel |
| Normal | 0,30–0,59 | Exigencia intermedia |
| Hard | 0,60–0,84 | Islas más pequeñas, más saltos y desnivel |
| Expert | ≥ 0,85 | Cadenas largas, tolerancia reducida y más combinaciones |

`ParkourVerticalTuning` expone anchura Easy/Expert (5,4/3,2 m), subida (0,35/0,8 m), longitud de cadenas (3/6), participación vertical mínima y peso de complejidad tranquila. La energía modula estas dimensiones moderadamente y, sobre todo, la selección musical. Los gaps y rampas anteriores también ajustan anchura/separación/desnivel. No se aplica un multiplicador uniforme a todo.

Las escaleras cuadradas mantienen la separación vertical necesaria entre vueltas; no se reduce esa separación para hacerlas fáciles. Las cadenas de precisión varían su cantidad y sus plataformas. La subida de una torre no es un cambio decorativo de Y.

Practice muestra los cuatro nombres de dificultad con el control existente. Practice y Free usan el catálogo real de GameGenerator; el prototipo usa otro asset. Ambos deben tener habilitados los módulos nuevos. Una partida guardada conserva su receta; para probar la generación nueva elegir otro recorrido explícitamente.

La selección opera sobre frases del MusicAnalysisProfile existente. Las zonas tranquilas reducen el peso de cadenas y tienen menor cuota vertical; las ascendentes favorecen escaleras/torres; las intensas favorecen cadenas y precisión. Las validaciones y el presupuesto musical tienen prioridad. No se cambian controles, gravedad, velocidad de canción ni PERFECT/GOOD.

Comparaciones y resultados reales se registran en [Seeds.csv](../TestResults/Phase091/Seeds.csv). Son métricas del modelo de recorrido; la valoración humana de Easy/Hard requiere probar ambos.
