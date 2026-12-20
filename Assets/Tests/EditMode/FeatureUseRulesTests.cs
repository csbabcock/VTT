using System.Linq;
using GameCore.PlayerData;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class FeatureUseRulesTests
    {
        private static DnD5eCharacterData Sheet(string name = "Paladin", int level = 8) => new()
        {
            characterClass = name, level = level, charisma = 18, hitDice = $"{level}d10",
            useAuthoredMaxHitPoints = true, maxHitPoints = 40, currentHitPoints = 40,
            temporaryHitPoints = 3, exhaustionLevel = 1, hasInspiration = true
        };

        [TestCase("Bard", 4, LimitedFeature.BardicInspiration, 4, false)]
        [TestCase("Bard", 5, LimitedFeature.BardicInspiration, 4, true)]
        [TestCase("Paladin", 1, LimitedFeature.LayOnHands, 5, false)]
        [TestCase("Paladin", 9, LimitedFeature.LayOnHands, 45, false)]
        [TestCase("Paladin", 20, LimitedFeature.LayOnHands, 100, false)]
        [TestCase("Paladin", 8, LimitedFeature.DivineSense, 5, false)]
        [TestCase("Paladin", 3, LimitedFeature.ChannelDivinity, 1, true)]
        [TestCase("Fighter", 1, LimitedFeature.SecondWind, 1, true)]
        [TestCase("Fighter", 16, LimitedFeature.ActionSurge, 1, true)]
        [TestCase("Fighter", 17, LimitedFeature.ActionSurge, 2, true)]
        public void CountsAreBoundedAndRespectRestType(string name, int level, LimitedFeature feature,
            int maximum, bool shortRest)
        {
            var sheet = Sheet(name, level);
            var state = CharacterCombatState.FromSheet(sheet);
            for (int i = 0; i < maximum + 2; i++)
                state = FeatureUseRules.Record(state, sheet, feature, false, false, true);
            Assert.AreEqual(maximum, state.Features.Spent(feature));
            var rested = CharacterRestRules.Apply(state, sheet, RestKind.ShortRest, false, null);
            Assert.AreEqual(shortRest ? 0 : maximum, rested.Features.Spent(feature));
            Assert.AreEqual(0, rested.HitDiceUsed);
            Assert.AreEqual(3, rested.TemporaryHitPoints);
            Assert.AreEqual(1, rested.ExhaustionLevel);
            Assert.IsTrue(rested.HasInspiration);
            Assert.Zero(CharacterRestRules.Apply(state, sheet, RestKind.LongRest, false, null).Features.Spent(feature));
        }

        [TestCase("Fighter", 8, LimitedFeature.LayOnHands)]
        [TestCase("Paladin/Warlock", 8, LimitedFeature.LayOnHands)]
        [TestCase("Paladin", 2, LimitedFeature.ChannelDivinity)]
        [TestCase("Fighter", 1, LimitedFeature.ActionSurge)]
        [TestCase("Cleric/Wizard", 8, LimitedFeature.ChannelDivinity)]
        [TestCase("Wizard", 8, LimitedFeature.BardicInspiration)]
        [TestCase("Bard", 0, LimitedFeature.BardicInspiration)]
        [TestCase("Bard", 8, (LimitedFeature)255)]
        public void UnknownOrUnavailableFeaturesCannotBeSpent(string name, int level, LimitedFeature feature)
        {
            var sheet = Sheet(name, level);
            var state = CharacterCombatState.FromSheet(sheet);
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, feature, false, true, true));
        }

        [TestCase(int.MinValue)]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(21)]
        [TestCase(int.MaxValue)]
        public void InvalidPointAmountsAreRejectedInFull(int amount)
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            state.Features.LayOnHands = 20;
            const LimitedFeature id = LimitedFeature.LayOnHands;
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, true, amount));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, true, true, false, amount));
        }

        [Test]
        public void PointSpendingUsesLatestBalanceAndOnlyDmCanRefund()
        {
            const LimitedFeature id = LimitedFeature.LayOnHands;
            var sheet = Sheet();
            var before = CharacterCombatState.FromSheet(sheet);
            before.Features.DivineSense = 1;
            Assert.AreEqual(before, FeatureUseRules.Record(before, sheet, id, false, false, false, 24));
            var state = FeatureUseRules.Record(before, sheet, id, false, false, true, 24);
            Assert.AreEqual(24, state.Features.LayOnHands);
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, true, 24));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, true, false, true, 5));
            state = FeatureUseRules.Record(state, sheet, id, false, false, true, 16);
            Assert.AreEqual(40, state.Features.LayOnHands);
            state = FeatureUseRules.Record(state, sheet, id, true, true, false, 40);
            Assert.AreEqual(before, state);
        }

        [Test]
        public void OrdinaryUsesCannotBeBatched()
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, LimitedFeature.DivineSense, false, false, true, 2));
            state.Features.DivineSense = 3;
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, LimitedFeature.DivineSense, true, true, false, 2));
        }

        [Test]
        public void KnockoutStillAllowsDmCorrectionsAndOnlyLongRestRefillsPoints()
        {
            const LimitedFeature id = LimitedFeature.LayOnHands;
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            state.CurrentHitPoints = 0;
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, true, 15));
            state = FeatureUseRules.Record(state, sheet, id, false, true, false, 15);
            state = FeatureUseRules.Record(state, sheet, id, true, true, false, 5);
            state.ApplyToSheet(sheet);
            state = CharacterCombatState.FromSheet(sheet);
            Assert.Zero(state.CurrentHitPoints);
            Assert.AreEqual(10, state.Features.LayOnHands);
            state.CurrentHitPoints = 5;
            var rested = CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, _ => 5);
            Assert.AreEqual(10, rested.Features.LayOnHands);
            Assert.Zero(CharacterRestRules.Apply(rested, sheet, RestKind.LongRestWithFoodAndWater, false, null).Features.LayOnHands);
        }

        [Test]
        public void DmCanCorrectOffTurnAndAtZeroButOwnerCannot()
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            const LimitedFeature id = LimitedFeature.DivineSense;
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, false));
            state.CurrentHitPoints = 0;
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, true));
            var spent = FeatureUseRules.Record(state, sheet, id, false, true, false);
            Assert.AreEqual(1, spent.Features.Spent(id));
            Assert.AreEqual(state, FeatureUseRules.Record(spent, sheet, id, true, true, false));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, true, true, false));
            spent.CurrentHitPoints = 10;
            Assert.AreEqual(spent, FeatureUseRules.Record(spent, sheet, id, true, false, true));
        }

        [Test]
        public void HitDieRechargesOnlyShortPoolsAndBlockedRestPreservesBoth()
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            state.Features = new FeatureUses { DivineSense = 2, ChannelDivinity = 1 };
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, RestKind.ShortRest, true, null));
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, null));
            state.CurrentHitPoints = 30;
            var healed = CharacterRestRules.Apply(state, sheet, RestKind.SpendHitDie, false, _ => 5);
            Assert.AreEqual(35, healed.CurrentHitPoints);
            Assert.AreEqual(1, healed.HitDiceUsed);
            Assert.Zero(healed.Features.ChannelDivinity);
            Assert.AreEqual(2, healed.Features.DivineSense);
            state.CurrentHitPoints = 0;
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, RestKind.ShortRest, false, null));
        }

        [Test]
        public void SheetRoundTripKeepsExpenditureWithoutWritingSessionCountersToJson()
        {
            var sheet = Sheet("Bard");
            var state = CharacterCombatState.FromSheet(sheet);
            state.Features.BardicInspiration = 3;
            state.ApplyToSheet(sheet);
            sheet.charisma = 8;
            Assert.AreEqual(1, FeatureUseRules.Pools(sheet).Single().Maximum);
            Assert.AreEqual(state, CharacterCombatState.FromSheet(sheet));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, LimitedFeature.BardicInspiration, false, false, true));
            StringAssert.DoesNotContain("sessionFeatureUses", PlayerDataJsonLoader.ToJson(sheet, false));
        }
    }
}
