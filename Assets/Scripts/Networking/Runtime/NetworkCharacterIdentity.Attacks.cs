using GameCore.Combat.Feedback;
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
        private readonly NetworkVariable<bool> _bonusActionAvailable = new(true,
            NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private AuthoritativeAttackService _attacks;
        private ulong _nextAttackRequestId;
        private ulong _pendingAttackRequestId;
        private Action<CombatActionResult> _attackCompleted;
        private readonly PendingProjectileDamage _incoming = new();
        private (double time, ulong request, CombatActionResultNetwork result)? _outgoing;

        internal bool HasUnresolvedProjectile => _outgoing.HasValue || _incoming.HasPending;

        private void Update()
        {
            if (!IsSpawned || !IsServer) return;
            double now = NetworkManager.ServerTime.Time;
            if (_incoming.Due(now))
                ApplyCombatStateAuthoritative(_incoming.Resolve(now, CombatState, MaxHitPoints, GetSheetData()));
            if (_outgoing is { } shot && now >= shot.time)
            {
                _outgoing = null;
                AttackResultOwnerRpc(shot.request, shot.result);
            }
        }

        public bool IsNetworkCombatActive => IsNetworkActive();
        public bool IsAttackPending => _pendingAttackRequestId != 0;
        public bool IsActionAvailable => CanMoveAndAct && _actionAvailable.Value;
        public bool IsBonusActionAvailable => CanMoveAndAct && _bonusActionAvailable.Value;

        private AuthoritativeAttackService Attacks => _attacks ??= new AuthoritativeAttackService(
            new CombatActionExecutor(new AttackStatBuilder(RulesetCalculatorFactory.GetDefaultCalculator()),
                new AttackResolutionService(), new UnityRandomSource()));

        public void RequestAttack(string attackId, IActor target, Action<CombatActionResult> completed)
        {
            var targetIdentity = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!IsSpawned || !IsOwner || targetIdentity == null || !targetIdentity.IsSpawned || IsAttackPending)
            {
                completed?.Invoke(CombatActionResult.Failed(CombatFailureReason.InvalidTarget,
                    _playerActor?.DisplayName, target?.DisplayName, LongswordAttackDefinition.ForSheet(GetSheetData()).DisplayName));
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
            // Missing encounter authority is not permission to bypass turn validation.
            var context = authority == null
                ? new EncounterContext(true, false)
                : new EncounterContext(authority.IsEncounterActive,
                    EncounterTurnPolicy.CanAct(authority.IsEncounterActive,
                        authority.CurrentTurnActorId, _playerActor?.ActorId ?? 0));
            var equippedAttack = LongswordAttackDefinition.ForSheet(_playerActor?.Sheet);
            var ranged = equippedAttack is RangedAttack equippedRanged && equippedAttack.AttackId == attackId
                ? equippedRanged : RangedAttack.Find(attackId);
            bool inRange = target != null && (ranged != null
                ? ranged.InRange(transform.position, target.transform.position, EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f)
                : WithinReach(target.transform));
            double started = NetworkManager.ServerTime.Time;
            double impact = ranged != null && target != null
                ? started + ProjectileFlight.Release + ProjectileFlight.TravelTime(transform.position, target.transform.position)
                : 0;
            int previousHp = target != null ? target.CurrentHitPoints : 0;
            var result = Attacks.Execute(requestId, rpcParams.Receive.SenderClientId, OwnerClientId, attackId,
                CanMoveAndAct ? ActorCombatBridge.CreateAttackParticipant(_playerActor) : null,
                target != null && target.IsSpawned && target.GetSheetData() != null
                    ? new ServerDamageable(target, impact) : null,
                target == this, inRange, context);
            _actionAvailable.Value = Attacks.ActionAvailable;
            var response = CombatActionResultNetwork.FromCore(result);
            if (result.Succeeded && ranged != null)
                _outgoing = (impact, requestId, response);
            else
                AttackResultOwnerRpc(requestId, response);
            if (!result.Succeeded || target == null) return;
            if (ranged == null)
                AttackAnimationFeedback.PlayIfCompleted(transform, result, target.transform,
                    lostHitPoints: target.CurrentHitPoints < previousHp);
            else
                ProjectileRpc(targetId, transform.position, target.transform.position, started,
                    result.AttackOutcome.DidHit, result.AttackOutcome.DamageAmount,
                    ranged == RangedAttack.FireBolt, ranged == RangedAttack.RayOfFrost,
                    ranged == RangedAttack.ChillTouch,
                    CombatGear.UsesBowDraw(ranged.WeaponName) ? CombatProp.Bow : CombatGear.Focus(GetSheetData()));
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void ProjectileRpc(ulong targetId, UnityEngine.Vector3 origin, UnityEngine.Vector3 end,
            double started, bool hit, int damage, bool fire, bool cold, bool chillTouch, CombatProp focus)
        {
            var manager = NetworkManager;
            if (manager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var victim))
                ProjectileFlight.Play(transform, victim.transform, origin, end, hit, damage,
                    () => manager.ServerTime.Time - started, fire, focus, cold, chillTouch);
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
            _bonusActionAvailable.Value = true;
        }

        public bool TrySpendActionServer()
        {
            if (!IsServer || !CanMoveAndAct || !Attacks.TrySpendAction()) return false;
            _actionAvailable.Value = false;
            return true;
        }

        public bool TrySpendBonusActionServer()
        {
            if (!IsServer || !CanMoveAndAct || !_bonusActionAvailable.Value) return false;
            _bonusActionAvailable.Value = false;
            return true;
        }

        // This adapter is created only by the server request handler. It bypasses local-player
        // sheet editing permissions, never bypassing the attack validation above.
        private sealed class ServerDamageable : ICriticalDamageable
        {
            private readonly NetworkCharacterIdentity _target;
            private readonly double _impact;
            public ServerDamageable(NetworkCharacterIdentity target, double impact)
            {
                _target = target;
                _impact = impact;
            }
            public string DisplayName => _target._playerActor.DisplayName;
            public int ArmorClass => ActorCombatBridge.GetArmorClass(_target._playerActor);
            public int CurrentHitPoints => _target.CurrentHitPoints;
            public int MaxHitPoints => _target.MaxHitPoints;
            public bool IsDestroyed => CharacterCombatStateRules.GetLifeStatus(_target.CombatState) == CharacterLifeStatus.Dead;
            public void ApplyDamage(int amount) => ApplyDamage(amount, false);
            public void ApplyDamage(int amount, bool critical)
            {
                if (!_target.IsServer || amount <= 0) return;
                if (_impact > 0)
                {
                    _target._incoming.Schedule(_impact, amount, critical);
                    return;
                }
                _target.ApplyCombatStateAuthoritative(CharacterCombatStateRules.ApplyDamage(
                    _target.CombatState, MaxHitPoints, amount, critical, _target.GetSheetData()), melee: true);
            }
        }
    }
}
