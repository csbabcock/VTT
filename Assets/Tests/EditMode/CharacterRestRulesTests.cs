using GameCore.PlayerData;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class CharacterRestRulesTests
    {
        private static DnD5eCharacterData Sheet() => new()
        {
            useAuthoredMaxHitPoints = true, maxHitPoints = 40, currentHitPoints = 10,
            constitution = 14, level = 8, hitDice = "2d8 + 6d6", hitDiceUsed = 1,
            temporaryHitPoints = 4, exhaustionLevel = 2, hasInspiration = true
        };

        [Test]
        public void MixedPoolUsesNextDieAndConstitutionOncePerRequest()
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            state = CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, sides => sides);
            Assert.AreEqual(20, state.CurrentHitPoints);
            Assert.AreEqual(2, state.HitDiceUsed);
            state = CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, sides => sides);
            state.ApplyToSheet(sheet);
            Assert.AreEqual(28, sheet.currentHitPoints);
            Assert.AreEqual(3, sheet.hitDiceUsed);
            Assert.AreEqual(4, sheet.temporaryHitPoints);
            Assert.AreEqual(2, sheet.exhaustionLevel);
            Assert.AreEqual("2d8 + 6d6", sheet.hitDice);
        }

        [TestCase(4, 10, 10)]
        [TestCase(14, 39, 40)]
        public void HealingIsBoundedAndStillSpendsDie(int constitution, int hp, int expected)
        {
            var sheet = Sheet();
            sheet.constitution = constitution;
            sheet.currentHitPoints = hp;
            var state = CharacterRestRules.Apply(CharacterCombatState.FromSheet(sheet), sheet,
                RestKind.SpendHitDie, false, _ => 1);
            Assert.AreEqual(expected, state.CurrentHitPoints);
            Assert.AreEqual(2, state.HitDiceUsed);
        }

        [TestCase("8d8", 8, 10)]
        [TestCase("8d8", 0, 40)]
        [TestCase("8d8 + 1d6", 0, 10)]
        [TestCase("8d20", 0, 10)]
        [TestCase("8d8 + bad", 0, 10)]
        [TestCase("", 0, 10)]
        [TestCase(null, 0, 10)]
        public void InvalidOrUnnecessarySpendDoesNotRoll(string pool, int used, int hp)
        {
            var sheet = Sheet();
            sheet.hitDice = pool;
            sheet.hitDiceUsed = used;
            sheet.currentHitPoints = hp;
            var state = CharacterCombatState.FromSheet(sheet);
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, null));
        }

        [TestCase(1, 1, 0)]
        [TestCase(5, 5, 3)]
        [TestCase(8, 1, 0)]
        [TestCase(8, 8, 4)]
        public void LongRestRecoversHalfRoundedDownWithMinimumOne(int level, int used, int remainingUsed)
        {
            var sheet = Sheet();
            sheet.level = level;
            sheet.hitDice = $"{level}d10";
            sheet.hitDiceUsed = used;
            var before = CharacterCombatState.FromSheet(sheet);
            var after = CharacterRestRules.Apply(before, sheet, RestKind.LongRest, false, null);
            Assert.AreEqual(remainingUsed, after.HitDiceUsed);
            Assert.AreEqual(40, after.CurrentHitPoints);
            Assert.Zero(after.TemporaryHitPoints);
            Assert.IsTrue(after.HasInspiration);
            Assert.AreEqual(2, after.ExhaustionLevel);
            Assert.AreEqual(1, CharacterRestRules.Apply(before, sheet, RestKind.LongRestWithFoodAndWater,
                false, null).ExhaustionLevel);
        }

        [TestCase(RestKind.SpendHitDie)]
        [TestCase(RestKind.LongRest)]
        [TestCase(RestKind.LongRestWithFoodAndWater)]
        public void EncounterOrUnconsciousBlocksRecovery(RestKind kind)
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, kind, true, null));
            state.ConditionFlags = (uint)DnD5eConditionFlags.Unconscious;
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, kind, false, null));
            state.ConditionFlags = 0;
            state.CurrentHitPoints = 0;
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, kind, false, null));
            state.DeathSaveFailures = 3;
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, kind, false, null));
        }
    }
}
