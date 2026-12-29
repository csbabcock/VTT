using System;
using System.Collections.Generic;
using GameCore.Combat;
using GameCore.Combat.Adapters;
using GameCore.Combat.Definitions;
using GameCore.Combat.Models;
using GameCore.Combat.Services;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class AuthoritativeAttackServiceTests
    {
        private AuthoritativeAttackService _service;
        private CountingRandom _random;
        private SheetAttackParticipant _attacker;
        private Target _target;
        private static readonly EncounterContext OwnTurn = new(true, true);

        [SetUp]
        public void SetUp()
        {
            _random = new CountingRandom();
            _service = new AuthoritativeAttackService(new CombatActionExecutor(
                new AttackStatBuilder(new DnD5eRulesetCalculator(new EmptyContent())),
                new AttackResolutionService(), _random));
            _attacker = new SheetAttackParticipant("Attacker", new DnD5eCharacterData { strength = 16, level = 1 });
            _target = new Target();
        }

        private CombatActionResult Execute(ulong id = 1, ulong sender = 7, string attack = "unarmed_strike",
            bool self = false, bool range = true, EncounterContext? context = null) =>
            _service.Execute(id, sender, 7, attack, _attacker, _target, self, range, context ?? OwnTurn);

        [Test]
        public void ShortbowRequiresEquipmentRangeAndAnAction()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.dexterity = 16;
            AssertRejected(Execute(attack:"shortbow"), CombatFailureReason.UnknownAttack);
            sheet.inventory.Add(new SheetItem { name="Shortbow", equipped=true });
            Assert.False(DnD5eWeaponCalculator.HasLongswordEquipped(sheet));
            AssertRejected(Execute(2, attack:"shortbow", range:false), CombatFailureReason.OutOfRange);
            AssertRejected(Execute(3, attack:"shortbow", context:new EncounterContext(true,false)), CombatFailureReason.NotYourTurn);
            var shot = Execute(4, attack:"shortbow");
            Assert.True(shot.Succeeded, shot.FailureReason.ToString());
            Assert.AreEqual(7,shot.AttackOutcome.DamageAmount);
            Assert.AreEqual(CombatFailureReason.ActionAlreadyUsed,Execute(5,attack:"shortbow").FailureReason);
            Assert.AreEqual(1,_target.DamageCalls);
        }

        [Test]
        public void LightCrossbowUsesItsOwnDamageProfileAndRange()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.dexterity = 16;
            sheet.inventory.Add(new SheetItem { name = "Light Crossbow", equipped = true });

            AssertRejected(Execute(attack: "weapon:light-crossbow", range: false), CombatFailureReason.OutOfRange);
            var shot = Execute(2, attack: "weapon:light-crossbow");

            Assert.True(shot.Succeeded, shot.FailureReason.ToString());
            Assert.AreEqual(8, shot.AttackOutcome.DamageAmount); // 1d8 piercing plus DEX +3.
            Assert.AreEqual(2, _random.Calls); // attack roll plus one damage die.
        }

        [Test]
        public void WarhammerUsesItsAuthoredMeleeDamageProfile()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.strength = 16;
            sheet.inventory.Add(new SheetItem { name = "Warhammer", equipped = true });
            var hit = Execute(attack: "weapon:warhammer");

            Assert.True(hit.Succeeded, hit.FailureReason.ToString());
            Assert.AreEqual(8, hit.AttackOutcome.DamageAmount); // 1d8 bludgeoning plus STR +3.
            Assert.AreEqual(2, _random.Calls); // attack roll plus one damage die.
        }

        [Test]
        public void ReturningTridentUsesItsOrdinaryAuthoredMeleeDamageProfile()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.strength = 16;
            sheet.inventory.Add(new SheetItem { name = "Trident", equipped = true });
            var hit = Execute(attack: "weapon:trident");

            Assert.True(hit.Succeeded, hit.FailureReason.ToString());
            Assert.AreEqual(8, hit.AttackOutcome.DamageAmount); // 1d6 piercing plus STR +3.
            Assert.AreEqual(2, _random.Calls); // attack roll plus one damage die.
        }

        [TestCase(1,1)]
        [TestCase(5,2)]
        [TestCase(11,3)]
        [TestCase(17,4)]
        public void FireBoltUsesWizardLevelAndSharedAction(int level, int dice)
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.level = level;
            sheet.intelligence = 16;
            sheet.spellbook.Add(new SheetSpell { name="Fire Bolt" });
            AssertRejected(Execute(attack:"fire_bolt"),CombatFailureReason.UnknownAttack);
            sheet.characterClass = "Wizard";
            AssertRejected(Execute(2,attack:"fire_bolt",range:false),CombatFailureReason.OutOfRange);
            var shot = Execute(3,attack:"fire_bolt");
            Assert.True(shot.Succeeded);
            Assert.AreEqual(4*dice,shot.AttackOutcome.DamageAmount);
            Assert.AreEqual(1+dice,_random.Calls);
            Assert.AreEqual(CombatFailureReason.ActionAlreadyUsed,Execute(4).FailureReason);
        }

        [Test]
        public void GuidingBoltUsesAuthoredSpellAttackAndRadiantDice()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.level = 9;
            sheet.wisdom = 16;
            sheet.cureWoundsAbility = "WIS";
            sheet.firstLevelSpellSlots = 4;
            sheet.authoredSpellIds.Add("spell.guiding-bolt");
            var shot = Execute(attack: "guiding_bolt");
            Assert.True(shot.Succeeded, shot.FailureReason.ToString());
            Assert.AreEqual(16, shot.AttackOutcome.DamageAmount);
            Assert.AreEqual(5, _random.Calls);
        }

        [Test]
        public void ChillTouchUsesAuthoredWizardCantripAndLevelScaling()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.level = 9;
            sheet.intelligence = 16;
            sheet.authoredSpellIds.Add("spell.chill-touch");
            var shot = Execute(attack: "chill_touch");
            Assert.True(shot.Succeeded, shot.FailureReason.ToString());
            Assert.AreEqual(10, shot.AttackOutcome.DamageAmount); // 2d8 at level 9; the fixture roll is 5 per d8.
            Assert.AreEqual(3, _random.Calls); // attack roll plus two damage dice.
        }

        [Test]
        public void RayOfFrostUsesAuthoredArtificerCantripAndLevelScaling()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.level = 9;
            sheet.intelligence = 16;
            sheet.authoredSpellIds.Add("spell.ray-of-frost");
            var shot = Execute(attack: "ray_of_frost");
            Assert.True(shot.Succeeded, shot.FailureReason.ToString());
            Assert.AreEqual(10, shot.AttackOutcome.DamageAmount); // 2d8 at level 9; the fixture roll is 5 per d8.
            Assert.AreEqual(3, _random.Calls); // attack roll plus two damage dice.
        }

        private void AssertRejected(CombatActionResult result, CombatFailureReason reason, int hp = 20, int rolls = 0)
        {
            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual(reason, result.FailureReason);
            Assert.AreEqual(hp, _target?.CurrentHitPoints ?? hp);
            Assert.AreEqual(rolls, _random.Calls);
            Assert.IsTrue(_service.ActionAvailable, "Rejection must not spend the action");
        }

        [Test]
        public void EquippedLongswordUsesOneActionAndRequiresACarriedWeapon()
        {
            var sheet = (DnD5eCharacterData)_attacker.Sheet;
            sheet.characterName = "Fighter";
            sheet.armorClass = 15;
            var draft = SheetEditData.FromSheet(sheet);
            Assert.True(draft.TryChangeStack("Longsword", 1, out _));
            AssertRejected(Execute(attack: "longsword"), CombatFailureReason.UnknownAttack);
            Assert.True(draft.TryEquip("Longsword", true, out _));
            Assert.True(draft.TryApply(sheet, out var error), error);
            var hit = Execute(2, attack: "longsword");
            Assert.True(hit.Succeeded);
            Assert.AreEqual(8, hit.AttackOutcome.DamageAmount); // 5 on d8 + 3 STR
            Assert.AreEqual(CombatFailureReason.ActionAlreadyUsed, Execute(3, attack: "longsword").FailureReason);
            Assert.AreEqual(1, _target.DamageCalls);
            Assert.AreEqual(2, _random.Calls);
            Assert.True(draft.TryChangeStack("Longsword", -1, out _));
            Assert.True(draft.TryApply(sheet, out error), error);
            Assert.False(DnD5eWeaponCalculator.HasLongswordEquipped(sheet));
        }

        [Test]
        public void ValidRequest_UsesHostStatsAndRoll_AppliesDamageOnceAndSpendsAction()
        {
            var result = Execute();
            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(15, result.AttackOutcome.AttackRollNatural);
            Assert.AreEqual(18, result.AttackOutcome.AttackRollTotal);
            Assert.AreEqual(4, result.AttackOutcome.DamageAmount);
            Assert.AreEqual(16, _target.CurrentHitPoints);
            Assert.AreEqual(1, _target.DamageCalls);
            Assert.AreEqual(1, _random.Calls);
            Assert.IsFalse(_service.ActionAvailable);
        }

        [Test]
        public void WrongOwner_CannotAttackOrPoisonOwnersSequence()
        {
            AssertRejected(Execute(ulong.MaxValue, sender: 8), CombatFailureReason.NoPermissionToApplyDamage);
            Assert.IsTrue(Execute().Succeeded);
        }

        [Test]
        public void NotYourTurn_RejectsWithoutMutation() =>
            AssertRejected(Execute(context: new EncounterContext(true, false)), CombatFailureReason.NotYourTurn);

        [Test]
        public void UnknownAttack_RejectsWithoutMutation() =>
            AssertRejected(Execute(attack: "forged_damage_99999"), CombatFailureReason.UnknownAttack);

        [Test]
        public void OutOfRange_RejectsWithoutMutation() =>
            AssertRejected(Execute(range: false), CombatFailureReason.OutOfRange);

        [Test]
        public void SelfTarget_RejectsWithoutMutation() =>
            AssertRejected(Execute(self: true), CombatFailureReason.SelfTarget);

        [Test]
        public void MissingTarget_RejectsWithoutMutation()
        {
            _target = null;
            AssertRejected(Execute(), CombatFailureReason.InvalidTarget);
        }

        [Test]
        public void MissingAttacker_RejectsWithoutMutation()
        {
            _attacker = null;
            AssertRejected(Execute(), CombatFailureReason.InvalidTarget);
        }

        [Test]
        public void DestroyedTarget_RejectsWithoutMutation()
        {
            _target.CurrentHitPoints = 0;
            AssertRejected(Execute(), CombatFailureReason.TargetDestroyed, hp: 0);
        }

        [Test]
        public void ZeroSequence_IsRejectedWithoutMutation() =>
            AssertRejected(Execute(id: 0), CombatFailureReason.DuplicateRequest);

        [Test]
        public void DuplicateCompletedRequest_CannotDamageAgain_EvenAfterTurnReset()
        {
            Execute();
            _service.ResetForNewTurn();
            AssertRejected(Execute(), CombatFailureReason.DuplicateRequest, hp: 16, rolls: 1);
            Assert.AreEqual(1, _target.DamageCalls);
        }

        [Test]
        public void RejectedRequest_CannotBeReplayedAfterRangeChanges()
        {
            Execute(range: false);
            AssertRejected(Execute(), CombatFailureReason.DuplicateRequest);
            Assert.IsTrue(Execute(id: 2).Succeeded);
        }

        [Test]
        public void OlderSequence_IsRejectedWithoutMutation()
        {
            Execute(id: 3, range: false);
            AssertRejected(Execute(id: 2), CombatFailureReason.DuplicateRequest);
        }

        [Test]
        public void NewRequestWhenActionUsed_DoesNotRollOrDamageAgain()
        {
            Execute();
            var result = Execute(id: 2);
            Assert.AreEqual(CombatFailureReason.ActionAlreadyUsed, result.FailureReason);
            Assert.AreEqual(16, _target.CurrentHitPoints);
            Assert.AreEqual(1, _random.Calls);
            Assert.IsFalse(_service.ActionAvailable);
        }

        [Test]
        public void NewTurn_RestoresActionForNewRequest()
        {
            Execute();
            _service.ResetForNewTurn();
            Assert.IsTrue(Execute(id: 2).Succeeded);
            Assert.AreEqual(12, _target.CurrentHitPoints);
        }

        [Test]
        public void Miss_SpendsActionWithoutDamage()
        {
            _random.Roll = 1;
            var result = Execute();
            Assert.IsTrue(result.Succeeded);
            Assert.IsFalse(result.AttackOutcome.DidHit);
            Assert.AreEqual(0, _target.DamageCalls);
            Assert.IsFalse(_service.ActionAvailable);
        }

        [Test]
        public void Critical_UsesHostDamageCalculation()
        {
            _random.Roll = 20;
            var result = Execute();
            Assert.IsTrue(result.AttackOutcome.IsCritical);
            Assert.AreEqual(5, result.AttackOutcome.DamageAmount);
        }

        [Test]
        public void OutsideEncounter_AllowsFreshRequestsButRejectsDuplicate()
        {
            Execute(context: EncounterContext.OutOfEncounter);
            AssertRejected(Execute(context: EncounterContext.OutOfEncounter), CombatFailureReason.DuplicateRequest, 16, 1);
            Assert.IsTrue(Execute(id: 2, context: EncounterContext.OutOfEncounter).Succeeded);
            Assert.IsTrue(_service.ActionAvailable);
        }

        [Test]
        public void DashThenAttack_RejectsAttackWithoutDamage()
        {
            Assert.IsTrue(_service.TrySpendAction());
            Assert.AreEqual(CombatFailureReason.ActionAlreadyUsed, Execute().FailureReason);
            Assert.AreEqual(0, _random.Calls);
            Assert.AreEqual(20, _target.CurrentHitPoints);
        }

        [Test]
        public void AttackThenDash_CannotSpendActionTwice()
        {
            Execute();
            Assert.IsFalse(_service.TrySpendAction());
        }

        private sealed class CountingRandom : IRandomSource
        {
            public int Calls;
            public int Roll = 15;
            public int RollDie(int sides) { Calls++; return sides == 8 ? 5 : sides == 6 || sides == 10 ? 4 : Roll; }
        }

        private sealed class Target : IDamageable
        {
            public string DisplayName => "Target";
            public int ArmorClass => 18;
            public int CurrentHitPoints { get; set; } = 20;
            public int MaxHitPoints => 20;
            public bool IsDestroyed => CurrentHitPoints <= 0;
            public int DamageCalls;
            public void ApplyDamage(int amount) { CurrentHitPoints = Math.Max(0, CurrentHitPoints - amount); DamageCalls++; }
        }

        private sealed class EmptyContent : IRulesetContentQuery
        {
            public string RulesetId => "DnD5e";
            public IReadOnlyCollection<RaceDefinition> GetRaces() => Array.Empty<RaceDefinition>();
            public IReadOnlyCollection<ClassDefinition> GetClasses() => Array.Empty<ClassDefinition>();
            public IReadOnlyCollection<BackgroundDefinition> GetBackgrounds() => Array.Empty<BackgroundDefinition>();
            public IReadOnlyCollection<SkillDefinition> GetSkills() => Array.Empty<SkillDefinition>();
            public IReadOnlyCollection<SpellDefinition> GetSpells() => Array.Empty<SpellDefinition>();
            public IReadOnlyCollection<RuleTopicDefinition> GetRuleTopics() => Array.Empty<RuleTopicDefinition>();
            public bool TryGetRace(string id, out RaceDefinition value) { value = null; return false; }
            public bool TryGetClass(string id, out ClassDefinition value) { value = null; return false; }
            public bool TryGetBackground(string id, out BackgroundDefinition value) { value = null; return false; }
            public bool TryGetSkill(string id, out SkillDefinition value) { value = null; return false; }
            public bool TryGetSpell(string id, out SpellDefinition value) { value = null; return false; }
            public bool TryGetRuleTopic(string id, out RuleTopicDefinition value) { value = null; return false; }
        }
    }
}
