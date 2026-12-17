# Active task — S-04a combat resources

Updated 2026-12-16. The user wants players and the DM to maintain current
values in the game. Stop reconstructing character creation history. Revisit
a specific source only if a playable feature needs it. Preserve the
[S-01a checkpoint](tasks/2026-12-16-s01a-checkpoint.md), fixture decisions,
the 2014 policy and Rowan’s class exception. R-F047 stays open.
Keep runtime templates unchanged while building these features.

## Implemented

- Edit in the sheet header opens Character, Skills and Training. Enter final
  scores, saving throw proficiencies, AC, name, player, background, alignment,
  skill tiers, tools, languages, armor and weapon training, and optional notes.
  AC is an explicit total until I-03. Notes confer no mechanics. Class, level,
  species, progression and equipped item automation are outside this slice.
- SheetEditView and InGameUIPresenter.SheetEditing use a detached draft and
  retain the selected actor. SheetEditData checks inputs before applying
  changes. CharacterSheetUIUpdater displays the same AC used by combat.
- NetworkCharacterIdentity.Sheet accepts owner requests or host edits on
  player objects. Host checks the original values, validates and serializes
  edits per actor. The owner writes the selected character through
  JsonPlayerDataService and acknowledges the result. Host applies only on
  success. A timeout after a write may require rejoining to reconcile.
  The public name and combat state use the existing replication path.
- Player JSON replaces atomically. Editing a bundled template creates a
  same-filename persistent player copy. No changes to Unity or package pins.
  Existing join logic still starts characters at full HP.

## Validation

Base commit 063e7f1. Inventory in Logs/DevelopmentHarness/snapshot-20261217-004506-107.json.
Opened Unity 6000.7.0a6. S-03a EditMode run passed 394/394 including
10 SheetEditTests. See Logs/S03-all.json and Logs/S03a-editor.log. The first
UI test missed events on a detached tree. Attaching the panel fixed it.
Inspected three tabs and corrected overlapping training fields. Screenshots
in Logs/S03-game.png and Logs/S03Sheet.png.

In Playground Play Mode a synthetic host-owned player exercised the DM
inspection button and save through UI Toolkit events. File and host agreed
on AC 19, initiative +3, Stealth +7, DEX save +5, languages and name.
A second save lowered CON and clamped HP to 22/22. Test file removed.
Final notes and input gating changes received EditMode coverage only.
A loopback Playground host and two Multiplayer Play Mode clients verified
owner edits through the request API, DM edits through the UI, owner disk,
public name and HP, private DEX and Stealth, wrong-owner refusal, stale
draft refusal and an externally changed save file. Rejoining with a new
client ID restored the saved DEX 18 and Stealth +8. Test files and driver
removed. Play Mode stopped with default scenario restored. Full process
restart, standalone builds and disconnect during save remain unverified.

## S-04a HP and combat edits

CharacterCombatStateRules.Apply resolves one edit against current state.
DirectCharacterSheetAuthority, CombatSheetMutator and NetworkCharacterIdentity
(including Attacks.ServerDamageable) use it. Negative HP deltas consume
temporary HP first. Healing from zero clears both death save counts.
Absolute corrections remain manual. Temp HP and exhaustion buttons send
deltas. Owner RPC now carries a single edit. Use matching builds on peers.

402/402 EditMode passed (Logs/S04-all.json). Playground host plus one
Editor client verified rapid changes. Five temp increments and three
damage left 28 HP and 2 temp. Six damage through the server adapter left
24 HP. The probe initially selected the wrong reflection constructor.
Retried with an explicit object array in the host. Client then requested
-24 HP, 2/1 saves, +4 HP. Both peers showed 4 HP, 0 temp, 0/0 saves and
exhaustion 2 (Logs/hp04-client.log). This tested the damage adapter,
not attack selection or hit resolution. Temporary scenario and driver removed.

## Next step

Continue S-04a with zero-HP transitions, stabilization and death save
handling. Distinguish knocked out, stable and dead before allowing ordinary
healing. Keep manual DM corrections. Test damage at zero and revival on
host/client. Hit dice, rests, limited resources and F-06 remain open.
