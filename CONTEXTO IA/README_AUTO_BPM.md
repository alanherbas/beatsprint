# Estado vigente — Fase 09.2

El detector actual es v2. Reanalizar conserva el BPM aplicado; cambiarlo requiere confirmación. Véanse [detección actual](README_BPM_DETECTION.md) y [Tap BPM](README_TAP_BPM.md). La descripción siguiente conserva el algoritmo y comportamiento históricos de 08.2.

---

# Ritmo automático — Fase 08.2

Al añadir una canción, deja el BPM vacío y pulsa **Guardar canción**. Se decodifica localmente y aparece «Analizando ritmo…». Puedes cancelar la tarea; una decodificación ya iniciada termina antes de liberar sus buffers. No se envía audio a Internet.

`OfflineTempoEstimator` utiliza `IMusicPcmSource` y la FFT multicanal de `MusicAnalysisService`. No añade otro reloj ni otro algoritmo FFT. Extrae hasta cuatro fragmentos de 18 segundos distribuidos entre principio y final; una canción breve utiliza un solo fragmento. Combina flujo espectral ponderado por energía, ataques de graves y diferencias positivas de RMS. El blanqueamiento local evita que una envolvente sostenida domine el resultado.

La búsqueda de 30–400 BPM combina autocorrelación interpolada de varios períodos con coherencia de fase de los ataques. La coherencia reduce confusiones con múltiplos de tres períodos o síncopas; la evidencia de graves evita premiar únicamente cambios de textura aguda. Una hipótesis superior a 220 BPM puede presentarse a mitad de tempo. Siempre se conservan alternativas half/double-time. El refinamiento a 0,01 BPM usa las posiciones originales de los fragmentos, sin concatenarlos artificialmente.

La FFT inicial tiene 1024 muestras y hop de un cuarto de ventana; aumenta a frecuencias de muestreo altas para conservar una ventana útil. Solo se usan buffers de ventanas, no un segundo PCM completo de toda la canción. Hay comprobaciones para silencio, tono sostenido, PCM inválido y clips demasiado cortos.

`TempoEstimate` guarda versión, BPM, confianza heurística, hipótesis alternativas, fase propuesta, diagnóstico, hash de origen, fragmentos y tiempo medido. La confianza expresa calidad de evidencia, **no una probabilidad calibrada** de haber resuelto la ambigüedad musical. Por debajo de 0,55 se recomienda revisar el ritmo. Si no se consigue una estimación, se conserva un valor editable y se avisa; no se anuncia una detección correcta.

## Correcciones y caché

En **Editar canción** puedes fijar el BPM. Se guarda `manualBpm` y se respeta al abrir, importar duplicados o jugar. **Volver a detectar ritmo** es la única acción explícita que sustituye esa corrección por una nueva estimación. Las canciones migradas conservan su BPM anterior como manual.

Opciones avanzadas muestra alternativas, confianza y ajuste de fase propuesto. Este ajuste no se aplica automáticamente: la localización del ataque tiene resolución de ventana y puede incluir retraso respecto al beat percibido. **Probar ajuste estimado** rellena el campo; Guardar confirma el cambio. El reloj sigue usando `beat n = offset + n × 60 / BPM` en segundos del archivo, nunca timestamps DSP guardados.

La caché `tempo-cache` utiliza SHA-256 del archivo, versión y parámetros del detector. Un archivo cambiado invalida el resultado; seleccionar una entrada no dispara otro análisis. Cambiar BPM/offset crea una identidad de recorrido diferente y conserva los archivos de recetas anteriores.

## Evidencia y límites

Resultados individuales: [Tempo.csv](../TestResults/Phase082/Tempo.csv). El corpus incluye 90, 110, 120, 134, 145, 160 y 180 BPM, con intro suave, golpes omitidos, compresión, estéreo en oposición de fase, pulsos half/double y un intervalo tranquilo. También se comprueban silencio y tono sostenido. `freak_it.wav` se contrasta con sus 134 BPM confirmados. Los tiempos corresponden a esta máquina y no garantizan rendimiento universal.

No se promete reconocimiento perfecto en ambient, percusión irregular, tempo variable, polirritmia o grabaciones sin pulso claro. Se estima un tempo predominante constante. No se ha evaluado un corpus amplio de géneros ni se ha implementado detección automática de compás.
