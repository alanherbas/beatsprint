# Beatsprint — cierre integrado y catálogo Legacy

Informe histórico anterior al cierre maestro del 12.12.2026. Para el estado vigente consultar [cierre maestro](CIERRE_MAESTRO_20261212.md) y [QA final](QA_CIERRE_20261212.md): Acid ahora cuesta 70 NOVAS, la órbita del personaje fue eliminada y el contenido personal se versiona por LFS en el repositorio privado. Las observaciones antiguas se conservan como historial.

Continuación del polish autorizado; no es una fase nueva. El Original ya está aprobado por el autor. El GDD DOCX permanece intacto. Secciones afectadas: 4–6, 8, 10–15, 19–20 y 25–26; las decisiones posteriores del autor autorizan ahora los quince audios Legacy y las skins.

## Implementado

- Crouch y Slide separados, cuerpo cerca del suelo, botas apoyadas y rodillas flexionadas hacia arriba. Causa: el eje local Z del Root apuntaba hacia atrás; además, el antiguo polo de piernas dirigía las rodillas bajo el suelo. Se editan acciones del rig aprobado, nunca su malla ni las físicas. Se suprimen lean global y bob musical incompatibles con la pose baja.
- Intro inicial de 2,6 s antes del countdown; también muestra texto con movimiento reducido. Reiniciar no repite la presentación. Se puede omitir con Espacio/Enter.
- Biblioteca con portada de 330×330, máscara redondeada y columna separada para título/metadatos. Textos con tamaño adaptable y elipsis; ajustes de playlists, carga y resultados.
- Aero, Bubblegum y Acid usan exactamente el mismo FBX, esqueleto y colisiones. Materiales acuáticos, perlados y metálicos diferenciados; pequeños detalles orbitales sin collider. Acid pulsa con el reloj musical existente. Se conservan precios de Aero/Bubblegum; Acid se incluye sin cargo configurable. Original sigue gratuito y predeterminado.
- Bruma en tres capas bajo el recorrido, hasta doce haces y dos luces sin sombras, burbujas/ecualizadores más expresivos, paletas saturadas y bloom. Distancia, calidad y opciones de accesibilidad limitan la carga visual. No se crean materiales ni objetos en cada beat.
- Decoración comprobada por bounds contra estructuras y contra la vista hacia Bunnybot y el tramo siguiente. NOVAS conservan estrella, posición, trigger y economía; aura adicional limitada a las más próximas. Checkpoints con identificación visible.
- Catálogo externo Legacy de quince pistas con BPM indicado por el autor, duración y portadas reales. Los dos Beatsprint Originals no reciben portadas inventadas. Dificultad existente creciente 0,20→0,90, seeds y módulos conservados. El catálogo completo sustituye el bloqueo de distribución 02–15; mantiene desbloqueo secuencial y guardados anteriores. Sin catálogo completo, el perfil de clase anterior sigue disponible.
- Portada real opcional tanto en selección Legacy como en resultados Legacy/Free; texturas y sprites se liberan con la pantalla. No se publica la música en Assets ni en Git.

## Archivos principales

Personaje: `Tools/Art/polish_bunnybot_actions.py`, `ArtSource/BunnybotOriginal/Reconstruction/BunnybotOriginal_Faithful.blend`, FBX/materiales/prefab bajo `Assets/_Beatsprint/Art/BunnybotOriginal/`; `BunnybotPresentation`, `BunnybotAppearance`, `BunnybotSprintTrails`, `ParkourBouncyVisual`, `ParkourMusicFeedback`, `BunnybotPortrait`, shader `BunnybotPearl` y materiales `Resources/Characters/Looks`.

Presentación: `FinalWorldPresentation`, `WorldDecorationSafety`, `NovaAuraPresentation`, `MusicalArchitecture`, `MusicalArtDirection`, `SculptedWorldPresentation`, `GameLevelBootstrap`, shader `AeroAtmosphere`.

UI/flujo: `GameUI`, `PremiumUi`, `MainMenuLibrary`, `MainMenuCover`, `MainMenuPlaylists`, `MainMenuPreferences`, `MainMenuHome`, `AlbumArtwork`, `AlbumCoverImage`, `ResultPresentation`, `LevelLoadingPresentation`, `LevelArrivalPresentation`, `ArtPresentationSettings`, `PackagedLegacy`, `DemoPackage`, `DemoBuildProfile`, `GameFlowController`, `MainMenuDemoLegacy`, `GameSessionBridge`.

Herramientas/QA: `FinalPolishBuild`, `FinalPolishCases`, `FinalLegacyCases`, `FinalLegacySmoke094`, pruebas existentes Phase12/095/094 adaptadas al catálogo; `Tools/Art/build_final_polish.ps1`, `verify_final_polish.ps1`, `package_final_legacy.py`.

## Integración y parámetros

- `Resources/ArtPresentation`: `introSeconds` (2–3 s al habilitar), BPM del menú, debounce/fade/posición/duración de previews, presupuesto y distancia de decoración. Opciones existentes: intensidad visual, reducir movimiento y destellos, calidad y volumen.
- Inspector de `BunnybotPresentation`: mezcla de poses y elasticidad de orejas. `ParkourBouncyVisual`: recuperación, squash/landing y lean. Todos son visuales.
- Blender: abrir el `.blend` citado; conservar armature y transforms. El script de polish carga ese archivo, modifica solo Crouch/Slide, exporta FBX y genera evidencia. No ejecutar el generador completo para reconstruir el Original.
- Compilar: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/build_final_polish.ps1`.
- Empaquetar los audios elegidos: Blender en background con `--python Tools/Art/package_final_legacy.py`; requiere la lista privada local ignorada por Git. Este paso nunca modifica originales. El manifest y las pistas están únicamente dentro de `Builds/Beatsprint_Final/DemoContent`.
- QA: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/verify_final_polish.ps1 -RunPrefix NOMBRE_NUEVO`; perfiles aislados, pruebas silenciadas, no tocar guardados del autor.

## Evidencia y límites

Consultar [evidencia de cierre](../TestResults/FinalPolish/), especialmente `PoseSupport.json`, `LegacyAudioAudit.json`, reportes de Windows y capturas. La malla conserva SHA256 `15fa5719fc37760cb3b583aacb0e1fc7e87b8acbf06e7980d3c4ce49eb7c4f74`.

Los offsets se estiman a BPM fijo mediante envolvente de transitorios en toda la pista y acuerdo entre seis secciones. Solo se aplican cuando superan los umbrales documentados en el script; en los demás casos se conserva cero. Es evidencia heurística, no una escucha humana ni garantía de fase exacta. Auditar manualmente los quince temas antes de considerarlos ajustados definitivamente.

La prueba Legacy coloca al personaje sobre la superficie terminal y utiliza el detector real: verifica carga/generación/meta/resultados/progresión, **no sustituye recorrer físicamente cada canción completa**. Las muestras de FPS son breves y no garantizan 60 FPS en cualquier equipo. Windows automatizado no equivale a una sesión manual completa en Editor. La build mantiene siete warnings de compilación: campos sin uso del runner histórico y una advertencia de serialización del estado temporal de navegación; se distinguen de errores.

## Checklist manual pendiente del autor

- [ ] Revisar crouch desde frente, lado y detrás.
- [ ] Slide en plano, pendiente y bajo techo; botas y rodillas correctas.
- [ ] Transición sprint→slide→carrera sin saltos visuales.
- [ ] Original mantiene rostro, brazos y proporciones aprobados.
- [ ] Equipar Aero, Bubblegum y Acid; volver a abrir y confirmar selección.
- [ ] Comprar/cancelar sin doble cargo; Original gratuito.
- [ ] Leer títulos largos y ver portada en Mi música a 720p/768p/900p/1080p.
- [ ] Playlists: portada, orden, editar, volver y scroll conservados.
- [ ] Revisar carga, intro legible 2–3 s y countdown musical correcto.
- [ ] Cambiar rápido de preview y abrir/cerrar Tap sin audio superpuesto.
- [ ] Tutorial desde el comienzo; TAB, consejos, objetivos y audio continuo.
- [ ] Wall-run y doble pared sin cambios de física.
- [ ] Agarrar/soltar tirolina; escalada y jump pads.
- [ ] Decoración nunca tapa plataformas, obstáculos ni NOVAS en Easy/Hard.
- [ ] Mirar debajo del mapa y comprobar bruma/altura.
- [ ] Revisar pulsos, luces, paletas y opciones de accesibilidad.
- [ ] Reconocer checkpoint, meta y frontera; retroceso sigue siendo peligroso.
- [ ] Morir tres veces tras checkpoint: mismo instante de música.
- [ ] Pausa y reanudación; cinco segundos de gracia y Game Over completo.
- [ ] Ganar con NOVAS incompletas; Mastered mantiene su regla.
- [ ] Legacy 01→15: dificultad, llegada física, desbloqueo y duración musical.
- [ ] Escuchar fase/offset de cada pista; revisar especialmente casos inciertos del informe.
- [ ] Portada real en resultados; Originals 10/12 sin portada falsa.
- [ ] Importar carpeta mientras se juega; cancelar conserva completadas.
- [ ] Guardados, biblioteca, playlists, ZIP y M4A conservados.
- [ ] Fullscreen, ventana, Alt-Tab y diálogo nativo sin recortes.

Decisiones para el siguiente GDD: catálogo de evaluación completo con las pistas indicadas por el autor; Acid incluido sin precio nuevo; intro de 2,6 s. No se ha editado el DOCX. Commit sugerido tras revisar el árbol: `feat: finalize presentation, grounded poses, cosmetics and packaged Legacy catalog`.

## Corrección de integración encontrada al incorporar los audios

Legacy 01 con su nueva duración exponía un fallo previo: la colocación comprobaba solapamiento de sólidos, pero reservaba la plataforma final demasiado tarde y podía bloquear el volumen del personaje en tramos ya colocados. Solo para recetas nuevas del catálogo empaquetado se reserva el espacio de la meta y se reutiliza el validador exacto de conexiones al aceptar candidatos cercanos. No se desactivan certificados ni se cambian colliders o movimiento. El marcador de fuente y configuración `reserved-finish-v2` invalida únicamente esas recetas nuevas; los modos aprobados y recetas históricas mantienen su política. Archivos adicionales: `ParkourWorldConfig`, `ParkourGraphPlanner`, `ParkourGraphValidator`. Los fallos anteriores se conservan como evidencia en FinalCandidatePortable y ReservedLegacy15; no son ejecuciones aprobadas.

### Catálogo completo y duración real

El currículo corto anterior excluía todos los módulos verticales. `PackagedLegacyCurriculum` los habilita progresivamente para el nuevo catálogo de canciones completas: precisión/azoteas al principio, escaleras/descensos, torres, multipisos, espiral, bifurcaciones y combinaciones avanzadas. Se conservan módulos anteriores, seeds y dificultad 0,20–0,90. El marcador `packaged-legacy-curriculum-v1` distingue esas recetas; no se reduce la velocidad global de Chase Zone ni se omiten certificados.

Windows produjo duraciones de MP3 diferentes de las indicadas por el contenedor (por ejemplo Fame is a Gun: 183,24 s frente a 184,08 s). `LegacyNativeDurations.json` registra la duración del decodificador usado por el juego y SHA256 de cada archivo. El empaquetador solo reutiliza esa calibración cuando coincide el contenido. El contador y el generador siempre usan el AudioClip real, sin alterar velocidad ni archivos originales.

Tanda `NativeCatalogLegacy15`: **197 comprobaciones / 0 errores**, carga y análisis reales de las quince pistas, meta mediante detector, desbloqueo secuencial, portadas y persistencia. Llegadas preparadas: no son quince partidas humanas completas. La opción explícita `-BakeLegacy` calibra el manifest externo; no modifica Assets ni el GDD.

## Entrega verificada — 11.12.2026

**497 comprobaciones automatizadas aprobadas, cero errores de ejecución en las ocho tandas.** Compilación Unity Release: 0 errores, 7 warnings. Tandas: presentación78, tutorial36, audio/checkpoints60, paletas13, paquete portable32, menús14, integración67 y catálogo Legacy197. Reporte de integridad: [Delivery.txt](../TestResults/FinalPolish/Delivery.txt); archivos: [ChangedFiles.txt](../TestResults/FinalPolish/ChangedFiles.txt).

Importación durante recorrido físico: 37,497 s, contador1→7, 2249 frames, media16,668ms, p95 16,729ms, máximo18,006ms. Equipo medido: Intel Core Ultra9 275HX, RTX5080 Laptop, 32175MB RAM, Windows1080p; audio silenciado en QA, no escucha humana. Gracia medida4,998s. Las estimaciones rápidas de las quince recetas ocupan86,79–93,68% de su AudioClip; son estimaciones, no tiempos de quince recorridos físicos completos.

Ejecutable: [Builds/Beatsprint_Final/Beatsprint.exe](../Builds/Beatsprint_Final/Beatsprint.exe). ZIP verificado: [Builds/Beatsprint_Final_Windows.zip](../Builds/Beatsprint_Final_Windows.zip), 478717858bytes. Se compararon237 entradas, tamaños y hashes del ejecutable/runtime/assembly/manifest. SHA256 del ZIP en Delivery.txt. Sin GDD ni documentos privados en el paquete. Log normal: `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Beatsprint/Player.log`. Registro del formulario original conservado.

Para empaquetar: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Art/finalize_windows_package.ps1 -KeepPreviousBuilds`. El script se niega a sobrescribir silenciosamente un ZIP final existente. Se suministra licencia Liberation Sans OFL que faltaba en el paquete anterior, con hash igual al texto original.

**Limitaciones:** aprobación visual y recorridos humanos completos siguen pendientes, al igual que escuchar los offsets inciertos. TowerAscent/SquareSpiral están habilitados por el currículo pero no aparecieron en estas quince recetas aceptadas; véase la composición real en LegacyLevels.txt. No se anuncia que cada familia de módulo figure en todas las pistas. No hubo commit global sobre el árbol con cambios previos del autor.

**Limpieza bloqueada:** la revisión automática rechazó incluso los borrados con rutas literales, con motivo `blocked by policy`. Se conservaron `Builds/BeforeFinal`, `Builds/Phase12` y `Builds/Beatsprint_Final_Windows.partial.zip`. El archivo `.partial.zip` corresponde al primer empaquetado con separadores no normalizados; usar exclusivamente el ZIP final verificado. También permanece una copia de Freak It del paquete anterior sin referencia en el catálogo, inofensiva para reproducción. No se intentó eludir el bloqueo ni se borraron música original, guardados o evidencia.
