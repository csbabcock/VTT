# Dedicated Spells and Inventory tabs

Overview pushed as 2e374ba. Snapshot 20261222-023145-376. SheetSpellbookView,
SheetInventoryView and InGameUI.uxml keep one empty message, on-demand help
and permission-aware Manage buttons. Hide empty gear groups. Filter only
when useful and clear a no-match search in one click. Added rebinding and
filter tests in CharacterSheetTabsViewTests. Joined Playground as owner,
opened and cancelled both editors. Used detached records for populated
visual checks. First preview showed redundant single entries and ambiguous
Show all wording. Removed single-entry counts and kept Prepared only as a
highlighted toggle. Clear filters restored all three example spells.
See Logs/TabCheck{EmptySpells,EmptyInventory,Spells,FinalFilter,FinalGear}.png.
Known CloneEditorRunNode assertion and stalled restart recovered on retry.
Removed TempTabCheck. Default Idle, clean MainMenu, 559/559 EditMode passed
(Logs/TabCheckTests.json). No standalone, DM or save round trip this pass.
Reviewed for commit. Finish this UI pass with the Spells and Inventory
Manage editors, then resume S-04. Use compact controls, short labels and
on-demand instructions. Verify adding, editing, removing, cancelling and
saving disposable records, including empty and populated layouts and the
existing permissions. Follow [interaction guidance](../ui/INTERACTIONS.md).
Avoid extending the UI pass into unrelated polish. See the S-04 checkpoint
at the end of this file for Fighter Indomitable tracking and long-rest reset.
Keep all six gates open and party audit paused.

# Owner controls and Overview summaries

Conditions pushed as 68296fa. Snapshot 20261222-020319-968. SheetSpellbookView,
SheetInventoryView and InGameUI.uxml hide empty Overview rows and empty gear
previews. Show only relevant gear counts. Dedicated tabs retain management.
CharacterSheetTabsViewTests covers clearing and rebinding. 557/557 EditMode
passed (Logs/OverviewOwnerTests.json). In joined Playground as owner at
720p, UI Toolkit events applied and cleared Blinded and Poisoned. HP and log
unchanged. Verified compact empty Overview and both dedicated tabs. Carried
and populated previews used detached example records, not network edits.
See Logs/OverviewOwner{Empty,Manage,Active,Carried,Populated,Spells,Gear}.png.
Known CloneEditorRunNode assertion, successful join. Removed TempOverview.
Default Idle, clean MainMenu. Changes uncommitted. Next simplify empty states
inside dedicated tabs (hide empty search and redundant zero counts, keep
Manage visible). All six gates open, party audit paused.

# Overview conditions

Base 219e3d4. Snapshot 20261222-015303-230. CharacterSheetCombatSectionView,
InGameUI.uxml and InGameUI.uss show active names or None active. Manage
reveals the existing toggles. Done collapses them. Same actor refreshes
preserve editing, switching actors closes it. Existing host requests unchanged.
CharacterSheetCombatSectionViewTests covers summary, requests, and switching.
556/556 EditMode passed (Logs/ConditionsTests.json). In two-peer Playground
used UI Toolkit events as DM on a joined player. Confirmed apply, wrap and
clear, matching roster and sheet, no HP/log changes. Inspected 720p
Logs/Conditions{Empty,Managing,Active,Wrap}.png. Existing CloneEditorRunNode
assertion appeared but session worked. Removed TempConditions and marker.
Default Idle, clean MainMenu. No owner-side visual or standalone run this slice.
Next verify owner controls and simplify empty Overview inventory and spell
summaries. Keep party audit paused and all six gates open.

# HP keyboard and live roster checks

Roster cleanup pushed as 219e3d4. Joined Playground with disposable Lark.
Hover highlighted the row without a name popup or filter obstruction
(Logs/NineLiveHover.png). In focused main DM Game view Windows number keys
entered 13, Backspace then 2 made 12. Overview stayed selected, zero
disabled damage. UI Toolkit submits applied damage and healing, clearing
input each time (20 to 8 to 15). Player HUD and DM agreed. See
Logs/TypingTwelve.png, TypingDamage.png and TypingHeal.png. Tab did not
open the sheet through desktop automation. After swapping roles, Windows
Tab produced no Unity Input System key transitions. Queued Unity Tab down/up
opened the joined owner sheet. Windows 6 entered 6 without changing tabs.
Damage submit changed HP from 20 to 14 and cleared the field (Logs/TypingOwner.png
shows entry). No field assignments. CloneEditorRunNode assertion still seen,
restart recovered stalled clone launch. Removed TempTyping and marker.
No production changes. Next check Tab on hardware or standalone and simplify
Overview conditions using on-demand controls. Keep party audit paused.

# Player mouse and roster follow-up

DM fix pushed as 38be874. Snapshot 20261221-210504-550. Removed redundant
name tooltip and enc-help on DmPanelView roster buttons. Added checks to
DmActorSelectionTests. Joined Playground as an in-memory Human Fighter.
Background Editor blocked input. Used temporary in-memory input settings
and queued MouseState on dynamic updates. Stealth and Longsword added one
entry each. Earlier bitfield input experiment threw in UI scheduler, and
screenshots lagged actual state. Restored settings and restarted. Clean run
with simulated Tab and mouse input on the joined player verified row vs roll,
Expertise source, combined attack, AC, Dexterity, HP focus, Damage and Heal
(20 to 13 to 16). See Logs/NineOwnerFinal{Skill,Attack,Ability}.png.
Simulated typing did not populate HP, amounts entered via field API.
Removed TempOwnerMouse, restored original settings asset, clean MainMenu,
default Idle. 555/555 EditMode passed (Logs/OwnerMouseFinalTests.json).
Roster tooltip change covered by EditMode, no fresh live DM hover check.
Next check hardware typing in the HP field and mouse hover in a focused
Game view or standalone build. No general UI expansion in this iteration.

# DM inspection and mouse checks

Reviewed UI pushed as cfdd044. Snapshot 20261221-205411-930. With permission
stopped the user's active Playground session. Disposable two-client DM host
using TempInspect. First MPPM launch stalled, stop/restart worked. Input System
mouse events on the roster, Acrobatics, roll source, AC, Damage and Longsword
worked. Briar joined at full HP so applied 20 damage to exercise death saves.
Found AC and skill panels stayed open across actors (Logs/NineDmAfter.png).
InGameUIPresenter now resets shared SheetHelpView and AC on actor change.
Rechecked with two clients. Skills tab stayed selected, pending HP and
details cleared, first click reopened the skill, Aster's +2 roll stayed
intact while inspecting Briar (-1). Move hidden, Dragonborn reference only
on Aster, death controls only at zero, DM Revive restored 1 HP. Inspection
and result clicks added no rolls. See Logs/NineDm{Reset,Dying,Healthy,Final}.png.
Mouse events queued through Input System, HP amount set through the field API.
No hardware mouse or standalone check. Removed helper, markers and scenario.
Default Idle and clean MainMenu. 555/555 EditMode (Logs/InspectFinalTests.json),
including SwitchingActorsClosesDetailsAndAllowsFirstClickToReopen. Diff check clean.
Fix pushed as 38be874. See follow-up above.

# Nine UI review tasks

See [interaction guide](../ui/INTERACTIONS.md). User correction takes priority
over older help-button and log-expander decisions. All nine changes implemented
locally on f230107. See SheetSkillsView, SheetAbilitiesView, SheetActionsView,
DiceResultView (original WeaponRollView GUID), FeaturePoolView, InGameUIView,
CharacterSheetCombatSectionView, GameLogService and DiegeticTheme.

First run picked up a stale test assembly. Confirmed new names after reload.
554/554 EditMode passed again after final Rest wording (Logs/NineFinalTests.json).
Joined Playground at 720p with an in-memory Dragonborn Fighter. Verified via
UI Toolkit submit events and field edits that inspection adds no rolls, a
skill or attack adds one entry, and individual terms show Expertise or
Proficiency. Checked all four action groups, Second Wind use, abilities,
themed checkbox, exact damage and recovery (12 to 5 to 0 to 9), death saves
only at zero and temp HP (8 to 5). See Logs/NineGrid.png, NineRollSource.png,
NineAbilities.png, NineZero.png and NineUsed.png. Effects remain manual.
Removed TempSkills and helper. Default Idle, clean MainMenu.

See DM check above. Keep all six gates open and party audit paused.

# Skills and shared roll presentation

Base f230107 pushed. Snapshot 20261221-112033-250. User wants one-click
skills, optional explanations and roll math, minimal text across the UX.
Reuse visual dice for skill and ability checks. Remove duplicate Overview
skill list. Verify all skill mappings, training, and live layout. Keep
existing saves, GUIDs and DM permissions. Implemented and checked above.

# Visual weapon rolls

Snapshot 20261221-111452-928. User wants separate visual hit and damage
results with fewer words like supplied reference. Keep one-click rolling,
one entry per attack, optional math and no duplicate map notice.
GameLogService emits WeaponRollPart data. GameLogView groups separate
WeaponRollView results. CombatLogOutcomeTests covers independent expansion,
criticals and misses. 544/544 passed (Logs/DiceTests.json). MainMenu
restored. Restarted stalled MPPM, joined Playground and verified one
entry per attack, no notice, optional independent damage math, d20/d6/d8
icons. Fixed duplicate critical border via USS and rechecked in play.
720p Logs/ActionsDice{Normal,Expanded,Math}.png. Temporary setup removed.
Programmatic input, no standalone run. Next consider the same optional
breakdown for skills. User wants minimal text and immediate actions.
Uncommitted for review. Six gates open, party audit paused.

# One-click actions

Snapshot 20261221-110627-673. User correction supersedes preview-first
behavior. Main buttons act immediately, help and roll math only on request.
No duplicate map notice for manual weapon rolls. Preserve targeting, DM
adjudication, optional AC and menu work. SheetActionsView separates the
action and help buttons. GameLogView offers per-roll Details, InGameUIView
suppresses the manual result overlay. Updated routing and log tests.
544/544 passed (Logs/QuickTests.json), MainMenu clean after test run.
First MPPM launch stalled, restart worked. Joined Playground, verified
five submissions including keyboard navigation handler produced five
entries, no notice or automatic expansion. Help and first log Details
opened independently without extra rolls. Inspected 720p screenshots
Logs/ActionsQuick{,Help,Final}.png. Removed helper and scenario.
Programmatic input only, no standalone rerun. Next apply direct rolls
and optional help to Skills. Keep changes uncommitted for review.

# Compact attacks, Armor Class and DM tools

Snapshot 20261221-104105-975. Continue uncommitted Actions work. User
prefers compact numbers like the two visual references, modifier sources
on selection, a combined roll and dedicated DM menus. Keep the roster
available. AC is a saved total without an equipment ledger, so label the
unarmored comparison separately. DnD5eCharacterDataAdapter, WeaponData
and sheet views show dice, ability and proficiency. DmPanelView switches
turn controls / enemy tools and cancels pending confirmation. First run
found AC toggle assumed inline style resolved in detached trees. Fixed
initial state. 541/541 EditMode passed (Logs/StatsFinalTests.json).
MainMenu restored. Joined DM inspection in Playground showed 17 AC,
12 unarmored reference and correct +6 / 1d8+3 sword. Checked both menus
in Logs/Actions{Stats,Armor}.png. Logs/ActionsCombined.png showed only
attack total despite damage in fallback text. GameLogService now uses
the visible summary and detail with conditional damage. CombatLogOutcomeTests
covers normal, critical and natural 1. 544/544 passed in Logs/StatsLogTests.json.
After tests MPPM stalled, stop/restart worked. Joined again and inspected
Logs/Actions{HitLog,FinalArmor}.png at 720p. To hit 8 (2+6), damage on
hit 7 (4+3). Removed helper, flag and scenario. Programmatic interaction,
no physical input or standalone run. No equipment automation or save changes.
Next apply compact totals and optional modifier sources to Skills.
Uncommitted, six gates open, party audit paused.

# Beginner-friendly Actions

Base 668332f, snapshot 20261221-102345-987. User wants a minimal,
modular sheet with D&D Beyond-style explanations of each action. Assume
no rules knowledge and avoid overwhelming any page. Remove duplicated
Overview actions. Preview safely before targeting, rolling or logging.
SheetActionsView, InGameUIView, CharacterSheetUIUpdater, InGameUI.uxml
and USS show one group and at most one expanded preview. Preserved attack
targeting, weapon dice, Dash and log-only actions. CharacterSheetTabsViewTests
checks previews and command routing. 539/539 EditMode passed
(Logs/ActionsTests.json). MainMenu restored. MPPM stalled on first start
after tests, stop and restart worked. Joined Playground with in-memory
Blue Fighter, Overview shortcut, Longsword roll, Use Object log entry and
unarmed targeting prompt confirmed via NavigationSubmitEvent. Inspected
Logs/Actions{Sword,Object,Dodge,Ready}.png at 720p. Found brief low
contrast on pressed group. Fixed active colors and simplified log label.
539/539 EditMode passed again (Logs/ActionsFinalTests.json). Second join
confirmed pressed colors and Ready example (Logs/ActionsColors.txt and
Logs/ActionsFinalReady.png). Temporary helper and scenario removed.
No physical input or standalone run. No new automation or equipment
binding. Next apply plain-language use cases and safe previews to Skills.
Six gates open, party audit paused. Uncommitted for review.

# Overview death saves

Base 19a0214, snapshot 20261221-100210-700. Joined Playground with
in-memory Blue Dragonborn Fighter via loopback. Logs/BreathOwner.png
inspected and Logs/BreathDM.txt confirmed matching DM label and bounds.
Legacy Dragonborn and Human cleared the live owner label via direct view
rebind, not a second network player. Breath effects remain manual.

CharacterSheetCombatSectionView and InGameUI.uxml collapse unused death
saves while conscious with a manual toggle. Non-conscious states and
recorded saves keep the card visible. View only, no save or network changes.
538/538 EditMode passed (Logs/OverviewTests.json). MainMenu restored.
MPPM stalled launching after tests, stopped and restarted scenario.
Joined again, inspected Logs/Overview{Healthy,Manual,Zero}.png. ClickEvent
toggle, owner damage request to zero opened the card and healing to 5 HP
collapsed it. Helper/scenario removed, default Idle and clean MainMenu.
No physical input, DM screenshot or standalone check. Next test keyboard
activation and DM switching across healthy and dying actors. Six gates
open, audit paused, match inventory and spell builds.

# Breath weapon reference

Base 4df69c5, snapshot 20261221-023456-284. Pushed 19a0214.
import_races.py generates optional optionDetails from the ten Dragonborn
rows. CharacterCreationPresenter/View and CharacterSheetUIUpdater show
damage, shape, dimensions and save. Missing or unknown choices hide the
reference. Manual effects, unchanged saves. Temporary full import generated
58 races, only dragonborn.json changed, all metas identical.

537/537 EditMode passed (Logs/Breath-tests.json). Creation fixture needed
both detail and choice refreshes without unrelated score widgets. Confirmed
MainMenu restored before Play Mode. Programmatic Silver selection and
temporary InGameUI tree with sample sheet in MainMenu, inspected 1280x720
Logs/Breath-final.png and Logs/Breath-final-sheet.png. Earlier Blue check
covered line and clearing on legacy sheet. No physical input, network or
standalone rerun. Next verify the reference on a joined owner sheet in
Playground. Six gates open, party audit paused, match inventory/spell builds.

# Draconic ancestry

Base Dragonborn pushed 0838844. Snapshot 20261221-022404-620. Generate ten
choices from the ancestry table, require one for new Dragonborn and retain
it via raceChoices. Display ancestry on join cards and sheet headers. No
combat effects, migration or save schema changes. Import reproduced 58
files with existing GUIDs. Created Gold Dragonborn Fighter, checked saved
JSON, joined virtual host in Playground and checked owner header. Inspected
Logs/Dragonborn-{open,selected,card,sheet}.png. Removed disposable file, helper
and scenario. Fixed stale validation after selecting an ancestry. Early Play
Mode start interrupted test scene restoration. Restored MainMenu and repeated
missing → Gold with programmatic UI events. Warning cleared. 533/533 EditMode
passed (Logs/Ancestry-tests.json). Clean MainMenu, default Idle verified.
Physical input and standalone unverified. Next consider displaying damage
type and breath shape alongside the chosen ancestry. Keep all six gates open,
party audit paused and builds matched for inventory and spells.

# Base Dragonborn creation fix

UI-11 pushed 2c0ce9d. Snapshot 20261221-021931-877. import_races.py limits
Dragonborn.txt to the 2014 base entry before extracting traits and mechanics.
Only dragonborn.json regenerated in place. Full importer preserves GUIDs and
reports unmatched outputs for review. Variants remain in source. Ancestry is
reference text only. No migration of existing saves.

530/530 EditMode passed (Logs/Dragonborn-tests.json), including the new
CharacterCreationCharacterBuilderTests regression. Temp copy full import
matched all 58 JSON files and metas byte for byte. Missing source boundary
rejected without deleting outputs. Fresh MainMenu → Fighter → Dragonborn.
Unity Input System drags and programmatic buttons. Confirmed 15/13/14/8/12/10
became 17/13/14/8/12/11, inspected ancestry and breath text at 1280×720 in
Logs/Dragonborn-{preview,traits}.png. Canceled, default Idle confirmed.
No standalone or multiplayer rerun for this content change. Next review
how to record a draconic ancestry choice before automating effects. Keep
all six gates open, matching builds for inventory and spells, audit paused.

# UI-11 score confirmation and create-to-join verification

UI-10 pushed 4ec78c7. Snapshot 20261221-021116-832. CharacterCreationModel,
Presenter, View and USS show assignment progress and allow Edit scores
without rerolling. Incomplete scores cannot lock. Locked scores reject
mutations. No changes to file format, save requirements or network protocol.
CharacterCreationMenuFlowTests regression included. 529/529 EditMode passed
(Logs/UI11-tests.json).

Desktop automation delivered down and up at the destination. Unity Input
System scheduled mouse events across frames exercised all six actual drops.
Standard Array 15/13/14/8/12/10. Confirm, edit, confirm preserved values.
Programmatic UI events for remaining actions. Fighter, Dragonborn, Soldier
with Intimidation and Dice set saved and auto-selected. Verified JSON, then
hosted Playground. Temporary virtual player helper selected the new file,
joined loopback, loaded Playground. Two peers and matching remote replicated
name on host. Existing CloneEditorRunNode assertion. Inspected 1280×720
Logs/UI11-{partial,locked,saved}.png. Removed temporary file, helper, flag
and scenario. Default Idle verified. Physical drag and standalone unverified.

Next investigate Assets/GameData/Rulesets/DnD5e/races/dragonborn.json.
Fixed bonuses include STR +2, CON +1, INT +2, CHA +1, while its primary
feature says STR +2 and CHA +1. Other variants appear combined. No rules
changes this iteration. Keep six gates open, matching builds for inventory
and spells, and party audit paused.

# UI-10 character creation

UI-09 pushed e49ee2d. Snapshot 20261221-014928-436. MainMenu to New character
with shared theme, class open, initial guidance and scoring methods first.
First captures showed hidden ability targets. Compact pool and additional
height during assignment fit all six targets. Presenter now keeps the last
selected detail through refreshes and revisits without clearing class choices.
CharacterCreationMenuFlowTests covers Fighter → race → background → revisit.
528/528 EditMode passed (Logs/UI10-tests.json). Fresh Play Mode, programmatic
events and field changes. Fighter level 2, Standard Array, Aarakocra,
Acolyte, Manual, Fighter again, Roll and Cancel. Inspected 1280×720 captures
Logs/UI10-{background,final}.png. Point Buy exercised in earlier pass.
Two-peer UI-09 check succeeded
using temporary clone Editor helper submitting local Join after host ready.
Host in Playground with 2 connected, clone logged Playground scene load.
Existing CloneEditorRunNode assertion. Scenario and helper removed, default
Idle confirmed. Next verify physical drag, confirm, save and join with a
disposable new character. Standalone unverified. Keep six gates open,
matching builds for inventory/spells and party audit paused.

# UI-09 MainMenu

UI-08 pushed b709d8c. Snapshot 20261221-014009-813. MainMenuView UXML, USS
and View share the encounter theme and selectable buttons. Preserve existing
DM host and player join paths. First 1280x720 captures showed small text.
Increased sizes. Inspected Logs/UI09-{dm,player,exit}.png. NavigationSubmitEvent
selected Playground, selected a character from four, canceled exit and
started a connected Playground host. Fresh MainMenu join started a client
on loopback without a host. 527/527 EditMode passed (Logs/UI09-tests.json).
MPPM CloneEditorRunNode assertion, clone stuck Launching with Pipeline HTTP
off after Idle retries. Removed UI09Menu asset, verified default Idle.
Next verify simultaneous host and player through Playground once the clone
is accessible. Physical input and standalone unverified. Keep the six gates
open and party audit paused. Matching builds for inventory and spells.

# UI-08 spellbook

UI-07 pushed as 6a91f66. Snapshot 20261220-211449-865. Empty spell catalog.
SheetSpell and SheetSpellbookView add a manual, source-specific reference list
through the existing SheetEditData flow. Limit 64 entries, levels 0–9,
name 64 and source 40 characters, existing 24,576 character edit payload cap.
Use matching builds. No spell legality, automatic casting or slot spending.
C-05a/b and six gates remain open. Party audit stays paused.

527/527 EditMode (Logs/UI08-tests.json). Fresh MainMenu → Playground after
Idle retry. Owner and host DM confirmed Cancel, name and source search,
prepared filter including always prepared, duplicate Paladin Bless rejected,
Cleric Bless saved by owner, DM changed Paladin entry to Known. Reloaded
owner JSON with 5 spells, 3 prepared and unchanged gear, HP and AC. Switching
to enemy cleared search and hid editing. Inspected 1280×720 screenshots
Logs/UI08-{owner,editor,filtered,duplicate,dm}.png. Programmatic UI events
and field changes only. Physical input, rejoin and standalone unverified.
Existing CloneEditorRunNode assertion in Logs/UI08-errors.json. Removed
temporary file and scenario and verified default Idle. Next UI-09 menus.

# UI-07 inventory

UI-06 pushed as 8341ecf. Snapshot 20261220-210508-099. Manual records in
DnD5eCharacterData and SheetEditData, rendered by SheetInventoryView on
Overview and Inventory. Manage items reuses sheet edit authority and save.
Manual tracking only, up to 64 entries, 64 characters per name, 1–9999 per
entry. No stable item IDs, derived effects, transfers or loot. I-01 and
the six gates remain open. Use matching host/client builds for the added
inventory field in the sheet edit JSON. Older character files start empty.

522/522 EditMode passed (Logs/UI07-tests.json) after restarting a run that
stalled during reload. Fresh MainMenu → Playground host DM and MPPM owner.
Owner added equipped Longsword, rejected zero quantity and saved 17 arrows.
DM canceled removal, then removed letter, packed shield and saved 19 arrows.
Reloaded owner JSON. Owner saved 18 while DM draft open. Host rejected stale
DM edit to 16, file retained 18 and HP 60, AC 18. Enemy inventory read-only.
Inspected Logs/UI07-{dm,edit,owner,overview,enemy}.png at 1280×720. Direct
UI Toolkit events and field changes. No physical input, standalone or rejoin.
Existing CloneEditorRunNode assertion in Logs/UI07-errors.json. Disposable
file and UI07Inventory scenario removed, default Idle confirmed. Next UI-08
spellbook. Keep party audit paused.

# UI-06 DM workspace

UI-05 pushed as 7d4422f. Snapshot 20261220-205202-130. DmPanelView,
DmPlayerRowState, DmEnemyControlsView, presenter and InGameUI UXML/USS
updated for filters, vitals, turn inspection and removal/reset confirmation.
516/516 EditMode after targeting NavigationSubmitEvent in the test.
Host/client verified three enemies, turn lookup across filters, removal
cancellation on selection change, confirmed removal and reset preserving
player HP. Expanded DM tools overlapped filters. Fixed flex shrink in USS
after a live preview. Fresh MainMenu → Playground retry from Idle verified
the fix at 1280×720 with three enemies, one player, shortcut guide, form and
confirmation open. Filter bottom and roster top both 95. Inspected
Logs/UI06-{roster,players,owner,turn,remove,reset,final}.png. Confirmed
removing North gate guard left two enemies. Reset ended encounter on owner
with 55/60 and +1 temp unchanged. Programmatic UI Toolkit events. Physical
input, standalone and larger parties unverified. Logs/UI06-tests.json,
existing CloneEditorRunNode assertion in Logs/UI06-errors.json. Removed
UI06Workspace and confirmed default Idle. Next inventory. Keep audit paused.

# UI-05 combat feedback

Snapshot 20261220-204508-428. GameLogService, GameLogView, InGameUIView,
InGameCombatController, InGameUIPresenter and InGameUI UXML/USS now show
a targeting prompt, local results and compact attack cards. 515/515 EditMode
passed (Logs/UI05-tests.json). Fresh MainMenu → Playground at 1280×720.
Owner Watch Captain hit for 5 and saw off-turn rejection. DM controlling
Courtyard sentry saw critical hit for 2, hit for 1, spent action rejection
and miss. Verified prompt picking Ignore, result expiry and retained log.
Inspected Logs/UI05-{prompt,attack,blocked,dm-result,dm-second,dm-third,closed-result}.png.
Used NavigationSubmitEvent and controller target completion. Closing the
sheet cancels targeting, so tested closed-sheet notice by starting via
controller. No physical targeting or standalone check. Results remain local
to the requester. Existing CloneEditorRunNode assertion in Logs/UI05-errors.json.
Stopped, removed UI05Feedback, verified default Idle. Next DM workspace.
Keep the party audit paused.

# UI-04 player and DM HUD

Snapshot 20261220-203743-557. InGameUI UXML/USS, CharacterSheetHeaderView,
DmPanelView and DmEnemyControlsView now show player vitals, collapsible
shortcuts, DM roster and scrolling enemy controls. 512/512 EditMode
passed (Logs/UI04-tests.json). MainMenu → Playground host DM and MPPM owner
at 1280×720. Inspected Logs/UI04-{dm,player,form,guide,spawn,turn,turn-player,next}.png.
DM selected Watch Captain, changed HP to 55/60 with +1 temp and applied
conditions. Owner HUD refreshed with sheet closed. Expanded both guides,
scrolled enemy controls, spawned Courtyard sentry, started encounter, advanced
from player to sentry and ended. Both turn banners cleared. Used programmatic
UI events, no physical input, standalone or live movement check. Scenario
required a retry from Idle. CloneEditorRunNode assertion recurred (Logs/UI04-errors.json).
Stopped, removed UI04Hud and verified default Idle. Next combat feedback,
then further DM workspace improvements. Keep the party audit paused.

# UI-03 Overview

Combat status, death saves, manual condition count and chips, inspiration,
exhaustion limits and ability check buttons updated in InGameUI UXML/USS,
CharacterSheetCombatSectionView and CharacterSheetUIUpdater. Snapshot
20261220-202819-206. Unity 6000.7.0a6 compiled, 511/511 EditMode passed
(Logs/UI03-overview-tests.json). Fresh MainMenu → Playground, Watch Captain
owner and host DM. Visually checked 1280×720 tabs, Overview and ability scores
on both (Logs/Overview-{owner,dm,owner-stats,dm-stats,owner-zero,dm-zero}.png).
Owner Poisoned, Prone, inspiration and exhaustion 1 replicated. DM removed
Prone, reduced exhaustion to 0 and lowered HP to 0. Both showed dying,
only DM had Revive. Owner CHA check 11 + 4 = 15 (Logs/Overview-roll.png).
Used UI Toolkit events and toggle value, no physical input or standalone.
Empty clone MainMenu on first run. Closed clean idle clone, restarted scenario
from Idle and confirmed six roots. CloneEditorRunNode assertion recurred
(Logs/Overview-errors.json). Stopped, temporary scenario removed, default Idle.
Keep matching builds and party audit paused.

# Active task — UI-03 sheet navigation

Replaced TabCarouselView via Unity asset move with CharacterSheetTabsView.
Seven visible destinations with independent ScrollViews. MainMenu → Playground
Watch Captain owner restored Overview 322 and Skills 155 after visiting Rest.
Queued virtual keyboard events switched owner and DM pages, Digit2 left
Points focused and switched pages after Escape. CLI simulate_key alone had
no effect. 507/507 EditMode (Logs/UI03-tabs-tests.json). Active bold moved
labels, fixed by keeping the same weight at 16px, confirmed stable host widths
on Rest and Features (Logs/UI03-dm-final.png). Owner layout inspected before
the font adjustment (Logs/UI03-tabs.png). Clone disconnected on stylesheet
reimport and stopped unexpectedly on retry. Existing CloneEditorRunNode
assertion also recorded. Once the prompt cleared, removed UI03Tabs and
verified default Idle. No final client typography recheck, physical input
or standalone verification. Next UI-03 slice: group Overview combat status
and conditions into readable controls, then verify both roles on fresh launch.

## UI-03 character sheet header

Header complete. CharacterSheetHeaderView renders identity, movement and
health in InGameUI.uxml / InGameUI.uss. CharacterSheetUIUpdater supplies
the sheet, CharacterSheetCombatSectionView refreshes both bars from the actor.
Initials stand in for portraits. Temp HP width is relative to max HP and caps
at full width without capping the number. Existing control IDs retained.

504/504 EditMode (Logs/UI03-header-tests.json). MainMenu → Playground host
DM and MPPM owner, Watch Captain level 9. Sent UI Toolkit ClickEvents for HP
(SimulateSingleClick alone didn't trigger those handlers). Both peers showed
46/60 HP and +8 temp, Edit opened and canceled on both, Move hidden for DM.
Inspected Logs/UI03-{owner,dm,long}.png. Long name and Cancel/0 movement
were view-only previews. No physical input, standalone or actual movement
or targeting tests. CloneEditorRunNode assertion recurred. Retried from Idle,
removed UI03Header and verified default Idle. Next UI-03 slice: improve tab
discoverability and keyboard navigation while preserving all seven sections.

## UI-02 resource controls

UI-02 input and help complete. HudInput handles field focus through the blur
frame and converts pointer coordinates for the HUD and button navigation.
ControlTooltip shows hover/focus help beside the sheet. UIInteractionService,
PlayerController and InGameUIPresenter gate gameplay and shortcuts.
498/498 EditMode (Logs/UI02-input-tests.json). EditMode frame count stayed
zero, so the blur test checks consecutive frame numbers explicitly.

MainMenu → Playground host DM and MPPM owner. On Features, UI Toolkit
Tab focused Spend, Escape released Points, both kept 45/45. PointerOver
showed help, Wheel dismissed it. Verified BlocksWorldAt on sheet, controls,
log and two world points. Screen 1920×1080, inspected 1280×720 capture
Logs/UI02-help.png. Simulated mouse stayed at zero, so these were direct
events and coordinates. Physical input, camera scroll and standalone remain
unverified. CloneEditorRunNode assertion recurred. Restarted from Idle,
removed UI02Input, confirmed default Idle.

FeaturePoolView now renders both sheet lists using the opt-in encounter
styles. Keep host requests and session tracking unchanged. Verify the same
17 spend / 5 refund scenario below in MainMenu → Playground, inspect both
peers and check the amount limit. 496/496 EditMode passed (Logs/UI02-tests.json)
using async test status after a script reload interrupted the first run.
Resource card slice complete. Unity CLI updated to 1.4.0, Editor still
6000.7.0a6. Live MainMenu → Playground host DM and MPPM owner. Programmatic
field edits and button callbacks spent 17, blocked 29 with "Only 28 remaining.",
refunded 5. Both Overview and Features balances on both peers reached 33/45,
HP stayed 60/60. Inspected 720p Logs/UI02-{owner,reject,dm}.png. Existing
CloneEditorRunNode assertion recurred (Logs/UI02-errors.json) despite working
replication. Default scenario restored, Idle, UI02Preview removed. Standalone,
physical keyboard/mouse and other resolutions unverified.

## UI-01 encounter design

At 1280×720 and 1920×1080, open the [offline prototype](../ui/encounter.html)
on the fixed overhead courtyard. Inspect the player HUD, open Watch Captain's
sheet, spend 17 of 45 points and switch to DM to refund 5. Expect 33 left,
no automatic healing and no obscured primary controls. Preview data only.
Keep the S-04a work below intact.

UI-01 preview complete. Chrome checked the above flow, overdraw, off-turn
rejection and layout overflow at 720p, 1080p, 1440p and 3440×1440.
Visually reviewed the three 720p layouts (Logs/UI01-*.png). Attack and Move
only show prompts. No Unity validation. [DiegeticTheme.uss](../../Assets/UI/Shared/Styles/DiegeticTheme.uss)
defines the matching opt-in --enc-* values.

## S-04a combat resources

Updated 2026-12-20. Implementation base aa6a8e8.
Current slice tracks Lay on Hands points with owner spends, DM correction,
long-rest reset and no automated effects. 490/490 EditMode passed
(Logs/S04f-tests.json). Host/client verification passed.

Keep playable feature development primary and the party history audit paused.
Preserve [S-01a checkpoint](2026-12-16-s01a-checkpoint.md), fixture decisions,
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

## Prior work — limited feature counters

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

## Current slice — Lay on Hands

FeatureUseRules caps the pool at five times single-class Paladin level.
NetworkCharacterIdentity and DirectCharacterSheetAuthority accept positive
amounts up to the available balance. Other features still take one use.
Host DM refunds cannot exceed expenditure. InGameUIView, InGameUIPresenter
and InGameUI.uss expose point controls on Overview and Features.
CharacterCombatStateNetwork appends a byte and the owner spend RPC now
takes an amount. Use matching builds. No JSON or runtime template changes.

Snapshot 20261220-123135-348. Unity 6000.7.0a6. MainMenu to Playground
with a level 9 Paladin and DM. Owner spent 17/45, rejected 29 against 28,
DM restored 5. Off-turn request rejected, active turn spent remaining 33.
DM restored 7 at zero HP, owner blocked. Short rest with Hit Die retained
7 and long rest restored 45 on both peers. Logs/S04f-*.json. Visually
inspected S04f-c.png and S04f-h.png. Programmatic field input and button
callbacks. Stopped Play Mode, removed temporary scenario, confirmed default Idle.

## Limits and next step

This is session tracking. C-06-G2 still owns targets, healing, cures and
action costs. Standalone, latency, rejoin and offline scene remain unverified.
Next candidate is Fighter Indomitable uses and long-rest reset (S-F032/033)
with a live Fighter check. Keep reroll resolution separate. F-06 remains open.
Keep the party history audit paused.
