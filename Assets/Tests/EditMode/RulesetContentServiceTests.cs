using System;
using System.IO;
using GameCore.PlayerData.Rulesets;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class RulesetContentServiceTests
    {
        [Test]
        public void EditorPath_UsesAuthoringCatalog()
        {
            Assert.AreEqual(Path.Combine("Assets", "GameData", "Rulesets", "DnD5e"),
                RulesetContentPaths.GetDirectory("DnD5e", true, "Assets", "StreamingAssets"));
        }

        [Test]
        public void PlayerPath_UsesPackagedCatalogInsteadOfDataRoot()
        {
            Assert.AreEqual(Path.Combine("StreamingAssets", "GameData", "Rulesets", "DnD5e"),
                RulesetContentPaths.GetDirectory("DnD5e", false, "VTT_Data", "StreamingAssets"));
        }

        [Test]
        public void ExplicitDirectory_LoadsCatalogAndLazySpellsWithoutEditorData()
        {
            string root = Path.Combine(Path.GetTempPath(), "VttRulesetTest-" + Guid.NewGuid().ToString("N"));
            try
            {
                foreach (string folder in new[] { "races", "classes", "backgrounds", "skills", "rules", "spells" })
                    Directory.CreateDirectory(Path.Combine(root, folder));
                File.WriteAllText(Path.Combine(root, "races", "race.json"), "{\"id\":\"race.fixture\",\"name\":\"Fixture\"}");
                File.WriteAllText(Path.Combine(root, "backgrounds", "Fixture.txt"),
                    "Fixture\nA fixture background description.\n\nSkill Proficiencies:Arcana, History\n\n- Choose a Language -\n\n- Choose a Language -\nFeature description.");
                File.WriteAllText(Path.Combine(root, "spells", "spell.json"), "{\"id\":\"spell.fixture\",\"name\":\"Fixture Spell\"}");
                var service = new RulesetContentService("Fixture", root);
                Assert.IsTrue(service.TryGetRace("race.fixture", out var race));
                Assert.AreEqual("Fixture", race.name);
                Assert.IsTrue(service.TryGetBackground("background.fixture", out var background));
                Assert.AreEqual("Arcana", background.skillProficiencies[0]);
                Assert.AreEqual("A fixture background description.", background.description);
                Assert.AreEqual(2, background.selectableChoices.Count);
                Assert.AreEqual(1, background.selectableChoices[0].count);
                Assert.AreEqual("language", background.selectableChoices[0].type);
                Assert.AreNotEqual(background.selectableChoices[0].id, background.selectableChoices[1].id);
                Assert.AreEqual(1, service.GetSpells().Count);
                Assert.IsTrue(service.TryGetSpell("spell.fixture", out _));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void DefaultDirectory_LoadsAuthoredRaceAndClassCatalogs()
        {
            var service = new RulesetContentService("DnD5e");
            Assert.IsNotEmpty(service.GetRaces());
            Assert.IsNotEmpty(service.GetClasses());
            Assert.AreEqual(47, service.GetBackgrounds().Count);
            Assert.IsTrue(service.TryGetBackground("background.acolyte", out var acolyte));
            CollectionAssert.AreEqual(new[] { "Insight", "Religion" }, acolyte.skillProficiencies);
            Assert.AreEqual(2, acolyte.selectableChoices.Count);
        }
    }
}
