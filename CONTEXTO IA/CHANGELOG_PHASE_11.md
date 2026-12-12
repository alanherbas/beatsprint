# Fase 11 — Gameplay y tutorial

Estado: **IMPLEMENTADO PARA ACEPTACIÓN; validación manual pendiente**. El alcance actual del autor es jugabilidad, no overhaul visual. Referencias GDD v2.2: §§6, 7.3, 9, 11.1 y 26. DOCX intacto.

## Causas y solución

1. **Tirolina pendiente aunque había suelo.** `SafeToExplain` mezclaba apoyo físico con distancia de aviso de Chase Zone. Después de enseñar la barrera podía rechazar el siguiente consejo indefinidamente, mostrando un mensaje de suelo engañoso. Además exigía cinco rayos fuera de la huella útil y un estado Grounded/Running estricto. El estado de contacto podía tardar en coincidir con el apoyo físico.

   Ahora se comprueba apoyo cercano al pie y dentro de la huella, con rayo central obligatorio y al menos tres apoyos. Un estado Falling rezagado puede reconocerse después de 0.25 s de apoyo estable, sin modificar posición, gravedad ni estado físico. Salto ascendente, slide, pared, escalada y cable siguen bloqueando la explicación hasta un aterrizaje real. La distancia de aviso ya no se etiqueta como falta de suelo; permanecer detrás del frontier sigue siendo letal. Una explicación nueva pendiente recibe hasta 5 s de protección de avance, una vez por lección/intento; TAB no renueva ese presupuesto. La protección no permite cruzar tramos consumidos y no congela indefinidamente la persecución. El audio, ducking, tarjeta, cursor y TAB mantienen el sistema de 10.1b.

2. **Texto de dos paredes con una sola superficie.** El Tutorial elegía `WallJump`, módulo diseñado para un impulso desde una pared, aunque la lección pide alternar. Se reutiliza `WallJumpChain` en esas dos secciones de la autoría nueva del Tutorial (módulos 26 y 38), conservando la primera introducción `WallRunLeft`. Son las dos superficies y sus colliders/identificaciones ya existentes; no se cambia el motor ni se convierten paredes individuales de otros modos.

   La autoría nueva incorpora `teaching-authoring:3`, con la misma seed. La caché solo se invalida para ese Tutorial; las recetas antiguas permanecen en disco y los demás modos no cambian su identidad. Se conserva el total de NOVAS mediante colocaciones seguras en aproximación/aterrizaje. Los IDs recogidos se migran por módulo y posición local, uno a uno, sin duplicación; si no puede conservarse el progreso, se rechaza la operación antes de guardar. El esquema JSON y los desbloqueos no cambian.

## Archivos

- [TutorialPopup.cs](../Assets/_Beatsprint/Scripts/Game/TutorialPopup.cs): apoyo físico, recuperación, cola y presupuesto educativo.
- [TutorialProgress.cs](../Assets/_Beatsprint/Scripts/Game/TutorialProgress.cs): reconoce la cadena de paredes en el consejo contextual existente.
- [ChaseZoneController.cs](../Assets/_Beatsprint/Scripts/Parkour/ChaseZoneController.cs): consulta opcional de protección; conserva muerte por frontier consumido.
- [TutorialRecipePlanner.cs](../Assets/_Beatsprint/Scripts/Game/TutorialRecipePlanner.cs): selección de cadena existente, versión, NOVAS y migración.
- [GameFlowController.cs](../Assets/_Beatsprint/Scripts/Game/GameFlowController.cs): catálogo/caché/migración exclusivos del Tutorial.
- QA separado: `Phase11Cases.cs`, selección en `Phase095Verification.cs`, `Editor/Phase11Build.cs` y sus metas nuevas.
- Índice de contexto, README raíz y exclusiones de backups/perfiles de prueba.

No se editan escenas/prefabs, BeatClock, gravedad, velocidades, controles, importadores, biblioteca, playlists, geometría global ni contenido Legacy. Los dos muros proceden del módulo existente, con centros a ±1.8 m, grosor 0.5 m, hueco interior 3.1 m y 5 m de altura. Se contrastan con los impulsos/cooldown reales y se verifica la travesía física; el certificado aproximado no reemplaza esa prueba.

Inspector: `TutorialPopup.supportRecoverySeconds=0.25`, `pendingChaseGraceSeconds=5`, además de estabilidad/animaciones ya existentes. No se añaden componentes de producción.

## Evidencia y límites

Informes: [TestResults/Phase11](../TestResults/Phase11/). QA usa perfiles aislados y audio silenciado; no representa escucha humana ni aprobación del autor. La colocación inicial del personaje en el módulo es un fixture identificado; no se debe presentar como haber completado el Tutorial entero desde la salida.

| Prueba final ejecutada en Windows | Evidencia |
|---|---|
| Gameplay: **40/40** | [GameplayFinal/Verification.txt](../TestResults/Phase11/GameplayFinal/Verification.txt). Sesión nueva sin muertes; posicionamiento QA inicial en sección de Chase/tirolina, primera/segunda visita, E/ESPACIO reales, apoyo estrecho y estado Falling rezagado, salto físico con explicación diferida, protección acotada. En el módulo generado: **6 saltos**, contactos `A-B-A-B-A-B`, salida apoyada en `(-0.86, 0.04, 32.54)` local, sin reposicionar durante la maniobra. |
| Compatibilidad y generación | Mapeo de las 288 NOVAS antiguas a 288 nuevas sin duplicación; fixture de guardado antiguo con 20 recogidas conserva las 20 al usar Continuar real, etapa y checkpoint. Repetir restaura la misma receta. Práctica Easy/Hard (`0.15/0.8`) en seeds **1, 42 y 251106**, recetas válidas sin protección educativa fuera del Tutorial. Validación de rutas no equivale a haber jugado íntegramente esos seis niveles. |
| Audio/checkpoints: **60/60** | [AudioFinal/Verification.txt](../TestResults/Phase11/AudioFinal/Verification.txt). Tres reintentos, segundo checkpoint, reinicio, countdown, pausa y cursores reales MP3/M4A. Preparación temporal acelerada declarada; no se afirma nueva espera ininterrumpida de 65→90 s ni audición humana. |
| Integración: **84/84** | [IntegrationFinal/Integration.txt](../TestResults/Phase11/IntegrationFinal/Integration.txt). Legacy DEMO 01/02–15, modos/navegación, M4A/Tap, importación de doce archivos durante recorrido físico breve, cancelación, pausa/opciones, gracia/victoria/timeout y tirolinas bidireccionales. Las victorias aisladas Legacy/deadline son fixtures; la ruta física breve es de QA, no el Tutorial completo. |

**184 comprobaciones automáticas finales aprobadas**, cero excepciones críticas buscadas en los tres Player.log finales. Unity Editor batch compiló Windows Release: **0 errores, 7 warnings**. No hubo sesión interactiva de Play Mode. Gracia observada 4.998 s con límite DSP configurado en 5 s; no se cambió esa regla. El BeatClock, escenas y configuraciones previas se conservaron. Primer intento retuvo el fallo reproducible de segunda visita por margen de Chase; la batería final lo verifica corregido. Una compilación preliminar falló por un tipo privado usado por QA, posteriormente corregido; no se cuenta como compilación aprobada.

Build candidata: [Builds/Beatsprint_Fase11/Beatsprint.exe](../Builds/Beatsprint_Fase11/Beatsprint.exe). Mismo DLL que las pruebas, SHA-256 `9DC278AD79A7930C00DF62E120EBE661D00AA024DB0389E8A39B4E2FC9750BFB`. Conserva contenido y manifiesto de demo; no se empaquetó música nueva. Todo queda dentro de Builds. La limpieza de builds anteriores sigue bloqueada como se informó antes; no se intentó el borrado por otro mecanismo.

Para el autor: abrir la candidata → Tutorial → **Empezar**, o **Reiniciar tutorial** si ya hay progreso. Probar sin morir primero la transición barrera → tirolina; después recorrer la introducción de pared única y la sección doble. Repetir con Continuar y checkpoint. En Editor, entrar por la escena de arranque habilitada y seguir el mismo flujo. Los catorce puntos manuales de abajo permanecen pendientes; en especial, **el Tutorial completo desde la salida hasta victoria aún necesita validación humana**. El informe no certifica ausencia universal de bloqueos ni habilidad humana mediante las pruebas aisladas.

Compilación reproducible desde raíz: `Unity.exe -batchmode -quit -projectPath "<proyecto>" -executeMethod Beatsprint.Editor.Phase11Build.Corrections -logFile "<log>"`.

Checkpoint previo: `checkpoint/before-phase11` (`4afc2ad9`); respaldo `Backups/Phase11_Before/Code.zip` y configuraciones previas. No se hace commit de entrega ni push sin petición. Commit sugerido: `fix: tutorial fiable de tirolina y sección de paredes alternadas`.

## Validación manual pendiente del autor

- [ ] Tutorial desde cero, sin aprendizaje ni reintentos previos.
- [ ] Consejo de tirolina después de la barrera, antes de necesitar el cable.
- [ ] Al estar apoyado no queda el mensaje de buscar suelo por proximidad de la barrera.
- [ ] Consejo diferido al aterrizar después de salto, slide, pared o tirolina.
- [ ] TAB/revisita no renuevan la protección ni duplican consejos.
- [ ] Primera pared individual seguida por sección de dos paredes.
- [ ] Tres impulsos alternados con ESPACIO y aterrizaje seguro.
- [ ] Cámara, NOVAS y paredes no interfieren en esa sección.
- [ ] Pausa/TAB mantienen música continua y volumen aprobado.
- [ ] Muerte/checkpoint restauran música, plazo y aprendizaje coherentes.
- [ ] Se completa el Tutorial entero sin una muerte obligatoria.
- [ ] Easy/Hard, Legacy 01, Práctica y Mi música siguen utilizables.
- [ ] Meta desde carrera/salto, resultados y cinco segundos de gracia funcionan.
- [ ] Guardado anterior conserva progreso, NOVAS, canciones y playlists.

El refinamiento visual queda fuera de esta entrega. No se modifica el GDD; estos son ajustes a requisitos existentes y la nueva autoría del Tutorial queda documentada para el propietario.

## Ajuste posterior — paleta continua durante consejos

El autor confirma el funcionamiento de Fase 11 y solicita este ajuste antes de avanzar. Sin nueva fase ni cambio de diseño del GDD (§§4, 8 y 26.1–26.2).

Causa: `ParkourMusicFeedback.LateUpdate` retornaba inmediatamente durante `TutorialReading`. El controlador de tema sí avanzaba con la música, pero los MaterialPropertyBlock de plataformas y colores de bordes conservaban el último valor visible; al aceptar se aplicaba de golpe la paleta avanzada. Ahora colores, emisión y bordes se actualizan durante la lectura; solo bob/orejas quedan detenidos y el intervalo leído no se acumula en su primer frame de vuelta. La pausa ordinaria mantiene el comportamiento anterior. No se modifica audio, físicas, persecución, plazos, recetas ni guardados.

Producción: solo `Scripts/Parkour/ParkourMusicFeedback.cs`. QA: `Phase11PaletteCases.cs` + selector opt-in en `Phase095Verification.cs`; copia anterior en `Backups/Phase11Palette_Before/`. No hay parámetros ni controles nuevos.

**13/13 comprobaciones Windows aprobadas**, 0 excepciones críticas detectadas en Player.log; compilación Editor batch con 0 errores y 7 warnings. Se forzó una transición de 1.6 s y se comprobó color intermedio real en plataforma/borde con tarjeta abierta, continuidad al cerrarla, pose/personaje/frontier/deadline quietos, música continua, tres reaperturas sin nuevas fuentes y pausa ordinaria. 143 muestras, cambio total de color normalizado 1.090195 y paso máximo por frame 0.021803; es una prueba funcional de continuidad de color, no un benchmark ni audición humana. Los colores de esta prueba son temporales y no sustituyen las paletas del juego.

Evidencia: [PaletteFix/Verification.txt](../TestResults/Phase11/PaletteFix/Verification.txt), capturas `Palette-before.png`, `Palette-reading.png` y `Palette-after.png`. No se repite ni se suma aquí la batería 184 de la entrega anterior. Play Mode interactivo y revisión visual humana de este ajuste siguen pendientes.

Build actualizada **en la misma ruta** `Builds/Beatsprint_Fase11/Beatsprint.exe`; DLL probado SHA-256 `0251D7B3A1B91C196C88CCC33047A8EDD66F65DC7486A0ADE11519ABCEE7EAFA`. GDD conserva SHA-256 `53E4B4F1A2961B5E450B11DEDF6F147187713B506043FDFBB8E85EF268078C1B`. Para comprobar manualmente: dejar un consejo abierto mientras cambia la paleta; cerrarlo a mitad del cambio y repetir con TAB. Commit sugerido: `fix: mantener transiciones de paleta durante consejos del tutorial`.
