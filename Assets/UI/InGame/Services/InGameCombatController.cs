using System;
using GameCore.Actors;
using GameCore.Interaction;
using GameCore.Combat;
using GameCore.Combat.ActionEconomy;
using GameCore.Combat.Adapters;
using GameCore.Combat.Definitions;
using GameCore.Combat.Feedback;
using GameCore.Combat.Models;
using GameCore.Combat.Services;
using GameCore.Combat.Targeting;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Grid;
using GameCore.PlayerData.Rulesets;
using GameCore.UI.InGame.Services;
using UnityEngine;

namespace GameCore.UI.InGame
{
    public sealed class InGameCombatController
    {
        private readonly TargetingSession _targetingSession;
        private readonly Action<IActor> _onAttackTarget;
        private int _attackRevision;
        private IAttackDefinition _attack;
        private readonly CombatActionExecutor _executor;
        private readonly ActionEconomyTracker _actionEconomy = new();

        private readonly IActorTargetResolver _targetResolver;
        private readonly GameLogService _gameLogService;
        private readonly InGameUIView _view;
        private readonly Func<IActor> _getLocalActor;
        private readonly Func<EncounterContext> _getEncounterContext;
        private readonly Func<IGridGenerator> _getGridGenerator;
        private readonly Func<float> _getFeetPerWorldUnit;

        public InGameCombatController(
            GameLogService gameLogService,
            InGameUIView view,
            Func<IActor> getLocalActor,
            Func<EncounterContext> getEncounterContext,
            Func<IGridGenerator> getGridGenerator,
            Func<float> getFeetPerWorldUnit,
            IActorTargetResolver targetResolver = null,
            IRandomSource randomSource = null,
            TargetingSession targeting = null, Action<IActor> onAttackTarget = null)
        {
            _targetingSession = targeting ?? new TargetingSession();
            _onAttackTarget = onAttackTarget ?? CompleteAttackAgainstTarget;
            _gameLogService = gameLogService;
            _view = view;
            _getLocalActor = getLocalActor;
            _getEncounterContext = getEncounterContext;
            _getGridGenerator = getGridGenerator;
            _getFeetPerWorldUnit = getFeetPerWorldUnit;
            _targetResolver = targetResolver ?? new RendererScreenActorTargetResolver();

            var calculator = RulesetCalculatorFactory.GetDefaultCalculator();
            _executor = new CombatActionExecutor(
                new AttackStatBuilder(calculator),
                new AttackResolutionService(),
                randomSource ?? new UnityRandomSource());
        }

        public bool IsTargeting => _targetingSession.IsActive;

        public bool CanBeginEncounterAttack()
        {
            var client = GetAttackClient(_getLocalActor());
            if (client != null && client.IsNetworkCombatActive)
            {
                var networkContext = _getEncounterContext();
                return !client.IsAttackPending && (!networkContext.IsEncounterActive
                    || (networkContext.IsLocalTurnActive && client.IsActionAvailable));
            }
            EncounterContext context = _getEncounterContext();
            if (!context.IsEncounterActive)
                return true;

            return context.IsLocalTurnActive && _actionEconomy.CanSpend(ActionCostKind.Action);
        }

        public void BeginUnarmedStrikeTargeting() => BeginAttack(UnarmedStrikeAttackDefinition.Instance);

        public void BeginEquippedAttackTargeting() =>
            BeginAttack(LongswordAttackDefinition.ForSheet(_getLocalActor()?.Sheet));

        public void BeginFireBoltTargeting() => BeginAttack(RangedAttack.FireBolt);

        public void BeginChillTouchTargeting() => BeginAttack(RangedAttack.ChillTouch);

        public void BeginRayOfFrostTargeting() => BeginAttack(RangedAttack.RayOfFrost);

        private void BeginAttack(IAttackDefinition attack)
        {
            _targetingSession.BeginActor(_getLocalActor(), _targetResolver, _onAttackTarget);
            _attackRevision = _targetingSession.Revision;
            _attack = attack;
        }

        public void CancelTargeting() => _targetingSession.Cancel();
        public void ResetActionEconomyForNewTurn() => _actionEconomy.ResetForNewTurn();
        public IAttackDefinition ActiveAttack => _attackRevision == _targetingSession.Revision ? _attack : null;

        public CombatActionResult ExecuteAgainstActor(
            IAttackDefinition attack,
            IActor attackerActor,
            IActor targetActor)
        {
            string attackerName = CharacterSheetAuthorityHelper.GetDisplayName(attackerActor);
            string targetName = CharacterSheetAuthorityHelper.GetDisplayName(targetActor);
            string attackName = attack.DisplayName;

            // Network attacks must use the asynchronous request path below. Never roll locally.
            if (GetAttackClient(attackerActor)?.IsNetworkCombatActive == true)
                return CombatActionResult.Failed(CombatFailureReason.NoPermissionToApplyDamage,
                    attackerName, targetName, attackName);

            if (ReferenceEquals(attackerActor, targetActor))
            {
                return CombatActionResult.Failed(
                    CombatFailureReason.SelfTarget,
                    attackerName,
                    targetName,
                    attackName);
            }

            if (attack is RangedAttack ranged
                ? !ranged.InRange(attackerActor.Transform.position, targetActor.Transform.position, _getFeetPerWorldUnit())
                : !IsWithinMeleeReach(attackerActor, targetActor))
            {
                return CombatActionResult.Failed(
                    CombatFailureReason.OutOfRange,
                    attackerName,
                    targetName,
                    attackName);
            }

            IAttackParticipant attacker = ActorCombatBridge.CreateAttackParticipant(attackerActor);
            if (attacker == null)
            {
                return CombatActionResult.Failed(
                    CombatFailureReason.InvalidTarget,
                    attackerName,
                    targetName,
                    attackName);
            }

            IDamageable target = ActorCombatBridge.TryCreateDamageable(targetActor, attackerActor);
            if (target == null)
            {
                return CombatActionResult.Failed(
                    CombatFailureReason.InvalidTarget,
                    attackerName,
                    targetName,
                    attackName);
            }

            EncounterContext context = _getEncounterContext();

            int previousHp = target.CurrentHitPoints;
            CombatActionResult result = _executor.TryExecute(
                attack,
                attacker,
                target,
                context,
                context.IsEncounterActive ? _actionEconomy : null);

            if (result.Succeeded && attack is RangedAttack)
            {
                double start = Time.timeAsDouble;
                ProjectileFlight.Play(attackerActor.Transform, targetActor.Transform, attackerActor.Transform.position,
                    targetActor.Transform.position, result.AttackOutcome.DidHit, result.AttackOutcome.DamageAmount,
                    () => Time.timeAsDouble-start, attack == RangedAttack.FireBolt,
                    CombatGear.Focus(attackerActor.Sheet as PlayerData.DnD5eCharacterData),
                    attack == RangedAttack.RayOfFrost, attack == RangedAttack.ChillTouch);
            }
            else AttackAnimationFeedback.PlayIfCompleted(attackerActor.Transform, result, targetActor.Transform,
                lostHitPoints: target.CurrentHitPoints < previousHp);
            return result;
        }

        public void CompleteAttackAgainstTarget(IActor targetActor)
        {
            IAttackDefinition attack = ActiveAttack;
            IActor localActor = _getLocalActor();
            if (attack == null || localActor == null || targetActor == null)
            {
                CancelTargeting();
                return;
            }

            var client = GetAttackClient(localActor);
            if (client != null && client.IsNetworkCombatActive)
            {
                CancelTargeting();
                client.RequestAttack(attack.AttackId, targetActor, result =>
                {
                    PresentResult(attack, targetActor, result);
                });
                return;
            }

            PresentResult(attack, targetActor, ExecuteAgainstActor(attack, localActor, targetActor));
            CancelTargeting();
        }

        private void PresentResult(IAttackDefinition attack, IActor targetActor, CombatActionResult result)
        {
            if (_view == null)
                return;
            bool dealtDamage = result.Succeeded && result.AttackOutcome.DidHit && result.AttackOutcome.DamageAmount > 0;
            string damageType = dealtDamage ? GetDamageType(attack.WeaponName) : null;
            _view.AddLogEntry(_gameLogService.FormatCombatAttackRoll(result, damageType));

            if (attack is RangedAttack && dealtDamage && targetActor.Transform != null && !HasCombatDamageReceiver(targetActor))
                DamageFlashIndicator.Flash(targetActor.Transform);
        }

        private static ICombatAttackClient GetAttackClient(IActor actor) =>
            actor?.Transform?.GetComponent<ICombatAttackClient>();

        public bool IsWithinMeleeReach(IActor attacker, IActor target)
        {
            if (attacker?.Transform == null || target?.Transform == null)
                return false;

            return MeleeRangeQuery.IsWithinMeleeReach(
                attacker,
                target,
                _getGridGenerator(),
                _getFeetPerWorldUnit());
        }

        private static string GetDamageType(string weaponName)
        {
            if (weaponName == RangedAttack.FireBolt.DisplayName) return "Fire";
            if (weaponName == RangedAttack.ChillTouch.DisplayName) return "Necrotic";
            if (weaponName == RangedAttack.RayOfFrost.DisplayName) return "Cold";
            var props = RulesetCalculatorFactory.GetDefaultCalculator().GetWeaponProperties(weaponName);
            return props.HasValue ? props.Value.DamageType : string.Empty;
        }

        private static bool HasCombatDamageReceiver(IActor actor)
        {
            if (actor?.Transform == null)
                return false;

            var components = actor.Transform.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] is ICombatDamageReceiver)
                    return true;
            }

            return false;
        }
    }
}
