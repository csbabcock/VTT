using GameCore.UI.InGame;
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
