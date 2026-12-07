# Fase 08.2 — cierre funcional

Esta fase extiende el proyecto real y conserva el parkour libre, el reloj musical, los generadores y las recetas históricas. No implementa Fase 09, geometría avanzada nueva, arte final ni interfaces animadas definitivas. No se encontró un archivo GDD en el árbol de trabajo; se utilizaron los requisitos aportados y la documentación existente.

## Sistemas

- [BPM offline y mediciones](README_AUTO_BPM.md): extracción existente, periodicidad, alternativas, confianza, corrección y caché.
- [Biblioteca Free y ZIP](README_FREE_LIBRARY.md): archivos/carpetas, búsqueda/orden, edición, eliminación segura e intercambio local.
- [Playlists](README_PLAYLISTS.md): CRUD, membresía múltiple, orden, shuffle y continuación tras resultados.
- [FIRST FLOW didáctico](README_TUTORIAL_POPUPS.md): ilustraciones provisionales, acciones reales, pausa sincronizada y práctica.
- [Legacy de desarrollo](README_LEGACY_DEV_CONTENT.md): 15 configuraciones provisionales y progresión provisional separada.
- [Arquitectura UI](README_UI_ARCHITECTURE.md): puntos de sustitución para el diseño futuro.

## Guardado y protección

El payload pasa del esquema 2 al 3, conservando el sobre con checksum y la escritura atómica con respaldo. Acepta esquemas 1 y 2; mantiene moneda, compras, progresión, canciones y BPM anteriores. Añade playlists, fecha de importación, resultado del tempo, marca de corrección manual y aprendizaje del tutorial. No copia audio al repositorio ni borra originales.

Respaldo: `Backups/Phase082_Before`; checkpoint Git: `checkpoint/before-phase082`. Los archivos de trabajo anteriores no se descartaron. Las escenas/prefabs no se modifican mediante YAML. Builds nuevas en `Builds/Phase082`, conservando las anteriores y respaldando una salida de esta fase si se vuelve a construir.

## Verificación

Los resultados definitivos se encuentran en `TestResults/Phase082`: corpus de tempo, comprobaciones, informe individual Legacy, informes de build y ejecuciones standalone. Los directorios de diagnóstico iniciales se conservan y no se cuentan como pases finales. Las pruebas con música se realizan offline o con listener silenciado dentro del Player; no se reproduce audio por herramientas externas.

La cobertura distingue:

- pruebas de algoritmos/persistencia/archivos;
- generación y validación constructiva de rutas y Mastered;
- Player Windows con UI, audio real preparado, pausa, reintento y cambios de escena;
- fixtures explícitos de meta para resultados/progresión;
- acciones físicas concretas del tutorial, sin atribuir al test una partida humana completa.

No se garantiza detección perfecta de BPM ni una prueba matemática de PhysX. Los quince Legacy requieren música y acabado oficiales. El objetivo temporal humano de FIRST FLOW y el diseño final necesitan validación posterior. La duración Free anterior sigue limitada a 180 segundos estimados de recorrido; no se promete cubrir cualquier archivo completo.

El inventario de archivos y las cifras finales se incorporan al informe de esta fase tras terminar las pruebas.

Commit sugerido: `feat: complete phase 08.2 offline BPM, music library, playlists and guided First Flow`

## Resultados ejecutados (30/11/2026)

- 143 comprobaciones de algoritmos, persistencia, archivos, corrupción, playlists, migración, tutorial y Legacy: PASS. [Informe](../TestResults/Phase082/Checks.txt).
- Corpus: 56 casos sintéticos y freak_it.wav. Los 56 quedan dentro del 3 % contemplando half/double (error equivalente medido 0 %); 47 coinciden directamente con el tempo nominal. Se publican ambos errores para no ocultar la ambigüedad.
- freak_it.wav: 134,00 BPM frente a 134 confirmados; error 0 %, confianza heurística 0,557, procesamiento offline aproximadamente 2,57 s en esta ejecución. No se anuncia certeza perfecta ni validación de todos los géneros.
- Windows Development 1920×1080: 129 comprobaciones, sin errores/excepciones. [Informe](../TestResults/Phase082/DevelopmentVerified/Phase082.txt).
- Windows Release 1280×720: 129 comprobaciones, sin errores/excepciones. [Informe](../TestResults/Phase082/ReleaseVerified/Phase082.txt).
- Reapertura real del ejecutable: 7 comprobaciones en cada configuración, conservando biblioteca, modo/orden de playlist, BPM manual, aprendizaje y quince victorias provisionales. Los informes Reopen.txt están junto a cada ejecución.
- Selector nativo Windows: selección real de carpeta confirmada, 3 comprobaciones y salida 0. [Informe](../TestResults/Phase082/FolderDialogConfirmed/FolderDialog.txt). El selector reserva su buffer Unicode y utiliza un hilo STA; la selección inicial se comunica dentro del propio proceso. Véase la [estructura Win32 oficial](https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/ns-shlobj_core-browseinfow).
- Regresión física del obby anterior: 129,668 m, 3 saltos, slide, ledge/climb, dos checkpoints, persecución y victoria; cero muertes y errores. [Informe](../TestResults/Phase082/Regression/CoursePlay.txt). Mediana Editor 16,67 ms, p95 17,18 ms; no es un benchmark standalone a 1080p.
- Las seis escenas conservan su hash. El guardado real del usuario mantiene fecha anterior al inicio del trabajo; los tests usan perfiles aislados. [Escenas](../TestResults/Phase082/SceneProtection.json), [perfil](../TestResults/Phase082/UserProfileProtection.json).

La primera prueba de navegación reveló un resultado anterior conservado entre canciones: ahora cada lanzamiento limpia LastResult. La salida del tutorial detectó una consulta GetComponent durante destrucción; TutorialPopup conserva y libera las referencias de sus suscripciones sin consultar componentes ya destruidos. Las ejecuciones Verified posteriores no presentan esas excepciones. Los intentos de diagnóstico anteriores permanecen separados y no se cuentan como aprobados. Una primera automatización del selector falló por un mensaje interproceso del propio helper; se sustituyó por selección inicial interna y confirmación de la ventana real.

Los informes de build conservan cero errores; aparecen de una a seis advertencias preexistentes según la caché de compilación. La revisión final añadió la persistencia/visualización de NOVAS de previews Legacy y validación de datos de tempo importados; las comprobaciones de datos actualizadas pasan las 143 aserciones. No se atribuyen a los fixtures de meta partidas físicas completas de los quince Legacy.

## Para mostrar el proyecto

1. Abre `Builds/Phase082/ReleaseTest/Beatsprint.exe`. Conserva su carpeta completa; no copies solamente el EXE.
2. Mi música → Añadir canción → `Assets/_Beatsprint/Audio/Music/freak_it.wav`. Deja el BPM vacío y guarda: se estima automáticamente. Jugar prepara el recorrido.
3. Enseña Canciones/Playlists, búsqueda/orden, edición, creación de playlist, selección múltiple, orden y modo aleatorio. Puedes cerrar y reabrir para mostrar persistencia.
4. En FIRST FLOW, muestra una explicación, su pausa y una acción física. Sigue el recorrido para aprender el resto; completar todas las lecciones con una persona sigue siendo parte de la validación manual pendiente.
5. Para jugar Legacy sin audio oficial usa `Builds/Phase082/Development/Beatsprint.exe` y su botón Probar audio provisional. Release conserva las restricciones; las quince canciones oficiales no están terminadas.

Controles: WASD, ratón, Shift, Espacio corto/mantenido, Ctrl/C, E en cable, Escape para pausa/regreso. En explicaciones Enter/Escape o Continuar cierra el panel. No se obliga al beat.

## Archivos y límites

[Inventario de cambios respecto al respaldo inicial](../TestResults/Phase082/ChangedFiles.txt). Las metas Unity de scripts nuevos se generan conservando los GUID anteriores. No se reescribieron escenas, prefabs, modelos ni el generador de geometría.

Pendiente de validación humana: FIRST FLOW completo con sus nuevas explicaciones y tiempo total de primera partida; recorrido físico de los quince Legacy; UX con bibliotecas reales grandes y variedad amplia de géneros. M4A/AAC, drag & drop, ruleta, carrusel final, arte final y geometría avanzada no se implementan aquí. El archivo musical original no se modifica. No se realizó commit ni push automático.

Inventario final: 23 archivos creados y 20 modificados, sin contar metas Unity; la lista completa está en ChangedFiles.txt. La revisión final de Release volvió a completar las 129 comprobaciones sin errores: TestResults/Phase082/FinalReleaseSmoke/Phase082.txt. Los fixtures de meta siguen identificados explícitamente; esto no representa quince partidas físicas completas.
