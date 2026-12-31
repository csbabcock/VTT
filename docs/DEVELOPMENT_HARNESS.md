# VTT development harness

[Root instructions](../AGENTS.md) route tasks. Use only the section needed.

## Development loop

Use this directly for small fixes. Write a plan only when it helps.

1. Define the expected behavior and one repeatable check. Resolve questions from
   source first. Ask about consequential gaps one at a time.
2. Trace the owner and callers. Search for other paths enforcing the same rule.
   Identify which consumers should change and which must behave differently.
3. Put the rule behind the smallest useful interface in the existing domain.
   Split responsibilities when they change independently. Avoid pass-through layers.
4. Reproduce the failure. For testable logic, confirm the test fails for the
   expected reason. Prove one complete path early, then check affected consumers
   and at least one relevant exception if present.
5. Review the combined diff for missed callers, duplicated rules, compatibility
   and unintended changes. Report evidence, gaps and important trade-offs.

## Discovery and Unity

Use [capability map](CAPABILITY_MAP.md) headings to find owners. For a fresh inventory
only, run `./tools/ProjectSnapshot.ps1` at the Git root. Query selected fields in the
ignored Logs/DevelopmentHarness report. Counts establish presence only.

Keep URP, UI Toolkit, Input System, Cinemachine and Netcode for GameObjects.
For version-sensitive work check ProjectSettings/ProjectVersion.txt and Packages/manifest.json.
For live commands use [setup](CODEX_SETUP.md) and the absolute checkout from
`git rev-parse --show-toplevel`. Report missing connections.

## Subagents

- **Main** owns design, integration, self-review and final verification.
- **Scout** investigates or reviews. Explicitly require read-only work because
  permissions are inherited. Use a read-only parent for filesystem enforcement.
- **Expert** handles hard bugs, architecture or high-risk review when simpler
  checks are insufficient. **Worker** implements an isolated change.
- In chat, report starts, blockers and completion in one line per changed agent,
  e.g. `Scout · done · found four equipment consumers`. No status files or polling.
- Give each subagent a goal, explicit file read and edit scopes, and completion criteria. Give each script, scene, prefab, and ScriptableObject a single editor at a time.
- Request brief findings, changed files, and open issues. Omit full file dumps.
- Before closing the task, inspect delegated diffs for conflicts, check Unity compilation when relevant, and report any checks you could not run.

## Choose validation by the change

| Change | Evidence required |
| --- | --- |
| Knowledge/docs/tooling | Run changed scripts, validate generated data and local links, inspect diff |
| Pure rules/service behavior | Focused existing or regression EditMode tests with fresh result artifact |
| Scene wiring/lifecycle | Compile plus an actual PlayMode/live scenario |
| UI | Exercise the interaction and visually inspect when possible |
| Multiplayer | Host/client scenario, authority rejection and agreement on replicated state |

Reuse `IRandomSource` / `QueueRandomSource` and `IInitiativeRoller` for deterministic
rules tests. Keep scene/presentation checks separate from domain assertions. Consult
the capability map for relevant test families rather than inventing parallel services.

## Session handoff

Use the [template](TASK_TEMPLATE.md) for substantial work. Replace stale sections in
[current task](ACTIVE_TASK.md) when acceptance changes, a meaningful result lands,
a blocker appears or work pauses. Keep one next action. On completion mark it done.
Use Git for change history. Archive useful prior details in docs/tasks/ and link
them. Open linked history only on request. Record lasting design decisions and
their rationale in [architecture standards](ARCHITECTURE_STANDARDS.md). Add a
short prevention rule here only when a mistake recurs. Skip routine retrospectives.
Recheck changed code, missing evidence or changed environments on resume.
Never describe historical results as fresh. Keep full logs local. Run
`./tools/TestHarness.ps1` after editing the handoff or instructions.

## Reducing expensive tweak cycles

Before implementing a substantial feature, write its observable acceptance criteria and
one reproducible scenario. For visual work, record the reference or requested appearance,
camera/view, actors, starting positions, and timing expectations. For multiplayer, record
host/client roles and what each should see. Ask only for genuinely missing preferences;
continue independent work while waiting.

Build the smallest complete path and check it early. During each adjustment:

1. Record the specific observed mismatch and expected behavior.
2. Choose one suspected cause or one closely related group of changes.
3. Use the same scenario to compare before/after. Inspect actual state or visuals when
   required; passing a math test does not settle an animation or UI complaint.
4. Keep or revise the change based on the result. Record only the latest accepted behavior
   and important unsuccessful approaches with their observed results.

If two attempts do not improve the same problem, pause speculative edits and improve the
reproduction or instrumentation. This is a diagnosis checkpoint, not an automatic request
for permission. Do not repeat a failed approach without new evidence.

For values repeatedly adjusted (blend times, spacing, speeds, UI sizing), prefer existing
serialized settings, data or USS variables over repeated code edits. Add a new tuning
surface only for an actual need. Record accepted values and their asset/property location;
do not introduce a generic configuration framework. Keep presentation tuning separate from
authoritative gameplay rules.

## Keep context focused

- Use `rg` to locate symbols and read bounded sections. Keep full logs/results in ignored
  Logs and report paths, counts and relevant failures. Do not dump inventory JSON into chat.
- Load only the needed skill and references once per context. Reserve Unity CLI
  and Pipeline skills for live Editor work. Capture only frames needed for comparison.
- Run focused checks while iterating. For gameplay code run the full EditMode
  suite once at final handoff plus the applicable scenarios above. For docs-only
  changes use the harness and diff checks. Repeat a suite only if evidence goes stale.
- Use the capability map for navigation, ACTIVE_TASK for current work, and result artifacts
  for evidence. Avoid copying the same narrative into every document.
- Keep one independently verifiable outcome per chat by default. For example,
  bow replication includes both peers and rejection checks. Keep corrections
  and retests together. A fresh chat should need only repo evidence and the request.
