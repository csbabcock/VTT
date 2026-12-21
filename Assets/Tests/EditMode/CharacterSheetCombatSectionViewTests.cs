using System.Collections;
using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class CharacterSheetCombatSectionViewTests
    {
        private VisualElement _root;
        private CharacterSheetCombatSectionView _view;
        private UiToolkitTestHost _host;

        [SetUp]
        public void SetUp()
        {
            _root = BuildCombatSectionRoot();
            _host = new UiToolkitTestHost();
            _host.Attach(_root);

            _view = new CharacterSheetCombatSectionView();
            _view.Initialize(_root);
        }

        [TearDown]
        public void TearDown()
        {
            _host?.Dispose();
            _host = null;
        }

        [Test]
        public void DeathSaves_CollapseOnlyWhenConsciousWithEmptyTracks()
        {
            var toggle = _root.Q<Button>("charsheet-death-toggle");
            var card = _root.Q("charsheet-death-card");
            var healthy = new CharacterCombatState { CurrentHitPoints = 12 };
            _view.Bind(healthy, 20);
            Assert.AreEqual(DisplayStyle.None, card.style.display.value);
            SimulateClick(toggle);
            _view.Bind(healthy, 20);
            Assert.AreEqual(DisplayStyle.Flex, card.style.display.value);
            SimulateClick(toggle);
            Assert.AreEqual(DisplayStyle.None, card.style.display.value);

            foreach (var state in new[] {
                new CharacterCombatState(),
                new CharacterCombatState { CurrentHitPoints = 12, DeathSaveFailures = 1 },
                new CharacterCombatState { CurrentHitPoints = 12, DeathSaveSuccesses = 1 }
            })
            {
                _view.Bind(state, 20);
                Assert.AreEqual(DisplayStyle.Flex, card.style.display.value);
                Assert.AreEqual(DisplayStyle.None, toggle.style.display.value);
                _view.Bind(healthy, 20);
                Assert.AreEqual(DisplayStyle.None, card.style.display.value);
                Assert.AreEqual(DisplayStyle.Flex, toggle.style.display.value);
            }
        }

        [Test]
        public void Initialize_BuildsAllConditionChips()
        {
            var grid = _root.Q<VisualElement>("charsheet-condition-grid");
            Assert.AreEqual(DnD5eConditions.AllConditionIds.Count, grid.childCount);
        }

        [Test]
        public void Bind_UpdatesInspirationAndExhaustionDisplay()
        {
            var state = new CharacterCombatState
            {
                HasInspiration = true,
                ExhaustionLevel = 2,
                TemporaryHitPoints = 3,
            };

            _view.Bind(state, maxHp: 20);

            Assert.IsTrue(_root.Q<Toggle>("charsheet-inspiration-toggle").value);
            Assert.AreEqual("2", _root.Q<Label>("charsheet-exhaustion-value").text);
        }

        [Test]
        public void Bind_RefreshesManualConditionsSeparatelyFromLifeStatus()
        {
            _root.Add(new Label { name = "charsheet-condition-count" });
            _root.Add(new Label { name = "charsheet-life-status" });
            var first = _root.Q<VisualElement>("charsheet-condition-grid")[0];
            _view.Bind(new CharacterCombatState { CurrentHitPoints = 10, ConditionFlags = 3 }, 20);
            Assert.AreEqual("2 active", _root.Q<Label>("charsheet-condition-count").text);
            Assert.True(first.ClassListContains("charsheet-condition-chip-active"));
            StringAssert.StartsWith("Remove ", first.tooltip);

            _view.Bind(new CharacterCombatState(), 20);
            Assert.AreEqual("None active", _root.Q<Label>("charsheet-condition-count").text);
            Assert.False(first.ClassListContains("charsheet-condition-chip-active"));
            StringAssert.StartsWith("Apply ", first.tooltip);
            Assert.True(_root.Q<Label>("charsheet-life-status").ClassListContains("life-impaired"));
        }

        [TestCase(0, false, true)]
        [TestCase(2, true, true)]
        [TestCase(CharacterCombatStateRules.MaxExhaustionLevel, true, false)]
        public void Bind_ExhaustionControlsRespectBounds(int level, bool decrease, bool increase)
        {
            _view.Bind(new CharacterCombatState { ExhaustionLevel = (byte)level }, 20);
            Assert.AreEqual(decrease, _root.Q<Button>("charsheet-exhaustion-minus").enabledSelf);
            Assert.AreEqual(increase, _root.Q<Button>("charsheet-exhaustion-plus").enabledSelf);
        }

        [UnityTest]
        public IEnumerator HitPointsAdjusted_FiresWhenButtonClicked()
        {
            yield return null;

            int? captured = null;
            _view.HitPointsAdjusted += delta => captured = delta;

            SimulateClick(_root.Q<Button>("hp-plus-one"));

            Assert.AreEqual(1, captured);
        }

        [UnityTest]
        public IEnumerator ConditionToggled_FiresWhenConditionChipClicked()
        {
            yield return null;

            string captured = null;
            _view.ConditionToggled += id => captured = id;

            var grid = _root.Q<VisualElement>("charsheet-condition-grid");
            SimulateClick(grid[0]);

            Assert.AreEqual(DnD5eConditions.AllConditionIds[0], captured);
        }

        [UnityTest]
        public IEnumerator DeathSavesChanged_FiresWhenSuccessPipClicked()
        {
            yield return null;

            int? successes = null;
            _view.DeathSavesChanged += (s, _) => successes = s;
            _view.Bind(new CharacterCombatState(), maxHp: 10);

            yield return null;

            var successesContainer = _root.Q<VisualElement>("charsheet-death-successes");
            SimulateClick(successesContainer[0]);

            Assert.AreEqual(1, successes);
        }

        private static void SimulateClick(VisualElement element)
        {
            Assert.IsNotNull(element, "Click target was not found.");
            Assert.IsNotNull(element.panel, "Click target must be attached to a panel.");

            using (var clickEvent = ClickEvent.GetPooled())
            {
                clickEvent.target = element;
                element.SendEvent(clickEvent);
            }
        }

        private static VisualElement BuildCombatSectionRoot()
        {
            var root = new VisualElement { name = "root" };
            root.Add(new Button { name = "charsheet-death-toggle" });
            root.Add(new VisualElement { name = "charsheet-death-card" });
            root.Add(new Label { name = "temp-hp-value" });
            root.Add(new VisualElement { name = "charsheet-death-successes" });
            root.Add(new VisualElement { name = "charsheet-death-failures" });
            root.Add(new VisualElement { name = "charsheet-condition-grid" });
            root.Add(new Toggle { name = "charsheet-inspiration-toggle" });
            root.Add(new Label { name = "charsheet-exhaustion-value" });
            root.Add(new Button { name = "hp-minus-five" });
            root.Add(new Button { name = "hp-minus-one" });
            root.Add(new Button { name = "hp-plus-one" });
            root.Add(new Button { name = "hp-plus-five" });
            root.Add(new Button { name = "temp-hp-minus-one" });
            root.Add(new Button { name = "temp-hp-plus-one" });
            root.Add(new Button { name = "charsheet-death-reset" });
            root.Add(new Button { name = "charsheet-exhaustion-minus" });
            root.Add(new Button { name = "charsheet-exhaustion-plus" });
            return root;
        }


        [Test]
        public void DeadStatusDisablesHealingAndRollingButKeepsCorrections()
        {
            _root.Add(new Label { name = "charsheet-life-status" });
            _root.Add(new Button { name = "charsheet-death-roll" });
            _root.Add(new Button { name = "charsheet-stabilize" });
            _view.Bind(new CharacterCombatState { DeathSaveFailures = 3 }, 20);
            Assert.AreEqual("Dead", _root.Q<Label>("charsheet-life-status").text);
            Assert.False(_root.Q<Button>("hp-plus-one").enabledSelf);
            Assert.False(_root.Q<Button>("charsheet-death-roll").enabledSelf);
            Assert.True(_root.Q<Button>("charsheet-death-reset").enabledSelf);
            _view.Bind(new CharacterCombatState { DeathSaveSuccesses = 3 }, 20);
            Assert.True(_root.Q<Button>("hp-plus-one").enabledSelf);
            Assert.False(_root.Q<Button>("charsheet-death-roll").enabledSelf);
        }
    }
}
