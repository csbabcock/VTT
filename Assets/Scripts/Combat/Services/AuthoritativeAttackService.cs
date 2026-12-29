using System;
using GameCore.Combat.ActionEconomy;
using GameCore.Combat.Definitions;
using GameCore.Combat.Models;

namespace GameCore.Combat.Services
{
    /// <summary>One server-owned instance per spawned attacker. Inputs other than intent come from the host.</summary>
    public sealed class AuthoritativeAttackService
    {
        private readonly CombatActionExecutor _executor;
        private readonly ActionEconomyTracker _economy = new();
        private ulong _lastRequestId;

        public AuthoritativeAttackService(CombatActionExecutor executor) =>
            _executor = executor ?? throw new ArgumentNullException(nameof(executor));

        public bool ActionAvailable => _economy.CanSpend(ActionCostKind.Action);
        public void ResetForNewTurn() => _economy.ResetForNewTurn();
        public bool TrySpendAction() => _economy.TrySpend(ActionCostKind.Action);

        public CombatActionResult Execute(
            ulong requestId, ulong senderId, ulong ownerId, string attackId,
            IAttackParticipant attacker, IDamageable target,
            bool selfTarget, bool withinRange, EncounterContext context)
        {
            var attack = attackId == RangedAttack.FireBolt.AttackId && RangedAttack.CanUseFireBolt(attacker?.Sheet)
                ? RangedAttack.FireBolt : attackId == RangedAttack.ChillTouch.AttackId &&
                RangedAttack.CanUseChillTouch(attacker?.Sheet) ? RangedAttack.ChillTouch :
                attackId == RangedAttack.RayOfFrost.AttackId &&
                RangedAttack.CanUseRayOfFrost(attacker?.Sheet) ? RangedAttack.RayOfFrost :
                attackId == RangedAttack.GuidingBolt.AttackId &&
                RangedAttack.CanUseGuidingBolt(attacker?.Sheet) ? RangedAttack.GuidingBolt :
                LongswordAttackDefinition.ForSheet(attacker?.Sheet);
            CombatActionResult Reject(CombatFailureReason reason) => CombatActionResult.Failed(
                reason, attacker?.DisplayName, target?.DisplayName, attack.DisplayName);

            // An unrelated sender cannot poison the owner's sequence. Reliable requests are monotonic
            // for the lifetime of this spawned actor, including rejected requests and later turns.
            if (senderId != ownerId)
                return Reject(CombatFailureReason.NoPermissionToApplyDamage);
            if (requestId == 0 || requestId <= _lastRequestId)
                return Reject(CombatFailureReason.DuplicateRequest);
            _lastRequestId = requestId;

            if (attackId != attack.AttackId)
                return Reject(CombatFailureReason.UnknownAttack);
            if (attacker?.Sheet == null || target == null)
                return Reject(CombatFailureReason.InvalidTarget);
            if (selfTarget)
                return Reject(CombatFailureReason.SelfTarget);
            if (!withinRange)
                return Reject(CombatFailureReason.OutOfRange);

            return _executor.TryExecute(attack,
                attacker, target, context, _economy);
        }
    }
}
