# Fase 07 — Parkour avanzado

Actualización 07.1: la restricción histórica de dos paredes por vuelo se sustituye por rearmado alterno cuando Enable Alternating Wall Chains está activo. Se añaden cables bidireccionales y recetas v3. Ver [cadenas](README_WALL_JUMP_CHAINS.md), [cables](README_ELECTRIC_ZIPLINES.md) y [resultados](README_PHASE_071.md). Los valores/reglas descritos abajo corresponden a la primera implementación de Fase 07 salvo esta actualización.

Abrir `Assets/_Beatsprint/Scenes/Parkour_Procedural.unity`. Esperar tres segundos. WASD/ratón/Shift/Espacio/C-Ctrl/ESC conservan su función. **E** agarra la tirolina al inicio; Espacio o C la suelta. Saltar junto a una pared marcada con `ParkourWallSurface` inicia wall-run si hay velocidad y dirección válida; Espacio durante wall-run impulsa hacia fuera. No hay auto-run ni obligación rítmica. La paleta puede cambiar el color de la pared durante gameplay.

## Componentes

`ParkourAdvancedTraversal` es una estrategia opcional del motor existente: comparte CharacterController, gravedad, detección de suelo y cámara. `ParkourWallSurface` autoriza superficies concretas. No se puede correr sobre cualquier collider. `JumpPad` y `ParkourZipline` describen interacciones reutilizables. `AdvancedParkourSettings` centraliza sus parámetros. `VisualRoot` recibe inclinaciones sin deformar colliders.

Valores iniciales: pared 7 m/s, máximo 1.2 s, gravedad ×0.08; alcance lateral 0.85 m; bloqueo de reenganche 0.28 s; máximo dos paredes distintas por vuelo. Wall-jump: arriba 8, fuera 5, adelante 6 m/s. La misma pared no se reutiliza hasta aterrizar. C cancela. El wall-jump es lateral desde wall-run, no escalada frontal infinita. Coyote y buffer normales permanecen en el motor; la pulsación de impulso se evalúa durante el estado de pared.

Pads: impulso vertical 12 y horizontal 8 m/s, cooldown global mínimo 0.6 s; lanzamiento según orientación del pad, sin reinicios de posición. Sólo contacto central próximo al suelo activa el impulso. Cable: 10 m/s, aceleración 24 m/s², alcance de agarre 1.5 m, cooldown 0.7 s. Se comprueba ocupación/barrido antes de mover el personaje; una obstrucción cancela en vez de atravesarla. Soltar antes del destino puede causar una caída legítima.

SFX provisionales reutilizan el pool existente: slide para wall-run, agarre para cable, climb para salida, Bounce para pads. No se agregaron sonidos comerciales ni un AudioListener adicional. Los eventos PERFECT/GOOD y visuales de salto/rebote siguen conectados.

## Procedural

Ocho módulos nuevos: WallRunLeft, WallRunRight, WallJump, WallToWall, JumpPadLaunch, BounceChain, ZiplineCrossing, AdvancedParkourCombination (pad y túnel). Coexisten con los once tipos anteriores. Selección musical y seed locales conservadas; en la demostración larga se garantiza exposición de todos los tipos habilitados, por lo que no debe interpretarse como una comparación musical pura.

`ParkourAdvancedModuleGeometry` construye plataformas, paredes marcadas, corredores y destinos antes de instanciar. `AdvancedTraversalSnapshot` guarda capacidades; `AdvancedTraversalLink` guarda lanzamiento, velocidad, destino y tiempo. Las nuevas recetas son v2; v1 conserva su serialización canónica/hash y validación antigua. Reintentar no genera ni modifica receta.

`AdvancedParkourValidation` verifica apoyos, anchura de llegada, trayectorias balísticas muestreadas a 120 Hz contra cápsula/OBB, corredor de cable, separación/duración/cooldown de paredes y presupuesto temporal. El testigo de NOVAS evita monedas en el aire de estas transiciones y sigue apoyos de aproximación/llegada. La barrera utiliza el mismo progreso de grafo y las asignaciones temporales; no un eje mundial. Se conserva su multiplicador 1.25.

La comprobación de paredes es una aproximación conservadora específica de los módulos incluidos, no una simulación completa de decisiones humanas ni garantía universal de PhysX. Cambios importantes de capacidades requieren nueva generación y Play. No se ofrece un generador de geometría arbitraria.

Para estas geometrías se rechazan perfiles de pared con velocidad <6.5 m/s, alcance <0.6 m, gravedad relativa >0.12 o duración <1.05 s. WallToWall exige además dos paredes por vuelo y el margen de impulso/cooldown certificado. Un candidato descartado revierte tanto geometría como enlaces/certificados avanzados, evitando referencias residuales durante reparación determinista. Los presupuestos rechazan NaN, infinitos y márgenes inconsistentes.

## Autoría

**Tools → Beatsprint → Phase 07 → Configure and Generate Advanced Parkour** configura referencias y genera usando Unity Editor. Es idempotente respecto a controladores/objetos. Hace respaldo mediante el baker y reemplaza sólo su raíz generada. Las recetas históricas se conservan; una nueva receta tiene nuevo hash. `ParkourWorldConfig.asset` permite seed, duración, perfil musical, dificultad, catálogo y presupuesto; `AdvancedParkourSettings.asset` ajusta maniobras. No ejecutar autoría durante Play ni con cambios de escena sin guardar.

Los tres prototipos anteriores no reciben estos componentes opcionales. La física del salto corto, las NOVAS doradas, su giro de 8 s y pulso ±6.5 %/2.8 s se conservan.
