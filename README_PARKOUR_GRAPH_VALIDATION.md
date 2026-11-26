# Phase 06 — graph validation

The previous timed three-lane ProceduralValidator remains unchanged. It cannot certify free 3D parkour. `ParkourGraphValidator` provides a separate, constructive **approximate** certificate for the new box-based modules.

## Checked properties

1. Nondegenerate directed edges, shared entry/exit positions, connected start/finish, all nodes reachable, no graph cycles, monotonically increasing edge progress.
2. Actual capsule dimensions and short/held ballistic profiles captured from ParkourSettings. Jumps use the positive descending root for landing elevation; required speed cannot exceed normal run speed. Landing has a .5 m support margin. Samples at 120 Hz test capsule clearance against oriented boxes.
3. Walking/crouch supports every .25 m, appropriate capsule height, marked ledge and hang/raised/landing clearance. Ramp normals and limits are additionally exercised by real motor tests; the mathematical model does not simulate the complete CharacterController solver.
4. Oriented-box SAT rejects intersections between nonadjacent modules. Adjacent modules deliberately share floor seams; module-internal chord seams and fork decks overlap slightly for continuous support. These authored seams are not treated as illegal road intersections.
5. Both fork branches are traversable. The completion witness chooses the simple branch. All-required currency has a separate continuous witness. The full-reward witness chooses the bonus branch at each fork, and includes ground pickup poses and airborne jump arcs.
6. NOVAS have safe support or lie within the sampled jump's collection corridor. Ground detours are checked continuously at .2 m intervals. Mandatory currency never occupies mutually exclusive branches. All bonus rewards are on one consistent branch per fork, so the full-reward witness can collect every generated coin in one run. This establishes a modeled possibility, not a perfect Mastered/PhysX guarantee.
7. Checkpoints require common branch progress, supported clear standing poses. The finish is inside the final safe platform.
8. Estimated full-reward traversal uses the slowest branch, crouch/climb times, reaction and observation allowances. The chase frontier is simulated against this budget; minimum lead must remain at least 4 m.

## Limits and repairs

Ballistic integration is a model: the actual motor uses substeps, skin width, ground probes, input-release cuts, acceleration and ledge raycasts. Capsule clearance uses sampled spheres; it is conservative on the authored flat/low-slope boxes but is not an exact swept capsule/PhysX theorem. Initial running speed and approach distance are assumed for launch witnesses. Arbitrary user changes require new validation and Play testing. The certificate does not guarantee every player action, sprint trajectory, mistimed jump or backward route will succeed.

Geometry planning retries placement at most 20 times per module. It rolls back candidate data, tries a compatible module, and ultimately retries the whole recipe at most Maximum Attempts. Failure is explicit. A safe fallback never bypasses validation. No runtime repair changes a memorized course.

`ParkourGraphChecks.Batch` runs multi-seed checks, exact JSON determinism, roundtrip hashes, both modes, synthetic feature profiles at 90/134/180 BPM and rejection tests for bad geometry/jumps/currency/exclusive branches. `ParkourGraphPlayChecks.Batch` is a real keyboard-driven generated-course test with the actual CharacterController and colliders. Logs and result files under `TestResults/Phase06` distinguish these forms of evidence.
