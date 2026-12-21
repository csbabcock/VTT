using GameCore.UI.InGame;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class CharacterSheetTabsViewTests
    {
        private static VisualElement BuildSheet()
        {
            var asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/MainMenu/UXML/InGameUI.uxml");
            return asset.CloneTree();
        }

        [Test]
        public void EachDestinationSelectsExactlyOneMatchingPage()
        {
            var root = BuildSheet();
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            string[] names = { "overview", "skills", "actions", "spells", "inventory", "features", "rest" };
            Assert.AreEqual(InGameUIModel.MAX_TAB_INDEX + 1, names.Length);
            Assert.AreEqual(names.Length, root.Query<Button>(className: "charsheet-tab").ToList().Count);
            for (int i = 0; i < names.Length; i++)
            {
                tabs.Show(i);
                Assert.AreEqual($"tab-{names[i]}-content", tabs.ActivePage.name);
                Assert.IsTrue(root.Q<Button>($"tab-{names[i]}").ClassListContains("active"));
                for (int j = 0; j < names.Length; j++)
                    Assert.AreEqual(i == j ? DisplayStyle.Flex : DisplayStyle.None, tabs.PageAt(j).style.display.value);
            }
        }

        [Test]
        public void ActionRowsSubmitOnceAndSeparateHelpNeverExecutesCommands()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            tabs.Show(2);
            var commands = new System.Collections.Generic.List<string>();
            SheetActionsView.Build(root, commands.Add, weapon => commands.Add("Roll " + weapon));
            Assert.IsNull(root.Q("tab-overview-content").Q("action-attack"));
            Assert.AreEqual(11, root.Query<Button>(className: "action-choice").ToList().Count);
            Submit(root, "help-action-attack");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("detail-action-attack").style.display.value);
            Submit(root, "help-attack-shortbow");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-action-attack").style.display.value);
            Submit(root, "group-move");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-attack-shortbow").style.display.value);
            Assert.AreEqual(DisplayStyle.None, root.Q("choices-attack").style.display.value);
            Submit(root, "help-action-dodge");
            Submit(root, "help-action-dodge");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-action-dodge").style.display.value);
            Assert.IsEmpty(commands);

            Submit(root, "action-dash");
            Submit(root, "group-other");
            Submit(root, "action-use-object");
            Submit(root, "group-attack");
            Submit(root, "action-attack");
            Submit(root, "attack-shortbow");
            Submit(root, "attack-longsword");
            Submit(root, "attack-longsword");
            CollectionAssert.AreEqual(new[] { "Dash", "Use Object", "Attack", "Roll Shortbow",
                "Roll Longsword", "Roll Longsword" }, commands);
            foreach (var detail in root.Query(className: "action-detail").ToList())
                Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
        }

        [Test]
        public void AttackSourcesAndArmorFollowTheInspectedSheet()
        {
            var root = BuildSheet();
            SheetActionsView.Build(root, _ => { }, _ => { });
            var fighter = new DnD5eCharacterData
            {
                level = 5, strength = 16, dexterity = 14, armorClass = 17
            };
            fighter.proficientWeapons.Add("Longsword");
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, fighter);
            var sword = root.Q("attack-longsword");
            var detail = root.Q("detail-attack-longsword");
            Assert.AreEqual("+6", sword.Q<Label>("hit").text);
            Assert.AreEqual("1d8+3", sword.Q<Label>("damage").text);
            StringAssert.Contains("+3 Strength", detail.Q<Label>("hit-source").text);
            StringAssert.Contains("+3 proficiency", detail.Q<Label>("hit-source").text);
            StringAssert.DoesNotContain("proficiency", detail.Q<Label>("damage-source").text);
            Assert.AreEqual("+2", root.Q("attack-shortbow").Q<Label>("hit").text);
            Assert.AreEqual("4", root.Q("action-attack").Q<Label>("damage").text);
            CharacterSheetHeaderView.ToggleArmor(root);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("ac-detail").style.display.value);
            Assert.AreEqual("17", root.Q<Label>("ac-total").text);
            StringAssert.Contains("+5", root.Q<Label>("ac-note").text);
            Assert.AreEqual(17, fighter.armorClass);

            CharacterSheetUIUpdater.UpdateCharacterSheet(root, new DnD5eCharacterData
            {
                classId = "class.monk", strength = 8, dexterity = 14, wisdom = 16, armorClass = 15
            });
            Assert.AreEqual("-1", sword.Q<Label>("hit").text);
            Assert.AreEqual("1d8-1", sword.Q<Label>("damage").text);
            StringAssert.DoesNotContain("proficiency", detail.Q<Label>("hit-source").text);
            Assert.AreEqual("0", root.Q("action-attack").Q<Label>("damage").text);
            StringAssert.Contains("+3 WIS", root.Q<Label>("ac-reference").text);
            StringAssert.Contains("matches", root.Q<Label>("ac-note").text);
            CharacterSheetHeaderView.ToggleArmor(root);
            Assert.AreEqual(DisplayStyle.None, root.Q("ac-detail").style.display.value);
        }

        [Test]
        public void DmMenuSwitchKeepsRosterAndCancelsPendingReset()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            var panel = new DmPanelView();
            panel.Initialize(root);
            panel.SetVisible(true);
            panel.Enemies.SetState(true, true, true, false);
            Submit(root, "dm-tools-menu");
            Assert.AreEqual(DisplayStyle.None, root.Q("dm-encounter-controls").style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-enemy-scroll").style.display.value);
            Assert.AreNotEqual(DisplayStyle.None, root.Q("dm-player-list-scroll").style.display.value);
            Submit(root, "dm-reset-enemies");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-confirmation").style.display.value);
            Submit(root, "dm-combat-menu");
            Assert.AreEqual(DisplayStyle.None, root.Q("dm-confirmation").style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-encounter-controls").style.display.value);
        }

        private static void Submit(VisualElement root, string name)
        {
            var button = root.Q<Button>(name);
            Assert.IsNotNull(button, name);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        [Test]
        public void ModelWrapsAndRetainsTabWhileClosed()
        {
            var model = new InGameUIModel();
            model.SetCharacterSheetOpen(true);
            model.PreviousTab();
            model.SetCharacterSheetOpen(false);
            model.SetTab(7);
            model.SetTab(-1);
            model.SetCharacterSheetOpen(true);
            Assert.AreEqual(6, model.State.CharacterSheetTabIndex);
            model.NextTab();
            Assert.AreEqual(0, model.State.CharacterSheetTabIndex);
        }

        [Test]
        public void RebindingReleasesPreviousClickHandler()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            int calls = 0;
            var first = new CharacterSheetTabsView(root, _ => calls++);
            first.Dispose();
            using var second = new CharacterSheetTabsView(root, index =>
            {
                Assert.AreEqual(5, index);
                calls++;
            });
            var button = root.Q<Button>("tab-features");
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
            Assert.AreEqual(1, calls);
        }
    }
}
