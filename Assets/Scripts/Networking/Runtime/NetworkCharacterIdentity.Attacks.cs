using System;
using GameCore.Actors;
using GameCore.Combat;
using GameCore.Combat.Adapters;
using GameCore.Combat.Definitions;
using GameCore.Combat.Models;
using GameCore.Combat.Services;
using GameCore.Combat.Targeting;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using Unity.Netcode;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity : ICombatAttackClient
    {
        private readonly NetworkVariable<bool> _actionAvailable = new(true,
            NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private AuthoritativeAttackService _attacks;
        private ulong _nextAttackRequestId;
        private ulong _pendingAttackRequestId;
        private Action<CombatActionResult> _attackCompleted;

        public bool IsNetworkCombatActive => IsNetworkActive();
        public bool IsAttackPending => _pendingAttackRequestId != 0;
        public bool IsActionAvailable => CanMoveAndAct && _actionAvailable.Value;

        private AuthoritativeAttackService Attacks => _attacks ??= new AuthoritativeAttackService(
            new CombatActionExecutor(new AttackStatBuilder(RulesetCalculatorFactory.GetDefaultCalculator()),
                new AttackResolutionService(), new UnityRandomSource()));

        public void RequestAttack(string attackId, IActor target, Action<CombatActionResult> completed)
        {
            var targetIdentity = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!IsSpawned || !IsOwner || targetIdentity == null || !targetIdentity.IsSpawned || IsAttackPending)
            {
                completed?.Invoke(CombatActionResult.Failed(CombatFailureReason.InvalidTarget,
                    _playerActor?.DisplayName, target?.DisplayName, UnarmedStrikeAttackDefinition.WeaponNameValue));
                return;
            }

            _pendingAttackRequestId = ++_nextAttackRequestId;
            _attackCompleted = completed;
            RequestAttackServerRpc(_pendingAttackRequestId, targetIdentity.NetworkObjectId, attackId);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void RequestAttackServerRpc(ulong requestId, ulong targetId, string attackId, RpcParams rpcParams = default)
        {
            if (!IsServer || rpcParams.Receive.SenderClientId != OwnerClientId)
                return;

            NetworkCharacterIdentity target = null;
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var targetObject))
                target = targetObject.GetComponent<NetworkCharacterIdentity>();

            var authority = EncounterSessionLocator.Authority;
            var manager = EncounterSessionLocator.Manager;
            // Missing encounter authority is not permission to bypass turn validation.
            var context = authority == null
                ? new EncounterContext(true, false)
                : new EncounterContext(authority.IsEncounterActive,
                    EncounterTurnPolicy.CanAct(authority.IsEncounterActive,
                        authority.CurrentTurnActorId, _playerActor?.ActorId ?? 0));
            bool inRange = target != null && MeleeRangeQuery.IsWithinMeleeReach(
                _playerActor, target._playerActor, manager?.GridGenerator, manager != null ? manager.GridCellSize : 1.524f);
            var result = Attacks.Execute(requestId, rpcParams.Receive.SenderClientId, OwnerClientId, attackId,
                CanMoveAndAct ? ActorCombatBridge.CreateAttackParticipant(_playerActor) : null,
                target != null && target.IsSpawned && target.GetSheetData() != null
                    ? new ServerDamageable(target) : null,
                target == this, inRange, context);
            _actionAvailable.Value = Attacks.ActionAvailable;
            AttackResultOwnerRpc(requestId, CombatActionResultNetwork.FromCore(result));
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void AttackResultOwnerRpc(ulong requestId, CombatActionResultNetwork result)
        {
            if (requestId != _pendingAttackRequestId)
                return;
            CompletePendingAttack(result.ToCore());
        }

        private void CompletePendingAttack(CombatActionResult result)
        {
            var completed = _attackCompleted;
            _attackCompleted = null;
            _pendingAttackRequestId = 0;
            completed?.Invoke(result);
        }

        public void ResetAttackActionServer()
        {
            if (!IsServer) return;
            Attacks.ResetForNewTurn();
            _actionAvailable.Value = true;
        }

        public bool TrySpendActionServer()
        {
            if (!IsServer || !CanMoveAndAct || !Attacks.TrySpendAction()) return false;
            _actionAvailable.Value = false;
            return true;
        }

        // This adapter is created only by the server request handler. It bypasses local-player
        // sheet editing permissions, never bypassing the attack validation above.
        private sealed class ServerDamageable : ICriticalDamageable
        {
            private readonly NetworkCharacterIdentity _target;
            public ServerDamageable(NetworkCharacterIdentity target) => _target = target;
            public string DisplayName => _target._playerActor.DisplayName;
            public int ArmorClass => ActorCombatBridge.GetArmorClass(_target._playerActor);
            public int CurrentHitPoints => _target.CurrentHitPoints;
            public int MaxHitPoints => _target.MaxHitPoints;
            public bool IsDestroyed => CharacterCombatStateRules.GetLifeStatus(_target.CombatState) == CharacterLifeStatus.Dead;
            public void ApplyDamage(int amount) => ApplyDamage(amount, false);
            public void ApplyDamage(int amount, bool critical)
            {
                if (!_target.IsServer || amount <= 0) return;
                _target.ApplyCombatStateAuthoritative(CharacterCombatStateRules.ApplyDamage(
                    _target.CombatState, MaxHitPoints, amount, critical, _target.GetSheetData()));
            }
        }
    }
}
