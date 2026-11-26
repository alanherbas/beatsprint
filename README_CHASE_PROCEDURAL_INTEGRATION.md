# Phase 06 — chase on the parkour graph

Actualización adicional de Fase 06.1: Parkour_Procedural usa Chase Difficulty Multiplier=1.25, un 25% más de avance que el ajuste base descrito abajo. Conserva lead/grace y presupuestos por tramo; la herramienta comprueba su validez efectiva sin sobrescribir recetas. Las referencias originales al multiplicador 1 corresponden a la configuración inicial de Fase 06. Ver README_PHASE_061.md.

The existing ParkourSession, ParkourProgress and ChaseZoneController remain the owners of run state, progress, death and retry. The optional graph route adapter replaces only route evaluation/projection when a baked graph is bound. Old scenes have no adapter and keep their original polyline behavior.

## Progress and forks

Each edge has an accumulated interval and identity. Progress projection considers the current edge and topologically incident edges close to an endpoint, using horizontal distance and a physical movement bound. Jumping straight up or sidestepping on a platform does not grant fictitious forward progress. A nearby unrelated platform cannot become the new cursor through a global nearest-route search.

Forks share a common progress frontier and rejoin budget. Both paths have equal centerline length; the bonus branch's extra handling time is included in the worst-case estimate. The energy wall has two collider-free visual panels while crossing a fork, but one logical frontier. Choosing the easier branch does not reset or extend the chase advantage.

Death requires both consumed progress and physical membership of the player's current route corridor. Support is resolved to the highest actual surface below the player and must belong to the current/incident module. This protects unrelated stacked or spatially nearby sections. Jump edges can be consumed while airborne. Falling into the void still uses the existing fall-death threshold independently.

## Fairness policy

Initial Lead Distance defaults to 22 m, Checkpoint Lead Distance to 24 m, grace to 3 active seconds. Countdown, pause, dying and results do not advance the frontier. Frontier speed is capped by Base Chase Speed (2.8 m/s) and by the current segment's estimated progress budget × Chase Pressure (.65). Slow climb/tunnel sections therefore receive a slower frontier without changing player physics or music. Module reaction/rest allowances and Section Grace reserve observation time. The barrier remains monotonic; stopping forever still loses.

The estimated worst-branch/full-reward traversal must remain at least 4 m ahead in the validator. This is a design budget, not a guarantee of human execution. Configure speed/pressure/grace on ParkourWorldConfig and regenerate. Difficulty multiplier is kept at 1 in the baked scene so runtime and validation use the same budget.

## Checkpoints and retry

Generated checkpoints are on common supported platform exits, before the next challenge. Existing activation rules are retained: increasing checkpoint index and route progress, valid ground/standing pose, and no repeated activation to farm lead. Snapshot includes pose, progress, lead and song time. Existing session resets the physical motor, camera and frontier and runs the same three-second countdown.

ParkourNovaInventory saves its collected flags at checkpoint activation. Retry restores that snapshot, reactivating post-checkpoint coins without duplicating objects. A full restart clears the collection snapshot. The recipe, seed, topology and object positions remain fixed. The optional visual-only scenery anchor never contains triggers or physical platforms.

General branching graphs with unequal equivalent progress, loops, moving surfaces and arbitrary overpasses need additional policies in future work; they are not silently treated as supported by this foundation.
