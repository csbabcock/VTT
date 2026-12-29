using GameCore.PlayerData;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public sealed class SpareTheDyingRulesTests
    {
        private DnD5eCharacterData _sheet;
        private CharacterCombatState _caster;
        private CharacterCombatState _target;

        [SetUp]
        public void SetUp()
        {
            _sheet = new DnD5eCharacterData
            {
                level = 9,
                intelligence = 17,
                authoredSpellIds = new System.Collections.Generic.List<string> { "spell.spare-the-dying" }
            };
            _caster = CharacterCombatState.FromSheet(_sheet);
            _target = new CharacterCombatState { CurrentHitPoints = 0, DeathSaveFailures = 1 };
        }

        [Test]
        public void StabilizesDyingTargetWithoutRestoringHitPoints()
        {
            string error = SpareTheDyingRules.Resolve(_sheet, ref _caster, ref _target, 60, true, true);

            Assert.IsNull(error);
            Assert.AreEqual(0, _target.CurrentHitPoints);
            Assert.AreEqual(CharacterLifeStatus.Stable, CharacterCombatStateRules.GetLifeStatus(_target));
            Assert.AreEqual(3, _target.DeathSaveSuccesses);
            Assert.AreEqual(0, _target.DeathSaveFailures);
        }

        [Test]
        public void RefusesConsciousStableOrDeadTargets()
        {
            var conscious = new CharacterCombatState { CurrentHitPoints = 1 };
            Assert.AreEqual("Target must be at 0 HP and dying.",
                SpareTheDyingRules.Resolve(_sheet, ref _caster, ref conscious, 60, true, true));

            var stable = new CharacterCombatState { CurrentHitPoints = 0, DeathSaveSuccesses = 3 };
            Assert.AreEqual("Target must be at 0 HP and dying.",
                SpareTheDyingRules.Resolve(_sheet, ref _caster, ref stable, 60, true, true));

            var dead = new CharacterCombatState { CurrentHitPoints = 0, DeathSaveFailures = 3 };
            Assert.AreEqual("Cannot stabilize a dead creature.",
                SpareTheDyingRules.Resolve(_sheet, ref _caster, ref dead, 60, true, true));
        }

        [Test]
        public void RefusesOffTurnAndSpentActionWithoutMutation()
        {
            var before = _target;
            Assert.AreEqual("Wait for your turn",
                SpareTheDyingRules.Resolve(_sheet, ref _caster, ref _target, 60, false, true));
            Assert.AreEqual(before, _target);

            Assert.AreEqual("Action already used",
                SpareTheDyingRules.Resolve(_sheet, ref _caster, ref _target, 60, true, false));
            Assert.AreEqual(before, _target);
        }
    }
}
