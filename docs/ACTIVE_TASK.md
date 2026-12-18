# Active task — S-04a combat resources

Updated 2026-12-17. Implementation base: a11ef66. User authorized committing and pushing this slice, then continuing the next task in a new chat.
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

## This iteration — zero HP and death outcomes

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

## Validation

Pinned Editor 6000.7.0a6, CLI 1.3.0, Pipeline 1.0.1. Inventory:
Logs/DevelopmentHarness/snapshot-20261217-012403-428.json.
Final full EditMode: 429/429 passed (Logs/S04b-final-all.json), including
27 new cases. Earlier 425/425 full and 22/22 focused formatter runs passed.
Initial tests exposed five incorrectly initialized fixtures and one obsolete
zero-HP assertion, then one critical-damage expected-value error; all corrected.
A helper parameter compile error was corrected. One final test launch lost its
connection during reload; status still showed the prior run, so it was retried
and produced the 429-test result. Initial sandbox connectivity
failed; elevated local CLI access worked. Newer netcode audit command unavailable.

Playground host plus one MPPM Editor client agreed on zero HP, stabilization,
critical damage at zero, death, healing refusal and DM UI revival to 1 HP.
Forged owner revival RPC was refused; wrong-owner convenience requests left a
DM enemy unchanged. Supplied die 123 was ignored and a valid host result replicated.
Owner UI roll also produced the same result on host. Screenshots inspected:
Logs/S04b-client-sheet.png and Logs/S04b-final-ui.png. Evidence: Logs/S04b-*.json.
Damage checks invoked the server adapter; full attack selection/hit resolution
was not exercised. One scenario restart returned stopped before host setup;
retry after confirmed Idle succeeded. Play Mode stopped, default scenario restored,
temporary scenario removed; no runtime probe or character files were added.

## Limits and exact next step

Rolls are explicitly requested when due; this slice does not enforce one roll per
turn. Mark Stable/Revive record adjudicated outcomes, without Medicine checks,
spell/resource costs or elapsed-time recovery. No new unconscious/prone animation,
movement restrictions or advantage/automatic-critical condition rules are claimed.
Standalone, latency and disconnect/rejoin combat recovery remain unverified.
Next: connect death-save eligibility to encounter turns and test unconscious
movement/action restrictions through host/client, then continue hit dice/rests
and limited resources. F-06 and full condition/spell automation remain open.
