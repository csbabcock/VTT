# Project Health

## F-06 network hosting, 2026-12-28

660/660 EditMode passed. Release x64 built with existing mesh and TMP
warnings. The Host menu defaults to same-PC play and supports a specific
network address. In a six-process test on one Windows PC the replacement
client failed to join over UDP after an abrupt exit. With WebSockets on
the same Wi-Fi IPv4 address the DM and five clients agreed on HP before
and after reconnect and a subsequent owner edit. See `Logs/Lan28`.
Separate PCs and the actual party remain unverified.

## Shield and sword presentation, 2026-12-28

658/658 EditMode passed with four new forearm alignment checks.
Unity Play Mode rig captures in `Logs/Guard28` cover the targeted sword
and six secondary gestures. No new network build for this visual pass.

## Melee flash timing, 2026-12-28

654/654 EditMode passed. Windows x64 Release built with two existing
warnings. The DM and two Windows clients on one PC recorded one red
flash on the contact frame for each hit. Host HP dropped 684 ms before
punch contact and 477 ms before sword contact. The rejected repeat
attack did not flash. Manual HP loss flashed once. See
`Logs/CombatFlash28/Windows`. Separate-PC timing remains unverified.

## Combat animation pass, 2026-12-28

Unity 6000.7.0a6 passed 652/652 EditMode tests. Windows x64 Release built
with two existing warnings about mesh pre-baking and the TMP shader pragma.
One PC, DM and two players with in-memory fighters. All observed 6 unarmed
and 10 sword damage, guard recovery and zero measured root drift. See
`Logs/CombatMotion28/Windows` locally. The players logged missing skill and
rule catalog directories and stripped URP post-processing passes. No gameplay
exceptions. Separate-PC timing remains unverified.

## F-06 local six-instance rehearsal — 2026-12-27

495/495 EditMode passed after removing the temporary Windows driver.
DM and five headless clients on one PC passed permissions, loot contention,
combat replication and client restart after normal and abrupt disconnect.
See [recovery steps, blockers and evidence](tasks/2026-12-27-f06-local.md).
LAN transport and actual party UI remain unverified.

## S-04a limited uses — 2026-12-18

477/477 EditMode passed on 6000.7.0a6 (Logs/S04e-tests.json).
Host and one MPPM owner agreed on Paladin spends, DM corrections,
off-turn and unconscious rejection, short recharge without a Hit Die and
long-rest recovery. Bard and Fighter counters have EditMode coverage only.
Session tracking covers expenditure and recharge. Effects, costs and
multiclass resolution remain open. See [handoff](ACTIVE_TASK.md).

## S-04a rest recovery — 2026-12-18

460/460 EditMode passed in Unity 6000.7.0a6 (Logs/S04d-final.json).
A host DM and one MPPM owner spent mixed Hit Dice, rejected rest requests
during encounter and at zero HP, exhausted the pool and confirmed a fed
long rest restored 4/8 dice, restored HP, cleared temporary HP and reduced
exhaustion by one. Existing JSON fields retained. Combat transport now
includes the spent count, so use matching builds.

## S-04a encounter death saves — 2026-12-18

Unity 6000.7.0a6 passed 440/440 EditMode tests (Logs/S04c-edit.json).
Playground host and one MPPM client verified turn eligibility, duplicate
rejection, DM corrections and blocked grid moves, Dash and unarmed attacks
while dying, stable, dead or manually unconscious. Recovery restored movement
and Dash. See [active handoff](ACTIVE_TASK.md) for limits and evidence.

## S-04a zero-HP outcomes — 2026-12-17

Unity 6000.7.0a6: 429/429 EditMode passed (Logs/S04b-final-all.json).
Host plus one MPPM client verified dying/stable/dead state, damage at zero,
critical-hit failures, healing refusal, owner death-save rolls and host-DM UI
revival. Forged owner revival RPC was refused; wrong-owner convenience requests
left a DM enemy unchanged. Visual checks covered owner and DM sheets and the
corrected DM status list. Damage was applied through the server adapter rather
than full attack selection/resolution. The final offline critical-context
forwarding change received EditMode coverage only. New fields were not added to
JSON or combat transport. Pins and templates unchanged.

Roll timing remains manually requested; stabilization/revival are adjudicated
outcomes, without skill/spell/resource automation. Full unconscious condition
mechanics, rest recovery, latency, standalone and disconnect checks remain open.
See [active handoff](ACTIVE_TASK.md). Temporary scenario removed; Editor stopped.


## S-04a combat edits - 2026-12-16

402/402 EditMode passed. A Playground host and one Editor client agreed
on rapid temp HP edits, server damage overflow, healing from zero, cleared
death saves and preserved exhaustion. The test invoked the damage adapter
directly. Full attack resolution, death states and rests remain open.

## S-03a sheet editing - 2026-12-16

Unity 6000.7.0a6 passed 394/394 EditMode tests including ten sheet edit
checks. A temporary host-owned Playground character saved through the DM
sheet and reloaded with matching training, AC and identity. A second save
clamped HP after a CON reduction. A Playground host and two local Editor
clients verified owner and DM edits, visibility, rejection of stale and
wrong-owner requests, a file conflict and rejoin from disk. Disconnect
during save and standalone persistence remain unverified. Historical fixture
reconciliation is paused while feature work continues.

## S-01a coverage mapping - 2026-12-15

The [mapping handoff](tasks/2026-12-15-s01a-source-mapping.md) records 664 catalog
occurrences across five fixtures. Only Rowan's Martial Weapon Training
remains unresolved in the catalog. Loadout and ability reconciliation continues. Joan's starting book now
contains the eleven user-confirmed leveled Wizard spells. Runtime acceptance
remains open. This supersedes the pending mapping status in the December 13 audit.

## F-05 host runtime and authored enemy HP - 2026-12-13

Connected pinned Unity 6000.7.0a6 Editor runtime: hosted Playground, spawned two
DM-owned enemies with unique actor IDs, selected both, verified host control, cycled
turns, removed the active enemy and observed turn advance. Reset returned the
remaining enemy to its spawn position and cleared encounter/turn state. This exposed
that class-derived HP clamped an authored 20 HP enemy to 8. Added an opt-in
`useAuthoredMaxHitPoints` data flag for enemy sheets; authored HP now survives combat
state and the same JSON reset copy used in runtime. Focused results: 17/17
`EnemyEncounterTests` and 4/4 `CharacterHitPoints` tests; reports are in
`Logs/F-05/enemy-hp-fix-enemy-tests.json` and
`Logs/F-05/enemy-hp-fix-hitpoints-tests.json`. Remote client permissions, replication,
and live multiplayer remain unverified. See `docs/tasks/2026-12-13-f05-host-runtime.md`.

## S-01a party source audit - 2026-12-13

Imported byte-identical copies of all five current level-9 source PDFs into
`Assets/GameData/CharacterSheets/PartyReleaseSource/` and recorded their SHA-256
values in `docs/party-fixtures/*.json`. The four older bundled PDFs and JSON
templates are lower-level snapshots; Rowan had no bundled template. Five authoring
fixtures distinguish source snapshot from release target. Fixture JSON and PDF
hashes were checked on 2026-12-13; this is source normalization evidence, not
gameplay validation. The per-entry rules-source/disposition/evidence map is still
pending, along with targeted spellbook and loadout reconciliations. See
`docs/ACTIVE_TASK.md`.

## S-02a character creation and persistence - 2026-12-13

Pinned Unity 6000.7.0a6 connected Editor: EditMode passed 383/383. The creation
flow now builds a named sheet, saves uniquely without replacing existing files,
refreshes/selects it in the menu, and survived a Play mode restart/reload in the
Editor. A temporary test save with two background language choices reloaded intact
and was removed afterward. `RulesetContentService` parses the 47 DnD5e background
text sources; the build processor includes them in StreamingAssets. The standalone
Windows build has not yet verified this new text inclusion. Runtime write failure,
F-05 host integration, and live multiplayer remain unverified. See
[ACTIVE_TASK](ACTIVE_TASK.md) and [CAPABILITY_MAP](CAPABILITY_MAP.md).

During the visual review, recompiling while Play mode was active caused one
`MainMenuPresenter.Initialize` NullReferenceException and two Netcode shutdown
exceptions during teardown. An unchanged Play mode start/stop afterward produced
no new errors; keep source recompiles out of active Play mode.

## F-02-D1 packaged catalogs - 2026-12-12

Resolved missing standalone ruleset root with build-time JSON inclusion and
StreamingAssets runtime paths. Full EditMode: 271/271; Windows build exit 0.
All 75 catalog files match source hashes; hidden standalone startup uses packaged
paths without missing-root/load errors. Evidence: Logs/F-02-D1; build:
Builds/F-02-D1/VTT.exe. Skill/rule/spell source catalogs remain empty;
missing-folder warnings for the first three are content gaps. Multiplayer testing
belongs to the user and remains unverified. See [ACTIVE_TASK](ACTIVE_TASK.md).


## F-02 partial smoke - 2026-12-12

Windows StandaloneWindows64 build succeeded with pinned Editor 6000.7.0a6; exit 0.
Standalone main menu and Playground hosting were observed; host bound to
127.0.0.1:7777. Client joining, replicated position/turn/HP and remote PCs remain
unverified. Remote checks deferred by user; desktop automation stopped before join.
Startup exposed missing packaged ruleset catalogs (RulesetContentService default
path); see [ACTIVE_TASK](ACTIVE_TASK.md) for reproduction and bounded follow-up.
Build-generated changes to 20 font/rendering assets were restored to pre-build
hashes. No gameplay source changed. Evidence: Logs/F-02-20261212 (ignored/local).


## F-01 baseline - 2026-12-12

Pinned Unity 6000.7.0a6 (b5c7d4d317b3), CLI 1.3.0, HEAD d54a400 with existing
local changes preserved. Fresh incremental compilation succeeded; full unfiltered
EditMode suite passed: 267 total, 267 passed, 0 failed/skipped/inconclusive.
CLI and Editor exited 0; run 06:34:20-06:35:11 -05:00.
Evidence: `Logs/F-01-20261212-1136/editor.log` and `editmode-results.xml` (local,
ignored). See [ACTIVE_TASK](ACTIVE_TASK.md) for command and non-blocking diagnostics.
Unity's generated font serialization was restored to its exact pre-run hash.
No gameplay fixes, engine/package upgrades, Windows build or host/client verification.
The older review below remains historical; this baseline does not refresh its
architecture, UI or multiplayer verdicts.


Last reviewed: 2026-08-02.

This is a snapshot, not a permanent truth. Update it after meaningful code changes, test runs, architecture decisions, or long breaks.

## Summary

| Area | Health | Notes |
| --- | --- | --- |
| Product direction | Strong | `README.md` has a clear VTT vision: 3D tabletop, 2D support, DM workflow, player perspectives, combat, encounter mode, and UI. |
| Architecture direction | Good | Existing docs already favor pragmatic SOLID, MVP for complex UI, server validation, and testable plain C# services. |
| Test surface | Good, current result unknown | There are 48 EditMode test files across combat, encounter, rules, networking bindings, player data, UI helpers, and utilities. Existing test logs are stale and show Unity returning `1`. |
| Assembly boundaries | Medium | Runtime code is mostly in broad `GameCore`; networking is split into `GameCore.Networking`; editor and tests have their own asmdefs. |
| Namespace/folder consistency | Mostly good | Most domains use `GameCore.<Domain>` namespaces. Some legacy or package-style scripts still live in root `GameCore` or no namespace. |
| AI handoff | Improving | New docs define check-in, roadmap, architecture standards, and AI assistant guidance. |
| Current worktree | Dirty before this doc pass | Pre-existing modifications were observed in `Assets/QuickOutline/Samples/Scenes/QuickOutline.unity`, `Packages/manifest.json`, `Packages/packages-lock.json`, and `ProjectSettings/ProjectSettings.asset`. |

## Current Architecture Map

Primary runtime assembly:

- `GameCore`: most gameplay, UI, rules, actors, encounter, combat, player data, visuals, and non-networking runtime code.

Additional assemblies:

- `GameCore.Networking`: Netcode runtime components and multiplayer/session integration.
- `GameCore.Editor`: editor-only tooling.
- `GameCore.Tests.EditMode`: NUnit/EditMode tests.

Major domains:

- Actors: player actor identity and character sheet authority.
- Combat: attacks, targeting, action economy, damage, and feedback.
- EncounterMode: grid, movement, pathing, reachable cells, turn order, and encounter state.
- Networking: Netcode behaviours, spawning, session launcher, network identity, replicated state.
- PlayerData: character sheets, ruleset adapters, D&D 5e calculations, persistence services.
- UI: UI Toolkit main menu, character creation, in-game views, presenters, models, and services.
- DmTools: fly camera, player spectate gateway, DM session bootstrapping.
- Visuals/Interaction: highlights, screen picking, overlays, tint effects.

## Architecture Strengths

- Clear intent to keep rules and state logic testable.
- MVP pattern already exists for MainMenu, CharacterCreation, and InGame UI.
- Many services are plain C# and covered by EditMode tests.
- Networking has its own asmdef and uses authority-oriented interfaces.

## Architecture Risks

- `GameCore` is broad enough that domain boundaries can blur over time.
- Some legacy scripts still use broad or missing namespaces, especially mobile/controller utility scripts.
- Character creation has active TODOs around persistence and refresh flow.
- Large UI Toolkit files may become hard to maintain if more logic drifts into Views.
- Test result is currently unknown because existing logs do not show a clean passing baseline.
- Third-party/sample assets have local modifications; confirm whether they are intentional before touching them.

## Check-In Procedure

Use this procedure whenever returning after a break.

1. Read project memory:

```text
README.md
docs/AI_ASSISTANT_GUIDE.md
docs/PROJECT_HEALTH.md
docs/ROADMAP.md
docs/ARCHITECTURE_STANDARDS.md
DECISIONS.md
TASKS.md
```

2. Inspect local state:

```powershell
git status --short
rg --files Assets -g "*.asmdef"
rg --files Assets\Tests\EditMode -g "*Tests.cs"
rg "TODO|FIXME|HACK|NotImplemented" Assets docs README.md CONTEXT.md DECISIONS.md TASKS.md -g "*.cs" -g "*.md"
```

3. Inspect the target area before editing:

```powershell
rg "namespace GameCore.Combat|class .*Attack|interface IAttack" Assets\Scripts\Combat Assets\Tests\EditMode -g "*.cs"
```

Replace the query and folders with the domain being changed.

4. Verify:

- Run the smallest relevant EditMode tests first.
- Run the full EditMode suite before considering a broad refactor complete.
- Use PlayMode or manual Unity validation for scene/lifecycle/networking behavior.

## Health Check Output Format

When asked for a project health check, return:

```text
Current progress:
Git state:
Architecture health:
Roadmap position:
Tests/builds verified:
Unknowns:
Risks:
Recommended next 3 tasks:
Files to read before coding:
```

Do not say tests pass unless they were actually run in the current session.

## Immediate Recommendations

1. Establish a fresh test baseline.
2. Finish character creation persistence and refresh flow.
3. Keep character creation MVP boundaries tight while adding validation and background selection.
4. Delay assembly splitting until after the next feature stabilizes.
5. When a new reusable module appears twice, extract it behind a small API and add tests.

## Attack animation integration — 2026-09-21

- Targeted attacks now request presentation after a completed combat result, including misses. Rejected actions do not animate.
- The gameplay ThirdPerson controller has an Attack trigger and state using Standing Melee Attack Downward. It returns to Idle Walk Run Blend after one cycle; the locomotion default and existing test controller are preserved.
- InGameCombatController routes the result through AttackAnimationFeedback and IAttackAnimationPlayer. The existing OwnerNetworkAnimator supplies synchronized trigger playback for the owner and direct Animator playback when unspawned.
- Damage still resolves immediately. Impact-frame damage, facing adjustments, movement locks, and animation queues are outside this first integration.
- Boundary rationale: the small presentation interface keeps Netcode out of GameCore and attack rules out of the animation adapter; no new ECS framework or assembly is introduced.
- Manual check: start MainMenu, host a session, choose Attack, and click an in-range target. Check both hits and misses, return to locomotion, a second attack, rejected actions, and visibility from another client.
- Automated validation: see the focused test result recorded below. Live host/client playback remains unverified.
- Validation: Unity 6000.7.0a6 compiled the temporary project and passed all 16 focused EditMode tests (AttackAnimationFeedbackTests and CombatActionExecutorTests). Result: Temp/AttackAnimationValidation/results.xml. git diff --check passed. Visual playback and live network replication still require the manual check above.

## Unity warning cleanup — 2026-09-21

- MainMenuView, CharacterCreationView, and InGameUIView use the versioned PanelRenderer reload callback signature. Reload behavior is unchanged; version-based deduplication is not introduced.
- Four render-pipeline assets have internal names matching their filenames, with GUIDs and references preserved.
- Unity 6000.7.0a6 reserialized LiberationSans.ttf importer metadata from version 2 to 4, preserving its GUID.
- Validation: a separate Library/CodexWarningValidation project compiled without the reported obsolete-callback warnings and verified all four imported asset names. No new tests were added for this API/metadata cleanup; interactive UI behavior was not exercised.
- The Pipeline package's non-automated-mode warning is informational during normal interactive Editor use; package source and launch flags are unchanged.
- User confirmed the integrated attack animation works in the Editor after warning cleanup. A separate host/client replication check has not been reported.

## Melee approach movement — 2026-09-21

- Attack approach no longer uses WorldMeleeApproach teleport fallbacks or unconditional final repositioning. Same-cell adjustments use the existing animated locomotion; actors without usable locomotion fail the approach instead of teleporting.
- Finalization waits for movement to finish, including approved network movement that starts after the first wait. Movement timeouts cancel locomotion instead of forcing the character into range; combat still validates reach before resolving.
- Grid arrival now uses a 0.05-world-unit horizontal tolerance rather than half a cell. Horizontal steps cannot overshoot the destination, short final adjustments can complete, and small grounding offsets are tolerated in either direction.
- Validation: Unity 6000.7.0a6 passed 44 focused EditMode tests in the isolated Library/CodexWarningValidation project. Results: Library/CodexWarningValidation/movement-final-results.xml. git diff --check passed.
- Live visual and host/client verification remains outstanding: test long approaches, the final partial cell, short moves, and blocked movement; confirm attack playback begins after locomotion stops. Arrival still permits a tiny positional correction within its tolerance. Impact-frame damage timing is unchanged.

## Target-facing attack lunge — 2026-09-21

- Completed attacks pass the target to the presentation adapter. AttackMotionPresentation turns the Skeleton toward that target, moves it to body-contact spacing during the swing, then eases it back to its original pose. Timing follows the Attack state's normalized playback time; interruption, disable and despawn restore the pose.
- The actor root and gameplay collider remain stationary. This supplies visual contact, not physics-based hit detection; combat damage timing is unchanged. Player locomotion is held during the presentation.
- Grid attack approaches now end at cell centers in local and network play, replacing the former local contact-position destination. The lunge handles the temporary distance from that center to the target.
- OwnerNetworkAnimator retains synchronized attack triggers and sends the visual target position/contact spacing through an owner-restricted RPC. GameCore presentation contains no Netcode dependency; pure AttackMotion geometry/timing is covered by EditMode tests.
- Validation: Unity 6000.7.0a6 passed 55 focused EditMode tests, including actual prefab/Animator sampling to verify visible displacement, return, and unchanged actor position. Results: Library/CodexWarningValidation/lunge-final-results.xml. git diff --check passed.
- Still requires live host/client visual checks for side/rear/diagonal targets, contact timing, repeat attacks, and interruption. The current lunge reaches contact at 30% of the clip, holds through 55%, and returns by the end; facing returns to the resting orientation afterward.

## Attack presentation sequencing — 2026-09-25

- Visual melee movement now approaches contact before triggering the attack, holds at contact until the Animator leaves the attack state (including its outgoing blend), then returns to the original pose.
- The owner delays the replicated attack trigger until arrival; remote clients receive the approach RPC as before.
- Updated EditMode regression coverage for delayed triggering, holding through clip completion, returning after state exit, and cancellation.
- Validation: git diff --check passed. Focused Unity EditMode batch run exited during startup with code 1 and produced no test results; compilation, in-game playback, and multiplayer timing remain unverified.

### Run presentation follow-up — 2026-09-25

- Approach plays the existing forward run clip; return plays that same looping clip backward while facing the target, then restores locomotion at the starting position.
- Attack state playback speed is now 2x. Completion still follows the actual Animator state, so the faster swing finishes before return begins.
- Regression checks now cover forward/reverse playback, shared run clip wiring, restoration to locomotion, and attack speed. Runtime verification remains pending the Unity startup/test-run limitation noted above.

### Normal attack travel speed — 2026-09-25

- Replaced fixed 0.2-second approach and 0.15-second return durations with distance divided by the character's configured run speed (PlayerController.SprintSpeed), using constant travel speed in both directions.
- Forward/reverse run clips remain at normal playback speed; only the attack state remains at 2x.
- Updated regression cases to check configured run speeds of 3 and 6 units/second and equal outbound/return timing. Static diff checks passed; Unity playback tests remain unverified due to the previously observed startup failure.

### Smooth attack sequence and retained facing — 2026-09-25

- Removed forced idle switches between approach, attack, and return. Entry/return-to-idle now crossfade over 0.12 seconds; the attack state blends directly into reverse run after its full clip completes.
- CombatMotion selects the return transition for targeted attacks and retains the idle exit for attacks without a movement sequence. Travel still uses normal run speed, with only attack playback at 2x.
- On normal return completion, transfer target-facing rotation from the visual to the actor before restoring the skeleton pose, avoiding the old orientation snap. Cancellation still restores the visual pose.
- Updated regressions for blend transitions, the full-clip exit gate, and a target to the right so facing preservation is exercised. Controller structure/transition checks and git diff --check pass. Unity execution remains unverified because the focused runner previously failed during startup.

### Unarmed combat clip update — 2026-09-25

- ThirdPerson controller uses Combat/Idle_Combat_Unarmed.fbx for its standing idle and Combat/Unarmed_Strike.fbx for Attack. Idle loops; strike is non-looping and retains the requested 2x attack speed.
- Added a normal-speed Hit state using Combat/Hit_Unarmed.fbx, imported as humanoid, with a short entry blend and full-clip exit back to idle.
- Positive offline combat damage dispatches target reaction feedback. Replicated HP loss triggers feedback on the target owner, whose NetworkAnimator distributes the reaction. Hits can interrupt attack presentation without the movement cleanup overriding the hit state.
- Preserved the pre-existing idle/strike humanoid import edits; only changed strike looping. Movement remains at configured run speed.
- Validation: isolated Unity project Library/CodexWarningValidation compiled and passed all 20 focused EditMode tests (combat-clips-playback-results.xml), covering controller clips/imports, damage feedback, hit playback and interruption, and attack movement. Corrected older tests to cross the non-looping exit threshold naturally and evaluate off-screen bones. Changed code/controller diff checks pass; pre-existing whitespace in the user's idle/strike importer changes remains.
- Live multiplayer and visual timing in the gameplay scene were not exercised by the EditMode suite.

- Follow-up: restored Unarmed_Strike attack playback to normal (1x) speed at the user's request; updated controller and exit-timing regression expectations. Static diff checks passed; Unity tests were not rerun for this speed-only adjustment.

### Encounter-only combat idle — 2026-09-25

- Replaced the previous unarmed combat idle with Combat/Idle.fbx. The locomotion state's idle branch now blends between Base/Stand--Idle.anim.fbx outside encounters and Combat/Idle.fbx during encounters.
- PlayerController updates the EncounterIdle Animator parameter before movement/attack early returns; AnimationHandler blends it over 0.15 seconds. Owner NetworkAnimator replication carries it to remote characters. Walk/run, attack, and hit states retain their existing behavior.
- Validation: all 21 focused Unity EditMode tests passed in Library/CodexWarningValidation/encounter-idle-results.xml, including actual clip weights on encounter entry/exit and preserved run selection. Changed-file diff checks passed. Live multiplayer playback was not exercised.

### Confirmed target hit reaction — 2026-09-25

- Successful attack results now pass `DidHit` into attack presentation. The target's Hit animation is triggered at the attack impact point (after approach, before return), rather than inferred from an HP update.
- Networked targets route the cosmetic hit request to the target owner, where `NetworkAnimator` replicates the Hit trigger. Removed HP-change-driven reaction dispatch to avoid duplicate reactions; misses do not trigger Hit.
- Focused isolated Unity validation passed all 20 attack/movement/hit/combat tests (`hit-confirmed-results.xml`).

- Hit single-play verification: existing Hit_Unarmed import has loopTime disabled and the Hit state exits to locomotion after one full clip. Added actual Animator playback regression verifying one trigger produces one entry, stays idle across multiple clip durations, and a later trigger plays once again. All 15 focused hit/controller tests passed in Library/CodexWarningValidation/hit-once-results.xml. No runtime change was needed.

### Duplicate network hit reaction fix — 2026-09-25

- Investigated the installed owner-authoritative NetworkAnimator trigger path: server forwarding can include the target owner after it already fired locally. A trigger received during Hit can remain pending and replay after exiting.
- OwnerNetworkAnimator now starts Hit with a direct fixed-time crossfade so standard state synchronization distributes playback without a separate Hit trigger message. Requests while entering, playing, or exiting Hit are ignored; a later hit after completion still plays.
- Reproduced the queued second reaction against the old implementation in the isolated validation project (hit-echo-before-results.xml: 1 expected failure). With the fix, all 22 focused hit/attack/movement tests passed (hit-echo-fixed-results.xml). Diff checks passed. Live host/client transport was inspected in source but not exercised by the EditMode suite.

### Floating miss feedback — 2026-09-25

- Missed attacks create a camera-facing 3D TextMeshPro Miss label above the target at the attack impact point. The warm-colored outlined label rises 0.65 world units and fades over 1.2 seconds, then destroys itself and its owned material. Its Ignore Raycast layer avoids blocking targeting.
- Attacker owner shows the local popup and sends one position-based RPC to non-owner replicas, where each popup faces that viewer's camera. Hits retain the hit reaction without a miss label. Offline/missing attack adapters have a local fallback.
- All 25 focused Unity EditMode tests passed in Library/CodexWarningValidation/miss-popup-final-results.xml, including impact timing, one popup per miss, no popup on a hit, rise, billboard rotation, fade, and lifetime completion. Changed-file diff checks passed. Live multiplayer visual placement remains unverified.

### Visible roll outcomes and floating damage — 2026-09-25

- Attack roll cards now include MISS, HIT, or CRITICAL HIT in their visible TO HIT label; the numeric roll remains unchanged. Previously the outcome was only in FullMessage, which the structured roll card does not render.
- Generalized MissTextPopup to CombatTextPopup, preserving its script GUID. Misses keep their warm Miss label; hits show red total damage text (including 0 damage) with the same camera-facing rise and fade. AttackOutcome.DamageAmount flows through the impact callback and a single outcome popup RPC, with no separate damage calculation.
- All 32 focused Unity EditMode tests passed in Library/CodexWarningValidation/combat-outcomes-results.xml, covering normal/natural-one misses, hit/critical roll labels, rejected actions, exact damage delivery and impact popups. Changed-file diff checks passed. Live multiplayer visual playback was not exercised.

### F-03 authoritative attacks — 2026-12-12

- Network unarmed attacks now send intent (request sequence, target object ID,
  attack ID). Host checks ownership, spawned target, turn, shared action budget and
  melee reach, then uses host sheet/AC/roll to resolve and apply damage. Removed the
  client-supplied damage RPC; legacy damage entry point is offline-only.
- Replays, including rejected requests and requests from previous turns, cannot
  roll/spend/damage again. Invalid attacks consume no action or HP. Dash and attack
  share the host action budget, reset on server turn transitions. Reach now rejects
  excessive vertical separation as well as horizontal distance.
- Requesting UI waits for the authoritative result; successful misses still spend
  an action. RPC permissions and client submission path have regression coverage.
- Validation: connected pinned Editor 6000.7.0a6, latest CLI 1.3.0. Full EditMode
  **301 passed, 0 failed/skipped**, including 30 new cases. Compile passed. Evidence:
  `Logs/F-03/full-result.json`, `full-results-detail.json`, `compile-result.json`.
  First full-run start lost connection during assembly reload; status still showed
  the prior 26-test run. Reissued after reload and obtained the fresh 301-test verdict.
- Existing animation/package/ruleset changes preserved by hash checks. No scene,
  prefab or existing asset GUID edits. Windows build/package verification remains
  the previous F-02-D1 evidence; no new build was run for F-03.
- Live multiplayer, peer HP/turn agreement and visual feedback explicitly pending.
  Only existing unarmed combat is in this slice. Owner-based turns (F-04), character
  submission/sheet-edit permissions and cosmetic RPC trust remain separate work.

### F-04 actor identity separated from ownership — 2026-12-13

- Registry, initiative/current-turn replication, DM selection/spectating and movement
  approvals now use session actor IDs. Owner IDs remain sender permission checks.
  Network IDs derive from spawned objects; offline IDs use a separate namespace.
- Same-owner registration/updates no longer steal local selection. Ambiguous owner
  lookup returns null. Removal preserves other actors and advances when the active
  actor leaves. Turn resets resolve the exact actor's movement/action components.
- Non-player owned actors cannot inherit or overwrite their owner's selected sheet.
  Delayed movement approvals target their original actor, and reopening movement
  does not refill an exhausted budget.
- Full EditMode via Unity CLI: **324 passed, 0 failed/skipped/inconclusive**, including
  23 new F-04 regressions. Evidence: Logs/F-04/editmode-final.xml, tests-final.log and
  full-result.json. Pinned Editor 6000.7.0a6; CLI exit 0. Connected compile had passed;
  the Editor later closed before focused results were retrieved. Confirmed no Editor
  remained, then ran the full suite in batch mode. No second Editor was launched.
- Existing package, animation and newly observed font changes preserved. No scene,
  prefab or existing GUID edits. New source metadata generated by Unity.
- Live multiplayer, visual inspection and full DM two-enemy control remain pending.
  F-05 is the next independent slice; session IDs do not provide persistence across
  despawn/reconnect, and all peers need the updated network layout.
