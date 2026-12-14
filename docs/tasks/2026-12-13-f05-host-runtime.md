# F-05 single-host runtime check - 2026-12-13

## Result

The connected Unity 6000.7.0a6 Editor completed a single-host Playground runtime
scenario. This closes the local host integration check only; no remote client was
connected, so multiplayer replication and non-host permission enforcement remain
unverified.

The host path was launched through `MainMenuPresenter.HandleLoadSceneClicked` with
Playground selected, using Unity Pipeline evaluation. The visible UI could not be
activated through computer-use input, so this was a runtime integration check through
the host presenter path rather than a manual visual UI check.

## Scenario and observations

- Started a host session and confirmed the Playground scene, `NetworkManager.IsHost`,
  a spawned encounter authority and host DM management permission.
- Spawned Runtime Guard A (20 HP) and Runtime Guard B (15 HP). Both had unique actor
  IDs, and the host reported control permission for both.
- Selected each local actor in turn. Started initiative and observed two distinct
  turns followed by a repeat of the first actor. Removing the active actor advanced
  the turn to the remaining enemy.
- `CanControlEnemy` returned true for both spawned actors. The manual in-game
  movement/attack controls were not driven; UI automation could not activate the
  Unity window during this run.
- Set the remaining enemy to 1 HP, teleported it away from the stored spawn point,
  and reset. Encounter and turn state cleared; the enemy returned to its spawn
  position (distance 0 in the runtime query).
- The first reset attempt exposed a defect: the 20 HP enemy reset to 8 HP. An empty
  `characterClass` caused the shared helper to derive the fallback 8 HP and clamp the
  authored value.
- Added `useAuthoredMaxHitPoints` to the character data model, set it only for
  `EnemyDefinition` sheets, and made `CharacterHitPoints` honor that explicit value.
  Repeated runtime scenario reset the 20 HP enemy to 20 HP. Removed the remaining
  test enemy and confirmed the actor registry was empty.

## Changes and validation

- `DnD5eCharacterData` carries an opt-in authored HP maximum marker. Existing player
  sheets default to false and retain class/level/CON-derived max HP.
- `EnemyDefinition.CreateSheet` sets the marker. The regression test verifies the
  authored value survives `CharacterCombatState` creation and the JSON copy used by
  enemy reset.
- Unity CLI compile completed without errors on the pinned Editor.
- `EnemyEncounterTests`: 17/17 passed; report:
  `Logs/F-05/enemy-hp-fix-enemy-tests.json`.
- `CharacterHitPoints` tests: 4/4 passed; report:
  `Logs/F-05/enemy-hp-fix-hitpoints-tests.json`.
- Play mode was stopped after cleanup. No full EditMode rerun was performed; the
  earlier F-05 full suite remains 340/340 before this focused fix.

## Remaining checks

- Exercise the in-game DM panel with direct UI input when available.
- Verify client-side visibility, denied non-host enemy mutations and shared state
  with at least one client, then include this in the six-user F-06 rehearsal.
- The live encounter used no real player character; player HP preservation follows
  from the reset implementation and its focused tests, not this host scenario.
