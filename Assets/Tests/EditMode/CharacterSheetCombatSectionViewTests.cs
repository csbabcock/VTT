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
        public void DeathSaves_AppearOnlyAtZeroHitPoints()
        {
            var card = _root.Q("charsheet-death-card");
            foreach (var state in new[] {
                new CharacterCombatState(),
                new CharacterCombatState { DeathSaveFailures = 3 },
                new CharacterCombatState { DeathSaveSuccesses = 3 }
            })
            {
                _view.Bind(state, 20);
                Assert.AreEqual(DisplayStyle.Flex, card.style.display.value);
                _view.Bind(new CharacterCombatState { CurrentHitPoints = 12, DeathSaveFailures = 1 }, 20);
                Assert.AreEqual(DisplayStyle.None, card.style.display.value);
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
            _root.Add(new Label { name = "charsheet-life-status" });
            var first = _root.Q<VisualElement>("charsheet-condition-grid")[0];
            _view.Bind(new CharacterCombatState { CurrentHitPoints = 10, ConditionFlags = 3 }, 20);
            Assert.AreEqual("Blinded · Charmed", _root.Q<Label>("charsheet-condition-summary").text);
            Assert.True(first.ClassListContains("charsheet-condition-chip-active"));
            StringAssert.StartsWith("Remove ", first.tooltip);

            _view.Bind(new CharacterCombatState(), 20);
            Assert.AreEqual("None active", _root.Q<Label>("charsheet-condition-summary").text);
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

        [TestCase("hp-damage", -17, false)]
        [TestCase("hp-heal", 17, false)]
        [TestCase("temp-hp-add", 17, true)]
        [TestCase("temp-hp-remove", -17, true)]
        public void HealthButton_SubmitsExactSignedAmountOnce(string name, int expected, bool temporary)
        {
            _view.Bind(new CharacterCombatState { CurrentHitPoints = 10 }, 20);
            int hp = 0, temp = 0;
            _view.HitPointsAdjusted += delta => hp += delta;
            _view.TemporaryHitPointsAdjusted += delta => temp += delta;
            var field = _root.Q<TextField>("hp-amount");
            var button = _root.Q<Button>(name);
            field.value = "17";
            Assert.True(button.enabledSelf);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
            Assert.AreEqual(temporary ? 0 : expected, hp);
            Assert.AreEqual(temporary ? expected : 0, temp);
            Assert.IsEmpty(field.value);
            Assert.False(button.enabledSelf);
        }

        [Test]
        public void HealthAmount_RejectsInvalidInputAndClearsWhenSwitchingActors()
        {
            var state = new CharacterCombatState { CurrentHitPoints = 10 };
            var field = _root.Q<TextField>("hp-amount");
            _view.Bind(state, 20, 5);
            foreach (string invalid in new[] { "", "0", "-1", "2.5", "abc", "2147483648" })
            {
                field.value = invalid;
                Assert.False(_root.Q<Button>("hp-damage").enabledSelf);
                Assert.False(_root.Q<Button>("temp-hp-add").enabledSelf);
            }
            field.value = "12";
            _view.Bind(state, 20, 5);
            Assert.AreEqual("12", field.value);
            _view.Bind(state, 20, 6);
            Assert.IsEmpty(field.value);
            Assert.False(_root.Q<Button>("hp-heal").enabledSelf);
        }

        [Test]
        public void ConditionPicker_OnlyEditsOnRequestAndResetsOnActorSwitch()
        {
            var grid = _root.Q("charsheet-condition-grid");
            var manage = _root.Q<Button>("charsheet-condition-manage");
            var summary = _root.Q<Label>("charsheet-condition-summary");
            int requests = 0;
            _view.ConditionToggled += _ => requests++;
            var state = new CharacterCombatState { CurrentHitPoints = 12 };
            _view.Bind(state, 20, 1);
            Assert.AreEqual(DisplayStyle.None, grid.style.display.value);
            Assert.AreEqual("Manage", manage.text);
            Submit(manage);
            Assert.AreEqual("Done", manage.text);
            Assert.AreEqual(DisplayStyle.Flex, grid.style.display.value);
            Assert.Zero(requests);
            SimulateClick(grid[0]);
            Assert.AreEqual(1, requests);
            Assert.AreEqual("None active", summary.text);
            state.ConditionFlags = 3;
            _view.Bind(state, 20, 1);
            Assert.AreEqual("2 active", summary.text);
            Assert.AreEqual(DisplayStyle.Flex, grid.style.display.value);
            Submit(manage);
            Assert.AreEqual("Blinded · Charmed", summary.text);
            Assert.AreEqual(DisplayStyle.None, grid.style.display.value);
            Submit(manage);
            _view.Bind(new CharacterCombatState { CurrentHitPoints = 10 }, 20, 2);
            Assert.AreEqual(DisplayStyle.None, grid.style.display.value);
            Assert.AreEqual("None active", summary.text);
            Assert.AreEqual(1, requests);
        }

        private static void Submit(Button button)
        {
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        [UnityTest]
        public IEnumerator ConditionToggled_FiresWhenConditionChipClicked()
        {
            yield return null;

            string captured = null;
            _view.ConditionToggled += id => captured = id;
            Submit(_root.Q<Button>("charsheet-condition-manage"));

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
            root.Add(new VisualElement { name = "charsheet-death-card" });
            root.Add(new Label { name = "temp-hp-value" });
            root.Add(new VisualElement { name = "charsheet-death-successes" });
            root.Add(new VisualElement { name = "charsheet-death-failures" });
            root.Add(new Label { name = "charsheet-condition-summary" });
            root.Add(new Button { name = "charsheet-condition-manage" });
            root.Add(new VisualElement { name = "charsheet-condition-grid" });
            root.Add(new Toggle { name = "charsheet-inspiration-toggle" });
            root.Add(new Label { name = "charsheet-exhaustion-value" });
            root.Add(new TextField { name = "hp-amount" });
            root.Add(new Button { name = "hp-damage" });
            root.Add(new Button { name = "hp-heal" });
            root.Add(new Button { name = "temp-hp-add" });
            root.Add(new Button { name = "temp-hp-remove" });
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
            _root.Q<TextField>("hp-amount").value = "1";
            Assert.False(_root.Q<Button>("hp-heal").enabledSelf);
            Assert.False(_root.Q<Button>("charsheet-death-roll").enabledSelf);
            Assert.True(_root.Q<Button>("charsheet-death-reset").enabledSelf);
            _view.Bind(new CharacterCombatState { DeathSaveSuccesses = 3 }, 20);
            Assert.True(_root.Q<Button>("hp-heal").enabledSelf);
            Assert.False(_root.Q<Button>("charsheet-death-roll").enabledSelf);
        }
    }
}
