# Universal Library replacement audit

2026-12-30 · Phase 2 baseline · Source editions

Keep all 8 gameplay clips from Base. Of the 14 remaining gameplay clips, **3 have close counterparts, 8 need adaptation and 3 lack a dedicated equivalent**. The remaining six clips belong to the test scene or have no identified consumer. A close match covers the action. Playback rate, contacts and transitions still need validation.

For new actions use the in-place Unity FBXs from the Source editions. PlayerArmature disables root motion. U1 and U2 refer to Universal Animation Library volumes 1 and 2. Unity prefixes their take names with `Armature|`. Durations are seconds at native speed.

## Shared equipment policy

All player armatures use the same equipment rules. The existing sword-and-shield override
now follows visible gear and draw state for any player. Its historical resource name is
retained for compatibility. Phase 3A/B now overrides Ready, Strike, Recoil and the death slot for empty gear. Remaining candidates are proposals for all players.
Use the active action and equipment together when choosing weapon, bow and casting clips.
Preserve existing fallback gestures for unsupported equipment, including crossbows that
currently share the bow family. Verify switching, stowing, rejoining and remote observers.

## 1. Source editions imported

Both Source folders were present and Standard folders already absent. Preserve existing
Git staging. Use Unity FBXs under Assets/Animations/Universal Library. Blender sources
remain untouched and their default takes are excluded from the audit.

Unity verified baked axis conversion, valid Humanoid avatars and Armature/root for
both in-place and _RM variants. UAL1 has 120 takes per FBX and UAL2 has 134.
All 508 non-preview clips matched default take names, were nonempty and had positive
durations. Only _Loop clips loop (202). Excluding T-poses and paired variants leaves
252 actions, including all 84 previous names. Female mannequin FBX is rig-only.

## Gameplay

[ThirdPerson](../../Assets/Animations/ThirdPerson.controller) uses 18 distinct clips. [Gideon](../../Assets/Animations/Resources/Gideon.overrideController) adds four through five overrides because both idles share one clip. The shield rows below abbreviate the file prefix “Sword And Shield”. The seven directly addressed shield states also belong to ThirdPerson.

| Current clip | Fit | Candidate | Integration notes |
|---|---|---|---|
| Stand--Idle, Walk_N, Run_N | Preserve | Existing Base clips | Keep both controllers, encounter blend inputs, footfalls, approach and reversed return intact. |
| JumpStart, InAir, JumpLand, Walk_N_Land, Run_N_Land | Preserve | Existing Base clips | Keep transition timing, landing blend and events. |
| Ready | Missing | No unarmed guard loop | Hold the final pose of PunchKick_Enter, then use PunchKick_Exit. Both hand positions at entry completion match the end of Punch_Cross to the nearest cm. No breathing guard loop. |
| Strike | Adapt | U1 Punch_Cross | Right punch with shorter reach. Recheck the shared weapon action separately. |
| Recoil | Adapt | U1 Hit_Chest | 0.620 → 0.333. Returns to relaxed arms. Blend to guard and retain directional feedback. |
| Shield idle | Close | U2 Idle_Shield_Loop | Verify grip and shield clearance in both idle slots. |
| Shield walk | Missing | Base Walk_N plus Idle_Shield_Loop | Optional upper-body blend only. No equipped walk cycle. |
| Shield run | Close | U2 Sprint_Shield_Loop | Candidate only. Keep the override unchanged pending review of cadence, approach and reverse. |
| Shield block | Close | U2 Shield_OneShot | Raises the left arm across the chest. Sword_Block leads with the weapon instead. Check miss timing at 0.567 → 0.833. |
| Shield casting | Adapt | U1 Spell_Simple_Enter, Shoot, Exit | Shoot starts with left arm extended, where the shield sits. Test mirroring or masking and release timing. |
| Shield death | Adapt | U1 Death01 | 3.900 → 2.400. Generic backward fall. Hold final pose and check equipment against floor. |
| Shield impact front | Adapt | U1 Hit_Chest | Generic flinch. Preserve equipment pose without masking the torso reaction. |
| Shield impact back | Missing | No rear flinch | Hit_Knockback throws the body backward. It does not convey a blow from behind. Test directional overlay instead. |
| Shield left turn | Adapt | U1 Turn90_L | Generic pivot. Preserve shield pose and avoid adding rotation to actor yaw. |
| Shield right turn | Adapt | U1 Turn90_R | Same constraints. Match variable heading changes starting at 40 degrees. |
| Shield turn | Adapt | U2 Turn180_L or Turn180_R | Above 135 degrees, choose the side from heading change. Current state has one motion. Preserve equipment and actor yaw. |

## Test scene and unreferenced sources

| Current clip | Use | Assessment |
|---|---|---|
| Standing Melee Attack Downward | AttackAnimationTest in AnimationTest.unity | U1 Sword_Attack_Standing gives an overhead cut. Adapt the step, timing and loop behavior. |
| Run_S | No reference found | Preserve this Base asset and its current unused status. |
| Combat/Idle.fbx | No reference found | Hands forward. No equivalent fighting idle. Use Idle_Loop only if neutral is acceptable. |
| Idle_Combat_Unarmed | No reference found | Same missing guard as Ready. |
| Unarmed_Strike | No reference found | U1 Punch_Cross for a straight punch, with a different arc. |
| Hit_Unarmed | No reference found | U1 Hit_Chest for a shorter body reaction. |

Both controllers contain stale serialized Fly records with an unresolved motion GUID. Neither lists Fly in its live state machine. No flight take exists in U1 or U2. This is separate from the DM camera.

## Evidence and migration checks

- Enumerated imported non-preview clips and compared GUIDs and local IDs against controllers, overrides, scenes and prefabs. Checked script loads and direct state playback. Unity found no other clip assets under Assets outside Animations. The Source FBXs include all 84 previous Standard action names plus 168 new ones. The four T-pose entries and duplicate root-motion versions are excluded from the 252 action count.
- Sampled legacy and Source in-place clips on an isolated PlayerArmature at 41 points each. Inspected selected poses on preview mannequins. In-place turns had zero average angular speed. The 90 and 180 degree clips last 2.000 and 1.667 s vs 0.933 s currently. The shield sprint RM speed is 7.30 m/s against the 5.335 m/s player speed. No equipped PlayMode, host/client or transition checks yet.
- At the [35% impact cue](../../Assets/Scripts/Combat/Feedback/AttackMotionPresentation.cs), right hand forward position dropped from 0.82 m in Strike to 0.58 m in Punch_Cross. Left foot displacement reached about 4 cm in the cross. Existing [tests](../../Assets/Tests/EditMode/AttackAnimationFeedbackTests.cs) check planted feet, reach, guard recovery, paths and 1.05 s duration. Preserve behavioral checks when updating paths.
- Preserve all of Assets/Animations/Base, including metadata, references, speeds, blend trees, transitions, events and override keys. Keep current shield locomotion overrides in place pending separate review. Never include Base in cleanup.
- [EquipmentPresentation](../../Assets/Scripts/Combat/Feedback/EquipmentPresentation.cs) switches controllers dynamically. Every sword-and-shield user inherits Strike. Test U1 Sword_Attack_Standing separately for equipped melee. Sampled left-foot displacement fell from 0.90 m in Sword_Attack to 0.13 m standing. The shield arm still moves back. [CombatGesture](../../Assets/Scripts/Combat/Feedback/CombatGesture.cs) also animates props and limbs procedurally. U2 now offers Bow_Notch, Bow_Aim_Down/Neutral/Up, Bow_Shoot and Bow_RapidShoot_Loop. Check grip, arrow release and string alignment before changing procedural bow handling. U1 Spell_Double_Shoot_Loop needs a deliberate exit and one release per cast. Keep the shield hand free for shield casts.
- Before deletion, repeat the reference scan and check runtime selection, one impact per observer, interrupted actions, foot contacts, equipment anchors and the test scene.
