using NUnit.Framework;
using GameCore.PlayerData;

namespace GameCore.Tests.EditMode
{
    public class CharacterCombatStateRulesTests
    {
        [TestCase(false, 0, 0, true)]
        [TestCase(true, 0, 0, false)]
        [TestCase(true, 2, 1, false)]
        [TestCase(true, 1, 0, false)]
        [TestCase(true, 1, 2, false)]
        [TestCase(true, 1, 1, true)]
        public void DyingActorNeedsItsOwnUnspentTurnInEncounter(bool active, int current, int due, bool allowed)
        {
            Assert.AreEqual(allowed, CharacterCombatStateRules.CanRollDeathSave(default, active,
                1, (ulong)current, (ulong)due));
        }

        [TestCase(0, 0, 0, false, false, true)]
        [TestCase(0, 3, 0, false, false, false)]
        [TestCase(0, 0, 3, false, false, false)]
        [TestCase(1, 0, 0, true, false, false)]
        [TestCase(1, 0, 0, false, true, false)]
        public void MovementActionsAndSavesRespectLifeState(int hp, int successes, int failures,
            bool unconscious, bool canAct, bool canRoll)
        {
            var state = new CharacterCombatState
            {
                CurrentHitPoints = hp, TemporaryHitPoints = 5,
                DeathSaveSuccesses = successes, DeathSaveFailures = failures,
                ConditionFlags = (uint)(unconscious ? DnD5eConditionFlags.Unconscious : DnD5eConditionFlags.Prone)
            };
            Assert.AreEqual(canAct, CharacterCombatStateRules.CanMoveAndAct(state));
            Assert.AreEqual(canRoll, CharacterCombatStateRules.CanRollDeathSave(state, true, 1, 1, 1));
        }

        [Test]
        public void ClampDeathSaveCount_ClampsToZeroAndThree()
        {
            Assert.AreEqual(0, CharacterCombatStateRules.ClampDeathSaveCount(-1));
            Assert.AreEqual(3, CharacterCombatStateRules.ClampDeathSaveCount(9));
            Assert.AreEqual(2, CharacterCombatStateRules.ClampDeathSaveCount(2));
        }

        [Test]
        public void ClampExhaustion_ClampsToZeroAndSix()
        {
            Assert.AreEqual(0, CharacterCombatStateRules.ClampExhaustion(-2));
            Assert.AreEqual(6, CharacterCombatStateRules.ClampExhaustion(99));
            Assert.AreEqual(4, CharacterCombatStateRules.ClampExhaustion(4));
        }

        [Test]
        public void ClampTemporaryHitPoints_FloorsAtZero()
        {
            Assert.AreEqual(0, CharacterCombatStateRules.ClampTemporaryHitPoints(-3));
            Assert.AreEqual(7, CharacterCombatStateRules.ClampTemporaryHitPoints(7));
        }

        [TestCase(9, 0, 1)]
        [TestCase(10, 1, 0)]
        [TestCase(19, 1, 0)]
        [TestCase(1, 0, 2)]
        public void DeathSaveUsesNaturalD20(int roll, int successes, int failures)
        {
            var state = CharacterCombatStateRules.ApplyDeathSave(default, 20, roll);
            Assert.AreEqual(successes, state.DeathSaveSuccesses);
            Assert.AreEqual(failures, state.DeathSaveFailures);
        }

        [Test]
        public void NaturalTwentyRevivesAndClearsSavesWithoutRemovingManualConditions()
        {
            var state = new CharacterCombatState { DeathSaveSuccesses = 2, DeathSaveFailures = 2,
                ConditionFlags = (uint)DnD5eConditionFlags.Poisoned };
            state = CharacterCombatStateRules.ApplyDeathSave(state, 20, 20);
            Assert.AreEqual(1, state.CurrentHitPoints);
            Assert.Zero(state.DeathSaveSuccesses);
            Assert.Zero(state.DeathSaveFailures);
            Assert.AreEqual((uint)DnD5eConditionFlags.Poisoned, state.ConditionFlags);
        }

        [TestCase(1, 3, CharacterLifeStatus.Dead)]
        [TestCase(10, 0, CharacterLifeStatus.Stable)]
        public void ThirdResultEndsDeathSaves(int roll, int failures, CharacterLifeStatus status)
        {
            var state = new CharacterCombatState { DeathSaveSuccesses = 2, DeathSaveFailures = 2 };
            state = CharacterCombatStateRules.ApplyDeathSave(state, 20, roll);
            Assert.AreEqual(failures, state.DeathSaveFailures);
            Assert.AreEqual(status, CharacterCombatStateRules.GetLifeStatus(state));
            Assert.AreEqual(state, CharacterCombatStateRules.ApplyDeathSave(state, 20, 20));
        }

        [Test]
        public void StableDamageStartsNewFailuresAndHealingWakesLivingOnly()
        {
            var state = CharacterCombatStateRules.Apply(default, 20, CombatSheetEdit.Stabilize, 0);
            Assert.AreEqual(CharacterLifeStatus.Stable, CharacterCombatStateRules.GetLifeStatus(state));
            state = CharacterCombatStateRules.ApplyDamage(state, 20, 1, true);
            Assert.Zero(state.DeathSaveSuccesses);
            Assert.AreEqual(2, state.DeathSaveFailures);
            state = CharacterCombatStateRules.ApplyDamage(state, 20, 1);
            Assert.AreEqual(CharacterLifeStatus.Dead, CharacterCombatStateRules.GetLifeStatus(state));
            Assert.AreEqual(state, CharacterCombatStateRules.Apply(state, 20, CombatSheetEdit.AdjustHp, 5));
            Assert.AreEqual(state, CharacterCombatStateRules.Apply(state, 20, CombatSheetEdit.Stabilize, 0));
            state = CharacterCombatStateRules.Apply(state, 20, CombatSheetEdit.Revive, 1);
            Assert.AreEqual(1, state.CurrentHitPoints);
            Assert.Zero(state.DeathSaveFailures);
        }

        [TestCase(10, 0, 10, CharacterLifeStatus.Dying)]
        [TestCase(10, 0, 29, CharacterLifeStatus.Dying)]
        [TestCase(10, 0, 30, CharacterLifeStatus.Dead)]
        [TestCase(10, 5, 30, CharacterLifeStatus.Dying)]
        [TestCase(0, 0, 20, CharacterLifeStatus.Dead)]
        [TestCase(10, 0, int.MaxValue, CharacterLifeStatus.Dead)]
        public void DamageUsesRemainderForInstantDeath(int hp, int temp, int damage, CharacterLifeStatus status)
        {
            var state = new CharacterCombatState { CurrentHitPoints = hp, TemporaryHitPoints = temp };
            state = CharacterCombatStateRules.ApplyDamage(state, 20, damage);
            Assert.Zero(state.CurrentHitPoints);
            Assert.AreEqual(status, CharacterCombatStateRules.GetLifeStatus(state));
        }

        [Test]
        public void ManualCorrectionsRemainIndependentAndInvalidRollsDoNothing()
        {
            var state = new CharacterCombatState { DeathSaveFailures = 3 };
            state = CharacterCombatStateRules.Apply(state, 20, CombatSheetEdit.SetHp, 5);
            Assert.AreEqual(3, state.DeathSaveFailures);
            Assert.AreEqual(CharacterLifeStatus.Conscious, CharacterCombatStateRules.GetLifeStatus(state));
            Assert.AreEqual(state, CharacterCombatStateRules.ApplyDeathSave(state, 20, 1));
            state = default;
            Assert.AreEqual(state, CharacterCombatStateRules.ApplyDeathSave(state, 20, 0));
            Assert.AreEqual(state, CharacterCombatStateRules.ApplyDeathSave(state, 20, 21));
        }

        [Test]
        public void TemporaryHpDoesNotPreventFailureOrPreserveStabilityAtZero()
        {
            var state = new CharacterCombatState { TemporaryHitPoints = 5, DeathSaveSuccesses = 3 };
            state = CharacterCombatStateRules.ApplyDamage(state, 20, 1);
            Assert.AreEqual(4, state.TemporaryHitPoints);
            Assert.Zero(state.DeathSaveSuccesses);
            Assert.AreEqual(1, state.DeathSaveFailures);
        }

        [Test]
        public void OfflineCriticalDamageIntentRetainsTwoFailures()
        {
            var state = CharacterCombatStateRules.Apply(default, 20, CombatSheetEdit.AdjustHp, -1, 1);
            Assert.AreEqual(2, state.DeathSaveFailures);
        }

        [TestCase(0, 0, "Dying 0/0")]
        [TestCase(3, 0, "Stable")]
        [TestCase(0, 3, "Dead")]
        public void DmSummaryDistinguishesZeroHpOutcomes(int successes, int failures, string label)
        {
            Assert.AreEqual(label, CharacterCombatStatusFormatter.FormatSummary(
                new CharacterCombatState { DeathSaveSuccesses = successes, DeathSaveFailures = failures }, 20));
        }
    }
}
