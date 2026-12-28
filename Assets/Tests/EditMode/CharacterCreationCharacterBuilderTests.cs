using System.Collections.Generic;
using System.Linq;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;
using GameCore.UI.MainMenu;
using GameCore.UI.MainMenu.Services;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class CharacterCreationCharacterBuilderTests
    {
        private Content _content;
        private CharacterCreationCharacterBuilder _builder;
        private CharacterCreationState _state;

        [SetUp]
        public void SetUp()
        {
            _content = new Content();
            _builder = new CharacterCreationCharacterBuilder(_content, new DnD5eRulesetCalculator(_content));
            _state = new CharacterCreationState
            {
                SelectedClassId = "class.fighter", SelectedRaceId = "race.fixture", SelectedBackgroundId = "background.fixture",
                CharacterLevel = 1, ClassLevels = new Dictionary<string, int> { ["class.fighter"] = 1 },
                AbilityScores = new[] { 15, 14, 13, 12, 10, 8 }, SelectedScoreMethod = "StandardArray",
                SelectedRaceAbilityChoices = new Dictionary<string, string>(), SelectedRaceChoices = new Dictionary<string, string>()
            };
        }

        [Test]
        public void Build_MapsRaceBonusesDerivedStatsAndProficienciesWithoutMutatingInputs()
        {
            _content.Race.abilityScoreBonuses = new List<AbilityScoreBonusDefinition> { new AbilityScoreBonusDefinition { ability = "CON", bonus = 1 } };
            Assert.IsTrue(_builder.TryBuild("  Ada  ", _state, out var sheet, out var error), error);
            Assert.AreEqual("Ada", sheet.characterName);
            Assert.AreEqual("Fighter", sheet.characterClass);
            Assert.AreEqual(14, sheet.constitution);
            Assert.AreEqual(12, sheet.maxHitPoints);
            Assert.AreEqual(sheet.maxHitPoints, sheet.currentHitPoints);
            Assert.AreEqual(12, sheet.armorClass);
            Assert.AreEqual(25, sheet.walkingSpeed);
            Assert.AreEqual("1d10", sheet.hitDice);
            Assert.IsTrue(sheet.IsProficientInSkill(DnD5eSkill.Athletics));
            Assert.Contains("STR", sheet.proficientSavingThrows);
            Assert.AreEqual(13, _state.AbilityScores[2]);
            sheet.proficientSavingThrows.Clear();
            Assert.AreEqual(2, _content.Class.savingThrowProficiencies.Count);
            sheet.baseAbilityScores[0] = 1;
            Assert.AreEqual(15, _state.AbilityScores[0]);
        }

        [Test]
        public void Build_RaceSelectionsAndCreationInputsSurviveJsonReload()
        {
            _content.Race.abilityScoreChoices = new List<AbilityScoreChoiceDefinition> { new AbilityScoreChoiceDefinition { id = "ability", bonus = 2 } };
            _content.Race.selectableChoices = new List<SelectableChoiceDefinition>
            {
                new SelectableChoiceDefinition { id = "language", type = "language", options = new List<string> { "Elvish" } },
                new SelectableChoiceDefinition { id = "cantrip", type = "cantrip", options = new List<string> { "Light" } }
            };
            _state.SelectedRaceAbilityChoices["ability"] = "INT";
            _state.SelectedRaceChoices["language"] = "Elvish";
            _state.SelectedRaceChoices["cantrip"] = "Light";
            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
            var reloaded = JsonUtility.FromJson<DnD5eCharacterData>(JsonUtility.ToJson(sheet));
            Assert.AreEqual(14, reloaded.intelligence);
            Assert.Contains("Elvish", reloaded.languages);
            Assert.AreEqual("Light", reloaded.raceChoices.Single(c => c.id == "cantrip").value);
            Assert.AreEqual("race.fixture", reloaded.raceId);
            CollectionAssert.AreEqual(_state.AbilityScores, reloaded.baseAbilityScores);
            Assert.IsTrue(reloaded.IsProficientInSkill(DnD5eSkill.Athletics));
        }

        [TestCase("")]
        [TestCase("  ")]
        [TestCase("A\nB")]
        public void Build_InvalidNameDoesNotProduceSheet(string name)
        {
            Assert.IsFalse(_builder.TryBuild(name, _state, out var sheet, out var error));
            Assert.IsNull(sheet);
            Assert.IsNotEmpty(error);
        }

        [Test]
        public void Build_UnknownDefinitionRejected()
        {
            _state.SelectedRaceId = "race.missing";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_UnassignedAbilityRejected()
        {
            _state.AbilityScores[0] = -1;
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_OverBudgetPointBuyRejected()
        {
            _state.SelectedScoreMethod = "PointBuy";
            _state.AbilityScores = new[] { 15, 15, 15, 15, 15, 15 };
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_MulticlassRejectedInsteadOfDiscardingSecondClass()
        {
            _state.ClassLevels["class.wizard"] = 1;
            _state.CharacterLevel = 2;
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_MissingOrInvalidRaceChoiceRejected()
        {
            _content.Race.selectableChoices = new List<SelectableChoiceDefinition> { new SelectableChoiceDefinition { id = "choice", options = new List<string> { "Elvish" } } };
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
            _state.SelectedRaceChoices["choice"] = "Invalid";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_BackgroundChoicesAreAppliedAndPreserved()
        {
            _content.Background.selectableChoices = new List<SelectableChoiceDefinition>
            {
                new SelectableChoiceDefinition { id = "skill-one", name = "Choose a Skill", type = "skill", count = 1 },
                new SelectableChoiceDefinition { id = "language-one", name = "Choose a Language", type = "language", count = 1 },
                new SelectableChoiceDefinition { id = "tool-one", name = "Choose a Tool", type = "tool", count = 1 }
            };
            _state.SelectedBackgroundChoices = new Dictionary<string, string>
            {
                ["skill-one"] = "Athletics", ["language-one"] = "Elvish", ["tool-one"] = "Herbalism Kit"
            };

            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
            Assert.IsTrue(sheet.IsProficientInSkill(DnD5eSkill.Athletics));
            CollectionAssert.Contains(sheet.languages, "Elvish");
            CollectionAssert.Contains(sheet.proficientTools, "Herbalism Kit");
            Assert.AreEqual("Elvish", sheet.backgroundChoices.Single(choice => choice.id == "language-one").value);
        }

        [Test]
        public void Build_RejectsUnknownOrUnrepresentableBackgroundChoices()
        {
            _content.Background.selectableChoices = new List<SelectableChoiceDefinition>
            {
                new SelectableChoiceDefinition { id = "skill-one", name = "Choose a Skill", type = "skill", count = 1 }
            };
            _state.SelectedBackgroundChoices = new Dictionary<string, string> { ["skill-one"] = "Made Up Skill" };
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out var error));
            StringAssert.Contains("recognized skill", error);

            _content.Background.selectableChoices[0].type = "option";
            _state.SelectedBackgroundChoices["skill-one"] = "Some feature option";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out error));
            StringAssert.Contains("cannot be represented", error);
        }

        [Test]
        public void Build_ClassImprovementsRequiredAppliedAndPersisted()
        {
            _state.ClassLevels["class.fighter"] = _state.CharacterLevel = 4;
            _content.Class.featuresByLevel = new List<ClassFeatureByLevelDefinition> { new ClassFeatureByLevelDefinition
                { level = 4, feature = new FeatureDefinition { name = "Ability Score Improvement" } } };
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
            var choices = CharacterCreationCharacterBuilder.GetClassAbilityChoiceIds(_content.Class, 4).ToDictionary(id => id, id => "STR");
            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error, choices), error);
            Assert.AreEqual(17, sheet.strength);
            Assert.AreEqual(2, sheet.classAbilityChoices.Count);
        }

        [Test]
        public void Build_RaceBonusCannotRaiseFinalScoreAboveTwenty()
        {
            _state.SelectedScoreMethod = "Manual";
            _state.AbilityScores[0] = 20;
            _content.Race.abilityScoreBonuses = new List<AbilityScoreBonusDefinition> { new AbilityScoreBonusDefinition { ability = "STR", bonus = 2 } };
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out var sheet, out _));
            Assert.IsNull(sheet);
        }

        [Test]
        public void Build_UniqueRaceAbilityChoiceCannotDuplicateLaterNonUniqueChoice()
        {
            _content.Race.abilityScoreChoices = new List<AbilityScoreChoiceDefinition>
            {
                new AbilityScoreChoiceDefinition { id = "first", bonus = 1, requiresUniqueAbility = true },
                new AbilityScoreChoiceDefinition { id = "second", bonus = 1, requiresUniqueAbility = false }
            };
            _state.SelectedRaceAbilityChoices["first"] = "STR";
            _state.SelectedRaceAbilityChoices["second"] = "STR";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
        }

        [Test]
        public void Build_ChoiceOfSizeRequiredAndPreserved()
        {
            _content.Race.size = "Medium or Small";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
            _state.SelectedRaceChoices["choice.size"] = "Small";
            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
            Assert.AreEqual("Small", sheet.raceChoices.Single(c => c.id == "choice.size").value);
        }

        [Test]
        public void Build_BaseDragonbornUsesOnlyItsOwnTraitsAndBonuses()
        {
            var catalog = new RulesetContentService("DnD5e");
            Assert.IsTrue(catalog.TryGetRace("race.dragonborn", out var race));
            _content.Race = race;
            _state.SelectedRaceId = race.id;
            _state.SelectedRaceChoices["choice.draconic_ancestry"] = "Red";

            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
            CollectionAssert.AreEqual(new[] { 17, 14, 13, 12, 10, 9 }, new[]
            {
                sheet.strength, sheet.dexterity, sheet.constitution,
                sheet.intelligence, sheet.wisdom, sheet.charisma
            });
            Assert.AreEqual(11, sheet.maxHitPoints);
            Assert.AreEqual(30, sheet.walkingSpeed);
            Assert.AreEqual(0, sheet.flyingSpeed);
            Assert.IsFalse(race.hasDarkvision);
            CollectionAssert.AreEquivalent(new[] { "Common", "Draconic" }, sheet.languages);
            var ancestry = race.features.Single(f => f.name == "Draconic Ancestry");
            StringAssert.Contains("White", ancestry.description);
            var breath = race.features.Single(f => f.name == "Breath Weapon");
            StringAssert.Contains("short or long rest", breath.description);
            Assert.IsFalse(race.features.Any(f => f.name == "Gem Flight" || f.name == "Chromatic Warding"));
        }

        [Test]
        public void Dragonborn_RequiresAncestryAndKeepsTheChoiceAfterReload()
        {
            var catalog = new RulesetContentService("DnD5e");
            Assert.IsTrue(catalog.TryGetRace("race.dragonborn", out var race));
            _content.Race = race;
            _state.SelectedRaceId = race.id;
            const string id = "choice.draconic_ancestry";
            var choice = race.selectableChoices.Single(c => c.id == id);
            CollectionAssert.AreEqual(new[] { "Black", "Blue", "Brass", "Bronze", "Copper",
                "Gold", "Green", "Red", "Silver", "White" }, choice.options);

            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out var missing));
            StringAssert.Contains("draconic ancestry", missing);
            _state.SelectedRaceChoices[id] = "Purple";
            Assert.IsFalse(_builder.TryBuild("Ada", _state, out _, out _));
            foreach (string color in choice.options)
            {
                _state.SelectedRaceChoices[id] = color;
                Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
                var saved = JsonUtility.FromJson<DnD5eCharacterData>(JsonUtility.ToJson(sheet));
                Assert.AreEqual("Dragonborn", saved.race);
                Assert.AreEqual(color, saved.raceChoices.Single(c => c.id == id).value);
                var card = new CharacterFileService.CharacterFileInfo { CharacterData = saved };
                StringAssert.EndsWith(color + " Dragonborn", CharacterFileService.GetCharacterCardSubtitle(card));
            }
        }

        [Test]
        public void Dragonborn_OlderSavesAndOtherRacesKeepTheirNames()
        {
            var data = new DnD5eCharacterData { race = "Dragonborn", raceId = "race.dragonborn", raceChoices = null };
            Assert.AreEqual("Dragonborn", data.RaceDisplayName);
            data.raceChoices = new List<CharacterCreationChoice> {
                new CharacterCreationChoice { id = "choice.draconic_ancestry", value = "Gold" }
            };
            data.race = "Human";
            data.raceId = "race.human";
            Assert.AreEqual("Human", data.RaceDisplayName);
        }

        [Test]
        public void Build_RaceMovementAndNaturalArmorMapped()
        {
            _content.Race.mechanicalEffects = new List<MechanicalEffectDefinition>
            {
                new MechanicalEffectDefinition { type = "speed", target = "fly", value = "equal to walking speed" },
                new MechanicalEffectDefinition { type = "naturalArmor", amount = 13 },
                new MechanicalEffectDefinition { type = "proficiency", target = "skill", value = "Perception" }
            };
            Assert.IsTrue(_builder.TryBuild("Ada", _state, out var sheet, out var error), error);
            Assert.AreEqual(25, sheet.flyingSpeed);
            Assert.AreEqual(15, sheet.armorClass);
            Assert.IsTrue(sheet.IsProficientInSkill(DnD5eSkill.Perception));
        }

        private sealed class Content : IRulesetContentQuery
        {
            public ClassDefinition Class = new ClassDefinition { id = "class.fighter", name = "Fighter", hitDie = 10,
                savingThrowProficiencies = new List<string> { "STR", "CON" }, weaponProficiencies = new List<string> { "Simple", "Martial" } };
            public RaceDefinition Race = new RaceDefinition { id = "race.fixture", name = "Fixture", speed = 25 };
            public BackgroundDefinition Background = new BackgroundDefinition { id = "background.fixture", name = "Fixture background", skillProficiencies = new List<string> { "skill.athletics" } };
            public string RulesetId => "DnD5e";
            public IReadOnlyCollection<RaceDefinition> GetRaces() => new[] { Race };
            public IReadOnlyCollection<ClassDefinition> GetClasses() => new[] { Class };
            public IReadOnlyCollection<BackgroundDefinition> GetBackgrounds() => new[] { Background };
            public IReadOnlyCollection<SkillDefinition> GetSkills() => new SkillDefinition[0];
            public IReadOnlyCollection<SpellDefinition> GetSpells() => new SpellDefinition[0];
            public IReadOnlyCollection<RuleTopicDefinition> GetRuleTopics() => new RuleTopicDefinition[0];
            public bool TryGetRace(string id, out RaceDefinition value) { value = id == Race.id ? Race : null; return value != null; }
            public bool TryGetClass(string id, out ClassDefinition value) { value = id == Class.id ? Class : null; return value != null; }
            public bool TryGetBackground(string id, out BackgroundDefinition value) { value = id == Background.id ? Background : null; return value != null; }
            public bool TryGetSkill(string id, out SkillDefinition value) { value = id == "skill.athletics" ? new SkillDefinition { name = "Athletics" } : null; return value != null; }
            public bool TryGetSpell(string id, out SpellDefinition value) { value = null; return false; }
            public bool TryGetRuleTopic(string id, out RuleTopicDefinition value) { value = null; return false; }
        }
    }
}
