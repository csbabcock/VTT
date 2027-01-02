# Unity 7 beta migration

Branch upgrade/unity7-beta. Baseline 157fb36 (pre-unity7) captures 6000.7.0a6 on main. The separate backup/unity7-original-index branch retains staged animation imports missing from disk. [Previous Windows playback results](tasks/2027-01-01-windows-playback.md).

7000.0.0b2 uses CoreCLR. Unity selected Netcode for GameObjects 3.2.1 with Entities and Transport 7.0.0. Visual Scripting 2.0.0-pre.2 fixes the C# 14 field conflict in 1.9.12. Pipeline 1.2.0 restored CLI access. GroundWeapon now has assembly visibility so Netcode can initialize its serializer. The wire fields are unchanged. Two unreferenced TMP surface shaders and their metadata moved intact to Legacy/Unity6.

[Clone cache recovery](CODEX_SETUP.md#unity-7-beta-on-windows) resolved incorrect Entities paths after Multiplayer Play Mode clones were created. Backups are under C:\VTT-Unity6-local-backup. Prefer standalone processes until the beta issue is resolved.

Final live and isolated EditMode runs each passed 736/736. No project shader errors in the live Editor. An instrumented Windows CoreCLR build verified one localhost client, matching HP and cell, rejected client encounter toggle and replicated host toggle. Build preceded the Pipeline upgrade and shader archival. Local evidence in Logs/Unity7. Rebuild all peers together before group play. Six peers, WAN and a clean release build remain unverified on this beta.
