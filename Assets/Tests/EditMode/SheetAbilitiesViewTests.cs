using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class SheetAbilitiesViewTests
    {
        [Test]
        public void ScoreExplainsAndOnlySignedModifierRolls()
        {
            using var host = new UiToolkitTestHost();
            var root = new VisualElement();
            root.Add(new VisualElement { name = "ability-grid" });
            host.Attach(root);
            int count = 0;
            SheetAbilitiesView.Build(root, code =>
            {
                Assert.AreEqual("STR", code);
                count++;
            });
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, new DnD5eCharacterData { strength = 16 });
            var score = root.Q<Button>("info-ability-str");
            var roll = root.Q<Button>("ability-str");
            var detail = root.Q("detail-ability-str");
            Assert.AreEqual("STR  16", score.text);
            Assert.AreEqual("+3", roll.text);
            Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
            Submit(score);
            Assert.AreEqual(0, count);
            Assert.AreEqual(DisplayStyle.Flex, detail.style.display.value);
            Submit(root.Q<Button>("info-ability-dex"));
            Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
            Submit(roll);
            Assert.AreEqual(1, count);
            Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, new DnD5eCharacterData { strength = 8 });
            Assert.AreEqual("-1", roll.text);
            Assert.AreEqual("STR  8", score.text);
        }

        private static void Submit(Button button)
        {
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }
    }
}
