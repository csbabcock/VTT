# Active task: F-03 - authoritative attacks

Status: Implementation and automated validation complete; live multiplayer pending.
Updated 2026-12-12. User explicitly prioritizes automated work and will perform
multiplayer verification; do not block independent work on unavailable live checks.

## Acceptance and result

Existing network unarmed attacks are host-validated and host-resolved. Host checks
actor ownership, target validity, turn, action availability and melee reach, selects
the attack definition and calculates roll/outcome/damage. Clients send request ID,
target NetworkObject ID and attack ID only. Rejected requests consume no action/HP;
duplicates do not roll or apply damage, including after turn resets. Dash shares the
host action budget. UI logs/animates only after receiving the host result.

Weapons/spells, full party combat and actor/owner identity separation are later
slices. Live host/client agreement remains unverified, so F-03 is not marked Done.

## Relevant source

- Combat/Services/AuthoritativeAttackService.cs: plain C# owner/replay validation,
  host-selected attack and per-attacker action budget; existing executor/rules reused.
- Combat/ICombatAttackClient.cs: asynchronous UI boundary.
- Networking/Runtime/NetworkCharacterIdentity.Attacks.cs: host request handling,
  spawned target resolution, server damage adapter, owner result RPC and action state.
- NetworkCharacterIdentity.cs: old damage RPC removed; legacy damage API offline-only.
- CombatActionResultNetwork.cs: result envelope; no client-authoritative outcomes.
- NetworkEncounterSession.cs / NetworkEncounterParticipant.cs: turn resets and Dash.
- InGameCombatController.cs / GameLogService.cs: intent submission/result presentation.
- MeleeRangeQuery.cs: vertical reach guard in addition to existing horizontal/grid rules.
- AuthoritativeAttackServiceTests.cs / AuthoritativeAttackBoundaryTests.cs: 30 new cases.

## Actual validation

Pinned Editor 6000.7.0a6, existing PID 22464; CLI 1.3.0 confirmed latest. Used connected
CLI/Pipeline only; no second Editor. No Editor/package upgrades, staging or commits.

- Compile succeeded, no errors: Logs/F-03/compile-result.json.
- Focused iterations: 20/20 then 26/26 passed.
- Full EditMode: **301 passed, 0 failed/skipped/inconclusive**, duration 4.59s;
  Logs/F-03/full-result.json and full-results-detail.json. CLI exit 0.
- Full command: unity command test run --mode editor --async-tests true
  --project-path D:/Projects/VTT --caller plugin --skill unity-pipeline --format json;
  retrieve with test status --detail full and the same project/caller/skill flags.
- First full start returned EDITOR_CONNECTION_LOST during assembly reload. Status
  retained the old 26-test verdict, not a new run. After reload completed, restarted
  once and captured the 301-test result. No failing assertions occurred.
- Diff/metadata/link checks and preservation hashes recorded under Logs/F-03.

## Preserved work and limits

HEAD d54a400 plus prior local changes; initial status and pre-edit copies at
Logs/F-03/git-before.txt and before/. Animation importer, package files, ruleset
loader and guide match pre-task hashes. Existing GUIDs preserved; Unity generated
metadata for new scripts. Prior 271-test/Windows packaging evidence is archived in
[packaging handoff](2026-12-12-f02-d1-packaging.md).
No new Windows build or live multiplayer test was performed.

Host-held sheets still originate in the existing owner submission flow. Sheet
editing and cosmetic RPC trust are separate from this attack request boundary.
All peers must use the same updated build (RPC/network-variable layout changed).

## Exact next step

User live check: updated host/client builds, valid hit/miss, wrong turn, out of range,
second action, Dash then attack/attack then Dash, next-turn reset and duplicate intent;
compare HP and feedback on both peers. Keep pending until actually observed.
Next independent automated slice: F-04 actor identity separate from owner identity.
Retain 2014 rules except Rowan's supplied Artificer/Cartographer; five level-9 PCs
plus DM; all six first-encounter systems remain required.
