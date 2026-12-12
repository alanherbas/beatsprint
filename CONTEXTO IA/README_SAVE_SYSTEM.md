Actualización vigente: [Fase 09.3](README_PHASE_093.md). Biblioteca con scroll reciclado; cola incremental independiente de Busy; metadata validada y ritmo diferido; extensión aditiva del esquema 3. El contenido anterior se conserva como historial.

# Guardado persistente

Fase 08.1: el payload usa esquema **2**, con migración de las lecciones antiguas a First Flow y conservación de todos sus registros/recompensas. El envelope con checksum sigue siendo versión 1 y puede contener payload 1 o 2; se valida antes de migrar. Se añaden etapa/colección del tutorial y duración/formato de la biblioteca. Los registros nulos se rechazan antes de usarse en la UI. Los detalles del tutorial están en [README_UNIFIED_TUTORIAL.md](README_UNIFIED_TUTORIAL.md).

Ubicación: `Application.persistentDataPath/BeatsprintGameV1`. `progress.json` contiene un envelope con versión de esquema 1, payload JSON y checksum SHA-256. La escritura crea un temporal, lo valida y reemplaza atómicamente el principal conservando `progress.json.bak`.

Guarda tutoriales, desbloqueos, mejores resultados, Mastered, NOVAS acreditadas/gastadas, tintes comprados/equipados, opciones y biblioteca local. Las recetas se almacenan aparte en `recipes/{fingerprint}.json`, con fuente musical y reglas usadas. Una repetición compatible restaura la receta exacta; no depende sólo de la seed. Los datos temporales de movimiento y countdown pertenecen a ParkourSession.

Si falta el archivo se crea un perfil nuevo. Si el principal está corrupto se intenta la copia. Si ambos son inválidos se conserva todo y se entra en perfil temporal de sólo lectura: no se reemplaza el contenido anterior por un guardado vacío. Opciones ofrece una confirmación explícita para crear un perfil nuevo; conserva copias `.preserved-{ticks}` de los archivos anteriores. No es cifrado ni un sistema antitrampas.

Recompensas: sólo tutorial y Legacy oficial conceden NOVAS gastables al ganar. Se acredita el incremento sobre el máximo ya acreditado para ese nivel, no cada recogida, muerte o checkpoint. Completar dos veces el mismo resultado no duplica moneda. Practice, Free y previews Legacy no acreditan moneda oficial. Las compras comprueban saldo y propiedad antes de guardar.

Mastered de esta estructura exige victoria, todas las NOVAS y cero muertes. Mejores puntos, NOVAS, tiempo y rango se guardan por nivel/modo. Las reglas de rango están desactivadas por defecto; no se inventa una fórmula oficial A+/Mastered.

Pruebas de Editor usan una carpeta Temp aislada mediante BEATSPRINT_TEST_SAVE. Las pruebas standalone sólo aceptan un perfil de diagnóstico aislado cuando se suministra explícitamente `--bs-selftest`; una partida normal sigue usando persistentDataPath. No se altera el perfil real del usuario. Se probaron recarga, checksum, backup, corrupción doble, compras y protección de recompensas duplicadas. Si no hay recuperación posible, la interfaz avisa de que la sesión es temporal y Opciones permite confirmar un perfil nuevo conservando copia de los archivos anteriores.

## Extensión 08.2 — esquema 3
Se migran esquemas 1/2 conservando el BPM existente como corrección manual. Se añaden playlists con IDs estables, resultados del detector, fecha de incorporación y aprendizaje del tutorial. Se mantienen checksum, backup y escritura atómica. Los paquetes de biblioteca son independientes del guardado completo. Véanse [playlists](README_PLAYLISTS.md) y [biblioteca/ZIP](README_FREE_LIBRARY.md).
