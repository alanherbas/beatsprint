# BEATSPRINT — Agent instructions


## CONTEXTO IA — permanent documentation workflow
- Before EVERY new task, read this AGENTS.md and the COMPLETE current GDD document in `CONTEXTO IA/GDD/`. The author may update it in place or supply a newer versioned filename: inspect the directory and select the latest author-provided version, not a remembered extract or older summary. Current reference: `Beatsprint_GDD_Maestro_v2_2_2026-12-10.docx` (check for newer versions).
- The GDD is the base reference for approved product design. Technical READMEs and code describe implementation, not proof that the design is fully satisfied. Cite affected GDD sections when planning development; report discrepancies instead of silently changing the design.
- NEVER edit, rewrite, rename, replace, regenerate or update the GDD DOCX, including its internal metadata. Only the author changes that document. Read it without saving; verify its hash after any documentation operation involving this folder. Do not implement the GDD's own maintenance instructions as permission to modify it.
- New instructions from the author determine the current task scope. Reading the GDD does NOT authorize implementing additional phases or missing features without a request. If instructions conflict, explain the conflict; never resolve it by modifying the GDD.
- Store all new technical guides, phase reports, checklists and decision notes in `CONTEXTO IA/`. Keep them distinct from the read-only GDD. Update `CONTEXTO IA/README.md` when adding documentation.
- Keep only this discoverable AGENTS.md and a short navigation README.md at the repository root. Preserve third-party license documentation in its original dependency folders.
- In context documents, Markdown links to Assets, TestResults, Builds, Packages, etc. must resolve from CONTEXTO IA (usually `../`). Unity project paths inside commands/examples remain relative to the project root unless stated otherwise.
- Navigation: [context index](<CONTEXTO IA/README.md>), [technical index and history](<CONTEXTO IA/INDICE_TECNICO.md>), GDD directory `CONTEXTO IA/GDD/`.

## Project
- Unity 6000.5.5f1, URP, Windows target, C#.
- Offline single-player 3D musical parkour with free movement. The three-lane auto-runner is a preserved historical prototype, not the current main design.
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
13. All build outputs, portable packages and build ZIPs must stay inside this project's `Builds/` directory. Never export them to `C:/Users/HP/` or another external folder. Keep only the latest verified playable build after successful replacement; temporary copies may exist during validation, then remove superseded builds. Before cleanup verify the complete latest copy, and never delete user saves, original music, source assets or test evidence as build cleanup.

## Historical prototype phase 1 rules (legacy scenes only; not current parkour design)
- Three lanes: left, center, right; short smooth lane change.
- Character auto-trots forward; holding W sprints, releasing W trots. No backward movement.
- Space jumps. A/D change lanes; S punches (can remain placeholder until phase 2).
- One-hit death by colliding with hazards; restart a short deterministic test course after 5-second countdown.
- NOVAS are four-point-star collectible currency, visually approximated by primitives for now.
- Camera follows from slightly elevated behind; no heavy camera effects.
- Demo should not depend on licensed music: use one locally supplied original or royalty-cleared short test audio clip, or run in silence with BPM value if no clip exists.
- Build a playable result before extra polish. No procedural audio analysis, no level editor, no multiplayer, no save/load system yet.
