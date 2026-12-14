# Aceptación de entrega — 14 diciembre 2026

## Resultado y alcance

Release Windows x64 Unity6000.5.5f1/URP, Development Build desactivado. Fuente35c3143 (los commits posteriores de informe/empaquetado no cambian gameplay). No se reconstruyó Bunnybot, física, movimiento, menús aprobados ni generación. El GDDv2.2 describe estados históricos de demo01/prototipo: prevalecen los15Legacy y el modelo aprobados expresamente por el autor. DOCX intacto.

## P0/P1/P2: estado real

| Prioridad | Ítem / archivos principales | Cambio / estado | Evidencia |
|---|---|---|---|
|P0|JSON autor, manifest, DemoPackage, SaveService|CAMBIADO; probado en build|35registros exactos; Audio91; copia JSON/hash y Calibration.csv|
|P0|CSIRAC/anthems y catálogo23|CAMBIADO; probado en build limpio aislado|23lecturas/decoders;0ausentes, migración idempotente y BPM manual posterior conservado|
|P0|F8 / GameFlowController|CAMBIADO; probado en build|Debugfalse, sin componente ni entrada F8; utilidad de Editor preservada|
|P0|Loading / SelectionPreview, Rhythm/ShellAudio|CAMBIADO; probado en build|preview de destino suave; fix de cancelación por generación; Content22 y Audio91 desde paquete|
|P0|Countdown / PlayerGameHud|CAMBIADO; probado en build|centro en1920×1080,1600×900,1280×720,1366×768; Geometry12|
|P0|CheckpointScanPresentation / Toast|CAMBIADO; probado en build|normales/rotaciones/inclinaciones, sin placa negra, feedback glass. Curvas de cada nivel: pendiente prueba manual|
|P1|ZiplinePlacement y presentación|CAMBIADO; probado en build|cable generado real: E, ida/vuelta, llegada segura; Signals22; sin cambiar plataformas ni velocidades|
|P1|Impulsores/caídas/chase|VERIFICADO en build|P027, Physics67, CheckpointAudio60; preserve reglas/hitbox ya aprobadas|
|P1|BunnybotPearl, superficies, paredes, focos, decoraciones|CAMBIADO; probado en build|Night9, Visual11, Signals22, capturas4skins/materiales reales. Intensidad artística final: pendiente prueba manual|
|P1|Tutorial/ruleta/playlist drag|CAMBIADO; probado en build|Selectors18 y Ui94; snapshot ghost, placeholder/easing, autoscroll y persistencia; checks/ZIP previos conservados|
|P1|15Legacy, Tutorial, Mi música, Práctica, saves|VERIFICADO en build y banco Editor|Legacy197, Tutorial36, Library34, Physics67, Editor32; pruebas de llegada/entrada controladas, no15partidas humanas completas|
|P2|AudioFileLoader / PreparedMusicCache|CAMBIADO; probado en build|69checks/34pistas; muestras/perfiles idénticos antes/después; límites y claves de invalidación|

No hay bloqueo técnico conocido tras las repeticiones aprobadas. No equivale a aprobación manual del autor. Informes [QA_Summary.txt](../TestResults/Delivery20261214/QA_Summary.txt), [archivos modificados](../TestResults/Delivery20261214/ModifiedFiles.txt), [changelog GDD pendiente](CHANGELOG_GDD_PENDING.md).

## Calibración real y portabilidad

Fuente del autor: `C:/Users/HP/AppData/LocalLow/DefaultCompany/Beatsprint/BeatsprintClassDemo095/rhythm-calibration.json`.
Copia exacta de desarrollo: `Backups/Delivery20261214/rhythm-calibration.json` y [AuthorCalibration_20261214.json](Calibration/AuthorCalibration_20261214.json). SHA2565BF5101CE88E8D574585133648EEF680646B0F69410F7584C5F2D742E948C604, igual al original. La copia de desarrollo NO se incluye en la distribución.

[Tabla completa35filas, ID y valores anteriores/nuevos](../TestResults/Delivery20261214/Calibration.csv). BPM se conserva salvo Round & Round138→137. Offsets en milisegundos; positivo retrasa la rejilla, negativo adelanta. Datos se asignan una vez y se convierten a segundos, nunca se suman al offset anterior. Identidad por ID/hash; cero IDs desconocidos/conflictos. Las referencias al mismo contenido reutilizan su calibración. Anthems150/225ms y CSIRAC145/0ms vuelven al catálogo usando bytes ya presentes para Legacy8/14. Catálogo final23precargadas/15Legacy, rutas relativas, carátulas existentes;0archivos faltantes. Archivos externos movidos siguen relocalizables. F8 no registrado en release, conservado únicamente como utilidad de desarrollo.

## Medidas y límites

Mismo PC: Intel Core Ultra9 275HX y RTX5080 Laptop GPU. [Datos34pistas antes/después](../TestResults/Delivery20261214/LoadTimes.csv): decodificación media3400.73→993.55ms; análisis frío inicial1557.64ms vs lectura de caché caliente85.52ms. Los34fingerprints coinciden exactamente. Perfiles propios comprimidos:34archivos/24.4MB, sin duplicar audio, con fingerprint y clave hash+BPM+offset+parámetros/versión. Cambiar seed reutiliza análisis y sigue invalidando receta según el contrato existente. Se evita trabajo redundante y la copia PCM usa presupuesto3ms; no se promete reproducción instantánea ni se confunden esos tiempos con tiempo total de carga. Mediciones incluyen actividad de QA y no son benchmark controlado entre máquinas.

Render estacionario Ultra1080p: media16.668ms,p9516.687ms. Recorrido físico con importación:37.494s,2249frames,media16.668ms,p9516.737ms,máximo18.009ms; completadas1→8 de12. Gracia observada4.995s, regla lógica5s intacta. No garantiza60FPS en todo PC/ruta. Listener silenciado en automatización: escucha, brillo subjetivo y manos/teclado reales siguen en checklist.

Compilación0errores/6warnings históricos. Se conservó el fallo intermedio Final_R2_ContentInteraction: una preview pendiente bloqueaba el cue intro. Corrección de ownership/generación probada en Candidate_R3 y en EXE empaquetado; no se contó el fallo como PASS. Los logs completos están junto a los informes locales, excluidos de Git por regla general de logs.

## Build y reproducción

[EXE](../Builds/Beatsprint_Final/Beatsprint.exe) y [ZIP](../Builds/Beatsprint_Final.zip), directamente en Builds, sin subcarpetas por fecha. [Manifest/hashes/commit/fecha](../TestResults/Delivery20261214/FinalPackage.txt); `BUILD_INFO.txt` dentro del paquete lleva fecha de generación y fuente. Desarrollo desactivado, F8 cerrado. Contiene23canciones,15Legacy,34perfiles preparados y4cues, controles/licencias/Formulario con URL del autor. Uso personal; no se publicó un release público ni se afirma permiso de redistribución comercial. No incluye GDD, calibración privada, perfiles de usuario, formularios Word ni fuentes Blender. KenneyCC0, CSCoreMsPL y LiberationSansOFL conservan atribuciones.

Reproducir desde raíz: establecer `$env:BEATSPRINT_BUILD_TARGET='Builds/Beatsprint_DeliveryCandidate'`; ejecutar `Tools/Build/BuildDelivery.ps1`. Probar con `Tools/Build/VerifyDelivery.ps1 -Binary Builds/Beatsprint_DeliveryCandidate/Beatsprint.exe` y prefijo nuevo. Respaldar la carpeta final previa sin sobrescribir; ejecutar Unity batch `-executeMethod Beatsprint.Editor.PersonalBuildPackage.CreateDelivery`, y `Tools/Build/FinalizeDelivery.ps1 -Reports` con rutas de informes PASS. Scripts rehúsan sobrescribir ZIP/evidencia. Perfiles de pruebas aislados mediante `--bs-selftest`; no dependen del LocalLow del desarrollador.

## Mini checklist MANUAL — pendiente de validación del autor

1. [ ] Abrir la carpeta final en otro directorio/PC; F8 no abre pantalla.
2. [ ] CSIRAC, anthems y otra precargada: portada, preview, Jugar y guardar/reabrir.
3. [ ] Escuchar offsets importados en360, Round & Round y una Ninajirachi.
4. [ ] Menú→previewA/B→alt-tab→loading→intro/countdown: audio único y suave.
5. [ ] Cancelar una carga y volver; menú y selección correctos, sin audio oculto.
6. [ ] Countdown centrado y legible en ventana/1080p/720p; bip alineado.
7. [ ] Tutorial: títulos dentro, único inicio, TAB/pausa/tirolina sin bloqueo.
8. [ ] Checkpoint en curva/rampa: alineación, glass discreto y tres respawns con música correcta.
9. [ ] Cable visible, E desde borde, ida/vuelta y soltar; pad activa también en extremos.
10. [ ] Cuatro skins de noche, paredes de colores y bordes LED; ningún halo gigante/bolita auxiliar de día.
11. [ ] Decoración orientada sin seguir al jugador, viñeta blanca suave y alarma roja prioritaria.
12. [ ] Drag de playlist con scroll y textos largos; orden persiste; checks/ZIP siguen correctos.
13. [ ] Legacy siguiente nivel: canción/portada destino, victoria/derrota, Mastered y NOVAS sin duplicar.
14. [ ] Importación activa jugando/cancelar; Mi música, Práctica y guardados siguen utilizables.
15. [ ] Presets y accesibilidad en PC objetivo, sin fallos críticos en Player.log.
## Cierre verificado
Generación14.12.2026 02:42:26(-04:00). ZIP308archivos,583658583bytes, SHA256DA72B96087A29DC2A351001A245D883ED3F88590796E8793F5DFDAD48A43C0E9; cada entrada cotejada. DLL54E3F1DD2D0776F831FF7987942D5B61C8EBE79666D59D16C2592EEE6C090FE8.18bancos/932comprobaciones;219repeticiones desde paquete no se suman como casos únicos. Último Editor32PASS/errors0;21Player.logs revisados sin prefijos críticos. Release sin componente F8. Fecha real en BUILD_INFO.txt, no en timestamp del stub EXE de Unity.

Rama stabilize/2026-12-14-delivery, origin privado alanherbas/beatsprint. Checkpoint809dc1d; audio/calibración1b2bd0e; geometría8ab12c8; UXed342e1; nochedfcae73; ownership/caché35c3143. Publicados sin forcepush. Evidencias históricas preexistentes conservadas: no se afirma working tree global vacío. Temporales de esta ejecución archivados en Builds/BeforeFinal tras bloqueo automático del borrado por política; no afecta a entrega. No se publicó un release público ni música comercial fuera del repo privado autorizado.
