---
name: vtt-check-in
description: Review the VTT repository's current progress, local changes, architecture, validation evidence, and next first-playable task. Use for project check-ins, resuming after a break, or requests for what to work on next; not for implementing a feature.
---

# VTT check-in

Work from the VTT repository root, identified by `AGENTS.md`, `Assets`, and `ProjectSettings`.

1. Read the root `AGENTS.md`, `docs/AI_ASSISTANT_GUIDE.md`, `docs/ARCHITECTURE_STANDARDS.md`, `docs/FIRST_PLAYABLE.md`, the active roadmap priority, and the most recent health notes. Consult `README.md` for product context. Read optional `DECISIONS.md` and `TASKS.md` only if present.
2. Inspect `git status --short`, relevant diffs, and recent commits. Distinguish committed features, local work, and planned work. Do not discard or modify changes during a check-in.
3. Inspect the source and tests relevant to the current milestone. Evaluate clear ownership, UI MVP boundaries, host/server validation, and existing assembly boundaries. Report concrete issues with file references rather than generic architecture advice.
4. Separate dated test/build evidence from verification performed now. A read-only check-in does not start Unity, run builds, or change files unless requested. If a fresh test run is requested, follow `docs/CODEX_SETUP.md` and record its actual result, including startup failures.
5. Give a concise progress summary, worktree state, architecture findings, test/build unknowns, and up to three next tasks ordered by the first-playable plan. Prefer one small actionable next step. Preserve manual DM adjudication as an acceptable path for unsupported rules.

If the user also requests a saved handoff, update only the relevant documentation with observed facts and the date; otherwise return the check-in in chat.
