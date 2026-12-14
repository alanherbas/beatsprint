# Calibración musical de desarrollo — revisión del autor

La herramienta se conserva hasta que el autor confirme explícitamente que terminó de calibrar. Los offsets de fábrica NO se modifican automáticamente. Esta build es de revisión, no una versión de producción aprobada.

## Abrir y usar

- Windows: abrir `Builds/Beatsprint_Final/Beatsprint.exe`, llegar al menú principal y pulsar **F8**. En Editor: escena `Assets/_Beatsprint/Scenes/Beatsprint_Main.unity`, Play, F8; también `Beatsprint > Audio > Calibrar música`.
- Seleccionar una pista; se reproduce el archivo completo con su portada. Play/Pausa, slider y Al comienzo actúan sobre el audio real. Solo una pista musical suena; el click opcional del metrónomo es independiente.
- **Offset positivo retrasa la rejilla de beats respecto al audio; negativo la adelanta.** Ajustar ±1/5/10/25 ms o escribir un número. El flash blanco procede de la fase real de audio; la escala solo lo acompaña. Precisión visual limitada al refresco de pantalla. El click se programa con DSP, pero la latencia de salida del equipo sigue requiriendo oído humano.
- Revisar BPM original/interpretado y 0.5×/1×/2×; NO modifica la velocidad ni el tono del audio. Rango admitido por el juego:30–300 BPM. Offset:±60000 ms.
- Guardar persiste por identificador de pista/contenido. Valor anterior restaura el valor al abrir esa pista; Original recupera los metadatos base. Pulsar Guardar después de restaurar si se desea persistirlo.
- Exportar JSON escribe `rhythm-calibration-export.json` junto al save. La propia interfaz muestra la ruta. Los datos activos están en `rhythm-calibration.json`, con reemplazo seguro y copia `.previous`. No mover ni borrar estas copias antes de confirmar la calibración.
- F8/Escape/Cerrar detiene la preescucha. Los cambios guardados se aplican al conductor al iniciar una nueva partida **solo en Editor/Development builds**. Los borradores no se aplican a producción, no reemplazan el BPM manual guardado ni reescriben el catálogo.
- Al terminar, avisar al desarrollador y conservar/exportar el JSON. Únicamente tras aprobación se consolidarán valores y se excluirá la interfaz de producción.

## Catálogo

Detecta los15 Legacy y las canciones realmente presentes en Mi música; en perfil limpio con el pack actual son36 entradas (15+21). Los imports locales pueden aumentar esa cifra. Los registros ausentes no se reproducen como si estuvieran disponibles. Lista exacta de fábrica en `../Content/manifest.json`.

## Límites honestos

No se han calibrado auditivamente las canciones por el usuario. No se afirma detección perfecta de drops ni precisión audiovisual independiente de la latencia del dispositivo. El test automatizado comprueba seek real a65s, guardado, aplicación del offset y exportación; no reemplaza el ajuste de oído. No hay editor de fase de compás separado: el offset y el BPM interpretado definen la rejilla existente.
### Legacy detectados

| Nivel | Canción | Artista | BPM base |
|---|---|---|---|
| 1 | 360 | Charli xcx | 120.0 |
| 2 | Fame is a Gun | Addison Rae | 138.0 |
| 3 | DTLA | Kim Petras | 99.0 |
| 4 | Like That | Doja Cat | 106.0 |
| 5 | Unlock it (Lock It) - feat. Kim Petras and Jay Park | Charli xcx | 135.0 |
| 6 | iPod Touch | Ninajirachi | 138.0 |
| 7 | Fuck My Computer | Ninajirachi | 136.0 |
| 8 | anthems | Charli xcx | 150.0 |
| 9 | 101 | Kim Petras | 124.0 |
| 10 | Want U So Bad | Beatsprint Originals | 160.0 |
| 11 | Battery Death | Ninajirachi | 149.0 |
| 12 | SPOTLIGHT | Beatsprint Originals | 161.0 |
| 13 | Up N Down | Charli XCX | 134.0 |
| 14 | CSIRAC | Ninajirachi | 145.0 |
| 15 | Freak It | Kim Petras | 134.0 |
