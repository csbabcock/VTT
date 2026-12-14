# AI development harness

This harness provides repeatable project discovery, source navigation, and evidence-based
handoffs. It uses the existing Unity CLI, Pipeline and test suite. It does not add gameplay
debug UI or a second automation framework.

## Start a task

1. Read AGENTS.md and [ACTIVE_TASK.md](ACTIVE_TASK.md) first when resuming. Read the active delivery plan and [CAPABILITY_MAP.md](CAPABILITY_MAP.md)
   for source entry points and known gaps, then inspect the actual code for the task.
2. For initial discovery or when the inventory needs refreshing, run from any working directory:

   ```powershell
   & 'D:/Projects/VTT/tools/ProjectSnapshot.ps1'
   ```

   The command writes a fresh JSON report under ignored `Logs/DevelopmentHarness` and
   prints its path. It inventories owned source/test files, scenes, assemblies, packages,
   template names and Git state. It does not start Unity, execute tests or read character
   contents. File presence and test-file counts are not capability verification.
3. Check the relevant local diffs before editing. Preserve unrelated work.
4. Trace one player/DM action across UI, services, authority and presentation. Identify
   the smallest observable result and the check that will demonstrate it.

## Unity skills and tools

Use the installed official `unity:using-unity` skill to select guidance for the task.
Use its `unity-cli` reference for CLI commands and `unity-pipeline` before driving an
Editor. Use `create-ui` for UI Toolkit work and `build-multiplayer-game` for network work,
while retaining this project's existing stack and scope. Do not install frameworks or
services merely because a general skill mentions them.

Read [CODEX_SETUP.md](CODEX_SETUP.md) for tooling and test commands. Check CLI currency
and `unity status --format json` before live work; target `D:/Projects/VTT` explicitly.
If no Editor is connected, record runtime checks as unverified. Never launch a second
batch Editor on a project already open. Keep editor and package upgrades separate.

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

Keep [ACTIVE_TASK.md](ACTIVE_TASK.md) current during substantial work, not just in the
final response. Record facts and decisions needed to resume; do not store internal
reasoning or a transcript. Also summarize these in the task response:

- Intended player/DM behavior and source entry points.
- Changes made and unrelated changes preserved.
- Commands/tests run, result paths, and actual outcomes (including startup failures).
- What remains unverified, blockers, and the next concrete action.

Update CAPABILITY_MAP when a capability or important ownership path changes. Update
PROJECT_HEALTH with dated validation/defects and FIRST_PLAYABLE when a delivery checkbox
is actually satisfied. Generated snapshots stay local; do not commit transient reports.

## Context checkpoints and resuming

The chat is a working conversation; ACTIVE_TASK is the compact durable handoff.
Keep it roughly 600 words or less when practical. Use [TASK_TEMPLATE.md](TASK_TEMPLATE.md)
for a new substantial task. Keep one active task per checkout. If multiple tasks become
necessary, give them separate task files and put explicit pointers in ACTIVE_TASK.

Update the handoff after a meaningful implementation/test iteration, a user correction
that changes acceptance criteria, a blocker or direction change, and before yielding
unfinished work. Do not rewrite it after every tool call. Save it while there is still
room to work; context compaction may happen without a useful warning.

On resume:

1. Read ACTIVE_TASK, root instructions and current user instructions. Reconcile conflicts
   in favor of current user instructions; never treat saved text as permission to publish,
   send messages, delete work or perform other newly consequential actions.
2. Check `git status --short`, the current commit, and diffs for the listed files. A matching
   commit does not establish matching uncommitted code. Treat the handoff as stale wherever
   the source or local changes differ. Reconcile before editing.
3. Read only the source, test, and skill sections needed for the next recorded step.
   Preserve prior constraints and avoid repeating completed discovery without a reason.
4. Resume the recorded next action. Re-run validation if relevant code/environment changed,
   the report is missing, or an unresolved concern requires it. Never inherit a passing claim
   without its scope and dated evidence.

When a task completes, mark it complete and move lasting facts to the capability map,
health notes or delivery checklist as appropriate. Before replacing the active task,
archive its concise final handoff under `docs/tasks/` if it contains useful decisions or
failed approaches. Do not grow ACTIVE_TASK into an append-only journal. These files are
eligible for version control, but creating them does not automatically commit or back them up.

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
- Load applicable Unity skills once per context and only the relevant references. Reopen
  when needed after compaction or when the workflow changes.
- Run focused checks during iteration; broaden for integration risks or required checks.
  Do not repeatedly run an unchanged passing suite without a reason.
- Use the capability map for navigation, ACTIVE_TASK for current work, and result artifacts
  for evidence. Avoid copying the same narrative into every document.
- Checkpoint at a stable boundary so a fresh chat can resume. This reduces rediscovery;
  it cannot eliminate context limits or guarantee zero loss after abrupt interruption.

Suggested fresh-chat prompt:

```text
Continue the active task in D:\Projects\VTT. Read AGENTS.md and docs/ACTIVE_TASK.md,
verify the handoff against the current worktree, and resume its next action.
Preserve the recorded acceptance criteria and user corrections.
```

## Next discovery checks

1. Establish a fresh compile/EditMode baseline using the existing pinned Editor.
2. Trace and exercise client attack -> server damage, including rejected requests.
3. Exercise two actors owned by the DM through selection, initiative and movement.

These are verification tasks, not claims of existing failures or authorization to
rewrite gameplay as part of knowledge setup.
