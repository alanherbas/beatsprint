# Detección de BPM — Fase 09.2

## Estado y uso

Free > Editar canción > Detectar BPM calcula una **recomendación**, su confianza y alternativas. El BPM aplicado se muestra por separado. Reanalizar conserva el BPM manual o marcado y la referencia de recorrido; «Aplicar ritmo detectado» es una confirmación explícita para cambiarlo.

El detector offline es `OfflineTempoEstimator` **v2**, con el helper `TempoConsensus`. Reutiliza `IMusicPcmSource`, el PCM decodificado por el cargador existente y la FFT multicanal de `MusicAnalysisService`. No instala modelos, paquetes ni servicios. No reproduce audio al analizar ni modifica pitch, archivo original o reloj del juego.

## Diagnóstico medido

Se encontró la entrada local de Round & Round que el autor confirmó como referencia de 137 BPM. Se reprodujo exactamente 165 BPM con v1. Su confianza ya era baja (0,181) y 137 figuraba entre las alternativas: no era una detección segura. Ambos algoritmos leyeron el mismo PCM, a 44100 Hz y dos canales; el hash del archivo original coincide con el registrado al importar. No hay evidencia de un cambio de velocidad de reproducción ni de sample rate como causa.

La selección v1 promediaba cuatro fragmentos de 18 s y combinaba autocorrelación con coherencia sin registrar el acuerdo por sección/método. Las alternativas y sus scores tampoco estaban alineadas por índice después de insertar hipótesis half/double. La evidencia del caso apunta a ambigüedad de acentos/periodicidad y selección de hipótesis; sin beats anotados no se atribuye el error a un instrumento concreto.

En v2, los seis ganadores locales del archivo fueron 165; 68,25; 274; 274,25; 85; 274,5 BPM. Cuatro de seis apoyan la familia de 137 considerando octavas. La recomendación agregada es 137, pero el acuerdo entre métodos es solo 0,25: se conserva «Confianza baja» (0,478), en lugar de fingir certeza.

## Algoritmo

1. Hasta seis fragmentos de 24 s distribuidos desde el comienzo hasta el final; las canciones cortas usan menos fragmentos. Se leen ventanas por canal con FFT adaptada a la frecuencia de muestreo, sin mezclar estéreo en antifase mediante una suma destructiva.
2. Se conservan envolventes de novedad combinada, ataques de graves y novedad de banda ancha. Blanqueamiento local de 0,35 s, normalización robusta P99 y límites de amplitud reducen el dominio de un ataque aislado; las zonas muy débiles pesan menos.
3. Tempograma local: autocorrelación interpolada a uno, dos y tres períodos. Evidencia complementaria: periodicidad Fourier de las envolventes mediante recurrencia Goertzel. No se ejecuta FFT pesada durante gameplay.
4. Búsqueda 30–300 BPM a pasos de 0,25; combinación de media ponderada, mediana y votos por fragmento. La preferencia débil por un intervalo perceptual razonable no sustituye la evidencia. Half/double se evalúan como hipótesis, sin una división obligatoria por dos para toda estimación rápida.
5. Refinamiento de ±0,3 BPM a pasos de 0,01 según periodicidad por fragmento. Evita exigir una única fase global a través de cortes o cambios de arreglo.
6. Confianza heurística basada en fuerza, acuerdo temporal, acuerdo ACF/Fourier y competencia de otras hipótesis. Conflictos entre secciones/métodos reducen la confianza; nunca se publica 1 como certeza universal. Scores y candidatos quedan alineados.

`TempoEstimate` v2 guarda candidatos, scores, tempos por sección/método, acuerdos y diagnóstico. Las mediciones de tiempo no forman parte del determinismo musical. El offset automático sigue siendo una sugerencia de resolución de ventana, con confianza limitada; no se aplica automáticamente.

## Resultados reales

[Corpus completo](../TestResults/Phase092/Tempo.csv), [v1 previo](../TestResults/Phase092/TempoV1.csv), [assertions](../TestResults/Phase092/Checks.txt).

| Fuente | Referencia | v1 | v2 | Error v2 | Confianza v2 |
|---|---:|---:|---:|---:|---:|
| freak_it.wav | 134 | 134,00 | 134,04 | 0,04 BPM | 0,796 |
| Round & Round, archivo local del autor | 137 | 165,00 | 137,00 | 0,00 BPM | 0,478, incierto |
| Pulsos estables, 7 tempos × 6 variantes | 90/110/120/134/137/145/180 | — | 42/42 dentro de ±1 | Ver CSV | Ver CSV |
| Cuatro señales sintéticas densas | 90/134/137/180 | — | Las cuatro referencias exactas | 0,00 | 0,875–0,95 |
| Pulsos half/double | 67/268 | — | 67/268 | 0,00 | Ver CSV |
| Silencio y tono sostenido | Sin BPM definido | — | Sin estimación | No aplica | 0 |
| Cambio 110 → 145,2 | Sin tempo único | — | 145,26, incierto | No hay error único | 0,49 |

La columna de error de la fila `changing-tempo-synthetic` en el CSV se calcula contra el primer tempo (110); esa fila se excluye de la tasa de precisión de pulsos estables. No se presenta ese cambio como canción de tempo constante.

Dos análisis de cada archivo real produjeron los mismos datos excluyendo tiempo de ejecución. En esta máquina, el análisis v2 midió aproximadamente 4,66 s por cada archivo real; v1 rondó 2,3 s, con menor cobertura. Los tiempos individuales están en CSV y no garantizan rendimiento universal. Se ejecuta en Task cancelable; la UI conserva feedback y cancelación. No se ha medido un pico de memoria nuevo.

## Caché, datos y límites

La caché usa hash de contenido, versión y parámetros. V1 sigue siendo legible; no se reanaliza al seleccionar una canción ni se sobrescriben BPM existentes. El cambio de algoritmo crea una clave de caché nueva. El esquema de guardado se mantiene en 3 con campos opcionales aditivos; se admite metadata v1. Una build antigua puede desconocer metadata de detector v2: conservar las copias de guardado al comparar builds.

BPM/offset/seed aplicados siguen determinando la identidad de generación. Confirmar otro BPM invalida la referencia dependiente; no borra el audio ni recetas anteriores. Reanalizar sin confirmar no altera esa identidad. El audio del usuario no se copia al repositorio; el caso real se leyó de su cache local ya existente.

Este corpus contiene solo dos referencias musicales reales, proporcionadas por el autor. No certifica todos los géneros, compases, polirritmias, música sin percusión o tempo variable. La confianza no es una probabilidad calibrada. El ajuste manual y [Tap BPM](README_TAP_BPM.md) siguen siendo necesarios cuando la evidencia sea ambigua.