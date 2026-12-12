# Ubicación histórica de builds

La última copia jugable está en ../Builds/Beatsprint_Fase10/. Todas las builds nuevas deben permanecer dentro de Builds/ del proyecto. El autor pidió retirar las versiones antiguas; la revisión automática bloqueó tanto el borrado masivo como el de una carpeta individual, por lo que la limpieza sigue pendiente y las rutas históricas aún pueden existir.

# Fase 09.5 — correcciones y preparación de demo

Fecha: 2026-12-09. Correcciones y paquete local de clase preparados con los archivos y el formulario indicados por el autor. No constituye aceptación manual ni publicación pública.

## Música y checkpoints

La causa encontrada era `graceRetryFloor`: el reintento conservaba como mínimo el tiempo consumido al morir, aunque restaurase la posición del checkpoint. Se elimina esa política conforme al contrato explícito de 09.5. Una muerte normal restaura el tiempo capturado al activar el checkpoint; sin checkpoint vuelve a cero. El reinicio completo borra el checkpoint activo.

La captura reúne posición, orientación, progreso, segmento topológico, tiempo musical, BPM y offset. `BeatClock.HoldAt` detiene audio y reloj durante la muerte; `RestartFrom` prepara la reproducción con DSP scheduling tras el countdown. `TimelineReset` reinicia envolventes y consumidores visuales cuando retrocede el reloj. No se crea otro reloj ni se altera el tempo. El deadline reutiliza ese tiempo restaurado; conserva cinco segundos de gracia y derrota con reinicio completo.

Los archivos importados se decodifican a AudioClip PCM antes del gameplay. El seek del reintento usa muestras de ese clip, no un salto ficticio de la etiqueta ni una nueva decodificación del archivo comprimido.

## Diálogos y tutorial

Los diálogos públicos de canciones, carpetas y ZIP pasan a una sesión STA asíncrona con propietario Windows y contexto DPI del propietario. Unity continúa actualizando en el hilo principal. Se conserva el tamaño/modo real de la ventana, foco y contexto de biblioteca; los cambios Unity se realizan en el hilo principal. El Canvas común usa Expand para conservar el área de referencia completa cuando cambia el aspecto disponible. No se cambian fuentes globalmente ni preferencias gráficas del usuario.

Se retira el botón de repetir explicación del HUD con cursor capturado. La repetición se ofrece desde la pausa del tutorial, conservando el estado pausado al cerrar la explicación.

## Archivos de implementación

- `Assets/_Beatsprint/Scripts/Parkour/`: ParkourSession.cs y ParkourProgress.cs.
- `Assets/_Beatsprint/Scripts/Audio/`: BeatClock.cs y MusicFeatureLookup.cs.
- `Assets/_Beatsprint/Scripts/Visual/`: BeatReactiveVisual.cs y ReactiveSkyController.cs.
- `Assets/_Beatsprint/Scripts/Game/`: LibraryDialogs.cs, NativeDialogService.cs, LocalMusicLibrary.cs, MainMenuLibrary.cs, MainMenuPlaylists.cs, MainMenuUI.cs, GameUI.cs, TutorialPopup.cs y GameSessionBridge.cs.
- QA: Phase095Verification.cs, Phase095Dialogs.cs, StandaloneVerification.cs, actualización de la expectativa de checkpoint de Phase093bPhysicalCases.cs y `Assets/_Beatsprint/Editor/Phase095Build.cs`.

## Evidencia ejecutada

- [AudioRealtime](../TestResults/Phase095/AudioRealtime/Verification.txt): 60 comprobaciones automáticas aprobadas, cero errores críticos. Audio sintético original de 180 segundos; espera DSP real hasta checkpoint 65.010667 s, muerte 90.013333 s, tres reintentos al mismo punto. También segundo checkpoint, ausencia de checkpoint, reinicio, pausa, fase de beat y cursores reales de MP3/M4A.
- [AudioFast](../TestResults/Phase095/AudioFast/Verification.txt): 60 comprobaciones aprobadas con preparación temporal acelerada. No sustituye la espera real anterior.
- Build Windows de correcciones compilada sin errores; siete warnings de build requieren conservar su log como diagnóstico. Es una build QA, no el paquete final con música/formulario.
- [UI_Final](../TestResults/Phase095/UI_Final/Verification.txt): 93 comprobaciones aprobadas, cero errores críticos. Diálogos reales de audio, carpeta y ZIP cancelados de forma automatizada en 1920×1080, 1600×900, 1366×768 y 1280×720; DPI observado 144 (150 %). Se conservan resolución, selección y scroll mientras Unity sigue actualizando. Incluye pantalla completa sin bordes, regreso desde Opciones y repetición del tutorial exclusivamente desde pausa. Capturas de las cuatro resoluciones junto al reporte. El primer chequeo de bounds incluía indebidamente filas recicladas ocultas por ScrollRect; se corrigió el chequeo para respetar la máscara. No se afirma haber probado DPI 125 % ni selección aceptada de archivos mediante el diálogo.
- [Regresión 09.4 sobre la build corregida](../TestResults/Phase095/Regression094/Integration.txt): 84 comprobaciones aprobadas, cero errores críticos. Incluye importación de carpeta durante una partida física completada, M4A, Tap BPM, retorno a biblioteca, cancelación sin parciales, Legacy 01 y bloqueo demo 02–15, victoria durante gracia, timeout, reinicio completo, Practice sin deadline musical inapropiado y tirolina bidireccional. Gracia medida: 4.989 segundos. No sustituye una partida humana completa de cada modo.

La automatización está silenciada: comprueba AudioSource, muestras y DSP, pero no acredita escucha humana por altavoces ni evaluación perceptiva. No se declara reproducida de forma concluyente la causa exacta del escalado reportado antes de la corrección.

## Paquete de clase

Carpeta externa al repositorio: `C:/Users/HP/Beatsprint_Entregas/Beatsprint_Clase_095_Final/`. Ejecutable `Beatsprint.exe`; ZIP hermano `Beatsprint_Clase_095_Final.zip`. Extraer todo el ZIP antes de ejecutar. No necesita Unity ni rutas de música del desarrollador.

`DemoPackage.cs` descubre únicamente en el perfil DEMO el manifiesto externo `DemoContent/manifest.json`, valida rutas relativas dentro del paquete y siembra tres registros estables en un perfil separado `BeatsprintClassDemo095`. El marcador de siembra impide duplicados y evita reponer canciones que el jugador haya eliminado. La relocalización repara enlaces ausentes de las precargas sin sobrescribir BPM, estadísticas o títulos editados. Los guardados normales y recetas anteriores conservan su formato. El FLAC de Legacy 01 se decodifica bajo demanda usando el cargador existente; no se reemplaza el asset histórico. No se añaden avisos de permisos ni anonimato en el juego o Formulario.txt.

| Precarga | BPM manual | Duración decodificada |
|---|---:|---:|
| CSIRAC — Ninajirachi | 145 | 201.931 s |
| anthems — Charli XCX | 150 | 170.088 s |
| BEAT UP CHANEL$ — Slayyyter | 134 | 199.758 s |

`Musica_para_importar/` contiene únicamente iPod Touch FLAC y Unlock it MP3, sin precargarlas. Legacy 01 usa Freak It FLAC, Kim Petras, 134 BPM. Los seis archivos conservan formato y bytes originales; no hay audio privado en Git. `Formulario.txt` usa el título BEATSPRINT - Encuesta y el enlace exacto del autor; `LEEME_PRIMERO.txt` incluye controles y pasos; `LICENSES_CREDITOS.txt` y `Licenses/` conservan atribuciones y licencias. El paquete excluye GDD, documentos Word, planificación, perfiles de prueba y logs.

[PackageFinal](../TestResults/Phase095/PackageFinal/Package.txt): **32 comprobaciones aprobadas, cero errores críticos**, ejecutando el EXE desde la carpeta externa con un perfil QA limpio. Verifica tres precargas, BPM, idempotencia, persistencia, decodificación real de cada archivo, recetas válidas, reintento de checkpoint con cursor real para las tres canciones, resultados de Free, Freak It FLAC en Legacy, bloqueo 02, Practice, explicación inicial de Tutorial y posterior importación real de las dos pistas separadas. Las victorias usan posicionamiento explícito en la zona final: no representan una ejecución humana completa del recorrido. Audio silenciado en automatización.

Para repetir: build mediante `Unity.exe -batchmode -quit -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.Phase095Build.Corrections -logFile "<log>"`. Empaquetar con `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Build/PackageClassDemo095.ps1 -Configuration "<configuración privada>" -BuildDirectory Builds/Phase095/QA_Corrections -Destination "<carpeta nueva>"`. La configuración contiene `preload[3]`, `import[2]`, `legacy`, `formTitle` y `formUrl`; cada pista tiene `source`, y las precargas además título, artista y BPM. Nunca versionar ese archivo con rutas privadas. Preparar metadatos con el EXE y `--bs-selftest --bs-package095 --bs-package095-bake`, estableciendo `BEATSPRINT_TEST_OUTPUT` en una carpeta QA independiente. Después comprimir la carpeta validada completa, sin perfiles QA. `DemoPackageVerification.cs` solo se activa con ese argumento explícito.

## Pendientes manuales y fuera de alcance

Escucha humana, selección aceptada de archivos desde diálogos, Alt-Tab con distintos monitores y DPI 125 %, y revisión en otro PC de clase. Las cuatro resoluciones y DPI 150 % sí se probaron automáticamente. La prueba completa humana de Tutorial y de cada canción no se declara realizada. Player.log normal: `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Beatsprint/Player.log`. No se realizaron benchmark nuevo de FPS, ruleta, arte final ni otra fase.

Archivos adicionales del cierre: `Assets/_Beatsprint/Scripts/Game/DemoPackage.cs`, `DemoPackageVerification.cs` y sus metadatos Unity; integración en GameFlowController.cs y exclusión del test genérico en StandaloneVerification.cs; `Tools/Build/PackageClassDemo095.ps1`. Evidencia automatizada final y comprobaciones de ZIP se guardan bajo `TestResults/Phase095/`.

## Protección

Checkpoint Git previo: `checkpoint/before-phase095`, commit `f9997ffffd7e0488a7e06f4bba2a8b7025838962`. Respaldo local ignorado: `Backups/Phase095_Before/`. No se modifica el GDD DOCX, escenas históricas, archivos musicales originales ni saves del usuario. Las pruebas usan perfiles privados desechables.

Commit sugerido: `fix: sincronizar checkpoints y audio, estabilizar diálogos Windows y preparar demo 09.5`.
