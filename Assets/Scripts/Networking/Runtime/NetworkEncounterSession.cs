using System;
using System.Collections.Generic;
using GameCore.Actors;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    /// <summary>
    /// Server-authoritative encounter session state: active flag and current turn actor.
    /// Place on the EncounterModeManager GameObject with a <see cref="NetworkObject"/>.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public partial class NetworkEncounterSession : NetworkBehaviour, IEncounterSessionAuthority
    {
        private const ulong NoTurnActor = 0;
        private readonly NetworkVariable<Unity.Collections.FixedString64Bytes> _sessionId = new();
        internal string SessionId => _sessionId.Value.ToString();
        internal readonly ReconnectLedger Reconnects = new();

        [SerializeField] private EncounterModeManager _encounterModeManager;

        private readonly NetworkVariable<bool> _isEncounterActive =
            new NetworkVariable<bool>(
                false,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        private readonly NetworkVariable<ulong> _currentTurnActorId =
            new NetworkVariable<ulong>(
                NoTurnActor,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        // Session-only. A new turn can start even when the actor ID stays the same.
        private readonly NetworkVariable<ulong> _deathSaveDue = new(NoTurnActor);
        public ulong DeathSaveDueActorId => _deathSaveDue.Value;
        public event Action DeathSaveDueChanged;
        private void HandleDeathSaveDueChanged(ulong previous, ulong current) => DeathSaveDueChanged?.Invoke();

        internal bool TryConsumeDeathSave(ulong actorId, CharacterCombatState state)
        {
            if (!IsServer || !CharacterCombatStateRules.CanRollDeathSave(state, IsEncounterActive,
                    actorId, CurrentTurnActorId, DeathSaveDueActorId))
                return false;

            _deathSaveDue.Value = NoTurnActor;
            return true;
        }

        private readonly EncounterTurnOrderService _turnOrderService = new EncounterTurnOrderService();
        private readonly IInitiativeRoller _initiativeRoller = new SystemInitiativeRoller();

        public bool IsEncounterActive => _isEncounterActive.Value;
        public ulong CurrentTurnActorId => _currentTurnActorId.Value;
        public bool HasActiveTurnOrder => IsEncounterActive && _currentTurnActorId.Value != NoTurnActor;

        public event Action<bool> EncounterActiveChanged;
        public event Action<ulong> TurnActorChanged;

        public override void OnNetworkSpawn()
        {
            if (_encounterModeManager == null)
                _encounterModeManager = GetComponent<EncounterModeManager>();

            if (IsServer) _sessionId.Value = Guid.NewGuid().ToString("N");
            EncounterSessionLocator.Authority = this;
            EncounterSessionLocator.Manager = _encounterModeManager;
            StartWeaponDrops();

            _isEncounterActive.OnValueChanged += HandleEncounterActiveChanged;
            _deathSaveDue.OnValueChanged += HandleDeathSaveDueChanged;
            _currentTurnActorId.OnValueChanged += HandleTurnActorChanged;
            ActorRegistry.ActorRegistered += HandleActorRegistered;
            ActorRegistry.ActorUnregistered += HandleActorUnregistered;
            ActorRegistry.ActorUpdated += HandleActorUpdated;

            ApplyEncounterActive(_isEncounterActive.Value);
            EncounterActiveChanged?.Invoke(_isEncounterActive.Value);
            TurnActorChanged?.Invoke(_currentTurnActorId.Value);
        }

        public override void OnNetworkDespawn()
        {
            StopWeaponDrops();
            _isEncounterActive.OnValueChanged -= HandleEncounterActiveChanged;
            _deathSaveDue.OnValueChanged -= HandleDeathSaveDueChanged;
            _currentTurnActorId.OnValueChanged -= HandleTurnActorChanged;
            ActorRegistry.ActorRegistered -= HandleActorRegistered;
            ActorRegistry.ActorUnregistered -= HandleActorUnregistered;
            ActorRegistry.ActorUpdated -= HandleActorUpdated;
            _turnOrderService.Clear();
            Reconnects.Clear();
            _enemies.Clear();

            if (ReferenceEquals(EncounterSessionLocator.Authority, this))
                EncounterSessionLocator.Authority = null;
            if (ReferenceEquals(EncounterSessionLocator.Manager, _encounterModeManager))
                EncounterSessionLocator.Manager = null;
        }

        public void RequestToggleEncounter()
        {
            if (!SessionRoleLocator.IsDungeonMaster)
                return;

            if (!IsNetworkActive())
            {
                ToggleEncounterLocal();
                return;
            }

            ToggleEncounterServerRpc();
        }

        public void RequestStartTurnOrder()
        {
            if (!SessionRoleLocator.IsDungeonMaster)
                return;

            if (!IsNetworkActive())
            {
                StartTurnOrderLocal();
                return;
            }

            StartTurnOrderServerRpc();
        }

        public void RequestEndTurn()
        {
            if (!SessionRoleLocator.IsDungeonMaster)
                return;

            if (!IsNetworkActive())
            {
                AdvanceTurnLocal();
                return;
            }

            EndTurnServerRpc();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void ToggleEncounterServerRpc(RpcParams rpcParams = default)
        {
            if (!IsServerHostSender(rpcParams))
                return;

            bool next = !_isEncounterActive.Value;
            _isEncounterActive.Value = next;
            if (!next)
            {
                _turnOrderService.Clear();
                _currentTurnActorId.Value = NoTurnActor;
                ResetAllBudgets();
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void StartTurnOrderServerRpc(RpcParams rpcParams = default)
        {
            if (!IsServerHostSender(rpcParams))
                return;

            _isEncounterActive.Value = true;
            RollInitiativeAndStartTurn();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void EndTurnServerRpc(RpcParams rpcParams = default)
        {
            if (!IsServerHostSender(rpcParams))
                return;

            if (_turnOrderService.AdvancePending) return;
            if (HasUnresolvedProjectiles())
                _turnOrderService.QueueAdvance();
            else
                AdvanceTurnServer();
        }

        private static bool HasUnresolvedProjectiles()
        {
            foreach (var actor in ActorRegistry.Actors)
                if (actor?.Transform != null &&
                    actor.Transform.TryGetComponent<NetworkCharacterIdentity>(out var identity) &&
                    identity.IsSpawned && identity.HasUnresolvedProjectile)
                    return true;
            return false;
        }

        // Damage resolves in each identity's Update. Evaluate death saves and budgets afterwards.
        private void LateUpdate()
        {
            if (IsSpawned && IsServer && _turnOrderService.AdvancePending && !HasUnresolvedProjectiles())
                AdvanceTurnServer();
        }

        private void HandleEncounterActiveChanged(bool previous, bool current)
        {
            if (IsServer && !current)
                foreach (var client in NetworkManager.ConnectedClientsList)
                    if (client.PlayerObject && client.PlayerObject.TryGetComponent<NetworkCharacterIdentity>(out var actor))
                        actor.StowWeapon();
            if (!current) Reconnects.ClearEncounterPositions();
            ApplyEncounterActive(current);
            EncounterActiveChanged?.Invoke(current);
        }

        private void HandleTurnActorChanged(ulong previous, ulong current)
        {
            TurnActorChanged?.Invoke(current);
        }

        private void HandleActorRegistered(IActor actor)
        {
            if (!IsServer || actor == null || !_isEncounterActive.Value || !CanParticipate(actor))
                return;

            bool hadTurns = _turnOrderService.HasTurns;
            if (!_turnOrderService.TryAddActor(actor.ActorId))
                return;

            var participant = actor.Transform?.GetComponent<NetworkEncounterParticipant>();
            participant?.ResetTurnMovementServer();
            actor.Transform?.GetComponent<NetworkCharacterIdentity>()?.ResetAttackActionServer();

            if (!hadTurns)
            {
                _currentTurnActorId.Value = actor.ActorId;
                ResetBudgetsForTurnActor(actor.ActorId);
            }
        }

        private void HandleActorUnregistered(IActor actor)
        {
            if (!IsServer || actor == null) return;
            _enemies.Remove(actor.ActorId);
            RemoveFromTurnOrder(actor.ActorId);
        }

        private void RemoveFromTurnOrder(ulong actorId)
        {
            ulong previous = _turnOrderService.CurrentActorId;
            if (!_turnOrderService.RemoveActor(actorId)) return;
            ulong next = _turnOrderService.CurrentActorId;
            _currentTurnActorId.Value = next;
            if (next != previous) ResetBudgetsForTurnActor(next);
        }

        private void HandleActorUpdated(IActor actor)
        {
            if (!IsServer || !IsEncounterActive || actor == null) return;
            if (actor.ActorId == DeathSaveDueActorId)
            {
                var identity = actor.Transform?.GetComponent<NetworkCharacterIdentity>();
                if (identity == null || CharacterCombatStateRules.GetLifeStatus(identity.CombatState) != CharacterLifeStatus.Dying)
                    _deathSaveDue.Value = NoTurnActor;
            }
            if (CanParticipate(actor)) HandleActorRegistered(actor);
            else
            {
                actor.Transform?.GetComponent<PlayerController>()?.CancelEncounterGridMovement();
                RemoveFromTurnOrder(actor.ActorId);
            }
        }

        private static bool CanParticipate(IActor actor)
        {
            var identity = actor?.Transform?.GetComponent<NetworkCharacterIdentity>();
            return identity != null && identity.IsSpawned && EncounterRosterPolicy.CanParticipate(
                identity.NetworkObject.IsPlayerObject, actor.Sheet != null, identity.CurrentHitPoints);
        }

        private void ApplyEncounterActive(bool isActive)
        {
            if (_encounterModeManager == null)
                return;

            if (isActive && !_encounterModeManager.IsEncounterModeActive)
                _encounterModeManager.ApplyEncounterActive(true);
            else if (!isActive && _encounterModeManager.IsEncounterModeActive)
                _encounterModeManager.ApplyEncounterActive(false);
        }

        private void ToggleEncounterLocal()
        {
            bool next = _encounterModeManager != null && !_encounterModeManager.IsEncounterModeActive;
            ApplyEncounterActive(next);
            EncounterActiveChanged?.Invoke(next);
            if (!next)
            {
                _turnOrderService.Clear();
                TurnActorChanged?.Invoke(NoTurnActor);
            }
        }

        private void StartTurnOrderLocal()
        {
            ApplyEncounterActive(true);
            EncounterActiveChanged?.Invoke(true);
            RollInitiativeAndStartTurnLocal();
        }

        private void AdvanceTurnLocal()
        {
            if (!_turnOrderService.HasTurns)
                return;

            ulong nextActor = _turnOrderService.Advance();
            ResetBudgetsForTurnActor(nextActor);
            TurnActorChanged?.Invoke(nextActor);
        }

        private void RollInitiativeAndStartTurn()
        {
            RollInitiativeAndStartTurnLocal();
            ulong actorId = _turnOrderService.CurrentActorId;
            _currentTurnActorId.Value = actorId;
            ResetBudgetsForTurnActor(actorId);
        }

        private void RollInitiativeAndStartTurnLocal()
        {
            _turnOrderService.RollInitiative(BuildInitiativeParticipants(), _initiativeRoller);
        }

        private IEnumerable<(ulong actorId, int initiativeModifier)> BuildInitiativeParticipants()
        {
            foreach (var actor in ActorRegistry.Actors)
            {
                if (actor == null || !CanParticipate(actor))
                    continue;

                int mod = 0;
                if (actor.Sheet is DnD5eCharacterData data)
                    mod = data.initiativeModifier;
                else if (actor.DataService?.GetCharacterSheet() is DnD5eCharacterData sheet)
                    mod = sheet.initiativeModifier;

                yield return (actor.ActorId, mod);
            }
        }

        private void AdvanceTurnServer()
        {
            if (!_turnOrderService.HasTurns)
                return;

            ulong nextActor = _turnOrderService.Advance();
            _currentTurnActorId.Value = nextActor;
            ResetBudgetsForTurnActor(nextActor);
        }

        private void ResetBudgetsForTurnActor(ulong actorId)
        {
            _deathSaveDue.Value = NoTurnActor;
            if (actorId == NoTurnActor)
                return;

            var actor = ActorRegistry.GetById(actorId);
            if (actor?.Transform == null)
                return;

            var participant = actor.Transform.GetComponent<NetworkEncounterParticipant>();
            participant?.ResetTurnMovementServer();
            var identity = actor.Transform.GetComponent<NetworkCharacterIdentity>();
            identity?.ResetAttackActionServer();
            if (IsEncounterActive && identity != null &&
                CharacterCombatStateRules.GetLifeStatus(identity.CombatState) == CharacterLifeStatus.Dying)
                _deathSaveDue.Value = actorId;
        }

        private static bool IsServerHostSender(RpcParams rpcParams)
        {
            return rpcParams.Receive.SenderClientId == NetworkManager.ServerClientId;
        }

        private static bool IsNetworkActive()
        {
            return NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        }
    }
}
