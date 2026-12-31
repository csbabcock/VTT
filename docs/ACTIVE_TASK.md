# Shared player animations · 3C equipped melee

2026-12-31 UTC · Local main fe85f3f. 3C presentation checks passed. Preserve staging and unrelated edits.
[Source audit](tasks/2026-12-30-animation-audit.md) records imports and coverage.
[Prior checkpoints](tasks/2026-12-30-checkpoints.md) include earlier equipment work.

## Protected scope

Keep all Assets/Animations/Base files, metadata, usages, events, blend trees, transitions,
approach and reversed return. Preserve equipment stowing, authoritative rules and network format.
No cleanup until replacements pass. Every player uses equipment and action context, never a name.

## Current state

3A/B unarmed overrides passed 711 EditMode tests before 3C. CombatGear.MeleeSet now
selects Melee, MeleeShield, Trident or TridentShield under Assets/Animations/Resources.
Shield sets retain the previous walk/run. EquipmentPresentation manages selection, turns,
block and grip. CombatGesture follows animated hands. OwnerNetworkAnimator and AttackMotion
use the first standing cut at 28% for swords/axes/hammers, 35% for the adapted Punch_Cross
trident thrust. Follow-through is visual only. No rules or wire changes.

Rapid replacement swings lost the first pending confirmed cue. Begin now delivers it
before resetting. Disable and despawn still clear pending feedback. Both 10 FPS cases
failed before the fix and passed afterward. Full EditMode suite passed 718/718.

MPPM host and client saw handaxe right, left and 180 turns return to idle. Probed
replicated gear and held flags on a temporary host-owned PlayerArmature. Both peers
showed stowed sword and shield on ThirdPerson, drawn MeleeShield and TridentShield,
then Unarmed with no rack. Inspected rendered sword cut and block poses. Sampled
100 phases per weapon against the shield disk using sword/trident centerlines and
axe/hammer vertices. No intersections detected. Earlier direct PlayAttack probes
covered hit, miss and trident. Default scenario restored, temporary asset removed.

## Resume

Next is 3D bow, then 3E casting. 3F still needs real combat requests, rejection,
client-owned swings, reconnect and live low-FPS network timing. Sampled clearance
does not cover all blends. Keep legacy override keys and defer cleanup.
