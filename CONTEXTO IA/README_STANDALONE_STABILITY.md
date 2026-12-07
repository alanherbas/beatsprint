# Estabilidad standalone

## Evidencia inicial

Los Player.log y Player-prev.log disponibles al inicio sólo contenían arranques/cierres; no conservaban el stack trace de la excepción reportada. Se archivaron antes de probar. La primera build Baseline recorrió pantallas, campos y carga de gameplay sin reproducir NullReferenceException. El usuario recordó que podía ocurrir al añadir música desde Free; se priorizó ese flujo.

La prueba ampliada sí reprodujo una **NullReferenceException real en Windows** al volver al menú con el deadline activo. Stack: `MusicDeadlineController.LateUpdate → Lose → ParkourSession.CommitGameOver → GameSessionBridge.Lose → Finish`. En Finish, `flow.Current` era nulo. La escena anterior todavía podía ejecutar LateUpdate: Home había detenido el reloj y liberado Current antes de completar la descarga; el deadline interpretaba Stop como derrota y llamaba al puente de resultados ya sin contexto.

Es una reproducción concreta del síntoma en el flujo real; los logs históricos no permiten afirmar que fuera la única causa de cada episodio recordado por el usuario. El informe previo a corregirlo se conserva en `DevelopmentVerified/Standalone.txt`.

## Correcciones y protección comprobables

- ParkourSession.LeaveForNavigation pasa a estado Leaving, desactiva productores de gameplay y deadline, limpia peticiones y detiene reloj/SFX antes de liberar contexto. No emite una victoria o derrota ficticia. GameFlowController.Home llama a ese cierre explícito antes de descargar escena.
- GameSessionBridge.PrepareForNavigation cancela corutinas de foco, desconecta eventos y oculta su vista. El puente conserva el LevelLaunchContext de su propia partida desde Bind; Finish no consulta un Current global que puede pertenecer a otra escena o haber sido liberado. Se corrige la vida útil de productores/oyentes, no se silencia la excepción con un guard genérico.

- SaveService.Read rechaza registros nulos dentro de listas, además de validar envelope/checksum. Antes una biblioteca/registro lógicamente inválido podía superar la lectura y ser desreferenciado por la UI. Se prueba el rechazo de JSON con checksum válido y entrada nula sin reemplazar el perfil dañado.
- MainMenuUI.Begin limpia el foco antes de descartar una página. Las opciones avanzadas de la ficha musical se muestran/ocultan sin reconstruir sus campos ni perder los textos editados.
- GameFlowController.ImportSong prepara audio antes de incorporar la canción; mantiene estado de carga y gestiona errores de archivo. Fail informa al jugador y registra las excepciones inesperadas completas; no se ocultan NullReferenceException con un catch silencioso.
- Carga y análisis usan referencias de propiedad claras; clips, perfiles temporales y portadas se liberan al salir. Los eventos del HUD/tutorial se desuscriben al destruirse.

## Builds y verificación

`Phase081Build.Development` genera Development con Script Debugging y stack traces completos. `Phase081Build.Release` usa BuildOptions.None: sin Development Build ni Script Debugging. Las carpetas están separadas bajo `Builds/Phase081`; una build anterior se conserva antes de reemplazar su carpeta. Phase08 permanece intacta.

El harness `--bs-selftest` está dormido en una partida normal. Con ese argumento usa un perfil aislado, silencia AudioListener sólo para la automatización y prueba la UI real, generación, reproducción, pausa, reinicio y resultados. `--bs-dialog` añade el selector nativo. No modifica el perfil real. `BEATSPRINT_TEST_OUTPUT`, `BEATSPRINT_TEST_AUDIO` y `BEATSPRINT_TEST_WIDTH` indican carpetas y resolución del test. No son servicios online.

Se revisan los logs de cada proceso y se exige ausencia de errores/excepciones en el recorrido. Las victorias de los tests de navegación emplean fixtures de meta explícitos; el recorrido físico completo de First Flow se comprueba por separado con teclado real en Play Mode. No se confunden esos tipos de evidencia.

Durante una primera ejecución, ScreenCapture de pantalla falló en batchmode: era un fallo del harness de captura, no una excepción de gameplay. Se sustituyó por una solicitud de render URP a RenderTexture y se volvió a ejecutar el recorrido. Se conservan los informes anteriores para trazabilidad.

La prueba posterior del bucle también detectó que AudioClip.length redondeaba más que la duración PCM: con 8854925 muestras a 48000 Hz la longitud musical debe calcularse por cociente de muestras/frecuencia. Se corrigió esa conversión en seek y consulta visual y se verificó alineación de beat con precisión de muestras.

No se promete ausencia absoluta de bugs ni FPS sin medición. Si reaparece la excepción histórica, conservar Player.log antes de otro arranque permite asociarla a clase/método/línea y acción exacta.
