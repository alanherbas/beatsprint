# Phase 06 — procedural free 3D parkour

Phase 07.1: v3 recipes add WallJumpChain, ZiplineOneWay and ZiplineBidirectional, immutable pressure/contact settings and validation of reverse exits/chain crossing time. Final v1/v2 hashes remain intact. A bounded adaptive chase replaces the old fixed pacing only when its optional profile is assigned. See [Phase 07.1](README_PHASE_071.md).

## Phase 07 update

New recipes use algorithm v2 with eight advanced module types, real capability snapshots and separate completion/all-NOVA musical time budgets. Previous v1 recipes retain their canonical hashes. `Parkour_Procedural` now includes wall-runs/jumps, launch pads and a zipline; free WASD remains unchanged. Configure through **Tools → Beatsprint → Phase 07**, or the existing world config Inspector. See [advanced parkour](README_ADVANCED_PARKOUR.md), [deadline/checkpoints](README_MUSIC_DEADLINE.md) and [actual Phase 07 evidence](README_PHASE_07_CHECKLIST.md). The following Phase 06 text describes the original foundation.

Phase 06.1 update: original golden NovaStar mesh restored with visual-only animation; optional slope sliding enabled in the procedural scene. Geometry/recipe remain unchanged. Synthetic Low/Rising/High/Alternating profiles demonstrate actual selection contrast without adding a new level or claiming perceptual full-song validation. See [README_PHASE_061.md](README_PHASE_061.md) and [README_SLOPE_SLIDING.md](README_SLOPE_SLIDING.md).

Additional tuning in the same phase: vertical-axis coin spin, slow ±6.5% visual breathing over 2.8 seconds, and a 1.25 chase pace multiplier. Effective chase safety is checked before baking; collection colliders and historical recipes stay unchanged.

This is a separate graph generator for **Parkour_Procedural**. It does not replace the three-lane generator or Parkour_Prototype. WASD, mouse camera, Shift, Space and C/Ctrl retain their Phase 05 behavior. There is no auto-run or rhythm gate.

## Use

Open `Assets/_Beatsprint/Scenes/Parkour_Procedural.unity` and enter Play. The scene contains a baked, validated design; no audio analysis or level generation runs during gameplay or retry.

Select `Assets/_Beatsprint/ParkourProcedural/ParkourWorldConfig.asset`. Its custom Inspector supports explicit same-seed generation, a new seed, opening the scene, statistics, revalidation and graph gizmos. The equivalent menu is **Tools → Beatsprint → Phase 06**. Exit Play and save other scene edits before authoring. The tool backs up the destination under `Backups/Phase06_Editor`, then replaces only its own generated root and counter. The fixed reference geometry remains disabled in the new scene. The three source scenes are never saved by this tool.

## Responsibilities

* `ParkourModuleDefinition`: configurable module catalog and successor restrictions; no scene state.
* `ParkourTraversalProfile`: captures actual motor settings, capsule, acceleration, short/held jump, crouch and ledge capabilities. A motor/config mismatch blocks a stale baked recipe and requires explicit regeneration.
* `ParkourMusicPlanning`: reads the existing analysis and selects phrase associations; does not run an analyzer or clock.
* `ParkourGraphPlanner`: local integer PRNG, bounded attempts, graph and module planning before instantiation.
* `ParkourModuleGeometry` / `ParkourGraphGeometry`: pure world transforms, oriented boxes, supports and sampled capsule clearance.
* `ParkourGraphWitness` / `ParkourGraphValidator`: separate completion and currency witnesses, branch validation and chase budget.
* `ParkourWorldBaker`: Unity Editor authoring, immutable recipe assets/JSON, shared materials, physical surfaces and separate reactive rims.
* `ParkourGraphRoute`: optional adapter on the existing `ParkourRoute`; old polylines remain the default when unbound.
* `ParkourGraphWorld`: validates the baked hash and capability snapshot once. Existing session/motor/camera own gameplay.
* `ParkourNovaInventory` / `ParkourNovaPickup`: free-parkour currency and checkpoint restoration. The old RunnerMotor-specific pickup is unchanged.
* `ParkourSceneryAnchor`: follows the player with visual background stations only, never gameplay geometry.

## Module catalog

WideStraight; WideCurveLeft/Right (eight chord surfaces per 90° arc); AscendingRamp; DescendingRamp; PlatformGap; SteppingPlatforms (four islands); ElevatedPlatform; LedgeClimb (explicit climbable upper surface); SlideTunnel (valid crouch clearance); SplitAndRejoin (two equally budgeted branches, one with a bonus jump).

Each baked segment records its definition, entry/exit nodes, poses, edges, useful progress interval, estimated duration, capabilities, challenge counts and musical association. Solids, NOVAS and safe checkpoint poses are explicit recipe data. Local right/forward follow the module quaternion; horizontal direction is not fixed to world Z. This version limits heading to forward and ±90° to avoid folding the route back over itself. Arbitrary 3D rotations/branch networks are outside this foundation.

Catalog assets are under `ParkourProcedural/Modules`. Duplicate one to create a tunable variant of an implemented geometry type. Changing the enum/geometry builder is required for an entirely new physical behavior. Empty successor lists allow all valid successors; a nonempty list restricts them. Keep a WideStraight definition enabled for safe start/end. Disabling a type removes it from selection. Invalid catalogs fail with diagnostics, never an infinite retry.

## Configuration

Seed and profile/config content determine the recipe. Random seed selection is explicit; retries never consume PRNG values. Target Duration is **estimated player traversal seconds**, not song-time × run speed. Difficulty changes selection weights. Module Density compresses/expands the safe straight/ramp/tunnel approach lengths, within geometry bounds. Phrase Beats defaults to 16. Checkpoint Every Modules, Maximum NOVA Spacing (metres), module weights, dimensions, gap/rise and enabled types are editable. Increased gaps/clearances still have to pass validation; Inspector ranges alone do not guarantee validity.

The default copies the actual Phase 05 motor (run 6 m/s, sprint 9 m/s; held height 1.7 m; short target .41 s). The old runner's 16 m/s is not used. Geometry is certified at normal running speed; sprinting blindly off a launch edge is not the certified execution.

## Music and duration policy

MusicAware consumes the existing expressive profile, validates its fingerprint/BPM/offset/PCM metadata, and embeds its exact JSON in the recipe. It averages expressive intensity over phrases and favors wide/rest modules for quiet phrases, ascents/steps for rising phrases, and chains/climb/tunnels for intense phrases. The optional variety rule also ensures representative types get selected early on long courses; this can deliberately place an occasional complex module in a quiet phrase.

The association uses estimated traversal budgets while authoring. The free player can arrive early, late, stop or backtrack: the live MusicConductor remains independent. Visualizers read the same immutable analysis through the existing provider and its precise song-time interpolation. No moving platform chases the song timestamp.

**Arrival controls victory.** Players may finish before or after freak_it.wav. The clip plays once at its original speed; the existing logical DSP timeline continues silently after natural EOF. A retry uses the existing checkpoint music policy, including silent timeline fallback for a checkpoint after EOF. The target is covered before adding a safe final module, so estimated duration can exceed the requested value by a module plus the final platform. This is intentional, not exact beat-end completion.

Missing, invalid or incompatible analysis produces an explicit BPMOnly warning and deterministic safe fallback. BPMOnly does not claim to have used audio analysis.

## Persistence and scope

Parkour graph algorithm **v1** is independent of runner recipe v7+. Generated assets/JSON live in `ParkourProcedural/Recipes` with seed and content hash in the name. Same content reuses the asset; changed input creates a new file. Old recipes are not silently rewritten. Geometry, motion profile, music snapshot, checkpoints, currency, chase parameters and witnesses are saved. Visual animation randomness never touches the gameplay PRNG.

See `README_PARKOUR_GRAPH_VALIDATION.md`, `README_CHASE_PROCEDURAL_INTEGRATION.md` and `README_PHASE_06_CHECKLIST.md` for certificate limits, chase policy and actual tests. No Phase 07 mechanics, final art or user-facing editor are included.

## Fase 09.1 — geometría vertical y dificultad

Las nuevas generaciones v4 incorporan islas de precisión, escaleras cuadradas, torres, varios pisos, descensos y bifurcaciones elevadas. Practice/Free usan el catálogo de GameGenerator; las partidas y prototipos guardados conservan sus datos. La escena nueva de demostración es `Parkour_Vertical_Demo`, sin sustituir los seis archivos de escena anteriores.

Consultar [informe 09.1](README_PHASE_091.md), [módulos](README_VERTICAL_MODULES.md), [dificultad](README_PROCEDURAL_DIFFICULTY.md) y [validación geométrica](README_GEOMETRY_VALIDATION.md). Las secciones anteriores describen sus versiones históricas, incluidas las antiguas restricciones de rumbo y selección.

## Fase 09.1b — integridad

Las nuevas recetas v5 unifican los pasajes de slide con soportes y validan una zona terminal estable. La persecución consume progreso topológico con independencia del renderer; la meta observa también barridos físicos. Las recetas archivadas permanecen intactas y tienen una capa estructural explícita de soportes. Véanse [informe 09.1b](README_PHASE_091B.md) y [decisiones](DECISION-LOG.md) para pruebas y límites.
