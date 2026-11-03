# BEATSPRINT — Agent instructions

## Project
- Unity 6000.5.5f1, URP, Windows target, C#.
- Offline single-player 3D rhythm-based three-lane auto-runner.
- This repository is the authoritative working Unity project. The GDD is product direction; the currently authorized task determines implementation scope.
- Main mascot Bunnybot is provisional. Use built-in primitive meshes as placeholders until original Blender assets arrive.
- Never import copyrighted third-party characters, songs, graphics, or assets without permission.

## Non-negotiable workflow
1. Read existing files, packages, and scenes before editing. Summarize the plan briefly.
2. Work ONLY on the requested phase. Avoid UI expansions, multiplayer, level editor, online services, generative AI, or major refactors.
3. Keep scripts small and organized under Assets/_Beatsprint. Separate gameplay, audio, UI, editor tooling, and data responsibilities.
4. Use the new Unity Input System for newly written controls. Project may have Active Input Handling = Both for compatibility; never process one action twice.
5. Prefer Unity built-ins and stable Unity Registry packages over paid/external dependencies.
6. Do not blindly edit Unity YAML .unity/.prefab files; use Unity Editor tooling or Unity CLI where possible. Preserve Unity meta GUIDs.
7. Provide a deterministic, reproducible playable scene; author Editor automation if direct scene editing is unavailable.
8. Add null guards, clear errors and Inspector-exposed tuning fields. Never swallow exceptions silently.
9. Unity project must compile without errors. Verify through Editor/CLI if available; otherwise explicitly state verification limitation.
10. At end report changed files, scene setup, key bindings, test checklist, known limitations, and suggested commit message. Do not claim to have run tests not actually run.
11. Ask before deleting or overwriting user-made scenes/assets or using paid services.
12. Git checkpoints before risky changes; never commit Library/, Temp/, Logs/, Obj/, Builds/, UserSettings/, or secrets. Keep Packages/manifest.json and packages-lock.json tracked.

## Prototype phase 1 rules
- Three lanes: left, center, right; short smooth lane change.
- Character auto-trots forward; holding W sprints, releasing W trots. No backward movement.
- Space jumps. A/D change lanes; S punches (can remain placeholder until phase 2).
- One-hit death by colliding with hazards; restart a short deterministic test course after 5-second countdown.
- NOVAS are four-point-star collectible currency, visually approximated by primitives for now.
- Camera follows from slightly elevated behind; no heavy camera effects.
- Demo should not depend on licensed music: use one locally supplied original or royalty-cleared short test audio clip, or run in silence with BPM value if no clip exists.
- Build a playable result before extra polish. No procedural audio analysis, no level editor, no multiplayer, no save/load system yet.
