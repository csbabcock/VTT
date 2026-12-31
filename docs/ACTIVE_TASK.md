# Shared player animations · 3D bow

2026-12-31 UTC · Local main. 3C pushed as adf4bbb. Preserve unrelated staging.
[Import audit](tasks/2026-12-30-animation-audit.md) and
[earlier checkpoints](tasks/2026-12-30-checkpoints.md).

## Protected scope

Keep Assets/Animations/Base, its usages, events, transitions, approach and reversed
return. Keep sword/shield walk and run, legacy keys and assets. No cleanup yet.
Every PlayerArmature selects by equipment and action. Preserve authority and RPC format.

## Verified

3C passed 718 EditMode tests. Rapid replacement swings deliver each pending confirmed
cue once. MPPM host and observer verified handaxe turns, switching, stowing and empty
gear. Sampled shield clearance and earlier PlayAttack probes covered hit, miss and thrust.

3D uses Universal Library 2 Bow_Notch through halfway, then Bow_Shoot and recovery.
For approved shortbow and longbow actions the existing projectile focus field carries
CombatProp.Bow. Crossbows and other weapons retain the previous fallback. CombatGesture
follows both hands, rotates the visual skeleton and releases to ProjectileFlight at
the existing 0.609 s cue. Full EditMode suite passed 727/727 including draw offsets
0, 0.32 and 0.605 s. Inspected eight PlayMode frames on a temporary PlayerArmature
with a controlled ProjectileFlight clock and a target ten metres ahead. Adjusted
string return speed and rechecked the same frames. Editor stopped.

## Resume

Next 3E casting, then 3F multiplayer verification. Bow still needs host/client
observation, especially client-owned attacks, interruptions and low FPS. Verify
actual accepted and rejected requests, reconnect and equipment changes in flight.
