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

        private const LimitedFeature Endurance = LimitedFeature.RelentlessEndurance;

        private static DnD5eCharacterData Orc()
        {
            var sheet = Sheet("Fighter", 9);
            sheet.raceId = "race.orc";
            return sheet;
        }

        [TestCase(RestKind.ShortRest)]
        [TestCase(RestKind.SpendHitDie)]
        [TestCase(RestKind.LongRest)]
        [TestCase(RestKind.LongRestWithFoodAndWater)]
        public void OrcFighterRestRecoversOnlyEligiblePoolsOutsideCombat(RestKind kind)
        {
            var sheet = Orc();
            sheet.constitution = 14;
            var state = CharacterCombatStateRules.ApplyDamage(CharacterCombatState.FromSheet(sheet), 40, 43, sheet: sheet);
            state = FeatureUseRules.Record(state, sheet, Endurance, false, false, false);
            foreach (var feature in new[] { LimitedFeature.SecondWind, LimitedFeature.ActionSurge,
                         LimitedFeature.Indomitable, LimitedFeature.AdrenalineRush })
                state = FeatureUseRules.Record(state, sheet, feature, false, false, true);

            var longOnly = new FeatureUses { Indomitable = 1, AdrenalineRush = 1, Endurance = EnduranceState.Spent };
            var spent = longOnly;
            spent.SecondWind = spent.ActionSurge = 1;
            Assert.AreEqual(spent, state.Features);
            Assert.AreEqual(1, state.CurrentHitPoints);
            Assert.AreEqual(state, CharacterRestRules.Apply(state, sheet, kind, true,
                _ => throw new AssertionException("Blocked rest rolled a Hit Die.")));

            int rolls = 0;
            var rested = CharacterRestRules.Apply(state, sheet, kind, false, sides =>
            {
                Assert.AreEqual(10, sides);
                rolls++;
                return 5;
            });
            bool longRest = kind is RestKind.LongRest or RestKind.LongRestWithFoodAndWater;
            bool spendDie = kind == RestKind.SpendHitDie;
            Assert.AreEqual(longRest ? default(FeatureUses) : longOnly, rested.Features);
            Assert.AreEqual(spendDie ? 1 : 0, rolls);
            Assert.AreEqual(rolls, rested.HitDiceUsed);
            Assert.AreEqual(longRest ? 40 : spendDie ? 8 : 1, rested.CurrentHitPoints);
            Assert.AreEqual(kind == RestKind.LongRestWithFoodAndWater ? 0 : 1, rested.ExhaustionLevel);
        }

        [TestCase(42, EnduranceState.Ready, 1, 0)]
        [TestCase(43, EnduranceState.Offered, 0, 0)]
        [TestCase(82, EnduranceState.Offered, 0, 0)]
        [TestCase(83, EnduranceState.Ready, 0, 3)]
        public void EnduranceChecksOverflowAfterTemporaryHp(int damage, EnduranceState expected, int hp, int failures)
        {
            var sheet = Orc();
            var state = CharacterCombatStateRules.ApplyDamage(CharacterCombatState.FromSheet(sheet), 40, damage, true, sheet);
            Assert.AreEqual(expected, state.Features.Endurance);
            Assert.AreEqual(hp, state.CurrentHitPoints);
            Assert.AreEqual(failures, state.DeathSaveFailures);
            Assert.Zero(state.TemporaryHitPoints);
            if (expected != EnduranceState.Offered)
                Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, Endurance, false, true, true));
        }

        [Test]
        public void EnduranceIsOptionalOffTurnAndLimitedUntilLongRest()
        {
            var sheet = Orc();
            var hit = CharacterCombatStateRules.Apply(CharacterCombatState.FromSheet(sheet), 40,
                CombatSheetEdit.AdjustHp, -43, sheet: sheet);
            hit.ApplyToSheet(sheet);
            Assert.AreEqual(hit, CharacterCombatState.FromSheet(sheet));
            Assert.AreEqual(EnduranceState.Offered, hit.Features.Endurance);
            Assert.AreEqual(hit, FeatureUseRules.Record(hit, sheet, Endurance, false, false, false, 2));
            var used = FeatureUseRules.Record(hit, sheet, Endurance, false, false, false);
            Assert.AreEqual(1, used.CurrentHitPoints);
            Assert.AreEqual(1, used.Features.Spent(Endurance));
            Assert.AreEqual(used, FeatureUseRules.Record(used, sheet, Endurance, false, false, false));
            Assert.AreEqual(used, FeatureUseRules.Record(used, sheet, Endurance, true, false, true));
            var corrected = FeatureUseRules.Record(used, sheet, Endurance, true, true, false);
            Assert.AreEqual(1, corrected.CurrentHitPoints);
            Assert.AreEqual(EnduranceState.Ready, corrected.Features.Endurance);
            var rested = CharacterRestRules.Apply(used, sheet, RestKind.ShortRest, false, null);
            Assert.AreEqual(EnduranceState.Spent, rested.Features.Endurance);
            var second = CharacterCombatStateRules.ApplyDamage(rested, 40, 1, sheet: sheet);
            Assert.AreEqual(0, second.CurrentHitPoints);
            Assert.AreEqual(second, FeatureUseRules.Record(second, sheet, Endurance, false, false, true));
            Assert.AreEqual(EnduranceState.Ready,
                CharacterRestRules.Apply(rested, sheet, RestKind.LongRest, false, null).Features.Endurance);
        }

        [TestCase(CombatSheetEdit.AdjustHp, -1)]
        [TestCase(CombatSheetEdit.AdjustHp, 1)]
        [TestCase(CombatSheetEdit.SetHp, 0)]
        [TestCase(CombatSheetEdit.SetDeathSaves, 0)]
        [TestCase(CombatSheetEdit.RollDeathSave, 12)]
        [TestCase(CombatSheetEdit.Stabilize, 0)]
        [TestCase(CombatSheetEdit.Revive, 1)]
        public void EnduranceOfferExpiresWithoutSpending(CombatSheetEdit edit, int value)
        {
            var sheet = Orc();
            var hit = CharacterCombatStateRules.ApplyDamage(CharacterCombatState.FromSheet(sheet), 40, 43, sheet: sheet);
            var state = CharacterCombatStateRules.Apply(hit, 40, edit, value, sheet: sheet);
            Assert.AreEqual(EnduranceState.Ready, state.Features.Endurance);
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, Endurance, false, false, true));
        }

        [Test]
        public void EnduranceRejectsWrongAncestryAndManualZero()
        {
            var sheet = Orc();
            var initial = CharacterCombatState.FromSheet(sheet);
            var zero = CharacterCombatStateRules.Apply(initial, 40, CombatSheetEdit.SetHp, 0, sheet: sheet);
            Assert.AreEqual(zero, FeatureUseRules.Record(zero, sheet, Endurance, false, true, true));
            var hit = CharacterCombatStateRules.ApplyDamage(initial, 40, 43, sheet: sheet);
            sheet.raceId = "race.human";
            Assert.AreEqual(hit, FeatureUseRules.Record(hit, sheet, Endurance, false, true, true));
            Assert.AreEqual(EnduranceState.Ready,
                CharacterCombatStateRules.ApplyDamage(initial, 40, 43, sheet: sheet).Features.Endurance);
        }

        [TestCase("Fighter", 1, 2)]
        [TestCase("Cleric", 5, 3)]
        [TestCase("Fighter", 9, 4)]
        [TestCase("Fighter/Bard", 13, 5)]
        [TestCase("Wizard", 20, 6)]
        public void OrcRushTracksProficiencyAndOnlyRechargesOnLongRest(string name, int level, int maximum)
        {
            var sheet = Sheet(name, level);
            sheet.raceId = "race.orc";
            const LimitedFeature rush = LimitedFeature.AdrenalineRush;
            var pool = FeatureUseRules.Pools(sheet).Single(p => p.Id == rush);
            Assert.AreEqual(maximum, pool.Maximum);
            Assert.False(pool.ShortRest);
            var initial = CharacterCombatState.FromSheet(sheet);
            var state = initial;
            for (int i = 0; i <= maximum; i++)
                state = FeatureUseRules.Record(state, sheet, rush, false, false, true);
            var expected = initial;
            expected.Features.AdrenalineRush = (byte)maximum;
            Assert.AreEqual(expected, state);
            var rested = CharacterRestRules.Apply(state, sheet, RestKind.ShortRest, false, null);
            Assert.AreEqual(maximum, rested.Features.AdrenalineRush);
            Assert.Zero(CharacterRestRules.Apply(rested, sheet, RestKind.LongRest, false, null).Features.AdrenalineRush);
        }

        [TestCase("")]
        [TestCase("race.half_orc")]
        [TestCase("race.human")]
        public void OrcRushRequiresCatalogAncestryEvenForDm(string raceId)
        {
            var sheet = Sheet("Fighter", 9);
            sheet.race = "Orc";
            sheet.raceId = raceId;
            var state = CharacterCombatState.FromSheet(sheet);
            Assert.False(FeatureUseRules.Pools(sheet).Any(p => p.Id == LimitedFeature.AdrenalineRush));
            Assert.AreEqual(state, FeatureUseRules.Record(state, sheet, LimitedFeature.AdrenalineRush, false, true, true));
        }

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
        public void HealingWordUsesBonusActionAndTheSharedFirstLevelSlotPool()
        {
            var sheet = Sheet("Bard", 9);
            sheet.authoredSpellIds.Add("spell.healing-word");
            sheet.firstLevelSpellSlots = 4;
            sheet.currentHitPoints = 30;
            var state = CharacterCombatState.FromSheet(sheet);
            int rolls = 0;
            string Cast(bool turn, bool bonusAction) =>
                HealingWordRules.Resolve(sheet, ref state, ref state, 40, turn, bonusAction, sides =>
                {
                    Assert.AreEqual(4, sides);
                    rolls++;
                    return 3;
                });

            Assert.IsNull(Cast(true, true));
            Assert.AreEqual(37, state.CurrentHitPoints);
            Assert.AreEqual(1, state.Features.FirstLevelSlotsSpent);
            Assert.AreEqual(1, rolls);
            state.CurrentHitPoints = 30;
            Assert.AreEqual("Bonus action already used", Cast(true, false));
            Assert.AreEqual(1, state.Features.FirstLevelSlotsSpent);
            Assert.AreEqual("Wait for your turn", Cast(false, true));
            state.Features.FirstLevelSlotsSpent = 4;
            Assert.AreEqual("No level 1 slots left", Cast(true, true));
        }

        [Test]
        public void MagicMissileUsesThreeDartsAnActionAndTheSharedFirstLevelSlotPool()
        {
            var sheet = Sheet("Wizard", 9);
            sheet.authoredSpellIds.Add("spell.magic-missile");
            sheet.firstLevelSpellSlots = 4;
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 40;
            int rolls = 0;
            string Cast(bool turn, bool action) => MagicMissileRules.Resolve(sheet, ref caster, ref target, 50,
                turn, action, sides =>
                {
                    Assert.AreEqual(4, sides);
                    rolls++;
                    return 2;
                }, out int damage);

            Assert.IsNull(Cast(true, true));
            Assert.AreEqual(34, target.CurrentHitPoints);
            Assert.Zero(target.TemporaryHitPoints);
            Assert.AreEqual(1, caster.Features.FirstLevelSlotsSpent);
            Assert.AreEqual(3, rolls);
            Assert.AreEqual("Action already used", Cast(true, false));
            Assert.AreEqual(1, caster.Features.FirstLevelSlotsSpent);
            Assert.AreEqual("Wait for your turn", Cast(false, true));
            caster.Features.FirstLevelSlotsSpent = 4;
            Assert.AreEqual("No level 1 slots left", Cast(true, true));
        }

        [Test]
        public void MagicMissileDoesNotSpendAResourceAgainstADeadTarget()
        {
            var sheet = Sheet("Wizard", 9);
            sheet.authoredSpellIds.Add("spell.magic-missile");
            sheet.firstLevelSpellSlots = 1;
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 0;
            target.DeathSaveFailures = 3;

            string result = MagicMissileRules.Resolve(sheet, ref caster, ref target, 50, true, true, _ => 4,
                out int damage);

            Assert.AreEqual("Cannot target a dead creature.", result);
            Assert.Zero(damage);
            Assert.Zero(caster.Features.FirstLevelSlotsSpent);
        }

        [Test]
        public void GuidingBoltUsesSpellAttackAndRadiantDamageDice()
        {
            var sheet = Sheet("Cleric", 9);
            sheet.authoredSpellIds.Add("spell.guiding-bolt");
            sheet.firstLevelSpellSlots = 4;
            sheet.cureWoundsAbility = "WIS";
            sheet.wisdom = 18;
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 40;
            target.TemporaryHitPoints = 0;
            int rolls = 0;

            string result = GuidingBoltRules.Resolve(sheet, ref caster, ref target, 50, 18, true, true, sides =>
            {
                rolls++;
                return sides == 20 ? 12 : 4;
            }, out int natural, out int total, out bool hit, out int damage);

            Assert.IsNull(result);
            Assert.AreEqual(12, natural);
            Assert.AreEqual(20, total);
            Assert.IsTrue(hit);
            Assert.AreEqual(16, damage);
            Assert.AreEqual(24, target.CurrentHitPoints);
            Assert.AreEqual(1, caster.Features.FirstLevelSlotsSpent);
            Assert.AreEqual(5, rolls);
        }

        [Test]
        public void GuidingBoltMissStillConsumesTheActionAndSpellSlot()
        {
            var sheet = Sheet("Cleric", 9);
            sheet.authoredSpellIds.Add("spell.guiding-bolt");
            sheet.firstLevelSpellSlots = 1;
            sheet.cureWoundsAbility = "WIS";
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 40;
            target.TemporaryHitPoints = 0;

            string result = GuidingBoltRules.Resolve(sheet, ref caster, ref target, 50, 30, true, true, _ => 1,
                out int natural, out int total, out bool hit, out int damage);

            Assert.IsNull(result);
            Assert.AreEqual(1, natural);
            Assert.AreEqual(5, total);
            Assert.IsFalse(hit);
            Assert.Zero(damage);
            Assert.AreEqual(40, target.CurrentHitPoints);
            Assert.AreEqual(1, caster.Features.FirstLevelSlotsSpent);
        }

        [Test]
        public void InflictWoundsUsesTouchRangeSpellAttackAndNecroticDice()
        {
            var sheet = Sheet("Cleric", 9);
            sheet.authoredSpellIds.Add("spell.inflict-wounds");
            sheet.firstLevelSpellSlots = 4;
            sheet.cureWoundsAbility = "WIS";
            sheet.wisdom = 18;
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 40;
            target.TemporaryHitPoints = 0;
            int rolls = 0;

            string result = InflictWoundsRules.Resolve(sheet, ref caster, ref target, 50, 18, true, true, sides =>
            {
                rolls++;
                return sides == 20 ? 12 : 6;
            }, out int natural, out int total, out bool hit, out int damage);

            Assert.IsNull(result);
            Assert.AreEqual(12, natural);
            Assert.AreEqual(20, total);
            Assert.IsTrue(hit);
            Assert.AreEqual(18, damage);
            Assert.AreEqual(22, target.CurrentHitPoints);
            Assert.AreEqual(1, caster.Features.FirstLevelSlotsSpent);
            Assert.AreEqual(4, rolls);
        }

        [Test]
        public void InflictWoundsRejectsOutOfTurnAndDeadTargetsWithoutSpending()
        {
            var sheet = Sheet("Cleric", 9);
            sheet.authoredSpellIds.Add("spell.inflict-wounds");
            sheet.firstLevelSpellSlots = 1;
            var caster = CharacterCombatState.FromSheet(sheet);
            var target = caster;
            target.CurrentHitPoints = 0;
            target.DeathSaveFailures = 3;

            Assert.AreEqual("Wait for your turn", InflictWoundsRules.Resolve(sheet, ref caster, ref target, 50, 10,
                false, true, _ => 10, out _, out _, out _, out _));
            Assert.Zero(caster.Features.FirstLevelSlotsSpent);
            Assert.AreEqual("Cannot target a dead creature.", InflictWoundsRules.Resolve(sheet, ref caster, ref target, 50,
                10, true, true, _ => 10, out _, out _, out _, out _));
            Assert.Zero(caster.Features.FirstLevelSlotsSpent);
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
        [TestCase("Paladin", 1, LimitedFeature.LayOnHands, 5, false)]
        [TestCase("Paladin", 9, LimitedFeature.LayOnHands, 45, false)]
        [TestCase("Paladin", 20, LimitedFeature.LayOnHands, 100, false)]
        [TestCase("Paladin", 8, LimitedFeature.DivineSense, 5, false)]
        [TestCase("Paladin", 3, LimitedFeature.ChannelDivinity, 1, true)]
        [TestCase("Fighter", 1, LimitedFeature.SecondWind, 1, true)]
        [TestCase("Fighter", 16, LimitedFeature.ActionSurge, 1, true)]
        [TestCase("Fighter", 17, LimitedFeature.ActionSurge, 2, true)]
        [TestCase("Fighter", 9, LimitedFeature.Indomitable, 1, false)]
        [TestCase("Fighter", 12, LimitedFeature.Indomitable, 1, false)]
        [TestCase("Fighter", 13, LimitedFeature.Indomitable, 2, false)]
        [TestCase("Fighter", 16, LimitedFeature.Indomitable, 2, false)]
        [TestCase("Fighter", 17, LimitedFeature.Indomitable, 3, false)]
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
        [TestCase("Fighter", 8, LimitedFeature.Indomitable)]
        [TestCase("Paladin", 17, LimitedFeature.Indomitable)]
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
