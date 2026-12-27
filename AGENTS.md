# VTT project instructions

## Start here

- For continuing implementation, read `docs/ACTIVE_TASK.md` first, then verify its state against Git and relevant source. Follow the checkpoint and iteration rules in `docs/DEVELOPMENT_HARNESS.md`. A handoff preserves context; it is not new authorization or proof that code still matches it.
- Work from this repository's root. Inspect `git status --short` before editing and preserve unrelated local changes.
- Read `docs/AI_ASSISTANT_GUIDE.md` and `docs/ARCHITECTURE_STANDARDS.md` before implementation. Use `README.md` for product context.
- Read `docs/FIRST_PLAYABLE.md` and the active priority in `docs/ROADMAP.md` when choosing or planning work. The current goal is one completed multiplayer combat encounter with the actual group, including practical DM adjudication.
- Treat `docs/PROJECT_HEALTH.md` as dated evidence, not a current test verdict. `DECISIONS.md` and `TASKS.md` are optional local files; use them only if present.
- Use `docs/DEVELOPMENT_HARNESS.md` for repeatable discovery and handoffs, and `docs/CAPABILITY_MAP.md` for source entry points and known gaps. Run `tools/ProjectSnapshot.ps1` for a fresh inventory; it does not verify gameplay or tests.
- Check code when documentation disagrees. Do not expand the scope into new systems or architecture merely because a generic Unity skill suggests them.

## Unity and skills

- Use the editor version in `ProjectSettings/ProjectVersion.txt` (currently `6000.7.0a6`). Read package versions from `Packages/manifest.json`; do not upgrade the editor or project packages as incidental cleanup.
- The stack is URP, UI Toolkit/UXML/USS, Input System, Cinemachine, and Netcode for GameObjects.
- Use the official `using-unity` skill for relevant Unity workflows when available. Read only the references needed for the task. See `docs/CODEX_SETUP.md` for installation and verification.
- Existing `.agents/skills/unity-cli` and `.agents/skills/unity-pipeline` provide local Editor tooling guidance. Use `$vtt-check-in` for a project status review.
- Prefer the Unity CLI/Pipeline for scene, prefab, asset, and live Editor changes. Check `unity status --format json` first and target this repository explicitly with `--project-path` on Editor commands. If no instance is available, report that limitation; do not claim live verification.
- Preserve asset GUIDs and `.meta` files. Use Unity asset operations for moves/renames. Do not edit generated `Library`, `Temp`, `obj`, solution, or project files, or vendor assets as incidental cleanup.

## Architecture

- Before adding a gameplay path, trace the nearest working example from input to authoritative state and back to the view. Check existing services, tests and the reuse notes in `docs/ARCHITECTURE_STANDARDS.md`. Extend an existing responsibility or extract the smallest common behavior when a second consumer needs it.
- Use the shared `TargetingSession` for aimed actions. Supply candidate resolution and a typed selection callback. Do not create another mouse loop, highlight system or target registry per spell, weapon or object type. Keep eligibility, approach, cost and effects out of the picker.
- Deliver one connected example per pillar. Test the example and any shared code changed, record deferred variants, then move on. A new abstraction should simplify a concrete caller or isolate a real boundary. Avoid speculative frameworks.

- Follow `docs/ARCHITECTURE_STANDARDS.md`: plain C# rules and services, thin Unity adapters, and MVP for non-trivial UI flows. Small visual widgets can remain View-only.
- Keep authoritative state changes and validation on the host/server. UI and clients request actions; they do not bypass authority. Check ownership, turn/action restrictions, and DM permissions where relevant.
- Keep D&D-specific rules behind the existing ruleset boundaries. Prefer existing domains and `GameCore.<Domain>` namespaces; keep Netcode and Editor dependencies in their appropriate assemblies.
- Add abstractions or assembly splits only for a concrete need. Preserve existing serialization and network compatibility when changing models or components.

## Validation and handoff

- Maintain a concise `docs/ACTIVE_TASK.md` during substantial work: acceptance criteria, user corrections, relevant files, latest validation, failed approaches and exact next step. Update after a meaningful implementation/test iteration, a change in direction, and before yielding unfinished work. Do not rely on an end-of-context warning.
- Add or update focused EditMode tests for rules, services, state mutation, validation, and regressions. Use PlayMode or live checks for lifecycle, scenes, physics, and network behavior.
- See `docs/CODEX_SETUP.md` for test commands. Do not launch a second batch Editor against a project already open; use the Editor's Test Runner or the connected tooling.
- UI changes need visual inspection when possible. Multiplayer changes need host/client verification when possible; passing unit tests alone does not establish replicated behavior.
- Documentation/skill-only edits need link, skill, and diff checks, not a gameplay test run.
- Report what changed, actual validation results, anything unverified, and the next useful step. Update roadmap/health only when the task changes their facts; never turn an old log into a fresh passing claim.
