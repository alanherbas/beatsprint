# Decisiones técnicas

## 2026-12-07 — Fase 09.1b: integridad de persecución, meta y slide

Referencia de diseño: GDD maestro vigente §7.3, §9 y §18–20; petición explícita del autor de Fase 09.1b. Este registro no modifica el GDD.

- La frontera letal consume progreso del grafo. El contacto con el plano visual deja de ser condición de muerte. El renderer se limita al contexto local y usa profundidad normal.
- La ocupación aérea conserva la conexión lógica; un contacto real con una superficie anterior puede recuperar su progreso anterior. La cercanía XYZ a otro piso no concede ni elimina progreso por sí sola.
- La meta se valida contra el suelo terminal y un volumen orientado compartido por ambos bakers. Los barridos de los desplazamientos reales del CharacterController complementan los triggers. La llegada no depende exclusivamente del cursor de progreso.
- El árbitro musical existente conserva la precedencia temporal: una llegada registrada dentro del límite y anterior o simultánea a una muerte gana; una llegada posterior al límite no gana. No se crea un segundo reloj.
- Recetas nuevas: versión 5. Se unifica el túnel de slide obligatorio y el techo de la combinación avanzada. Los soportes y la zona de llegada participan en la validación.
- Recetas archivadas: JSON, fingerprint y posiciones originales permanecen intactos. Se aplica una capa estructural explícita `ParkourLegacySlideSupports.Revision = 1` que añade únicamente soportes ausentes si su geometría es válida. Una intersección no se ignora: se rechaza con diagnóstico. No se regeneran recetas durante el reintento.
- No se modifican gravedad, altura, cadencia ni controles del salto o slide. Los observadores de movimiento no alteran el desplazamiento solicitado.

No se autoriza con estas decisiones ninguna fase adicional ni el arte definitivo.
- La regresión física del prototipo fijo detectó una meta inicializada a Y=0 antes de reconstruir su ruta, pese a estar la plataforma a Y=4,2. Se corrige el orden de inicialización; se conserva intacto su adaptador de ruta histórico. La prueba anterior de captura en meta no se atribuye a una nueva necesidad de balance.

## 2026-12-07 — Fase 09.2: anticipación de persecución y edición musical

Referencia: GDD §8, §9, §11.4, §13.3, §14.3, §16–20 y petición explícita posterior de Fase 09.2.

- La mención histórica de Chase Zone invisible no impide sus advertencias visibles autorizadas ahora. La posición letal sigue siendo el frontier irreversible; su plano y avisos son presentación independiente. No se cambian velocidad, progresión, checkpoints ni reglas de captura.
- Se elimina el descarte visual por piso. Se mantiene oclusión de objetos sólidos y se añaden contorno local, dirección/altura y sonido gradual calculados con ventaja de ruta. Se añade reducción de pulsos accesible. La presentación puede refrescarse durante la gracia inicial sin avanzar el peligro.
- Detector BPM v2: varios fragmentos, evidencia ACF/Fourier, consenso temporal y confianza conservadora. No se escribe una regla particular para Round & Round. Dos referencias reales no constituyen validación universal.
- Reanalizar actualiza recomendación, no el BPM aplicado. Aplicar detección, introducir/guardar un manual o confirmar Tap son decisiones explícitas. Se conserva la receta si no cambió un dato dependiente.
- Tap BPM mide intervalos monotónicos, no fase/offset. En canciones existentes Aplicar BPM persiste el valor marcado a dos decimales; en una nueva prepara el borrador hasta Guardar canción. El origen Tap se protege como corrección manual.
- No se modifica el GDD, la física, el generador, los formatos admitidos ni los desbloqueos. Guardado esquema 3 con campos opcionales; datos de detector v1 legibles y cache v2 separada.
## 2026-12-08 — Fase 09.2c

Preview con propietario y limpieza al salir; Tap automático con confirmación explícita; navegación contextual preservada; preview separado de BPM/MusicAware/receta. No se cambia gameplay ni persistencia. [Detalles y solicitud para el autor](GDD_CHANGE_REQUEST_092C.md), [evidencia](README_PHASE_092C.md). GDD DOCX intacto.

## 2026-12-08 — Fase 09.3

Políticas de publicación con ritmo pendiente, pausa cooperativa, cancelación y recuperación de cola: [changelog 09.3](CHANGELOG_PHASE_093.md). Son concreciones de §§11.4/13.3/14.2 para la próxima revisión del autor; no se edita el DOCX ni se cambian mecánicas, Legacy o economía.

## 2026-12-09 — Fase 09.3b, revisión 2

Objetivos de duración por rutas, presión recuperable, tiempo gastado no rebobinado por checkpoints, Practice sin deadline inapropiado, importación presupuestada durante gameplay, retorno contextual y M4A AAC Windows: [decisiones y fuente del autor](GDD_CHANGE_REQUEST_093B.md). El GDD DOCX no se modifica. No autoriza 09.4.

Cierre técnico de pendientes del mismo día: fixture de entrada del tutorial robusto frente a recuperación del cursor, sin alterar el detector de aprendizaje ni los controles de producción. Regresión Windows 129/129, reapertura 7/7 y hashes de recetas repetidos en dos procesos; evidencia en [informe 09.3b](README_PHASE_093B.md). No introduce decisiones nuevas de producto ni requiere cambiar el GDD por esta corrección de QA. La aceptación humana se mantiene diferenciada.

## 2026-12-09 — Fase 09.4, consolidación de clase

Se aplica el [anexo explícito del autor](GDD_CHANGE_REQUEST_094.md): cola activa durante todos los estados de partida; menú provisional de cuatro modos con Jugar ligado a selección; nombre visible Tutorial; HUD limpio y barra de progreso/frontera; tirolinas señalizadas; perfil compilado de demo con solo Legacy 01. Ruleta y distribución musical/formulario de 09.5 quedan aplazados. El DOCX no se modifica y la progresión canónica sigue separada del filtro demo. Implementación y evidencia: [README_PHASE_094.md](README_PHASE_094.md).
