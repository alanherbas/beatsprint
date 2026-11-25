# Beatsprint — Fase 02: música

## Estado de entrega
Scripts runtime y Editor compilados con Roslyn y las referencias del Unity 6000.5.5f1 instalado (sin errores). La comprobación matemática independiente se ejecuta con Tools/VerifyBeatGrid.ps1.
El Editor terminó de importar, compiló y configuró Prototype_01 mediante la herramienta aditiva. FreakIt.asset ya está creado y vinculado al WAV, a 134 BPM, offset 0 y 4/4. La validación matemática pasó también dentro del Editor. No se editaron archivos YAML manualmente ni se reconstruyó el curso. No se ejecutó la prueba Play Mode: el Editor no procesó la solicitud posterior. La solicitud automática se retiró; la prueba se puede iniciar manualmente desde el menú. Audio real, pausa/reinicio en juego, efectos y las doce funciones originales siguen pendientes de verificación jugable.

## Configuración en Unity
1. Permitir que Unity termine de importar y compilar. Abrir Assets/_Beatsprint/Scenes/Prototype_01.unity (la copia en Assets/Scenes contiene únicamente cámara y luz).
2. Guardar cualquier edición pendiente de esa escena.
3. Ejecutar Tools > Beatsprint > Phase 02 > Configure Prototype_01. Es idempotente: reutiliza el único PrototypeRun, BeatClock y HUD; añade AudioSource, una baliza decorativa local a la cámara y panel de depuración. Guarda la escena existente mediante EditorSceneManager.
4. Crea Assets/_Beatsprint/Audio/Music/FreakIt.asset con 134 BPM, offset 0, 4/4 y asigna Assets/_Beatsprint/Audio/Music/freak_it.wav si ya está importado. El WAV ya existe en disco; no se modificó ni se añadió contenido musical externo. Si no aparece asignado, arrastrarlo a Clip en el asset. No se restablecen valores de un asset existente al repetir el menú.
5. Si no hay clip, funciona en silencio con el mismo reloj. AudioSource: 2D, pitch 1, sin loop y sin Play On Awake.
6. En Prototype HUD > MusicDebugHud desmarcar Show Panel para ocultar todo el panel. En Rhythm Beacon ajustar colores, Scale Amount e Intensity Amount. No se modifican materiales compartidos.
7. Para otras canciones: Create > Beatsprint > Music Track; asignar clip, título/artista, BPM y offset; asignar el asset a BeatClock.Track antes de Play.
8. La lista de escenas de Build Settings todavía apunta a SampleScene (preexistente). Para un ejecutable, seleccionar Prototype_01 de _Beatsprint como escena inicial; no se cambió esa lista.

## Arquitectura y API
- MusicTrackData (Scripts/Data): datos de canción, BPM positivo/finito, offset firmado en segundos, compás. BeatDuration = 60/BPM. Valores de canción se capturan al iniciar cada intento; cambiar BPM durante la reproducción requiere reiniciar.
- BeatGrid (Scripts/Audio): matemáticas puras de índice, fase y primer beat desde un seek.
- BeatClock: conductor central conservando la clase y GUID existentes. No depende de jugador ni HUD. La firma Configure(PrototypeRun, tempo, offset) existe sólo por compatibilidad con el generador antiguo y no almacena el owner.
- RestartFrom(startSeconds, countdownSeconds=5): cancela audio anterior y programa PlayScheduled. Sirve de API musical para futuros checkpoints; no mueve al personaje. Seek fuera del clip produce un error claro.
- MusicTime, Bpm, BeatDuration, BeatIndex, BeatPhase, CountdownRemaining, IsPlaying, State; evento C# Beat(long index), con índice cero para el primer beat.
- Pause/Resume: congela posición y cursor; cancela audio y reprograma desde la muestra correspondiente. Resume incluye un margen de preparación de al menos 0,2 s (o el tamaño de los buffers, si es mayor). Durante ese margen no avanza ni música lógica ni corredor. No se reemiten beats consumidos.
- Stop(state)/ResetClock: cancela audio programado y limpia cursor. Estados Waiting, Countdown, Playing, Paused, Restarting, Finished.
- PrototypeRun mantiene partida, pausa y reinicio. Su único countdown lee el plazo del conductor; IsRunning exige que el conductor haya alcanzado Playing. Die cancela audio inmediatamente; tras la animación de muerte se inicia el countdown existente. Win detiene audio.
- BeatPulse se suscribe/desuscribe a Beat y calcula el decaimiento desde la fase absoluta. Usa escala y luz moderadas; no instancia materiales.
- MusicDebugHud añade información sin sustituir PrototypeHud.
- RhythmSetup añade configuración vía APIs de Unity y ofrece Validate Beat Grid. No ejecutar el generador antiguo Build Prototype Scene: reconstruye fase 01.
- No se implementaron giros. El código musical no usa ejes mundiales; la baliza usa coordenadas locales de cámara. Las limitaciones de eje Z del motor/cámara originales se conservan fuera del alcance de esta fase.

## Semántica temporal
Offset positivo significa que beat 0 ocurre más tarde dentro de la canción, sin retrasar el archivo. Offset negativo permite una cuadrícula iniciada antes del segundo cero. Antes de beat 0 no hay pulso. Seek entre beats empieza a emitir en el siguiente beat, sin reproducir eventos históricos.
134 BPM = 0,4477611940298507 s por beat. 120 BPM = 0,5 s; 90 BPM = 0,666666667 s.
Los eventos se entregan en el hilo principal, sujetos a un frame de latencia. Tras un frame lento se recuperan índices faltantes una sola vez; los visuales usan la fase actual. El audio usa DSP y no acumula deltaTime.
Si el clip termina antes que el curso, el reloj continúa en silencio hasta Win; no hace loop ni cambia el tempo.

## Verificación reproducible
- PowerShell: powershell -ExecutionPolicy Bypass -File Tools/VerifyBeatGrid.ps1
- Unity: Tools > Beatsprint > Phase 02 > Validate Beat Grid
- Los tests de cuadrícula verifican 90/120/134 BPM, 10.000 beats, límites a 60 segundos, offsets firmados y seek. No prueban el dispositivo de audio, la pausa del AudioSource ni toda la partida.

## Pruebas manuales pendientes
1. Play: cinco segundos de countdown, sin desplazamiento/audio previo; al terminar ambos comienzan en el mismo plazo DSP (movimiento visible en el siguiente frame).
2. Auto-run; A/D tres carriles; W sprint/soltar trote; Espacio salto; S feedback.
3. NOVAS suman, cámara sigue, HUD conserva progreso/intentos, obstáculo mata, muerte cancela música y reinicia con cinco segundos.
4. Repetir muerte diez veces; registrar Beat para comprobar secuencia única por intento y reinicio en cero.
5. Escape durante countdown y durante carrera: reloj/audio congelados. Reanudar: posición conservada y sin beats repetidos; observar margen de preparación.
6. Llegar al final: resultados y botón/R reinician. Comprobar pausa en resultados y durante muerte.
7. 134 BPM: observar pulso cada ~0,447761 s. Repetir con assets a 120 y 90 BPM.
8. Ejecutar 60 segundos y comparar el pulso con un beat conocido del WAV; ajustar offset si el primer beat audible no coincide con cero. BPM manual no garantiza que una grabación tenga tempo constante.
9. Ocultar panel y editar colores/intensidad desde Inspector. Probar sin clip.
10. Detener Play durante un countdown y repetir: no debe quedar audio programado.

## Archivos
Modificados: Scripts/Audio/BeatClock.cs; Scripts/Core/PrototypeRun.cs.
Nuevos: Scripts/Data/MusicTrackData.cs; Scripts/Audio/BeatGrid.cs y BeatPulse.cs; Scripts/UI/MusicDebugHud.cs; Editor/RhythmSetup.cs; Tools/VerifyBeatGrid.ps1; README_RHYTHM.md.
Creados por Unity: Audio/Music/FreakIt.asset y los .meta correspondientes. Modificada también Scenes/Prototype_01.unity mediante EditorSceneManager. Nuevo Editor/RhythmSmokeTest.cs: prueba opcional mediante Tools > Beatsprint > Phase 02 > Run Play Mode Smoke Test (unos 75 s). Guarda las ediciones antes de ejecutarla; abre la escena de forma aditiva y restaura la selección anterior al terminar. Resultado en Temp/BeatsprintRhythmSmoke.result.

## Git
Checkpoint creado: checkpoint/phase02-before-music (HEAD previo). No se hizo commit de implementación.
Library/ArtifactDB ya estaba modificado y Library tiene archivos previamente versionados; no se añadieron al staging. Packages y ProjectSettings ya aparecían sin seguimiento. Al preparar el commit, incluir Packages/manifest.json y Packages/packages-lock.json y los assets/scripts/meta pertinentes; nunca Library, Temp, Logs, Obj, Builds, UserSettings ni secretos.
Mensaje sugerido: feat: integrate DSP music clock and 134 BPM rhythm feedback



