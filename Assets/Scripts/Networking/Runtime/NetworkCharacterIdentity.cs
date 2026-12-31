using System.Collections;
using GameCore.Actors;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using Unity.Netcode.Components;
using GameCore.Combat.Feedback;
using GameCore.PlayerData;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    /// <summary>
    /// Transmits the owning client's selected character to the server on spawn and
    /// replicates combat-tracking sheet fields to every client.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public partial class NetworkCharacterIdentity : NetworkBehaviour, ICharacterSheetAuthority, ICombatDamageReceiver, ICureWoundsCaster, IHealingWordCaster, IMagicMissileCaster, IGuidingBoltCaster, IInflictWoundsCaster, ISpareTheDyingCaster, IPotionOfHealingUser
    {
        [SerializeField] private PlayerActor _playerActor;

        private readonly NetworkVariable<FixedString128Bytes> _displayName =
            new NetworkVariable<FixedString128Bytes>(
                default,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        private readonly NetworkVariable<CharacterCombatStateNetwork> _combatState =
            new NetworkVariable<CharacterCombatStateNetwork>(
                default,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        private readonly NetworkVariable<byte> _visibleGear = new();

        private void RefreshGear(byte previous, byte current)
        {
            EquipmentPresentation.Apply(transform, current);
            RefreshEquipmentLifeState();
            EquipmentPresentation.SetHeld(transform, current != 0 && _heldWeapon.Value);
        }

        private void RefreshEquipmentLifeState()
        {
            if (TryGetComponent<EquipmentPresentation>(out var view))
                view.SetDead(CharacterCombatStateRules.GetLifeStatus(CombatState) == CharacterLifeStatus.Dead);
        }

        private System.Guid _reconnectKey;
        private ReconnectLedger _ledger;

        public CharacterCombatState CombatState =>
            IsSpawned ? _combatState.Value.ToCore() : CharacterCombatState.FromSheet(GetSheetData());

        public bool CanMoveAndAct => CharacterCombatStateRules.CanMoveAndAct(CombatState);

        public int CurrentHitPoints => CombatState.CurrentHitPoints;

        public int MaxHitPoints => CharacterHitPoints.GetDisplayMaxHp(GetSheetData());

        public int TemporaryHitPoints => CombatState.TemporaryHitPoints;

        public int DeathSaveSuccesses => CombatState.DeathSaveSuccesses;

        public int DeathSaveFailures => CombatState.DeathSaveFailures;

        public uint ConditionFlags => CombatState.ConditionFlags;

        public int ExhaustionLevel => CombatState.ExhaustionLevel;

        public bool HasInspiration => CombatState.HasInspiration;

        public string ReplicatedDisplayName => _displayName.Value.ToString();

        public override void OnNetworkSpawn()
        {
            if (IsServer)
                ResetAttackActionServer();

            if (_playerActor == null)
                _playerActor = GetComponent<PlayerActor>();

            _playerActor?.BindNetworkIdentity(NetworkObjectId, (int)OwnerClientId, IsOwner, NetworkObject.IsPlayerObject);

            if (IsServer && !NetworkObject.IsPlayerObject && GetSheetData() != null)
            {
                _displayName.Value = new FixedString128Bytes(Truncate(GetSheetData().characterName, 60));
                ApplyCombatStateAuthoritative(CharacterCombatState.FromSheet(GetSheetData()));
            }

            _visibleGear.OnValueChanged += RefreshGear;
            _heldWeapon.OnValueChanged += RefreshHeld;
            RefreshGear(0, _visibleGear.Value);
            _displayName.OnValueChanged += HandleDisplayNameChanged;
            _combatState.OnValueChanged += HandleCombatStateChanged;
            _actionAvailable.OnValueChanged += HandleActionChanged;
            _bonusActionAvailable.OnValueChanged += HandleActionChanged;
            ApplyDisplayName(_displayName.Value);
            // The owner's sheet is the submission source. Do not overwrite its resources
            // with the empty spawn value before the server receives it.
            if (!IsOwner || !NetworkObject.IsPlayerObject)
                ApplyCombatStateToLocalServices(_combatState.Value.ToCore());
            if (IsOwner && NetworkObject.IsPlayerObject)
                StartCoroutine(SubmitLocalCharacterWhenReady());
        }

        public override void OnNetworkDespawn()
        {
            // Settle accepted hits into the reconnect snapshot before releasing the seat.
            if (_ledger != null)
            {
                var snapshot = _incoming.Resolve(double.PositiveInfinity, _combatState.Value.ToCore(), MaxHitPoints, GetSheetData());
                _ledger.Leave(_reconnectKey, snapshot,
                    EncounterSessionLocator.Authority?.IsEncounterActive == true ? transform.position : null);
            }
            _incoming.Clear();
            _outgoing = null;
            _ledger = null;
            _reconnectKey = default;
            _saveUnconfirmed = _pendingSheet != null;
            // A reserved pickup stays quarantined if the owner disconnects mid-save.
            // Do not dispatch completion RPCs on a despawned player.
            _saveCompletion = null;
            _interactionResult = null;
            _castResult = null;
            _pendingSheet = null;
            FinishSheetEdit("The character disconnected.");
            _playerActor?.UnbindNetworkIdentity();
            CompletePendingAttack(GameCore.Combat.Models.CombatActionResult.Failed(
                GameCore.Combat.Models.CombatFailureReason.InvalidTarget, _playerActor?.DisplayName, null, "Unarmed Strike"));
            _attacks = null;
            _nextAttackRequestId = 0;
            _visibleGear.OnValueChanged -= RefreshGear;
            _heldWeapon.OnValueChanged -= RefreshHeld;
            if (TryGetComponent<EquipmentPresentation>(out var equipment))
                equipment.enabled = false;
            _displayName.OnValueChanged -= HandleDisplayNameChanged;
            _combatState.OnValueChanged -= HandleCombatStateChanged;
            _actionAvailable.OnValueChanged -= HandleActionChanged;
            _bonusActionAvailable.OnValueChanged -= HandleActionChanged;
        }

        public void RequestDamageFromAttacker(int amount, int attackerOwnerId, bool critical = false)
        {
            // Legacy offline entry point. Network combat accepts intent, never a damage amount.
            if (amount <= 0 || IsNetworkActive())
                return;
            RequestCombatMutation(CombatSheetEdit.AdjustHp, -amount, critical ? 1 : 0);
        }

        public void RequestSetCurrentHitPoints(int value) =>
            RequestCombatMutation(CombatSheetEdit.SetHp, value);

        public void RequestAdjustCurrentHitPoints(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustHp, delta);

        public void RequestSetTemporaryHitPoints(int value) =>
            RequestCombatMutation(CombatSheetEdit.SetTemporaryHp, value);

        public void RequestAdjustTemporaryHitPoints(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustTemporaryHp, delta);

        public void RequestSetDeathSaves(int successes, int failures) =>
            RequestCombatMutation(CombatSheetEdit.SetDeathSaves, successes, failures);

        public void RequestResetDeathSaves() => RequestSetDeathSaves(0, 0);

        public void RequestFeatureUse(LimitedFeature feature, bool refund, int amount = 1)
        {
            bool dm = SessionRoleLocator.IsDungeonMaster;
            if (!IsOwner && !dm) return;
            if (!IsNetworkActive())
                ApplyCombatStateLocal(FeatureUseRules.Record(CombatState, GetSheetData(), feature, refund, dm, true, amount));
            else if (IsServer)
                ApplyFeatureUseServer(feature, refund, dm, amount);
            else if (IsOwner && !refund)
                SpendFeatureServerRpc(feature, amount);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void SpendFeatureServerRpc(LimitedFeature feature, int amount) =>
            ApplyFeatureUseServer(feature, false, false, amount);

        private void ApplyFeatureUseServer(LimitedFeature feature, bool refund, bool dm, int amount)
        {
            var session = EncounterSessionLocator.Authority;
            if (!IsServer || session == null || !NetworkObject.IsPlayerObject) return;
            bool onTurn = EncounterMode.Services.EncounterTurnPolicy.CanAct(session.IsEncounterActive,
                session.CurrentTurnActorId, _playerActor?.ActorId ?? 0);
            var state = CombatState;
            var next = FeatureUseRules.Record(state, GetSheetData(), feature, refund, dm, onTurn, amount);
            if (!next.Equals(state)) ApplyCombatStateAuthoritative(next);
        }

        private void HandleActionChanged(bool previous, bool current)
        {
            if (_playerActor != null) ActorRegistry.NotifyActorUpdated(_playerActor);
        }

        public void RequestRest(RestKind kind)
        {
            if (!IsOwner && !SessionRoleLocator.IsDungeonMaster) return;
            if (!IsNetworkActive())
            {
                ApplyCombatStateLocal(CharacterRestRules.Apply(CombatState, GetSheetData(), kind,
                    EncounterSessionLocator.IsEncounterActive(), new GameCore.Combat.UnityRandomSource().RollDie));
            }
            else if (IsServer) ApplyRestServer(kind);
            else if (IsOwner) RequestRestServerRpc(kind);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void RequestRestServerRpc(RestKind kind) => ApplyRestServer(kind);

        private void ApplyRestServer(RestKind kind)
        {
            var session = EncounterSessionLocator.Authority;
            if (!IsServer || session == null || !NetworkObject.IsPlayerObject) return;
            var state = CombatState;
            var next = CharacterRestRules.Apply(state, GetSheetData(), kind, session.IsEncounterActive,
                new GameCore.Combat.UnityRandomSource().RollDie);
            if (!next.Equals(state)) ApplyCombatStateAuthoritative(next);
        }

        public void RequestRollDeathSave() => RequestCombatMutation(CombatSheetEdit.RollDeathSave, 0);
        public void RequestStabilize() => RequestCombatMutation(CombatSheetEdit.Stabilize, 0);
        public void RequestRevive(int hitPoints) => RequestCombatMutation(CombatSheetEdit.Revive, hitPoints);

        public void RequestToggleCondition(string conditionId)
        {
            if (DnD5eConditions.TryParse(conditionId, out var flag))
                RequestCombatMutation(CombatSheetEdit.ToggleCondition, (int)flag);
        }

        public void RequestSetExhaustionLevel(int level) =>
            RequestCombatMutation(CombatSheetEdit.SetExhaustion, level);

        public void RequestAdjustExhaustionLevel(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustExhaustion, delta);

        public void RequestSetInspiration(bool hasInspiration) =>
            RequestCombatMutation(CombatSheetEdit.SetInspiration, hasInspiration ? 1 : 0);

        private void RequestCombatMutation(CombatSheetEdit edit, int value, int secondary = 0)
        {
            if (!SessionRoleLocator.IsDungeonMaster && !IsOwner)
                return;
            if (edit == CombatSheetEdit.Revive && !SessionRoleLocator.IsDungeonMaster) return;

            if (!IsNetworkActive())
            {
                if (edit == CombatSheetEdit.RollDeathSave)
                    value = new GameCore.Combat.UnityRandomSource().RollDie(20);
                ApplyCombatStateLocal(CharacterCombatStateRules.Apply(CombatState, MaxHitPoints, edit, value, secondary, GetSheetData()));
            }
            else if (IsServer)
                ApplyCombatEdit(edit, value, secondary);
            else if (IsOwner)
                RequestOwnerCombatEditServerRpc(edit, value, secondary);
        }

        private void ApplyCombatEdit(CombatSheetEdit edit, int value, int secondary = 0)
        {
            var state = CombatState;
            if (edit == CombatSheetEdit.RollDeathSave)
            {
                if (EncounterSessionLocator.Authority is not NetworkEncounterSession session ||
                    !session.TryConsumeDeathSave(_playerActor?.ActorId ?? 0, state))
                    return;
                value = new GameCore.Combat.UnityRandomSource().RollDie(20);
            }
            var next = CharacterCombatStateRules.Apply(state, MaxHitPoints, edit, value, secondary, GetSheetData());
            if (!next.Equals(state))
                ApplyCombatStateAuthoritative(next);
        }

        private IEnumerator SubmitLocalCharacterWhenReady()
        {
            const int maxFrames = 120;

            for (int frame = 0; frame < maxFrames; frame++)
            {
                var sheet = PlayerDataServiceLocator.Service?.GetCharacterSheet() as DnD5eCharacterData;
                if (sheet != null && !string.IsNullOrEmpty(sheet.characterName) &&
                    EncounterSessionLocator.Authority is NetworkEncounterSession session &&
                    !string.IsNullOrEmpty(session.SessionId))
                {
                    SubmitLocalCharacter();
                    yield break;
                }

                yield return null;
            }

            SubmitLocalCharacter();
        }

        private void SubmitLocalCharacter()
        {
            var sheet = PlayerDataServiceLocator.Service?.GetCharacterSheet() as DnD5eCharacterData;
            string json = sheet != null ? PlayerDataJsonLoader.ToJson(sheet, false) : string.Empty;
            string fallbackName = SessionRoleLocator.IsDungeonMaster ? "DM" : $"Player {OwnerClientId}";
            var session = EncounterSessionLocator.Authority as NetworkEncounterSession;
            SubmitCharacterServerRpc(json, fallbackName, LocalReconnectKey.ForCurrentSave(session?.SessionId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void SubmitCharacterServerRpc(string characterJson, string fallbackName, string key)
        {
            if (!NetworkObject.IsPlayerObject || _ledger != null ||
                EncounterSessionLocator.Authority is not NetworkEncounterSession session)
                return;

            if (!System.Guid.TryParseExact(key, "N", out var id) ||
                !session.Reconnects.TryJoin(id, out var previous, out var position))
            {
                NetworkManager.DisconnectClient(OwnerClientId, "Character already connected or invalid reconnect key.");
                return;
            }
            _ledger = session.Reconnects;
            _reconnectKey = id;
            DnD5eCharacterData data = null;
            if (!string.IsNullOrEmpty(characterJson))
                data = PlayerDataJsonLoader.LoadFromJson(characterJson);

            if (_playerActor == null)
                _playerActor = GetComponent<PlayerActor>();

            if (data != null && _playerActor != null)
                _playerActor.SetDataService(new InMemoryPlayerDataService(data));

            string resolvedName = data != null && !string.IsNullOrEmpty(data.characterName)
                ? data.characterName
                : fallbackName;

            _displayName.Value = new FixedString128Bytes(Truncate(resolvedName, 60));

            if (_playerActor != null)
                _playerActor.SetDisplayName(resolvedName);

            if (data != null)
            {
                if (!previous.HasValue) CharacterHitPoints.EnsureFullHealth(data);
                ApplyCombatStateAuthoritative(previous ?? CharacterCombatState.FromSheet(data));
                if (session.IsEncounterActive && position.HasValue)
                    RestoreEncounterPosition(position.Value);
            }

            if (_playerActor != null)
                ActorRegistry.NotifyActorUpdated(_playerActor);
        }

        private void RestoreEncounterPosition(Vector3 previous)
        {
            var manager = EncounterSessionLocator.Manager;
            if (manager == null) return;
            manager.EnsureGridGenerated();
            var occupied = new System.Collections.Generic.List<Vector3>();
            foreach (var actor in ActorRegistry.Actors)
                if (actor.Transform != null && actor.Transform != transform)
                    occupied.Add(actor.Transform.position);

            // Never displace an actor that moved onto the old square during the disconnect.
            if (EncounterSpawnPlacement.TryFind(manager.GridGenerator, previous, occupied, out var cell))
                RestoreEncounterPositionRpc(cell);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void RestoreEncounterPositionRpc(Vector3 cell)
        {
            // This prefab replicates movement from the owner. Only the host chooses the recovery cell.
            if (!IsOwner || !TryGetComponent<NetworkTransform>(out var movement)) return;
            GetComponent<PlayerController>()?.CancelEncounterGridMovement();
            var controller = GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;
            if (wasEnabled) controller.enabled = false;
            try { movement.Teleport(cell, transform.rotation, transform.localScale); }
            finally { if (wasEnabled) controller.enabled = true; }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void RequestOwnerCombatEditServerRpc(CombatSheetEdit edit, int value, int secondary)
        {
            if (edit == CombatSheetEdit.Revive) return;
            ApplyCombatEdit(edit, value, secondary);
        }

        private void HandleDisplayNameChanged(FixedString128Bytes previous, FixedString128Bytes current)
        {
            ApplyDisplayName(current);
        }

        private void HandleCombatStateChanged(CharacterCombatStateNetwork previous, CharacterCombatStateNetwork current)
        {
            if (!CharacterCombatStateRules.CanMoveAndAct(current.ToCore()))
                GetComponent<PlayerController>()?.CancelEncounterGridMovement();

            RefreshEquipmentLifeState();
            ApplyCombatStateToLocalServices(current.ToCore());
        }

        private void ApplyDisplayName(FixedString128Bytes value)
        {
            if (_playerActor == null)
                _playerActor = GetComponent<PlayerActor>();

            string name = value.ToString();
            if (!string.IsNullOrEmpty(name))
                _playerActor?.SetDisplayName(name);
        }

        private void ApplyCombatStateAuthoritative(CharacterCombatState state, bool melee = false)
        {
            var data = GetSheetData();
            if (data == null)
                return;

            int maxHp = CharacterHitPoints.GetDisplayMaxHp(data);
            state.CurrentHitPoints = CharacterHitPoints.ClampCurrent(state.CurrentHitPoints, maxHp);
            state.ApplyToSheet(data);
            byte gear = CombatGear.VisibleGear(data);
            if (CombatGear.Primary(gear) != CombatGear.Primary(_visibleGear.Value)) StowWeapon();
            _visibleGear.Value = gear;
            int previousHp = _combatState.Value.CurrentHitPoints;
            _combatState.Value = CharacterCombatStateNetwork.FromCore(CharacterCombatState.FromSheet(data));
            NotifyActorServiceChanged();

            // HP replication can arrive on either side of the swing cue. Melee owns
            // its flash at contact. Other HP losses still flash as they resolve.
            if (!melee && IsSpawned && IsServer && _combatState.Value.CurrentHitPoints < previousHp)
                PresentDamageFlashRpc();
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentDamageFlashRpc() => DamageFlashIndicator.Flash(transform);

        private void ApplyCombatStateLocal(CharacterCombatState state)
        {
            var data = GetSheetData();
            if (data == null)
                return;

            int maxHp = CharacterHitPoints.GetDisplayMaxHp(data);
            state.CurrentHitPoints = CharacterHitPoints.ClampCurrent(state.CurrentHitPoints, maxHp);
            state.ApplyToSheet(data);

            if (IsServer)
                _combatState.Value = CharacterCombatStateNetwork.FromCore(CharacterCombatState.FromSheet(data));

            ApplyCombatStateToLocalServices(CharacterCombatState.FromSheet(data));
        }

        private void ApplyCombatStateToLocalServices(CharacterCombatState state)
        {
            var data = GetSheetData();
            if (data != null)
                state.ApplyToSheet(data);

            NotifyActorServiceChanged();

            if (_playerActor != null)
                ActorRegistry.NotifyActorUpdated(_playerActor);

            if (_playerActor != null && _playerActor.UsesLocalPlayerSheet)
            {
                var localSheet = PlayerDataServiceLocator.Service?.GetCharacterSheet() as DnD5eCharacterData;
                if (localSheet != null && !ReferenceEquals(localSheet, data))
                {
                    state.ApplyToSheet(localSheet);
                    NotifyServiceChanged(PlayerDataServiceLocator.Service);
                }
            }
        }

        private void NotifyActorServiceChanged()
        {
            NotifyServiceChanged(_playerActor?.DataService);
        }

        private void NotifyServiceChanged(IPlayerDataService service)
        {
            if (service == null)
                return;

            switch (service)
            {
                case InMemoryPlayerDataService inMemory:
                    inMemory.NotifyChanged();
                    break;
                case JsonPlayerDataService json:
                    json.NotifyChanged();
                    break;
                case LocalPlayerDataService local:
                    local.NotifyChanged();
                    break;
            }
        }

        private DnD5eCharacterData GetSheetData()
        {
            return _playerActor?.DataService?.GetCharacterSheet() as DnD5eCharacterData;
        }

        internal void ResetEnemySheetServer(DnD5eCharacterData initial)
        {
            if (!IsServer || NetworkObject.IsPlayerObject || initial == null) return;
            _incoming.Clear();
            var copy = PlayerDataJsonLoader.LoadFromJson(PlayerDataJsonLoader.ToJson(initial, false));
            _playerActor.SetDataService(new InMemoryPlayerDataService(copy));
            ApplyCombatStateAuthoritative(CharacterCombatState.FromSheet(copy));
        }

        private static bool IsNetworkActive()
        {
            return NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        }

        private static string Truncate(string value, int maxChars)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxChars)
                return value ?? string.Empty;
            return value.Substring(0, maxChars);
        }
    }
}
