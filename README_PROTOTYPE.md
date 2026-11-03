# BEATSPRINT — Phase 01

Unity **6000.5.5f1**, URP 17.5.0, Input System 1.19.0, uGUI 2.5.0. Offline Windows prototype; no soundtrack or external assets.

## Play immediately

1. Open this project in Unity 6000.5.5f1 and allow imports/compilation to finish.
2. Open **Assets/_Beatsprint/Scenes/Prototype_01.unity**. Other scenes named Prototype_01 are not this generated course.
3. Select **1920 × 1080** in the Game view, press Play, and click the Game view for keyboard focus.
4. After the five-second countdown, Bunnybot automatically trots forward. Reach the yellow finish gate.

## Generate or rebuild

1. Exit Play mode. Open another scene first (save any edits you want to keep).
2. Choose **Tools > Beatsprint > Build Prototype Scene**.
3. Use BPM **120** and phase offset **0** for the verified default layout; click **Build / Rebuild Prototype Scene**.
4. On a fresh checkout, bundled TMP Essentials are imported if missing. Wait for import, then press Build again.
5. Click **Open Generated Scene** and press Play.

The builder creates an additive scene, saves it, closes it, and restores the previously active scene. It reuses generated materials and mesh assets, preserves their GUIDs, and refuses to replace an unmarked scene or rebuild while the generated scene is open. The `.beatsprint-generated` marker identifies the generator-owned scene. Rebuilding replaces edits to that generated scene: duplicate it to keep custom changes. No hand-authored scene YAML is used.

## Controls

| Input | Action |
| --- | --- |
| A / D | One lane left / right; tap again for another lane |
| Hold W / release W | Sprint / trot |
| Space | Jump when grounded |
| S | Pink attack feedback only; no combat |
| ESC | Pause / resume, including countdown |
| R or Restart button | Fresh attempt after success |

Lane transitions take 0.16 seconds. Inputs during a transition are blocked, not queued. Holding A/D does not repeatedly change lanes. There is no reverse movement.

## Implemented

- Cyan/white primitive Bunnybot, CharacterController, fixed elevated damped follow camera.
- Continuous three-lane platform, safety rails, beat markings, pastel pylons and floating spheres.
- Deterministic 360 m default course: approximately 60 seconds at 6 m/s trot, 36 seconds at 10 m/s sprint, plus countdown. Thirteen hazard stations, tall blockers and jumpable 0.65 m hurdles. Every station has a clear lane.
- Twenty-eight rotating four-point NOVAS. Pickup tally and pickup visibility reset for every attempt.
- One-hit collision death, expanding pink primitive flash, brief fade, reset to start and five-second countdown. Attempt begins at 1, deaths at 0; winning/restarting increments attempts without adding a death.
- NOVAS, attempts, deaths, progress, visual beat pulse, countdown, pause, success and restart HUD.
- 1080p standalone window configuration and 60 FPS target. Actual performance depends on hardware and must be profiled.

## Tuning and beat semantics

Select Bunnybot for trot/sprint speeds, lane width, lane-change duration, jump height and gravity. CharacterController exposes body dimensions. Lane width must match the generated 3 m lanes; changing it requires corresponding course edits.

Use the builder's BPM/phase controls to rebuild both course spacing and the visual clock together. BPM is clamped to 90–160, phase offset to 0–2 seconds. The course is 120 beats long; at 120 BPM each beat spans 3 m at the reference trot speed. Hazards are eight beats apart (24 m by default): 4 seconds at trot and 2.4 seconds at sprint. Even at 160 BPM, spacing is 18 m / 1.8 seconds at sprint. Changing speeds beyond defaults requires another fairness check.

The phase offset is the delay before beat zero; positions are shifted by `6 * phaseSeconds`. Beat time resets at each attempt and begins after the countdown. This is an explicit visual beat grid, not music detection or input quantization. Sprinting changes arrival timing relative to the pulse. Do not claim perfect rhythmic movement timing.

Default clear-lane sequence at z=24,48,...,312 m: **left, right, center, left, center, right, left, right, center, right, left, center, right**. Change lanes after passing the previous row. NOVAS guide this route; jumping is optional for winning.

## Verification and manual smoke tests

Unity successfully compiled the scripts and executed the generator, saving and rebuilding the real scene. A rendered gameplay screenshot and the natural collision/death/reset loop were observed. Automated full-course checks using an injected keyboard were inconclusive: Editor focus and script reloads disrupted the test, and simulated route attempts collided. That temporary test harness was removed. Full-course completion, jump behavior, pause, restart-button interaction and performance have NOT been verified automatically; complete the manual checklist below before the demo.

Before the demo, manually check:

1. Countdown shows 5 through 1, then auto-trot starts. Holding W accelerates; releasing returns to trot.
2. A/D move exactly one lane with smooth motion; rapid tapping and holding cannot leave the track. Complete the documented route at trot and again while holding W.
3. Space jumps over a low pink hurdle. Holding Space must not auto-repeat jumps. A tall blocker kills on contact; S cannot destroy it.
4. Pick up several NOVAS, die, and verify one death increment, one new attempt, zero NOVAS, all stars restored, start position/camera reset and five-second countdown. Repeat while sprinting and mid-lane-change.
5. ESC freezes movement, pickups, beat and countdown; ESC resumes. Check pause during death and countdown too.
6. Reach the finish, verify movement stops and success appears. Test both the mouse Restart button and R; deaths stay unchanged.
7. Stop/re-enter Play twice. Check Console for errors and missing references, and check the HUD at 1080p and a smaller window.
8. Rebuild twice from another scene: one generated scene, 28 NOVAS, no duplicate assets, and unrelated scenes remain intact.
9. Profile a Windows build on the demo PC. A 60 FPS target is configured, not guaranteed or benchmarked.

## Windows build

Open File > Build Profiles, select Windows / x86-64, and include only the generated scene for this demo build. Build outside Assets (for example `Builds/Phase01`). Build Profiles and unrelated scene lists are not changed by the generator. Do not commit Builds, Library, Temp, Logs or UserSettings.

## Added files and assets

- `Assets/_Beatsprint/Scripts/Core/PrototypeRun.cs`
- `Assets/_Beatsprint/Scripts/Player/{RunnerMotor,FollowCamera}.cs`
- `Assets/_Beatsprint/Scripts/Audio/BeatClock.cs`
- `Assets/_Beatsprint/Scripts/Level/{Hazard,NovaPickup,FinishGate}.cs`
- `Assets/_Beatsprint/Scripts/UI/PrototypeHud.cs`
- `Assets/_Beatsprint/Editor/PrototypeSceneBuilder.cs`
- Generated `Assets/_Beatsprint/Scenes/Prototype_01.unity` and ownership marker
- Seven generated materials under `Assets/_Beatsprint/Materials`
- Generated four-point star mesh `Assets/_Beatsprint/Prefabs/NovaStar.asset`
- Unity-bundled TMP Essentials under `Assets/TextMesh Pro` and generated `.meta` files
- This README

No procedural music analysis, level editor, Legacy campaign, persistent NOVAS economy, save system or online services are implemented. No audio was supplied, so the prototype is silent. Jump feel, mouse interaction and hardware performance still require the manual checks above. The workspace was not a Git repository when inspected; no commit or checkpoint was created.

Suggested commit: `feat(prototype): playable three-lane autorunner foundation`
