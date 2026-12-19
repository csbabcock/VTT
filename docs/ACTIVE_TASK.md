# Active task — S-04a combat resources

Updated 2026-12-18. Implementation base fc9a195.
Prior slice passed 429/429 EditMode and local host/client checks.

Keep playable feature development primary and the party history audit paused.
Preserve [S-01a checkpoint](tasks/2026-12-16-s01a-checkpoint.md), fixture decisions,
2014 policy, Rowan's class exception and open R-F047. Runtime templates and
Unity/package pins are unchanged.

## Completed slices

S-03a sheet editing: detached draft, validated final stats/training, owner JSON
save acknowledged before host applies; DM can edit selected player sheets.
Prior evidence: 394/394 EditMode plus host/two Editor clients, conflicts and rejoin.
Current AC remains explicit. Join still starts characters at full HP; combat
resources are session state, not a new persistence workflow.

Earlier S-04a: individual HP/temp HP/exhaustion intents resolve against latest
host state. Prior 402/402 EditMode and host/client damage/overflow/healing check.

## Prior slice — zero HP and death outcomes

Acceptance met for the sheet/damage slice: distinguish conscious, dying, stable
and dead; host resolves requested d20 death saves; damage at zero adds failures
(two on a critical hit), massive damage causes death, healing clears living
zero-HP saves but cannot revive the dead. Explicit host-DM revival restores
1 HP through the sheet button. Absolute HP and pip corrections remain available.

CharacterCombatStateRules owns transitions. Existing terminal counts represent
stable (3 successes) and dead (3 failures at zero HP), preserving JSON and wire
fields; positive manual HP corrections take precedence. Stable damage starts
fresh failures. Temporary HP loss at zero still counts as taking damage.
Manual condition flags are preserved separately from the derived life status.
Reference: [2014 combat rules](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/combat).

DirectCharacterSheetAuthority and NetworkCharacterIdentity expose roll/stabilize/
revive requests; the host ignores supplied die values and refuses owner revival
RPCs. ICriticalDamageable carries critical-hit context through CombatActionExecutor
and both character adapters. Legacy offline damage receivers retain that context.
CharacterSheetCombatSectionView, InGameUIView and InGameUIPresenter wire the new
controls. CharacterCombatStatusFormatter labels the DM list consistently.

## Previous iteration — encounter turns

NetworkEncounterSession replicates the actor due a save at turn start. Only a
dying actor gets one requested roll on that turn. NetworkCharacterIdentity
consumes eligibility before rolling for owner or DM. Healing, stabilization or
death closes eligibility. Manual corrections do not reopen it. Falling to zero
mid-turn waits for next turn. Outside encounters requests remain manual.
Character JSON and combat payloads unchanged. Use matching host/client builds
for the additional session NetworkVariable.

CharacterCombatStateRules.CanMoveAndAct gates NetworkEncounterParticipant
grid movement, Dash and NetworkCharacterIdentity.Attacks for zero HP and
manual Unconscious. Cancel grid movement on replicated incapacity. Presenter
and combat section refresh the roll button on turn, eligibility and sheet edits.

## Validation

Unity 6000.7.0a6, CLI 1.3.0. Snapshot 20261218-210434-462.
440/440 EditMode including 11 new cases (Logs/S04c-edit.json).
MainMenu to Playground host + one MPPM client and one DM enemy. Off-turn,
mid-turn and repeated rolls rejected. Owner double request plus DM retry
produced one success. Renewed next turn. Checked DM roll, stabilization,
revival, corrections, outside-encounter roll and inspected DM/owner buttons.
Dying, stable, dead and manual Unconscious at 1 HP each rejected an adjacent
move, Dash and unarmed RPC (InvalidTarget). Target stayed at 20 HP and
movement at 30. Recovery allowed same move and Dash, 55 feet on both peers.
Logs/S04c-*.json and visually inspected Logs/S04c-sheet.png.

Start from MainMenu for SessionLauncher. Direct Playground lacked it.
Retry from Idle if scenario stays stopped. CLI HTTP failed on clone. Used
authenticated local Pipeline protocol with script eval on both Editors.
Stopped Play Mode, removed temporary scenario, confirmed default and Idle.

## Prior iteration — hit dice and rest recovery

CharacterRestRules, CharacterCombatState, CharacterCombatStateNetwork,
DirectCharacterSheetAuthority and NetworkCharacterIdentity now support
one host-rolled die per short-rest spend and long-rest recovery. RestKind
is the only request input. Owner or DM, player characters only on server,
outside encounters, conscious. Existing hitDice and hitDiceUsed JSON fields.
Matching builds required for the appended combat counter. Owner submission
preserves prior usage. No new persistence, join still starts at full HP.

InGameUIPresenter, InGameUIView, InGameUI UXML/USS bind Overview and Rest.
Mixed pools spend in sheet order, recover last spent first because the sheet
has one counter. Invalid or level-mismatched pools disable spending. Long
rest restores HP, clears temp HP and refunds half the pool rounded down
(minimum one). Food and water checkbox reduces exhaustion by one. Table
adjudicates timing including once per day, provisions and eligibility.
See [2014 resting](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/adventuring)
and [exhaustion](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/appendix-a-conditions).

Snapshot 20261218-211708-726. EditMode 458/458 then 460/460 after offline
guards and DM tests (Logs/S04d-final.json). Local host + MPPM client
confirmed owner/DM spending, mixed d8 to d6, zero HP and encounter rejection,
empty pool and 4/8 regained, temporary HP cleared, exhaustion 2 to 1.
During styling a direct AssetDatabase.ImportAsset in the clone crashed that
Editor. Import only from main. Restarted clone, confirmed brighter label
(Logs/S04d-style.png) and repeated owner short and fed long rests across
both tabs. Logs/S04d-*.json. Stopped, temporary scenario removed, default Idle.

## Current work — limited feature counters

FeatureUseRules and CharacterRestRules track single-class Bardic Inspiration,
Paladin Divine Sense and Channel Divinity, Fighter Second Wind and Action
Surge. See [2014 classes](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/classes).
Host uses the submitted class, level and current CHA. Owner RPC only spends
one use, requires consciousness and active turn in encounters. Host DM can
adjust either way for adjudication, including off-turn and at zero HP.
Short rest without a die works at full HP. A valid die spend also recharges
short pools. Long rest resets all five. No elapsed-time validation.

CharacterCombatStateNetwork appends five session counters. Use matching
builds. DnD5eCharacterData sessionFeatureUses is nonserialized. Player
JSON, templates and pins unchanged. InGameUIView and InGameUIPresenter
replace the generic feature buttons with counters on Overview and Features.
Rolls, effects, targets, action costs and per-turn feature limits still
require table resolution. Multiclass level splits are not inferred.

Snapshot 20261218-212854-624. 477/477 EditMode (Logs/S04e-tests.json).
Initial scenario found a stale virtual Editor with zero MainMenu roots.
Stopping scenario, closing the clean idle clone and restarting resolved it.
Confirmed six MainMenu roots in Play Mode before starting host and client.
Paladin owner and DM verified capped duplicate spend, turn and zero HP
rejections, DM refund, short rest at full HP preserving Divine Sense and
Hit Dice, long rest restoring both pools. Inspected both panels in
Logs/S04e-c.png and Logs/S04e-h.png. Evidence Logs/S04e-*.json.
Play Mode stopped, default Idle confirmed and temporary asset removed.

## Limits and next step

Bard and Fighter have EditMode coverage only. Standalone, latency, rejoin,
offline scene and interrupted movement remain unverified. Next small slice
is a variable-point pool for Lay on Hands with DM correction and long-rest
reset. Keep C-06 target/effect resolution separate. F-06 remains open.
Keep the party history audit paused.
