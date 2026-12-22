# S-04a combat resources

Base f2d2a77 on codex/character-sheet-ui. Snapshot 20261222-100549-892.
Editors, Indomitable and Rush pushed. [Earlier checkpoints](tasks/2026-12-22-sheet-ui-and-s04.md)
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

## Relentless Endurance — pushed as ba9fda1

Base f2d2a77 pushed. Snapshot 20261222-111008-511.
CharacterCombatStateRules offers the catalog Orc trait on damage from
positive HP to zero after temporary HP absorption, excluding instant death.
NetworkCharacterIdentity, DirectCharacterSheetAuthority and CombatSheetMutator
supply sheet context. FeatureUseRules permits an off-turn choice for 1 HP.
InGameUIView and FeaturePoolView show the option beside death saves and in
the feature lists. Zero HP applies until accepted. No timed pause.
Further damage, death save, stabilization or HP/pip correction closes it.
DM refund changes only availability. CharacterCombatStateNetwork appends
one session byte. Matching builds required. No save format changes.

57/57 focused and 589/589 full EditMode passed on 6000.7.0a6
(Logs/EnduranceFocused.json and Logs/EnduranceAll.json).
MainMenu to Playground with DM and level 9 Orc Fighter. Used DM damage
adjustments and owner UI Toolkit submits. Inspected Logs/EnduranceChoice.png.
Actor 3 accepted at zero during actor 4's turn. Both peers agreed on 1 HP,
spent use, short rest preservation, refund at zero and long rest recovery.
Repeat damage at zero and 120 damage from 60/60 denied further use with
one and three failures respectively. Temporary scenario removed, default
Idle, clean MainMenu. No standalone, offline scene or live attack roll.

## Live attack regression passed

Snapshot 20261222-111941-719, commit ba9fda1. First scenario stalled
before Play Mode. Restarted from Idle. MainMenu to Playground on both
Editors. DM spawned a STR 30 Brawler beside the level 9 Orc owner,
set HP to 1/60 and used NetworkCharacterIdentity.RequestAttack with
unarmed_strike. Off-turn attack rejected. Three real hits rolled 8, 14
and 12 for 11 damage each. Both peers agreed throughout.

1. Owner used Endurance off-turn via the sheet. Restored 1 HP. Enemy
   repeat rejected. No save due or accepted on the Orc turn.
2. Spent use stayed unavailable. No off-turn roll. Two owner requests
   plus DM retry gave one failure. Next Orc turn renewed the save.
   Healing cleared the pending save and pips.
3. DM refunded before the third hit. Owner rolled instead of using
   Endurance. One success. Late use rejected, charge retained.

Logs/EnduranceAttack{Session,Setup,First,Use,Second,Save,Recovery,Decline}.txt.
Removed temporary scenario. Clean MainMenu and default Idle. No production
changes or new EditMode run. Standalone and additional clients unverified.

## S-04a mixed recovery passed

Base 4256702 pushed. Snapshot 20261222-112451-646. Added four cases to
FeatureUseRulesTests. 61/61 focused and 593/593 full EditMode passed
(Logs/MixedRestFocused.json and Logs/MixedRestAll.json).

Unity 6000.7.0a6 MainMenu to Playground with DM and level 9 Orc Fighter.
Programmatic owner requests spent one of each resource including Endurance
after DM damage. Host and owner agreed. All four rest requests from either
peer left state unchanged in combat. Outside combat, short rest at 1 HP
recovered only Second Wind and Action Surge without using dice. Spent
both again. A d10 rest restored the same two and healed to 5 HP. Spent
both again. Long rest recovered all five, the die and 60 HP. Repeated
all five spends. Only a provisioned long rest reduced exhaustion from
1 to 0. Logs/MixedRest{Setup,Encounter,Short,Long}.txt. Default Idle,
clean MainMenu, temporary scenario removed. No gameplay changes, standalone
or additional client checks. New tests and notes uncommitted for review.

## Next

S-04a candidate: verify Bardic Inspiration at Bard levels 4 and 5 in
Playground. Check that the short-rest recharge starts at 5, both recover
on long rest and a Charisma edit preserves expenditure. Leave granting
and resolving inspiration to C-06-A1. Keep C-06-S3 and all six gates
open, party history audit paused.
