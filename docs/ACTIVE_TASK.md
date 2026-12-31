# Shared player animations · 3E casting

2026-12-31 UTC · Local main 858e1ba. Phase 3E unstaged. Preserve unrelated staging.
[Import audit](tasks/2026-12-30-animation-audit.md) and
[earlier checkpoints](tasks/2026-12-30-checkpoints.md).

## Protected scope

Preserve Base assets and usage, transitions, approach, reversed return, sword/shield
walk and run, legacy keys and assets. No cleanup yet. Every PlayerArmature uses
equipment and action. Preserve rules, authority and RPC format.

## Verified

3C adf4bbb and 3D 858e1ba pushed. Host and observer checked melee presentation,
gear and stowing. Bow uses U2 Bow_Notch and Bow_Shoot with the projectile clock.
Crossbows retain fallback. Prior PlayMode checks used controlled shot timing.

3E adds two Universal Library 1 sequences to ThirdPerson. CombatGesture mirrors
Spell_Simple for a right-hand focus or free casting hand with shield. Empty hands use
Spell_Double with explicit exit before the loop repeats. Projectile release remains
0.609 s. EquipmentPresentation stows weapons while casting. Potion uses the previous
gesture. Instant spell results retain original timing. No RPC or rule changes.

732/732 EditMode passed including five cast tests. Inspected controlled PlayMode
frames for empty hands, wand, staff and sword/shield. Fixed disappearing sword and
early gesture end on slow first frames. Real-time self-cast showed Enter, Shoot,
Exit and Idle with gesture disabled at 1.051 s. Editor stopped.

## Resume

3F multiplayer remains. Verify real accepted and rejected requests, client ownership,
bow and spell replication, interruption, reconnect, gear changes and low FPS.
