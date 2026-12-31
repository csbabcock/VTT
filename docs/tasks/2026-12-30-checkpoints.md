# Active task - Party inventory and spells

Read AGENTS.md and verify Git before editing. Preserve unrelated local settings and package edits.
See [Party runtime plan](../PARTY_RUNTIME_PLAN.md). The next check is a connected
join, edit, save and reconnect with Joan and Rowan before expanding the UI.
The Windows rehearsal remains open.

## Stowing and ground weapons

Equipped weapons stow outside encounters, draw on entry and stow again on exit.
Inventory > Drop > Drop one removes one supported weapon after the owner saves.
Actions > Use Object selects a ground model. Within 5 ft choose Put in inventory
or Hold. Hold switches weapons and leaves the previous one packed. The host
reserves each pickup while awaiting the save. An unconfirmed pickup remains
locked. Ground objects last only for the network session. Recover gear before
shutdown. This does not implement a per-turn object interaction budget.

Unity EditMode passed 708/708. Next, run host and two clients with disposable
copies of Rowan and Gideon. Inspect hip/back clipping, start and end combat,
drop a weapon, join late, race two pickups, check a full pack and reconnect.
Verify that only one inventory gained the original entry and the model vanished.

Apateon's five cantrips are still manual. The coverage file marks their rules
pending. The spellbook labels unsupported authored actions and the published
template corrects Ray of Enfeeblement to level 2. Existing saves are unchanged.

## Sword grip and casting checkpoint

The sword crossguard and edge axis now follow the forearm projected across
the grip during carry, guard and swings. Actions and Spells share nine Cast
buttons. Equipped weapon Target uses the same picker. Character selections
retain their existing authority checks. In-range clicks on solid scenery
play a local preview with a roll and effect. No slots, actions or HP change
for previews. There is no replicated damage to props or area damage yet.

Unity EditMode passed 701/701 including grip geometry, both tab layouts,
range and preview math. Next, visually inspect the sword on an animated rig
and check both tabs, targeting and cancellation on host and client. Verify
actor damage and slot use once per cast before adding networked scenery.

## Party template and catalog checkpoint

The local picker returned exactly five level-nine party files after retiring
four level-eight templates and archiving a local Joan save. Publishing the
runtime-loadable catalog produced 110 inventory stacks and 204 spell entries
across the five templates. Sheet edits preserve definition IDs. Equipped
tridents now fit the existing network gear mask. Unity EditMode passed 697/697.
Live replication, new catalog controls and migration of existing saves remain open.

## S-01o authored Potion of Healing presentation slice, 2026-12-29

Joan's authoritative `J-I013` Potion of Healing stack now uses a dedicated
healing-vial presentation. The existing owner-authoritative action still
checks action/turn/full-HP/quantity gates, consumes one stack entry and heals
`2d4 + 2`; offline/direct authority use remains unsupported.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer item verification remain open.

## S-01n authored Spare the Dying presentation slice, 2026-12-29

Joan's authoritative `J-S003` Spare the Dying row now uses a dedicated
stabilization halo presentation. The host-authoritative action still changes a
dying target to stable at 0 HP without healing, a slot or an attack roll.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01m authored healing presentation slice, 2026-12-29

Joan's authored Cure Wounds and Healing Word rows now use distinct healing
presentation assets: a restorative cross for Cure Wounds and a rose-gold word
sigil for Healing Word. The existing host-authoritative touch/bonus-action
rules, first-level healing dice and slot pools remain unchanged; upcasting and
additional healing riders remain unsupported.

Validation: the new props are covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01l authored Fire Bolt presentation slice, 2026-12-29

Joan's authoritative `J-A006` / `J-S005` Fire Bolt rows now use a named fiery
bolt projectile asset and the existing fire impact/trail presentation. The
host-authoritative cantrip remains a 120 ft Intelligence attack with
level-scaled fire damage; no additional spell rider is applied.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01k authored Ray of Frost presentation slice, 2026-12-29

Rowan's authoritative `R-A002` / `R-S001` Ray of Frost rows now use a
dedicated frost-ray projectile and impact presentation. The existing
host-authoritative cantrip remains a 60 ft Intelligence attack with
level-scaled cold damage; the speed-reduction rider and expiry remain
unsupported.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01j authored Chill Touch presentation slice, 2026-12-29

Joan's authoritative `J-A005` / `J-S007` Chill Touch rows now use a dedicated
spectral-hand projectile and impact presentation. The existing authored
host-authoritative cantrip remains a 120 ft attack with level-scaled `d8`
necrotic damage; the undead disadvantage and no-regain-HP riders remain
unsupported.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01i authored Inflict Wounds presentation slice, 2026-12-29

Joan's authoritative `J-S021` / `J-S041` Inflict Wounds rows now use a
dedicated necrotic claw impact presentation. The server-authoritative
first-level melee spell attack, 5 ft range, `3d10` necrotic damage and slot
use remain unchanged; upcasting and additional spell riders remain unsupported.

Validation: the new prop is covered by the existing renderable-geometry test;
full EditMode passed 691/691. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01h authored Guiding Bolt presentation slice, 2026-12-29

Joan's authoritative `J-S009` / `J-S039` rows and Rowan's `R-S029` row now
use a dedicated radiant-bolt impact presentation. The server-authoritative
first-level action, 120 ft range, `4d6` radiant damage, slot use and attack roll
remain unchanged; upcasting and the 2014 advantage-on-next-attack rider remain
unsupported.

Validation: full EditMode passed 691/691. The connected Editor is ready with
Play Mode stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01g authored Magic Missile presentation slice, 2026-12-29

Joan's authoritative `J-S042` Magic Missile row now uses a dedicated three-
missile force impact presentation. The server-authoritative first-level action,
single-creature targeting, slot consumption and exact `3d4 + 3` force damage
remain unchanged; upcasting and independent dart allocation remain unsupported.

Validation: full EditMode passed 691/691. The connected Editor is ready with
Play Mode stopped and current console errors/warnings at zero; real-target and
multiplayer spell verification remain open.

## S-01f authored Returning Trident asset slice, 2026-12-29

Rowan's authoritative `R-A001` / `R-I005` Returning Trident now has a dedicated
trident presentation and ordinary melee action path. The imported runtime sheet
keeps the actual trident equipped, the action retains `weapon:trident`, and host
resolution uses the PHB 1d6 piercing plus Strength profile at melee reach. The
trident mesh is distinct from swords, axes and hammers. The Returning Weapon +1
bonus, thrown 20/60 ft behavior, return-to-hand state and versatile 1d8 option
remain unsupported and are not silently applied.

Validation: CombatGear passed 23/23, authoritative attack tests passed 32/32,
party content authoring passed 6/6, and full EditMode passed 691/691. The
connected Editor is ready with Play Mode stopped and current console
errors/warnings at zero; real-target and multiplayer verification remain open.

## S-01e authored Warhammer asset slice, 2026-12-29

Joan's authoritative `J-A004` Warhammer row now has a dedicated equipped
weapon presentation and action path. Inventory equip validation recognizes the
Warhammer family, the character action retains the actual `weapon:warhammer`
identity, and host-authoritative resolution uses the existing PHB 1d8
bludgeoning plus Strength profile at melee reach. The new hammer prop keeps
the presented asset distinct from swords and axes. Versatile, ammunition,
mastery and other weapon riders remain unsupported.

Validation: CombatGear passed 21/21, authoritative attack tests passed 31/31,
and full EditMode passed 687/687. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero. Real-target/multiplayer
verification remains open.

## S-01d authored Light Crossbow asset slice, 2026-12-29

Joan's authoritative `J-A001` Crossbow, Light row now retains its actual
equipped weapon identity instead of falling through to the Shortbow definition.
The existing authored sheet/inventory path can equip it as `Light Crossbow`,
the action uses its 1d8 piercing and Dexterity profile, and the network host
validates the dedicated `weapon:light-crossbow` action at its 80 ft range.
Projectile presentation continues to use the existing ranged arrow effect;
crossbow-specific loading/ammunition and mastery riders remain unsupported.

Validation: CombatGear passed 19/19, authoritative attack tests passed 30/30,
and full EditMode passed 685/685. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero. Real-target/multiplayer
verification remains open.

## S-01c authored Ray of Frost slice, 2026-12-29

Ray of Frost is now a supported authored cantrip from Rowan's actual
`R-S001` spell row. The catalog assigns `spell.ray-of-frost`, Rowan's runtime
sheet carries that ID, and the spell card targets the existing ranged attack
path at 60 ft with an Intelligence attack and level-scaled cold damage
(`1d8`, `2d8` at level 5, and the shared cantrip progression thereafter).
The projectile uses the existing server-authoritative hit, damage, action,
range and replay validation. The 2014 speed-reduction rider is deliberately
not applied yet and remains visible as unsupported in the spell card.

Validation: the focused authoritative attack suite passed 29/29, party content
authoring passed 6/6, and full EditMode passed 683/683. The connected Editor is
ready with Play Mode stopped and current console errors/warnings at zero.
Potion of Healing remains network-authoritative only; direct/offline item use
and real-target/multiplayer verification remain open.

## S-01b authored Potion of Healing slice, 2026-12-29

Potion of Healing is now the first authored party item with a functional
runtime action. The importer assigns the stable `item.potion-of-healing` ID to
the six authoritative Potion of Healing rows, including source-only rows that
remain records rather than becoming available inventory. The inventory view
shows a `Use` control for the actual item; the host validates turn, action,
life-state, full-HP and quantity gates, rolls `2d4+2`, consumes exactly one
stack entry, saves the updated sheet through the existing owner-save path and
replicates the healing presentation. This is network-authoritative support;
offline/direct sheet authority and unsupported potion variants remain deferred.

Validation: PotionOfHealingRules passed 2/2, PartyContentAuthoring passed 6/6,
and full EditMode passed 682/682. The connected Editor is ready with Play Mode
stopped and current console errors/warnings at zero. The next open work remains
real-target/multiplayer verification for the supported authored actions and
explicitly unsupported spell/item riders.

## S-01a authoritative party content slice, 2026-12-28

Imported the five supplied level-9 fixtures into `Assets/Content/Authoring/`:
`apateon.asset`, `gideon.asset`, `joan.asset`, `rowan.asset`, `sergio.asset`, and
`PartyContentCatalog.asset`. The catalog contains all 664 source rows with stable
IDs for spells, items, attacks/weapons, features and traits; deferred, tracked,
unresolved, zero-quantity and duplicate rows retain their provenance and are not
silently granted as supported effects. Runtime conversion preserves authored IDs,
display records, exact release-target ability/HP/AC values, proficiencies and
loadout state. Fire Bolt, Chill Touch, Spare the Dying, Cure Wounds, Healing
Word, Magic Missile, Guiding Bolt and Inflict Wounds availability now use
authored action IDs;
equipped party weapon names resolve through the existing attack path. Feature and
trait rows appear in the Features tab with their disposition/source. Unsupported
spell and feature effects remain explicit records only.

The importer also emits `Party-*.json` bridges in `Assets/StreamingAssets/Characters`
so the existing character picker loads these authored sheets without touching the
four stale historical templates.

Validation: focused authored-content tests passed 6/6; the feature/rules tests
passed 71/71; ranged-authority tests passed 28/28; full EditMode passed 680/680.
Connected Editor compile and console status are clean. The authored party,
Healing Word, Magic Missile and Guiding Bolt checkpoints are pushed to
`origin/main`; this slice adds Inflict Wounds from Joan's J-S021/J-S041 source
rows. MainMenu-to-Playground live checks selected `Party-joan.json`; Joan loaded
at level 9 with the authored Magic Missile, Guiding Bolt and Inflict Wounds cards
visible and enabled, showing `3d4 + 3 force · 120 ft · 1 action`, `4d6 radiant ·
120 ft · 1 action · Attack +6` and `3d10 necrotic · 5 ft · 1 action · Attack +6`.
Deferred Cure Wounds rows still do not grant runtime actions. Current console
errors and warnings were both zero.
Joan's authored Chill Touch now appears as a cantrip card with level-scaled
necrotic ranged attack details and resolves through the same host-authoritative
attack boundary. Spare the Dying now uses the authoritative 0-HP death-state
transition to stabilize a dying ally at 0 HP, without a slot or attack roll.
The Chill Touch no-regain-HP and undead disadvantage riders remain explicitly
unsupported. Next concrete step is to exercise Fire Bolt, Chill Touch, Spare
the Dying, Cure Wounds, Healing Word, Magic Missile, Guiding Bolt and Inflict
Wounds against real targets, then verify the same authored loadouts across
peers.

## F-06 host address and crash recovery

The normal MainMenu Host flow was bound to loopback. Added a Host IP
choice with same-PC hosting as the default. The first Windows rehearsal
used the Wi-Fi IPv4 address on one PC. Five clients joined and all six
agreed on 69 HP after a DM adjustment. After terminating one client,
the replacement could not rejoin over UDP within 42 seconds.

Unity Transport WebSockets now serve both same-PC and network sessions.
The host binds the selected address only. With matching Windows builds
the disconnected actor 4 returned as 9 with 69 HP. All six processes
then saw the owner change to 68 HP and four other players still at 76.
660/660 EditMode passed. Play Mode menu reviewed. Two Windows build
warnings as before. Logs/Lan28 contains results, menu and player logs.
The disposable Windows driver invoked the Host menu callback and client
launcher. Removed drivers, private builds and seats. All 13 original
save files and seven unrelated edits matched initial hashes.

Next run the F-06 encounter on separate PCs with matching builds.
Choose the DM's shared-network IPv4 address in Host IP and enter that
address on each Join screen. Default port is TCP 7777. Test turn
advancement, resources and occupied-square recovery across machines.

## Animation polish paused by user

Keep this checkpoint as the baseline. The user plans to import specific
frames before further animation work. Leave animation polish paused until
requested. The follow-up checks below apply when that work resumes.

## Forearm guard and sword wind-up, 2026-12-28

User requested a closer shield and stronger body movement, with Solasta
as a visual reference. CombatPropMesh now has an offset handgrip and
forearm strap. CombatGesture places the shield along the forearm in
both EquipmentPresentation and attacks. Manual and targeted swords
share the high backswing, shoulder turn and diagonal cut. Other weapon
and cast gestures layer a torso turn above the existing leg animation.
No edits to clips, locomotion, gameplay or networking in this iteration.

Unity 6000.7.0a6 passed 658/658 EditMode tests. Play Mode prefab renders
sampled the cut from both sides, manual sword, axe, bow, staff, wand
Fire Bolt and healing. The first cut missed the centerline and the
crossguard caught the rim on recovery. Retuned the sweep. At 22/63
the blade tip was 3.5 cm off center and 1.66 m forward. No sword mesh
vertices inside the sampled shield disc in 63 frames. Logs/Guard28
holds test results, poses and frame sheets. Removed capture drivers.
When resumed, validate against moving opponents in a new multiplayer build.
The Windows logs below predate these presentation changes.

## Melee damage flash verified locally, 2026-12-28

The server still resolves melee damage during the attack request. The
swing now carries whether current HP fell. AttackAnimationFeedback shows
the red overlay with the popup and sparks on the first local frame at
or past 35% of Strike. HP replication no longer triggers a second flash.
NetworkCharacterIdentity sends a server-only presentation RPC for other
HP losses. Use matching builds on all peers because the swing RPC changed.

654/654 EditMode passed. Windows x64 Release and one-PC DM plus two
clients passed. Punch 6 and sword 12 each produced one flash with zero
frames between contact and flash on all peers. Both returned to guard.
Repeat attack rejected with no flash. Manual -1 HP flashed once. Evidence
in Logs/CombatFlash28. Private test player and drivers removed. Seven
local edits and 13 save files matched their initial hashes. Unity's
untracked Assets/_Recovery scene was left intact. Separate-PC checks remain open.

## Combat motion pass complete locally after d8c550f3, 2026-12-28

The user found the old combat clips rigid. Replaced only Ready, Strike and
Recoil in Assets/Animations/Combat. The editable humanoid clips retain
their GUIDs, lengths and 35% strike cue. The controller, exploration,
movement, run in and reversed return, prefab and old FBXs are unchanged.
No rule, targeting, inventory, camera, grid or network authority changes.

On PlayerArmature the punch now loads the rear leg and transfers the hips
about 18 cm forward. Knuckle reach went from 53 to 91 cm. Initial root
extraction slid the feet. Baking body motion into the pose and recalculating
foot targets fixed it. AttackMotion sets visual spacing to 1.06 m unarmed
and 1.53 m sword against a 25 cm radius target. No run is needed if already
in reach. CombatGesture reads AttackMotionPresentation's observed strike
phase. The blade returns outside the target. EquipmentPresentation shares
grip poses, and HitDirection redirects upper body recoil on each observer.
OwnerNetworkAnimator still owns triggering. A stale remote yaw sample caused
a 90 degree snap. The skeleton now holds and releases its facing during
interpolation. The final DM sample stayed within 6 degrees of the sword turn.

652/652 EditMode passed. Windows x64 Release succeeded with the existing
mesh and TMP warnings. Logs/CombatMotion28 contains EditMode.json, bin,
warnings.txt and Windows peer logs, bone samples and timings. Hidden window
framebuffer captures were blank and culled the rig. Rendering the game
cameras into textures fixed the rehearsal. On one PC the DM and two
in-memory STR 20 fighters on adjacent squares agreed on the punch for 6
and sword hit for 10, ending at 66/70 HP. Both recovered with no measured
root drift. Also observed a miss on the preceding pass. No player exceptions.
Restored 20 build changes and verified all seven unrelated edits and all
13 save and reconnect files unchanged. Removed test drivers and private players.

Reviewed full and half speed from multiple angles. Sampled the manual axe,
bow draw, wand and staff, healing and Fire Bolt gestures in Play Mode.
Separate-PC latency and live spell/projectile checks with this pass remain
open. The early damage flash was addressed in the follow-up above. Next
repeat side-on and diagonal attacks with a separate-PC observer. Leave
party variants paused and do not push without a request.

## Combat-only animation replacement (baseline after 5251a26)

User priority is replacing the manually imported combat motions only.
ThirdPerson.controller has just three motion substitutions. Ready.anim,
Strike.anim and Recoil.anim are editable humanoid clips, keyed from the
original standing rig reference with new guard, punch and flinch curves.
The old FBXs remain available but are no longer used by gameplay.
Preserve all original movement clips, transition logic, run approach and
reversed return. CombatGesture gives the sword a separate shoulder-relative
sweep synchronized with the 35% impact frame. Keep unrelated tasks paused.

649 EditMode tests passed. Checked front and side poses on PlayerArmature.
Windows Release x64 succeeded with the two existing warnings. One-PC DM
and two clients completed a 7-damage sword attack and a zero-damage unarmed
hit, both returning to their squares. No exceptions or errors in three logs.
Test characters, keys and temporary preview script removed. Seven local
settings and package edits unchanged. Next check a positive-damage punch
and recoil from multiple angles, including a separate-PC observer.

## Next Turn during flight (pushed 5251a26)

649 EditMode tests passed. Host queues a single Next Turn while projectiles
are pending, then advances after server damage resolution. Clear, reroll or
removal of the active actor cancels that request. Windows Release x64 built
with two existing warnings. On one PC the DM clicked Next Turn during a
wizard's Fire Bolt. Guard had 1 HP in flight, took 14 damage, began its turn
at 0 HP and could roll a death save once. Both DM and guard saw two failures
after the roll. No exceptions or errors in three logs. Test saves and keys
removed. Seven unrelated settings/package edits verified unchanged.

Next animation gap observed in that rehearsal: unconscious guard still
standing with gear drawn. Test visual collapse, stable/downed state and
revival without moving the network root or breaking picking. Separate-PC
timing and disconnect during long flights remain open. Keep variants paused.

## Moving targets and timed damage (pushed 0c71fa5)

647 EditMode tests passed. Server rolls and spends the action at acceptance.
The target queues ranged hits in arrival order. Damage uses current defenses
at impact and the shooter receives the result then. Disconnect settles incoming
damage into the reconnect snapshot. DM enemy reset discards pending damage.
Melee stays immediate. Confirmed hits track target motion, misses stay fixed.

Windows Release x64, same two build warnings. DM plus two local clients,
AC 10 test guard. Captured 68 HP during Fire Bolt windup and 51 HP on
17-damage impact. No errors in three logs. In a separate rendered Unity
preview moved both targets during flight. Arrow anchored 1.18 m above the
new root and scorch 9 mm above the new ground position. Temporary saves,
keys and preview script removed. Seven local settings/package edits preserved.

Next verify moving targets and disconnect during travel on separate PCs.
Test DM advancing turns during long flights. Keep party variants paused.

## Projectile release and impacts (pushed 319a4ca)

644 EditMode tests passed. Windows Release x64 built with the same two
warnings. Shortbow and Wizard Fire Bolt reuse the existing authoritative
attack rules. HP resolves on server acceptance, with visual impact on arrival.
The gesture supplies a release point on the bow arrow, wand, staff or hand.
A late observer without a gesture uses the original fallback. Misses seek
ground beyond the target. Landed arrows and cooling ground marks expire
after eight seconds. Hand bone alignment, shield handle, bow and blade
details share the existing procedural equipment and inventory toggles.

Rendered hit and miss previews and verified cleanup. Final Windows rehearsal
on one PC with DM and two temporary clients used an AC 10 guard. Wizard
Fire Bolt hit for 13 and shortbow for 7 (68 to 55 to 48 HP). DM saw scorch,
fade and embedded arrow. No exceptions or errors in three logs. Test saves,
seat keys and preview script removed. Seven unrelated edits preserved.

Next verify cross-PC timing and moving targets, especially staff casts.
Residue uses floor colliders and attached arrows follow the actor root.
Scenery is not a damageable participant. Party variants remain paused.

## Equipped gear and gesture effects (pushed 7f04f0c)

643 EditMode tests passed. Windows x64 Release succeeded with two existing
warnings (mesh pre-baking and TMP pragma). All peers need the updated build
because NetworkCharacterIdentity now replicates a visible gear mask.
One equipped weapon plus shield and focus. CombatGear resolves supported
families. EquipmentPresentation overlays the humanoid after locomotion and
yields to CombatGesture. GestureEffects adds blade trails and casting sparks.
Manual weapon rolls are still local. Only existing targeted rules apply.

Rendered five PlayerArmature instances with sword/shield, axe, bow, wand
and staff at idle, walk, run, gesture and recovery. Windows DM plus two
clients on one PC saw separate guard and mage gear, including late join.
DM unequip and re-equip replicated. Longsword hit for 7 and shortbow hit
for 6, both returned to carry poses. No runtime errors in three logs.
Temporary characters, seat keys and preview script removed.

Next check Fire Bolt and Cure Wounds with stowed focus on separate PCs,
then refine transitions between carried and attack poses. Family models
share geometry. Non-equipped inventory is not rendered. Verify mixed gear
from other angles, including a shield with a bow. Keep party variants paused.

## Standalone Windows follow-up (pushed de25a01)

637 EditMode tests passed. Release x64 on one PC, 1600x900 DM and
1024x768 player through the normal menus. DM encounter start no longer
opens a blank character sheet. Roster selection opens the correct sheet.
The compact turn notice stacks below vitals and stays clear of the sheet.
World nameplates can still sit behind the HUD.

Reproduced a changed spawn square on reconnect. The host now remembers
the last position during the same encounter and checks placement before
restoring it. Ending combat clears the positions. Retested by moving the
mage away from spawn, applying 5 damage, closing the player and rejoining.
The DM saw the roster empty then return with the mage on the same square,
45/50 HP and active turn. No runtime errors in the rehearsal logs.
This single-player encounter does not verify turn order or spent actions
with other players. Next test on separate PCs with another actor occupying
the original square and verify movement and action budgets after rejoin.

## Rendered Windows rehearsal on one PC (local after 783e1c9)

DM and two clients at 1280x720, test copies of Joan (Wizard) and Gideon.
Three rounds with Scout and Guard using desktop clicks for targeting and a
temporary driver for setup, DM actions and repeat requests. After switching
windows PlayerInputs reapplied exploration lock. The HUD now shares its policy
through CursorPolicyLocator and applies it on focus gain. Shoulder-relative
shield reach follows the lunge. Moved notices beside the sheet while open.
Short automated Tab presses sometimes missed after a window switch. The
pointer stayed free after the fix. Esc cancelled without spending an action.

Matched across all three: Scout 80 to 72 by arrow then 62 by Fire Bolt.
Guard 80 to 75 by longsword. DM lowered Joan to 35, Cure Wounds restored 5
and used one slot. After three rounds DM set Scout to 1. Fire Bolt defeated
it and the turn skipped it. Reset restored both enemies to 80, ended combat
and retained Joan at 40 and Gideon's spent slot. Logs/DesktopRound28 has
the samples, screenshots and 633/633 passing EditMode results. Initial full
build succeeded. Fixes retested by rebuilding GameCore with the Unity player
response file for all three instances. Removed temporary driver/build and
test saves. Restored 20 build-generated changes, verified seven local hashes.
URP warned about stripped depth of field and Panini passes, no gameplay
exceptions. Clean Editor console after tests.

Next: clean matching Windows builds on separate PCs. Verify keyboard focus,
LAN latency, reconnect, and other screen sizes. Cover and long range remain
open. Keep party variants paused.

## Shortbow, grips and Fire Bolt (local work after 783e1c9)

Equip one Shortbow or Longsword via inventory. Actions > Target uses the equipped
weapon, defaulting to unarmed. Manual Roll remains local. Shortbow uses 80 ft
normal range. Wizard Spells > Fire Bolt uses 120 ft, INT and level-scaled d10s.
Assumes a single-class Wizard knows this cantrip. No slot cost. Recorded notes
alone grant nothing. Party variants remain paused. Existing saves with both
weapons marked equipped must uncheck one before saving edits.

Shared TargetingSession skips approach for ranged. NetworkCharacterIdentity
checks host range, equipment/class, ownership and shared action. Damage resolves
on host immediately. ProjectileFlight samples server time and snapshots endpoints
for visual travel and popup timing. Use matching builds. No collision, cover,
ammo, disadvantage or long-range automation. Grip uses middle knuckle when
available. Added draw recovery, axe windup and shield forearm placement.

623 EditMode passed after bow and again after grips. Final 627/627 passed
(Logs/BoltTests.json). Inspected 26 grip frames and 32 staged flight frames.
Local MPPM DM and temporary Wizard copy, 35 ft: bow hit 120 to 114, no movement,
both saw arrow at z 6.16/6.20 within 3 ms of server time. Second rehearsal via
UI Toolkit submit and projected torso confirmation: Fire Bolt 120 to 105 on both,
then encounter shortbow miss and repeat spell rejected ActionAlreadyUsed.
Logs/BowSample0/1.txt and FireSample0/1.txt. Known host CloneEditorRunNode
startup assertion, client console clean. Removed test save, probes and scenario.

Next, check real desktop pointer, WAN/LAN timing, cover and ranged eligibility
on matching Windows players. Recheck HUD focus before actual group rehearsal.

## Earlier combat visuals at 783e1c9 plus local work

Original faceted sword, axe, bow/arrow, wand, staff and shield in CombatPropMesh.
CombatGesture follows humanoid hands and adds a two-bone reach for manual rolls
and casting. CombatEffect adds contact sparks, slash and rising healing ring.
OwnerNetworkAnimator and NetworkCharacterIdentity.Spells send presentation
choices from the server. Use matching builds for the changed RPCs. No changes
to attack eligibility, damage, inventory persistence or turn resolution.
Equipped Wand takes precedence over Staff/Quarterstaff. Shield is cosmetic.
Sheet Shortbow, Longsword and new Battleaxe Roll animate locally without a
target or network damage. Only Longsword and Unarmed Strike have Target combat.

621/621 EditMode passed (Logs/CombatArtTests.json), including Battleaxe stats
and submission. Sampled five humanoid poses over 26 frames in Play Mode.
Temporary local MPPM DM + Gideon: both saw wand, shield and healing 56 to 61,
longsword slash 80 to 64 on guard, unarmed miss without impact, unequipped
strike with shield and sparks 64 to 59. Logs/ArtSample0.txt and ArtSample1.txt.
First clone launch stalled. Restarted scenario, one known CloneEditorRunNode
assertion. Removed scenario and temporary save. Default Idle restored.

Next, check real-time gestures, trail timing, grip alignment and the new
Battleaxe row in matching Windows players. Aimed ranged combat remains open.
Use the existing TargetingSession without melee approach for that work.
Separate-PC focus and LAN validation still pending.

## Character sheet integration

Merged UI 25960ec with main 9ce1881 on codex/integrate-character-sheet-ui.
The shared sheet inventory now drives loot, quick controls, Manage and equipped
attack stats. Keep the main limits of 32 distinct stacks, 48 characters per name
and 999 per stack. Other equipped gear is for manual adjudication.

Unity 6000.7.0a6 compiled and passed 613/613 EditMode tests. Play Mode checks
covered Main Menu and temporary Actions, Inventory and Spells previews. A style
refresh recreated the temporary preview, which was rebound and checked again.
### Merged rehearsal at ff08a32

Ran a headless Windows DM and five standalone clients on one machine using
temporary character copies. All six agreed on encounter state, HP and slots.
Player attempts to change another character's HP, toggle or start combat and
end another player's turn had no effect. The DM advanced turns and adjusted HP.
Sergio's equipped Longsword dealt 7 damage to Gideon. Gideon's Cure Wounds
restored 5 HP to Sergio and spent one slot. Off-turn and repeat casts failed.
After separate client restarts both returned at 69 HP with new actor IDs.
Gideon retained the spent slot and Sergio retained the equipped sword and torch.

The first loot attempt had one player outside range. In a fresh session two
in-range requests were issued 13 ms apart. Gideon received one
torch and Sergio saw Transfer pending. Both retries reported Already empty.
Reloading both saves confirmed exactly one torch. The temporary driver retried
one command after a file sharing error. Removed the driver and test saves.
The clean project then passed 613/613 EditMode tests.

## Rendered Windows check at 783e1c9 plus local presenter fix

1280x720 desktop clicks, temporary copies. Spells > Ally exposed Sergio,
58 to 64 HP, one slot and action spent on all three peers. Actions > Longsword
left the sheet covering the cancel hint and miss result. InGameUIPresenter
now closes the player sheet on valid encounter attack targeting. Preserve
DM inspection and exploration cursor behavior. Turn banner can still be
partly covered while browsing. Party variants remain paused.

Retested using the player compiler response file and updated GameCore.dll
in a disposable copy of the earlier probe build. One rendered player,
headless DM and two others. Right-click cancelled, Tab reopened Actions.
Target exposed Apateon on the right. Torso click produced a readable critical
hit for 9. All four agreed on 50 HP and spent action. Logs/desk2823/aim.png,
view.png and tests.json (613/613 EditMode passed). Removed temporary build
and seven test saves. No probe in Assets.

Next, check focus switching on separate machines. With three rendered windows
on one desktop the cursor sometimes recentered and a tab attempt moved Sergio.
One rendered client worked. Verify Esc with physical input and repeat on a
clean full player build before group play.

Headless checks exercise network requests and persistence only. Earlier
rehearsals below predate this merge.

## Standalone desktop targeting and party placement

Playground had one spawn marker for five players. It now has five ordered
markers on adjacent grid squares. NetworkPlayerSpawner checks live player
positions before choosing a marker. When all are occupied the previous
round-robin fallback still applies. Scene root sibling indices were all zero
in the Windows build. PlayerSpawnPoint uses serialized order instead.

Windows build_073528e78748, one rendered caster, four headless peers and
a headless DM on loopback. No manual movement. Desktop clicks on Spells,
Ally and Sergio in the 1280 by 800 player healed 66 to 71. All six agreed
on HP, one slot and one action spent. Sergio rejoined on the vacant square
at 71 HP. The desktop click test supersedes the earlier Editor input gap.
The caster's left controls can overlap a nameplate. The brief popup was
not captured in this standalone run. See Logs/PointerCheck.txt.
Unity MPPM had unreliable input edges. Standalone clicks worked without
carousel changes. Removed the test driver and temporary saves.
497/497 EditMode passed (Logs/PointerCheck-tests.json). EditMode skipped
normal callbacks and SendMessage asserted. The test invokes the marker
callbacks directly. Restored and hash-checked 20 build-generated changes.

Next, repeat the disconnect procedure on separate PCs with LAN transport.
All six rendered views and actual party play remain open.

## Rendered ally targeting — 2026-12-27

F-06 and synchronized feedback pushed at f293137. InGameUIPresenter.Interaction
now closes the sheet when aiming Cure Wounds in encounters. The Spells tab
previously covered Sergio at one cell right of Gideon. Exploration keeps
the sheet open for cursor control. Tab reopens it after a cast or cancel.

495/495 EditMode passed (Logs/HudCheck-tests.json). MPPM host and two clients
agreed on 66 to 74 HP, one slot and action spent. Inspected HudAim.png
and HudHeal.png in Logs. Used UI Toolkit submit events then confirmed a
projected torso point in TargetingSession after testing the UI input gate.
Injected button edges were unreliable in the unfocused clone. Desktop input was verified later in the standalone build. Reopened the sheet and cancelled on the
next turn without spending the action. Restarted a stalled clone scenario.
Removed HudCheck and restored default Idle.

## Six-instance checkpoint — 2026-12-27

User requested six users, permissions, torch contention, disconnect recovery
and blocker fixes with retesting. See [run and recovery steps](2026-12-27-f06-local.md).
One local Windows DM plus five standalone clients passed. Rechecked after
a client crash, clean client restart and duplicate join. Gideon retained
67 HP, one spent slot and one torch. All six agreed on the next heal.

NetworkCharacterIdentity and NetworkEncounterSession restore combat state
via LocalReconnectKey and ReconnectLedger. EntityCombatOverlay skips missing
graphics and GraphicsSettings includes the silhouette shader. A larger UDP
queue failed. NetworkSessionLauncher uses WebSockets on loopback. Match builds.
No party fixture expansion. No six-person UI or separate-PC result.

495/495 EditMode passed after removing the driver (Logs/F06-tests.json).
Logs/F06-local.txt contains final peer observations. Unity stopped, default
Idle. Temporary data removed and 20 pre-build asset hashes verified.

**Next action.** Verify crash recovery on separate PCs with the configured
LAN transport before release. Keep the host alive and use the same save.
Check visual readability on all screens. G-03 and the six release gates remain open.

## Cure Wounds and three-peer rehearsal, 2026-12-27

NetworkCharacterIdentity.Spells.cs sends PresentHealingRpc on the confirmed
recipient after applying state. CombatTextPopup shares placement, fade and
cleanup with melee. The owner result remains separate. CombatTextPopupTests
and AuthoritativeAttackBoundaryTests cover placement and server permission.

493/493 EditMode passed (Logs/V03-tests.json). Run
`unity command test run --mode editor --async-tests true --project-path "$PWD"`
then poll `unity command test status --json --project-path "$PWD"`.

Local DM, Gideon and Sergio using in-memory sheets and Pipeline requests,
not pointer input. Full HP rejected. Sergio 74 to 76, one +2 HP on each
peer, one slot and action spent. DM reduced HP to 66. Repeat rejected
without another popup or cost. Turn 5 melee missed on all three. Next
Gideon turn healed 66 to 76, one +10 HP per peer, two total slots spent.
Destroyed the recipient popup early. All peers advanced to turn 5.
Logs/HealLive.txt and Logs/HealView.png. Open sheet overlapped the HP suffix.
Remote non-owner MaxHitPoints returned 1 without sheet data. DM and owner
reported 76. Current HP agreed. Check for visible impact during F-06.

MPPM initially stalled at Launching. Restarted and waited for both clients
to report Application.isPlaying. Clone HTTP is disabled by design. Used
the package Pipeline protocol for clone commands. Two startup assertions.
Removed HealCheck and restored default Idle. No six-user result yet.

## Earlier checkpoints

## S-04a combat resources


Updated 2026-12-18. Implementation base fc9a195.
Prior slice passed 429/429 EditMode and local host/client checks.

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

## S-04f Lay on Hands checkpoint (2026-12-26, base aa6a8e8)

FeatureUseRules and CharacterCombatStateNetwork add a sixth session counter.
Single-class Paladins have five points per level. The sheet sends an amount
through both authority adapters. The host rejects invalid amounts, off-turn
owner requests and owner refunds. DM corrections use the same bounds.
Short rests retain expenditure and long rests clear it. Use matching builds
because the RPC and network payload changed. No target or healing effect.

New laptop has Unity CLI 1.4.0 and pinned 6000.7.0a6. Hub lists VTT.
Pipeline 1.0.1 was missing from the local cache. Reinstalling the pinned
version restored the connection. After warning fixes, compilation succeeded,
Console showed zero errors and warnings, and 479/479 EditMode tests passed
(Logs/S04f-tests.json). Local multiplayer verified in Playground with Gideon and a DM host.
Both sheets showed 40 -> 9 after spending 31, rejected a further 10
(disabled button and direct owner request), then showed 16 after a DM
refund of 7. Short rest kept 16, long rest restored 40. Spending left
76 HP unchanged. Owner spend was disabled and rejected at zero HP and
on enemy turn 4. On Gideon's turn (actor 3), spending 10 left both at 30.
Inspected Logs/S04f-c.png and Logs/S04f-h.png. Both sheet tabs agreed.

The first scenario stalled with a pre-existing clone in Edit Mode. Stop
and restart brought both to six MainMenu roots. Unity MPPM logged one
CloneEditorRunNode assertion during startup (04:17:55 UTC), with no
subsequent game errors. Returned to default Idle and removed S04fCheck.

## S-04g Bard and Fighter multiplayer verification (2026-12-27)

Local Playground DM host plus two simultaneous Editor clients, Apateon
(Bard 8) and Sergio (Fighter 8). All three agreed on expenditure at every
sample in Logs/S04g-checks.txt. Both tabs reflected corrections. Bardic
Inspiration capped at four, Second Wind and Action Surge at one each.
Duplicate, wrong-class, unauthorized refund and cross-owner requests did
not change balances. DM refunds worked, including off-turn Action Surge.
Short rests restored only the resting character's pools. An encounter
blocked a short rest. Spending worked on turn and failed off turn and at
zero HP. Both long rests restored all three spent pools. No HP effects.

First long-rest check missed Action Surge because the tab was hidden.
Reopened sheets, confirmed all three spent and repeated successfully.
Two Unity MPPM CloneEditorRunNode startup assertions on host, one per
clone. Both clients had zero console errors and warnings. No gameplay
exceptions. Stopped Play Mode, restored default Idle, deleted S04gCheck.

## I-01/I-02 carried stacks verified (2026-12-27)

User direction: prioritize one end-to-end example per major system, verify it
and move on. Keep class and ancestry variants in the backlog. Party audit paused.

Inventory uses ItemStack on DnD5eCharacterData and the existing SheetEditData
validation, host conflict check and owner save. Overview shows quantities.
Inventory supports named stacks and +/- for the player or DM. Names match
case-insensitively, up to 32 stacks and 999 per stack. No unique equipment,
transfer, currency or mechanical effects yet.

480/480 EditMode passed (Logs/I01-tests.json). Temporary Sergio copy in local
Playground: player added three torches, DM removed one. Both panels and
a fresh JSON load agreed on two. Inspected Logs/Pack1.png. MPPM repeated
its CloneEditorRunNode startup assertion. Removed temporary scenario and
test character. Default Idle restored.

## I-03/C-01/C-02 one-handed longsword verified (2026-12-27)

Carried Longsword stacks support Equip and Unequip via the existing sheet save.
The last copy leaving inventory removes the equipped weapon. Actions uses the
equipped weapon or an unarmed strike. Manual Rolls remain separate. The host
matches the requested attack to its sheet and rolls weapon dice on a hit.

481/481 EditMode tests passed (Logs/C02-tests.json). Local DM and temporary
Sergio client agreed on equipped status. Reloaded the owner save. Triggered the
Actions button and supplied the adjacent Practice Guard to the targeting
controller through Pipeline. Critical hit for 14, 40 to 26 HP on both peers.
Second button press did not start targeting. Direct repeat returned
ActionAlreadyUsed and HP stayed 26. Logs/C02-inventory.png and C02-hit.png.
No manual pointer selection test. Existing animation, no visible sword model.
One known MPPM CloneEditorRunNode startup assertion. Default Idle restored,
temporary player file and scenario removed.

## C-05 Cure Wounds verified (2026-12-27)

Checkpoint 07435e0 pushed to main before spell work. CureWoundsRules assumes
a single-class Paladin with Cure Wounds prepared. Owner casts on self at level 1
from Spells. NetworkCharacterIdentity validates on the host and shares the
attack action budget. FeatureUses tracks level 1 slots in session state.
Use matching builds for the appended network byte. Other targets, preparation,
other classes and offline casting are deferred.

483/483 EditMode passed (Logs/C05-tests.json). Local Playground DM and Gideon:
full HP blocked, 56 to 65 HP on his turn, four slots to three and action spent.
Direct second request unchanged. Long rest restored 76 HP and four slots.
Logs/C05-live.txt and C05-cast.png. One known Unity CloneEditorRunNode
assertion at launch. Scenario removed and default Idle restored.

## Shared selection and one chest verified

The HUD owns one TargetingSession. Actor and world resolvers share screen
picking and highlighting. Actions own eligibility and host validation.
Use the actor path for future ranged attacks. Only melee approaches.
See ARCHITECTURE_STANDARDS.md before adding another interaction.

Unity MPPM host and two players, via HUD callbacks and projected screen points:
Actions > Use Object > Supply chest > Take Torch. Host rejected a distant
request, accepted one nearby transfer and rejected a repeat. Reloaded
inventory had one torch. A late joiner saw Empty. Chest resets per session.
An uncertain save blocks a second grant pending DM reconciliation.

Gideon spent one slot healing Sergio from 56 to 67. Overlapping actors
can select the nearer one (Sergio took a melee hit intended for the guard).
With a clear target the guard went from 40 to 35. Two CloneEditorRunNode
assertions on host startup. Both clients clean. Restored Idle and MainMenu.
After HUD cancellation and click blocking cleanup, 489/489 EditMode tests
passed including replacement of an active selection (Logs/O01-tests.json).

## V-01/V-02 representative melee cue verified

Host resolves attack, replies to owner, then publishes a server-only swing
through the existing animator adapter. Each observer presents one impact.
Missing attack triggers use the existing motion timeout. No presentation
callback owns turn progression or damage. 491/491 EditMode tests passed.

Unity MPPM host and one player recorded motion and one 5 damage popup
on both peers. With the player animator disabled, a missing remote popup
exposed a dropped impact. After the fix, both saw one 5, the guard went
from 40 to 35, the action was spent, and host advanced turn 4 to 5 on both.
Scenario removed, default Idle restored. Other weapons and latency untested.

## Gideon sword and shield

Gideon Alexandros uses Assets/Animations/Resources/Gideon.overrideController with a drawn sword and shield. EquipmentPresentation selects the set from NetworkCharacterIdentity and follows the animated hands. ThirdPerson contains the extra action states. Misses with a known source show Block, and death uses Dead only. Strike stays unchanged.
Unity preview on PlayerArmature verified all 11 Humanoid clips, action returns, the unchanged strike and controller restoration. Next check hand alignment and observer playback in a connected encounter.

# Gideon sword and shield

2026-12-30 · Local changes on main at fe85f3f. Connected verification pending.
This is the latest local implementation checkpoint. Resume only when requested.
Preserve unrelated package, settings and animation changes.

## Expected behavior

Gideon Alexandros draws sword and shield in combat. Both follow the animated hands.
A miss with a known source shows Block. Death uses Dead only. Strike stays unchanged.

## Where to look

- Assets/Scripts/Networking/Runtime/NetworkCharacterIdentity.cs selects the set.
- Assets/Scripts/Combat/Feedback/EquipmentPresentation.cs loads Assets/Animations/Resources/Gideon.overrideController.
- Assets/Animations/ThirdPerson.controller and Assets/Scripts/Combat/Feedback/{CombatGesture,HitAnimationFeedback}.cs handle action playback.

## Evidence and next check

The prior handoff reports a PlayerArmature preview covering 11 Humanoid clips,
returns, unchanged strike and controller restoration. No report path was recorded.
Recheck the current diff before relying on that preview.

Next, observe Gideon in the same encounter on owner and observer. Compare grip and
shield alignment at idle, strike and recovery, then check a known-source miss and
death on both peers. Record any divergent pose and timing before adjusting clips.

## Other open work

[Earlier checkpoints](2026-12-30-checkpoints.md) include “Stowing and ground weapons”
(two-client pickup race) and “Party inventory and spells” (Joan and Rowan save/rejoin).
See the [party plan](../PARTY_RUNTIME_PLAN.md) or [roadmap](../ROADMAP.md) when switching tasks.
Separate-PC rehearsal remains open. Search history by heading only as needed.
