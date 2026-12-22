# S-04a combat resources

Base 2172b49 on codex/character-sheet-ui. Snapshot 20261222-100549-892.
Uncommitted for review. [Earlier checkpoints](tasks/2026-12-22-sheet-ui-and-s04.md)
cover the reviewed tabs, prior UI, HP, rests and Lay on Hands.
All six gates remain open. Keep the party history audit paused.

## Completed the Manage editors

SheetEditView, SheetInventoryView, SheetSpellbookView and InGameUI.uss use
two lines per entry and optional Help. Keep all fields, detached drafts,
permissions, validation and manual effects. No further UI polish planned.
The fixed 800px panel hid the footer at 720p and the longest status clipped.
Capped editing height at 98% and widened the status control. The clone
retained old USS during play. Verified final layouts in the main DM Game
view at 1280x720, including scrolling to the ninth spell. See Logs/Manage
images EmptyFinal, DMSpell, InventoryEmpty and Inventory.

Owner saved three spells. DM removed them and cancelled, then saved
three items. Owner edited and removed gear and cancelled. Reloaded the
disposable JSON and verified both lists and unchanged quantity. Used
UI Toolkit submit events and programmatic field changes.

## Fighter Indomitable tracking

FeatureUseRules grants a single-class Fighter 1/2/3 uses at levels
9/13/17 under [2014 classes](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/classes).
CharacterCombatStateNetwork appends one session byte. Use matching builds.
No save schema change. Existing owner turn restrictions and DM corrections
apply. Rerolls and off-turn adjudication remain manual. S-F032/033 and
C-06-S3 are not complete.

Unity 6000.7.0a6 MainMenu to Playground, DM host and level 9 Fighter owner.
Owner Use and repeat request capped at one. Short rest retained 0/1.
DM refund returned 1/1. Spent again and long rest restored 1/1. Both
peers agreed on Overview and Features. See Logs/ManageFighterSpent.png.
Clone HTTP was disabled. Used authenticated local Pipeline on both peers.
Removed disposable character and scenario, restored both Game views,
confirmed clean MainMenu and default Idle. No standalone or third peer.

Connected Editor test run passed SheetEditTests 26/26, FeatureUseRulesTests
36/36 and final EditMode 568/568. Logs/ManageFocused.json,
Logs/IndomitableFocused.json and Logs/ManageFighterFinal.json.
Wait for reload and verify new test names because early runs used old code.

## Completed Adrenaline Rush tracking

Snapshot 20261222-101733-920. FeatureUseRules uses the catalog ID race.orc
and total proficiency bonus regardless of class. Display text alone does
not qualify. CharacterCombatStateNetwork appends another session byte.
Matching builds required. InGameUIView includes the counter under Bonus
Action, Overview and Features. Dash, bonus action cost and temporary HP
remain manual. S-F040/041 and C-06-S3 remain open.

44/44 focused and 576/576 EditMode passed (Logs/RushFocused.json and
Logs/RushAll.json). MainMenu to Playground with DM host and level 9 Orc
Fighter owner in memory. UI Toolkit submissions spent twice. DM refund
restored 3/4. Short rest preserved 3/4 and long rest restored 4/4.
Both peers agreed, HP stayed 60, temp HP zero. Visually checked
Logs/ManageRushBonus.png. Removed scenario, clean MainMenu, default Idle.
Standalone and third peer unverified.

## Next

Continue S-04a with Relentless Endurance (S-F044/045). Trace damage,
instant death and existing zero-HP transitions first. Preserve the player's
choice and distinguish dropping to zero from taking damage while already
at zero. Verify once per long rest, DM correction and both peers.
