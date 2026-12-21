using GameCore.Actors;
using GameCore.Networking;
using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class CharacterSheetUIUpdaterTests
    {
        [TestCase("Blue", "Lightning · 5 by 30 ft. line (Dex. save)")]
        [TestCase("Gold", "Fire · 15 ft. cone (Dex. save)")]
        [TestCase("Silver", "Cold · 15 ft. cone (Con. save)")]
        [TestCase("Purple", null)]
        public void BreathReference_UsesOnlyTheSelectedDragonbornOption(string option, string expected)
        {
            var data = new DnD5eCharacterData { raceId = "race.dragonborn" };
            var root = BuildMinimalSheetRoot();
            var label = new Label { name = "breath-reference" };
            root.Add(label);
            data.raceChoices.Add(new CharacterCreationChoice { id = "choice.draconic_ancestry", value = option });
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, data);
            Assert.AreEqual(expected == null ? "" : "Breath weapon · " + expected, label.text);
            Assert.AreEqual(expected == null ? DisplayStyle.None : DisplayStyle.Flex, label.style.display.value);

            data.raceChoices = null;
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, data);
            Assert.IsEmpty(label.text);
            Assert.AreEqual(DisplayStyle.None, label.style.display.value);
        }

        [Test]
        public void UpdateCharacterSheet_SetsHitPointsAndTemporaryHitPoints()
        {
            var root = BuildMinimalSheetRoot();
            var data = new DnD5eCharacterData
            {
                characterName = "Aldric",
                characterClass = "Fighter",
                level = 3,
                constitution = 14,
                currentHitPoints = 18,
                temporaryHitPoints = 5,
            };

            CharacterSheetUIUpdater.UpdateCharacterSheet(root, data);

            Assert.AreEqual("18 / 28", root.Q<Label>("hp-value").text);
            Assert.AreEqual("+5", root.Q<Label>("temp-hp-value").text);
            Assert.AreEqual("Aldric", root.Q<Label>("character-name").text);
        }

        [Test]
        public void UpdateCharacterSheet_ShowsZeroTemporaryHitPoints_WhenNone()
        {
            var root = BuildMinimalSheetRoot();
            var data = new DnD5eCharacterData
            {
                characterClass = "Fighter",
                level = 1,
                constitution = 10,
                currentHitPoints = 10,
                temporaryHitPoints = 0,
            };

            CharacterSheetUIUpdater.UpdateCharacterSheet(root, data);

            Assert.AreEqual("0", root.Q<Label>("temp-hp-value").text);
        }

        [TestCase(15, 60, 6, 25, 10, "+6")]
        [TestCase(0, 60, 0, 0, 0, "0")]
        [TestCase(80, 60, 90, 100, 100, "+90")]
        [TestCase(1, 0, -3, 0, 0, "0")]
        public void HealthTracksClampOnlyTheirVisualRange(int hp, int max, int temp,
            float hpWidth, float tempWidth, string tempText)
        {
            var root = BuildMinimalSheetRoot();
            root.Add(new VisualElement { name = "hp-fill" });
            root.Add(new VisualElement { name = "temp-hp-fill" });
            CharacterSheetHeaderView.BindHealth(root, hp, max, temp);
            Assert.AreEqual(hpWidth, root.Q("hp-fill").style.width.value.value, 0.001f);
            Assert.AreEqual(LengthUnit.Percent, root.Q("hp-fill").style.width.value.unit);
            Assert.AreEqual(tempWidth, root.Q("temp-hp-fill").style.width.value.value, 0.001f);
            Assert.AreEqual(tempText, root.Q<Label>("temp-hp-value").text);
        }

        [Test]
        public void PlayerHudMirrorsSheetValuesAndClearsSpentTemporaryHealth()
        {
            var root = BuildMinimalSheetRoot();
            foreach (var name in new[] { "hud-name", "hud-hp", "hud-temp", "hud-ac", "hud-movement" })
                root.Add(new Label { name = name });
            root.Add(new VisualElement { name = "hud-hp-fill" });
            CharacterSheetHeaderView.BindIdentity(root, "Rowan");
            CharacterSheetHeaderView.BindStats(root, "Ranger", 17, 2, 30);
            CharacterSheetHeaderView.BindMovement(root, 10, 30);
            CharacterSheetHeaderView.BindHealth(root, 15, 20, 5);
            Assert.AreEqual("Rowan", root.Q<Label>("hud-name").text);
            Assert.AreEqual("AC 17", root.Q<Label>("hud-ac").text);
            Assert.AreEqual("10 / 30 ft", root.Q<Label>("hud-movement").text);
            Assert.AreEqual("HP  15 / 20", root.Q<Label>("hud-hp").text);
            Assert.AreEqual(75, root.Q("hud-hp-fill").style.width.value.value);
            Assert.AreEqual("+5 temp", root.Q<Label>("hud-temp").text);
            CharacterSheetHeaderView.BindHealth(root, 10, 20, 0);
            Assert.IsEmpty(root.Q<Label>("hud-temp").text);
        }

        [Test]
        public void RebindingIdentityReplacesInitialsAndFullName()
        {
            var root = BuildMinimalSheetRoot();
            root.Add(new Label { name = "portrait-initials" });
            CharacterSheetHeaderView.BindIdentity(root, "  Watch   Captain  ");
            Assert.AreEqual("WC", root.Q<Label>("portrait-initials").text);
            CharacterSheetHeaderView.BindIdentity(root, "Rowan");
            Assert.AreEqual("R", root.Q<Label>("portrait-initials").text);
            Assert.AreEqual("Rowan", root.Q<Label>("character-name").tooltip);
            CharacterSheetHeaderView.BindIdentity(root, " ");
            Assert.AreEqual("—", root.Q<Label>("portrait-initials").text);
        }

        [Test]
        public void MovementRefreshClearsExhaustedStyleAndDisplaysRemainingFeet()
        {
            var root = BuildMinimalSheetRoot();
            var speed = root.Q<Label>("speed-value");
            CharacterSheetHeaderView.BindMovement(root, 0, 30);
            Assert.IsTrue(speed.ClassListContains("speed-exhausted"));
            CharacterSheetHeaderView.BindMovement(root, 55, 60);
            Assert.AreEqual("55 / 60 ft", speed.text);
            Assert.IsFalse(speed.ClassListContains("speed-exhausted"));
        }

        private static VisualElement BuildMinimalSheetRoot()
        {
            var root = new VisualElement { name = "root" };
            root.Add(new Label { name = "character-name" });
            root.Add(new Label { name = "character-details" });
            root.Add(new Label { name = "hp-value" });
            root.Add(new Label { name = "temp-hp-value" });
            root.Add(new Label { name = "ac-value" });
            root.Add(new Label { name = "initiative-value" });
            root.Add(new Label { name = "speed-value" });
            return root;
        }
    }
}
