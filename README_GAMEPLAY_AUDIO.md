# Beatsprint — audio de gameplay del parkour

Fase05.1b, Unity6000.5.5f1. No se modificó `freak_it.wav`, su tempo134BPM ni su importación. Los runners anteriores conservan sus fuentes/recetas.

## Diagnóstico del audio previo

Las acciones ya emitían eventos y el componente creaba chirps en memoria, pero los slots del asset estaban vacíos. La síntesis tenía amplitud0.3, envolvente muy breve y gain SFX0.18: pico teórico previo≤0.054 antes de la mezcla, muy bajo frente a Music0.75. Además no existían clips distintos ni conexiones para GOOD, checkpoint y muerte. La corrección incluye señal persistente, nivel y enrutamiento, no sólo nombres de campos.

Ahora hay12 WAV originales en `Assets/_Beatsprint/Audio/Parkour/Phase051B_<Cue>.wav`, asignados en `ParkourRhythmFeel.asset`, al que apunta ParkourActionAudio en la escena. El autor usa senos/chirps, ruido filtrado con PRNG local y fades de5ms; no descargas ni canciones comerciales. Pico PCM0.82 y RMS medido por clip en `TestResults/Phase051B/AudioPCM.csv`. Archivos mono22050Hz de90–240ms, PCM16, preloaded/decompress para estos clips pequeños. Los ajustes del importador se aplican mediante SampleSettings de Unity6000.5, no la propiedad obsoleta AudioImporter.preloadAudioData.

| Cue / clip | Evento o uso | Canal |
|---|---|---|
| Jump | Jumped real | Gameplay |
| LandSoft | Impacto normal o suave; intensidad escala con velocidad | Gameplay |
| LandHard | Impacto≥Hard Landing SFX Speed, inicial11.5m/s | Gameplay |
| Slide | SlideStarted real | Gameplay |
| LedgeGrab | Entrada en LedgeHanging | Gameplay |
| Climb | ClimbComplete real | Gameplay |
| Bounce | API preparada; no habilidad nueva | Gameplay |
| Perfect | Juicio PERFECT | Rhythm Feedback |
| Good | Juicio GOOD | Rhythm Feedback |
| NovaCollect | API preparada; no hay NOVAS nuevas en este circuito | UI |
| Checkpoint | CheckpointActivated aceptado, una vez | UI |
| Death | Died real, tras detener otras voces | Gameplay |

## Mezcla de cuatro canales

El proyecto no tenía un AudioMixer de parkour. Se usa la arquitectura compatible de **cuatro ganancias por fuente**, sin inventar APIs de creación de mixers ni editar YAML:

- Music Volume0.75: sólo el AudioSource del BeatClock existente.
- SFX Volume0.55: acciones; se multiplica por magnitud de impacto acotada.
- Rhythm Feedback Volume0.35: PERFECT y GOOD, independiente de las acciones.
- UI Volume0.50: checkpoints y futuros coleccionables.

Todos son campos0..1 en `ParkourRhythmFeel.asset`. MusicGroup/GameplayGroup/RhythmGroup/UIGroup aceptan grupos de un AudioMixer existente si se crea posteriormente; inicialmente están sin asignar porque se usan las ganancias anteriores. **No se entregó un nuevo asset .mixer** ni snapshots/ducking. No cambiar AudioListener para ajustar la mezcla normal.

Durante Play aparecen seis AudioSources bajo PhysicsRoot, creados una sola vez. Son2D, pitch1, doppler0, mute=false, PlayOnAwake=false y reciben un clip real al despachar un cue. Los12 slots están asignados en el SO de la escena: no hay que rellenarlos manualmente. No se usa PlayOneShot ilimitado ni se crea un objeto por sonido.

Maximum Simultaneous SFX6 se configura antes de entrar en Play; Same Sound Cooldown0.04s y una protección adicional por tipo/frame evitan duplicados. CapacityRejected indica falta de voz; Suppressed indica deduplicación/cooldown. Dropped se conserva como suma de ambos para herramientas previas. Muerte puede recuperar una voz, nunca la de música. No se aplica ducking agresivo.

Pausa usa Pause/UnPause y conserva reproducción pendiente. Muerte limpia otras voces y reproduce Death; respawn/resultados detienen efectos y limpian cooldowns. Desactivar ParkourActionAudio restaura el gain previo de música. Repetir un checkpoint aceptado no vuelve a generar su evento/cue. La música continúa siendo independiente de caminar o detenerse.

## Sustituir sonidos

Asignar clips propios/autorizados a los slots, ajustar los cuatro gains y probar en Play. Las importaciones para SFX cortos pueden mantenerse preloaded; no aplicar ese ajuste a toda una canción larga. Si falta un clip, hay una advertencia clara; no se finge una reproducción. La síntesis tenue en memoria de05.1 se retiró de la ruta normal.

`ParkourActionAudio.PlayCue(ParkourSound cue,float strength=1)` permite integrar posteriormente NovaCollect/Bounce. Los eventos existentes ya están conectados. No hay que llamar al sonido desde UI y motor simultáneamente para una misma acción.

## Verificaciones y escucha

La prueba de Play comprobó los12 clips mediante fuentes en reproducción, con gain0.55 en gameplay,0.35 en juicios y0.50 en UI; PCM no vacío con pico0.82. Comprobó límite de6voces, supresión de sonidos idénticos en un frame, cues reales de caída fuerte, checkpoint y muerte, y ausencia de voces nuevas al reintentar. Ver `Feedback.txt` y `AudioPCM.csv`.

El proceso automatizado mantiene AudioListener.volume=0 únicamente durante la prueba; esto evita audio por altavoces y se restaura al salir. **No se afirma haber escuchado manualmente la mezcla.** La revisión final de audibilidad, balance frente a freak_it.wav y comodidad en el dispositivo del usuario sigue siendo manual. Los datos de PCM/gain y isPlaying prueban la ruta de señal, no un nivel SPL o percepción humana.

Prueba manual: abrir Parkour_Prototype sin herramientas de test; verificar Master/altavoces del sistema y AudioListener normal. Saltar, aterrizar, slide, borde, checkpoint y caída deben producir sonidos breves; buscar PERFECT/GOOD. Si cuesta oírlos, ajustar SFX/Rhythm/UI de este asset, manteniendo Music como referencia. No subir todas las ganancias a1 simultáneamente. Activar Show Debug Panel es opcional; la puntuación visible no depende de él.
