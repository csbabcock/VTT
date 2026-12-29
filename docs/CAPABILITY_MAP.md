# VTT capability map

Source review: 2026-12-13. This is a navigation map, not a general passing test report.
Paths below are relative to the repository root. Recheck the source before changing behavior.
Use `tools/ProjectSnapshot.ps1` for a fresh file inventory and worktree snapshot.

## Evidence levels

- Source: implementation or call site inspected; not proof the scene/build works.
- Coverage: relevant test source exists; not proof it currently passes.
- Runtime: only claim this with a dated run, environment, result, and report.

The 2026-12-13 S-02a connected-Editor runtime check created, saved, restarted and
reloaded a character; this does not establish standalone player packaging or live
multiplayer. Other historical results retain their original dates.

## Capability inventory

| Area | Source evidence and entry points | Existing coverage / next verification |
| --- | --- | --- |
| Character creation | `Assets/UI/MainMenu/Presenters/CharacterCreationPresenter.cs` maps validated choices via `Services/CharacterCreationCharacterBuilder.cs`; `CharacterCreationView.cs` accepts name and background picks. | 2026-12-13: full EditMode 383/383; connected Editor form rendered repeated picks and create/save/restart/reload selected the saved character. Runtime write failure and standalone player remain unverified. |
| Sheet editing | InGameUIPresenter.SheetEditing and SheetEditView → SheetEditData → NetworkCharacterIdentity.Sheet → owner JsonPlayerDataService. Host commits after owner save. | SheetEditTests and Playground host with two Editor clients verified owner and DM edits, privacy, conflicts and rejoin. Check standalone restart. |
| Combat edits | CharacterCombatStateRules.Apply handles individual changes from DirectCharacterSheetAuthority and NetworkCharacterIdentity. ServerDamageable uses the same HP rules. | EditMode and host/client tested zero HP, stabilization, death saves, critical damage at zero, healing refusal and DM revival. Rolls are explicitly requested; turn gating, full condition effects and rest recovery remain open. |
| Character loading | `Assets/Scripts/PlayerData/CharacterFileService.cs` atomically creates unique player JSON files and enumerates them with templates; `PlayerDataFilePaths.cs` selects persistent Characters plus StreamingAssets templates. `DnD5eCharacterData.cs` retains choice IDs including background picks. | S-02a runtime reload confirmed on 2026-12-13. Verify packaged player paths/build. |
| Party content authoring | `Assets/Scripts/Editor/ContentAuthoringMenu.cs` imports the five `docs/party-fixtures` companions into `Assets/Content/Authoring/Resources/PartyContentCatalog.asset` plus five `CharacterSheetAsset` presets and `Party-*.json` picker bridges; `CharacterSheetAsset.ToRuntime` resolves stable IDs and preserves source dispositions. | 2026-12-29: focused authored-content and ranged-authority coverage now includes Ray of Frost from Rowan's R-S001 row, Light Crossbow from Joan's J-A001 row, Warhammer from Joan's J-A004 row and the ordinary melee path for Rowan's Returning Trident R-A001/R-I005. Fire Bolt, Chill Touch, Ray of Frost, Spare the Dying, Cure Wounds, Healing Word, Magic Missile, Guiding Bolt and Inflict Wounds are the supported authored spell actions, Potion of Healing is a supported network-authoritative consumable action, equipped Light Crossbow uses its dedicated `weapon:light-crossbow` 1d8 piercing/DEX/80 ft path, equipped Warhammer uses `weapon:warhammer` 1d8 bludgeoning/STR/melee, and Rowan's imported `Returning Trident` uses `weapon:trident` 1d6 piercing/STR/melee with a dedicated trident presentation. Joan's authored Magic Missile has a dedicated three-missile force impact mesh, Guiding Bolt has a dedicated radiant-bolt impact mesh, Inflict Wounds has a dedicated necrotic claw impact mesh, Chill Touch has a dedicated spectral-hand projectile/impact mesh, Fire Bolt has a named fiery bolt projectile with its existing fire impact/trail presentation, Cure Wounds has a restorative cross presentation, Healing Word has a rose-gold word-sigil presentation, Spare the Dying has a dedicated stabilization halo and Potion of Healing has a dedicated healing-vial presentation while retaining the same host-authoritative rules. Ray of Frost uses the host-authoritative ranged path with level-scaled cold damage and a dedicated frost-ray projectile/impact presentation, with no speed rider yet; Chill Touch uses level-scaled necrotic damage; Spare the Dying uses the host-authoritative stabilization transition; Potion of Healing validates action/turn/full-HP/quantity gates, consumes one stack entry and heals 2d4+2 through the owner-save path. Crossbow loading/ammunition/mastery, Warhammer versatile/mastery, Returning Weapon +1/thrown/return/versatile, Magic Missile upcasting/independent dart allocation, Guiding Bolt upcasting/advantage rider, Inflict Wounds upcasting/additional riders, Chill Touch riders, Ray of Frost speed reduction, Cure Wounds/Healing Word upcasting and additional healing riders, offline/direct Potion of Healing use and other item riders are not applied yet. Deferred rows remain records only. Real-target and multiplayer action verification remain open. Full EditMode is 697/697. |
| Session launch | `HostAddresses` supplies the Host IP choices to MainMenuPresenter. `NetworkSessionLauncher` binds the selected IPv4 address with Unity Transport WebSockets and loads Playground. | 2026-12-28 Windows host plus five clients verified local adapter selection, HP replication and abrupt reconnect on one PC. Separate-PC reachability remains open. |
| Actor identity | `ActorIdentity.cs` / `PlayerActor.cs`: session actor IDs independent of owners; network IDs derive from spawned object IDs, local IDs use a separate namespace. `ActorRegistry.GetById` resolves exact actors; ambiguous owner lookup returns null. | 2026-12-13: full EditMode 324/324, including identity/rebinding, same-owner selection and sheet isolation regressions. Live verification pending. IDs are session identities, not saved-character identifiers. |
| Encounter movement | `Assets/Scripts/EncounterMode/Services/EncounterMovementCoordinator.cs`, `EncounterMoveValidator.cs`, `EncounterPathPlanner.cs`; networking `NetworkEncounterParticipant.cs` handles owner requests and movement state. | Movement, path, reachability, grounding, grid and dash-related tests. Verify movement and rejection on host/client. |
| Initiative and turns | `EncounterTurnOrderService.cs` and `NetworkEncounterSession.cs`: initiative/current turn keyed by actor ID; removing an actor preserves siblings and advances if needed. `EncounterTurnPolicy` gates attacks/movement by exact actor. Start/end/advance remain DM-gated. | Same-owner turns/action budgets and removal cases pass EditMode. Live movement-budget replication, late join and removal remain pending. Player end-turn is not exposed through this authority's current request method. |
| Attacks | `InGameCombatController` submits network intent through `ICombatAttackClient`; `NetworkCharacterIdentity.Attacks.cs` validates spawned actors/range and uses `AuthoritativeAttackService` for ownership, replay protection, host resolution and action budget. Offline execution retains `CombatActionExecutor`. | 2026-12-12: 301/301 EditMode, including 30 new authority/boundary cases. Live host/client checks pending. Only the existing unarmed attack is exposed; weapons/ranged/spells remain later slices. |
| Combat state / DM adjustments | `Assets/Scripts/Actors/CharacterSheetAuthorityHelper.cs`, Combat/Services/CombatSheetMutator, networking NetworkCharacterIdentity, and `Assets/UI/InGame/Views/CharacterSheetCombatSectionView.cs`: HP/temp HP, death saves, conditions, exhaustion, inspiration. | Combat state, mutation policy, authority and sheet UI tests. Verify permissions and replication for each mutation. |
| DM tools | `Assets/Scripts/DmTools`, `Assets/Scripts/Networking/Runtime/NetworkEncounterSession.Enemies.cs`, and `Assets/UI/InGame/Views/DmPanelView.cs` / `DmEnemyControlsView.cs`: enemy authoring, host spawn/remove/reset and selection/control. | 2026-12-13 connected-Editor single-host scenario verified two unique enemies, host authorization and selection, turn cycling, active removal and reset. Manual DM movement/attack UI and remote-client permissions/replication remain unverified. |
| Perspectives | `Assets/Scripts/PlayerController/PerspectiveManager.cs` toggles first/third person. TopDown controller files exist but do not establish an accessible tactical camera. | `PerspectiveManagerTests.cs`; verify camera binding, input and selection in multiplayer. |
| Feedback | `OwnerNetworkAnimator` triggers melee. `AttackMotionPresentation` places the skeleton and supplies the strike phase to `CombatGesture`. `AttackAnimationFeedback` flashes HP loss at contact. `NetworkCharacterIdentity` signals other HP losses. `HitDirection` redirects recoil. Clips are in `Assets/Animations/Combat`. | EditMode covers the rig, foot placement, motion, hit, flash, popup and log outcomes. Windows DM and two clients on one PC saw one flash on each impact frame and recovered on their squares. Separate-PC timing remains open. |

Test filenames in this table are under `Assets/Tests/EditMode` unless specified otherwise.
The generated snapshot lists all test files; it does not count discovered NUnit cases.

## Important source findings

1. **Attack authority implemented; multiplayer verification pending (2026-12-12).**
   Network attacks carry intent only. The host resolves outcomes and damage; the old
   client-damage RPC is removed. Server turn transitions reset the shared attack/Dash
   action budget without resetting request replay protection. Host-held sheets are
   still supplied by the existing character submission flow; sheet editing and
   cosmetic RPC permissions are separate boundaries, not hardened by this slice.
2. **Actor identity separated from ownership (2026-12-13).** Registry, turn state,
   DM selection/spectating and movement approvals use actor IDs. Owners still govern
   permissions. Non-player owned actors cannot inherit or overwrite the owner's
   selected character sheet. F-05 now has a single-host two-enemy runtime check;
   this does not establish remote permission checks or live replication.
3. **Party content is authored but not yet a finished selection workflow.** The five
   fixture sheets and 664-row catalog now resolve into runtime sheet data; selection,
   persistence and unsupported-effect coverage still need explicit verification.

## Working flows to trace before editing

- Session: MainMenuPresenter -> ISessionLauncher / NetworkSessionLauncher -> NGO scene load
  -> NetworkPlayerSpawner -> NetworkCharacterIdentity / ActorRegistry.
- Network attack: InGameCombatController -> targeting/approach -> ICombatAttackClient
  -> NetworkCharacterIdentity.RequestAttackServerRpc -> AuthoritativeAttackService
  -> CombatActionExecutor -> server-only damage adapter -> replicated combat state.
  Owner result RPC drives the requesting UI/presentation. Offline attacks retain
  ActorCombatBridge -> CharacterDamageableAdapter -> CombatSheetMutator.
- Turns: DM panel/presenter -> IEncounterSessionAuthority -> NetworkEncounterSession ->
  EncounterTurnOrderService -> replicated current actor / exact actor budget reset.
- Sheet editing: UI -> ICharacterSheetAuthority -> direct or network implementation ->
  state notification/replication. Inspect permission checks at every boundary.

## Scene and assembly anchors

- Enabled build scenes: `Assets/Scenes/MainMenu.unity`, `Assets/Scenes/Playground.unity`.
- `Assets/Scenes/AnimationTest.unity` exists but is not enabled in EditorBuildSettings.
- Assemblies: `Assets/GameCore.asmdef`, `Assets/Scripts/Networking/Runtime/GameCore.Networking.asmdef`,
  `Assets/Editor/GameCore.Editor.asmdef`, `Assets/Tests/EditMode/GameCore.Tests.EditMode.asmdef`.
- Editor pinned to 6000.7.0a6; inspect Packages/manifest.json for actual package versions.
- Pipeline and Multiplayer Play Mode are present in the manifest; presence does not prove
  an Editor connection or configured multi-instance scenario.

## Packaged ruleset catalogs (2026-12-13)

RulesetContentBuildProcessor includes authored JSON in build StreamingAssets;
RulesetContentPaths selects the Editor source or desktop player location.
Windows packaging was verified for all 75 JSON files; full EditMode 271/271 in the
2026-12-12 run. `RulesetContentService` now also parses the 47 DnD5e background
`.txt` sources, and `RulesetContentBuildProcessor` includes those files in
StreamingAssets. The parser/catalog checks and S-02a suite passed 383/383 on
2026-12-13; a standalone build including the text corpus has not been run. Other
skills/rules/spells content gaps remain.
See the [packaging handoff](tasks/2026-12-12-f02-d1-packaging.md) for evidence and scope.
