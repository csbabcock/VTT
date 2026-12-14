# Active task: feature roadmap grounded in project state

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

Confirmed scope: the first release supports the actual party's classes, levels, spells and features, not every 2014 core class across levels 1-20. All six required systems still gate the first group encounter. The five level-9 characters are recorded in [PARTY_ROSTER](../PARTY_ROSTER.md); sheet selections are captured in PARTY_FEATURE_COVERAGE.md; the rules policy is confirmed; detailed content mapping remains.

- Status: in progress; source assessment and detailed initial roadmap saved, content scope pending
- Updated: 2026-12-11 (America/New_York)
- Baseline: main at d54a400. Preserve existing animation metadata, package manifest/lock,
  guidance changes and untracked harness/setup files. Planning changes remain uncommitted.

## Goal and acceptance

Create an organized feature roadmap with current-state evidence, dependencies and
observable done checks, sized for incremental development. Keep future feature groups
separate from first-release requirements and preserve a resumable next action.

## User corrections and constraints

Confirmed this session:
- Spell preparation changes are required; the release is not restricted to the exported preparation snapshot.
- First milestone: completed encounter with the actual D&D group.
- Windows PC, about six people including DM; D&D 5e 2014.
- Aim for one or two features/week; treat as small verified slices, not whole subsystems.
- ALL six must-haves must work BEFORE first group encounter: fully functional character
  sheet, inventory, interactable objects, animated attacks, spell FX and 5e combat.
- This supersedes the older manual-first release. Manual DM corrections remain useful,
  but cannot substitute for missing required systems. Internal tests can happen earlier.

No deadline or exact party/content/level scope given. Do not invent completion dates
or assume one demo spell satisfies full combat. This task authorizes planning/docs,
not implementation of the entire roadmap.

## Relevant files

- PROJECT_ASSESSMENT.md: source-backed state and evidence limits.
- ROADMAP.md: F/S/I/C/O/V/G task IDs, dependencies and acceptance checks.
- FIRST_PLAYABLE.md: updated integrated gate matching all six requirements.
- CAPABILITY_MAP.md: existing source/test navigation; unchanged.
- tasks/2026-12-11-*: archived previous roadmap, encounter plan and completed harness handoff.

## Current state

Rechecked creation save TODOs, local attack/damage RPC, owner-based turns/registry,
DM-only end-turn, loading and session launch. Inventory tab references exist; inspected
owned code does not establish a complete item workflow. Interaction folder covers
screen picking; general objects/spell-resource workflows are not established.

Roadmap stages: foundation -> sheets/inventory -> 2014 combat -> world interactions ->
attack/spell presentation -> integrated six-user Windows encounter, with dependencies
allowing appropriate interleaving. Broader campaign/editor features remain later.
No runtime files changed.

## Validation

Inventory: Logs/DevelopmentHarness/snapshot-20261211-214231-030.json.
237 source files, 56 test/support files, three scenes, four assemblies, four templates.
No fresh Unity compile/tests/build/live session. Historical passes are not a current verdict.
Final revised docs passed 20 local-link checks and whitespace checks across seven files;
git diff --check passed. Git emitted only existing LF/CRLF conversion warnings.

## Attempts worth remembering

Initial draft retained manual-first release; user explicitly rejected that boundary.
Both ROADMAP and FIRST_PLAYABLE now use the stricter all-six gate. Preserve this correction.
Old roadmap referenced absent TASKS.md and placed packaging/authority late; archived it.

## Sheet coverage iteration (2026-12-11)

Read all five supplied PDFs through page widget values (canonical fields empty).
Created PARTY_FEATURE_COVERAGE.md with per-character features/options, inventory,
attunement and individual spell entries preserving source and P/O markers.
Visually spot-checked Rowan page 6: DC 17/+9 and P/O markers match widgets.
Source feature text instead reports DC 16/+8; equipment/ruling reconciliation is pending.
PHB-2024 spell references and mastery labels occur outside Rowan; do not treat
export labels as authorization to switch editions. Custom item mechanics remain open.

Handoff verification: HEAD remains d54a400; git status matches recorded unrelated
animation/package/guidance/harness work. Source still contains creation save/refresh
TODOs, damage RPC accepting amount, and owner lookup. No runtime source changed.
No fresh Unity compilation, tests, build or live verification performed.
PDF extraction intermediates remain in ignored Logs/DevelopmentHarness/sheets.

## Latest user decisions

- Use 2014 rules for everything except Rowan's supplied Artificer class/Cartographer subclass; supersedes earlier discretionary mixed-edition permission.
- Changing spell preparations is required; leveling beyond 9 is deferred.
- Nine named homebrew item effects are deferred, with reusable GUI/ScriptableObject item authoring desired.
- Objects must compose independent inventory, map image/representation and durability capabilities. A chest should become lootable, visible and destroyable by adding those capabilities.
- OBJECT_ITEM_COMPOSITION.md defines the plan and ROADMAP adds O-06/O-07 and I-06. No ECS migration or gameplay implementation is authorized.
- Rowan's class/subclass exception is confirmed and no longer an open question. Other 2024 options must not be inherited merely because they appear on his sheet.

## Exact next action

Apply the confirmed rules mapping and refine the named class/spell scenarios and component slices into small acceptance tasks. Preparation support, level-9 scope, homebrew deferral and composable objects are settled decisions. F-01 remains the first proposed implementation baseline. Continue planning only until implementation is authorized.

Latest documentation checks: local links and whitespace checked for the changed planning files; no Unity compile, tests, build or live session. Unrelated worktree changes preserved.

## Planning completion

Execution plan finalized in IMPLEMENTATION_PLAN.md. Next chat starts F-01; no runtime implementation or fresh Unity checks performed. Earlier open scope statements above are historical; the execution plan records settled scope and bounded content follow-ups.
