# Shared player animations · 3F multiplayer verification

2026-12-31 · main 94dd06c (3E pushed). 3F is local. Preserve unrelated staging.
[Import audit](tasks/2026-12-30-animation-audit.md) and
[earlier checkpoints](tasks/2026-12-30-checkpoints.md).

## Protected scope

Keep Base assets and usages, approach, reversed return, sword/shield walk and run,
legacy override keys and old assets. Use equipment and action on every PlayerArmature.
Keep host rules and RPC format unchanged.

## Verified

MPPM main DM host, one client with disposable JSON, host-owned PlayerArmature target.
Called RequestAttack with real initiative, sheets and owner RPCs. Self, wrong weapon,
spent action, wrong turn and range rejected without another attack. Both peers saw
melee, bow, spell, hit and block feedback. A host Fire Bolt interrupted a client bow
draw. Both attacks resolved once. Rejoin retained 145 HP, position and TridentShield.
Client equipment changes used RequestSheetEdit.

Fixed extra standing turns after attack facing transfer, including stale observer yaw.
Fixed late release replay on observers and deferred controller changes during aimed
gestures. At about 10 FPS, observed one release per peer for wand/shield Fire Bolt
and empty-hand Ray of Frost. Switching from trident/shield to shortbow during a cast
kept release and recovery intact. Full EditMode suite passed 736/736.

Final trident replay at 9.79 FPS reproduced stale root rotation from 90 to 0
degrees. Both peers returned to 90 without another turn clip and agreed on 138 HP
and action spent. Removed test save, seat and Verify3F scenario. Editor stopped.

## Remaining scope

Local two-peer Editor checks used direct gameplay APIs and clip/state sampling.
No Windows build, WAN simulation, full-party session or exhaustive spell/UI pass.
Review local changes before any cleanup.
