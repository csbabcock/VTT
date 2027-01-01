# Shared player animations · 3F Windows playback

Windows playback fixes follow c8447aa in MainMenu.unity and OwnerNetworkAnimator.cs.
Preserve unrelated staging, every Base usage, approach and reversed return, sword/shield
walk and run, old assets and host authority. Use equipment and action across every
PlayerArmature. [Import audit](tasks/2026-12-30-animation-audit.md).

## Reproduction and fixes

DM and five Windows clients over localhost using disposable party sheets.
A five-second client stall overflowed 128 packets with WebSocket ProtocolError.
1,024 passed client pause but lost all five during host pause. Set MainMenu transport
to 4,096 packets with the same timeout. Both pauses passed with three enemies,
matching state and reset. Earlier rejoin tests retained HP, spent slot and cell.

One trident swing blended from Attack into Attack and rewound from 20% to 10%.
A direct network crossfade skipped rapier anticipation and replayed turns.
Use the existing server-confirmed swing RPC to trigger Attack locally at contact.
No extra network trigger, RPC or game rule change.

## Verification and gaps

All 736 EditMode tests passed. Temporary standalone instrumentation recorded
every frame including blends on six peers for trident, rapier, shortbow and Fire
Bolt. No repeated melee blend or extra turn. Warm observer at 480×360 averaged
60 FPS. Owners still saw 57–90 ms frames around NetworkEarlyUpdate before
strike or release. Profile that separately. Cold rendering can hitch. No WAN,
physical multi-PC, full-screen UI or OS suspend verification.

Probe, test processes and disposable saves removed. Local evidence in
Logs/Windows3F/playback-results.csv and PlaybackRun. Clean Windows ZIP
VTT-Windows-3F-fixed.zip in Logs/Windows3F booted from its release folder.
All 338 archive files matched. Two warnings about mesh collisions and TMP.
