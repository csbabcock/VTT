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

        [Test]
        public void CureWoundsConsumesASlotOnlyOnValidCastAndRechargesOnLongRest()
        {
            var sheet = Sheet();
            var state = CharacterCombatState.FromSheet(sheet);
            int rolls = 0;
            int Roll(int sides) { Assert.AreEqual(8, sides); rolls++; return 5; }
            string Cast(bool turn, bool action) =>
                CureWoundsRules.Resolve(sheet, ref state, ref state, 40, turn, action, Roll);
            Assert.NotNull(Cast(true, true));
            state.CurrentHitPoints = 29;
            Assert.NotNull(Cast(false, true));
            Assert.NotNull(Cast(true, false));
            state.Features.FirstLevelSlotsSpent = 3;
            Assert.IsNull(Cast(true, true));
            var healed = state;
            Assert.AreEqual(38, healed.CurrentHitPoints);
            Assert.AreEqual(4, healed.Features.FirstLevelSlotsSpent);
            Assert.NotNull(Cast(true, true));
            Assert.AreEqual(1, rolls);
            var rested = CharacterRestRules.Apply(healed, sheet, RestKind.ShortRest, false, null);
            Assert.AreEqual(4, rested.Features.FirstLevelSlotsSpent);
            Assert.Zero(CharacterRestRules.Apply(rested, sheet, RestKind.LongRest, false, null).Features.FirstLevelSlotsSpent);
        }

        [Test]
        public void LayOnHandsRejectsInvalidRequestsAndAllowsDmCorrection()
        {
            var sheet = Sheet();
            var initial = CharacterCombatState.FromSheet(sheet);
            const LimitedFeature id = LimitedFeature.LayOnHands;
            var state = FeatureUseRules.Record(initial, sheet, id, false, false, true, 31);
            Assert.AreEqual(31, state.Features.LayOnHands);
            Assert.AreEqual(initial.CurrentHitPoints, state.CurrentHitPoints);
            foreach (int amount in new[] { -1, 0, 10, int.MaxValue })
                Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, true, amount));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, false, false, false, 2));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, true, false, true, 2));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, id, true, true, false, 32));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, LimitedFeature.DivineSense, false, true, true, 2));
            var corrected = FeatureUseRules.Record(state, sheet, id, true, true, false, 7);
            Assert.AreEqual(24, corrected.Features.LayOnHands);
        }

        [TestCase("Paladin", 8, LimitedFeature.LayOnHands, 40, false)]
        [TestCase("Bard", 4, LimitedFeature.BardicInspiration, 4, false)]
        [TestCase("Bard", 5, LimitedFeature.BardicInspiration, 4, true)]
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
