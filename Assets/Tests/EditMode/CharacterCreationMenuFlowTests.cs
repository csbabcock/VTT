using System.Reflection;
using GameCore.UI.MainMenu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class CharacterCreationMenuFlowTests
    {
        private GameObject _object;
        private CharacterCreationPresenter _presenter;
        private CharacterCreationView _view;
        private Label _status;
        private Button _create;

        [SetUp]
        public void SetUp()
        {
            _object = new GameObject("Creation flow test");
            _object.SetActive(false);
            _view = _object.AddComponent<CharacterCreationView>();
            _presenter = _object.AddComponent<CharacterCreationPresenter>();
            SetField(_presenter, "_view", _view);
            Invoke(_presenter, "EnsureDependencies");
            _status = new Label();
            _create = new Button();
            SetField(_view, "_creationStatusLabel", _status);
            SetField(_view, "_createButton", _create);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_object);

        [Test]
        public void Ancestry_OnlyValidSelectionsClearThePromptAndChangingRaceResetsTheChoice()
        {
            var choices = new VisualElement();
            SetField(_view, "_detailSubraceOptions", choices);
            var catalog = GameCore.PlayerData.Rulesets.RulesetContentQueryProvider.GetOrCreate("DnD5e");
            Assert.IsTrue(catalog.TryGetRace("race.dragonborn", out var dragonborn));
            const string choice = "choice.draconic_ancestry";
            Invoke(_presenter, "HandleRaceSelected", "race.dragonborn");
            _view.SetCreationStatus("Choose a draconic ancestry.");
            Invoke(_presenter, "HandleRaceChoiceSelected", choice, "Purple");
            Assert.IsNotEmpty(_status.text);
            Assert.IsFalse(_presenter.Model.State.SelectedRaceChoices.ContainsKey(choice));

            Invoke(_presenter, "HandleRaceChoiceSelected", choice, "Gold");
            Invoke(_presenter, "UpdateDetailPanel", _presenter.Model.State);
            Invoke(_presenter, "UpdateRaceChoiceControls", _presenter.Model.State, dragonborn);
            Assert.AreEqual("Breath weapon · Fire · 15 ft. cone (Dex. save)",
                choices.Q<Label>(className: "choice-reference").text);
            Assert.AreEqual(DisplayStyle.None, _status.style.display.value);
            Invoke(_presenter, "HandleRaceSelected", "race.dragonborn");
            Assert.AreEqual("Gold", _presenter.Model.State.SelectedRaceChoices[choice]);
            Invoke(_presenter, "HandleRaceSelected", "race.aarakocra");
            Assert.IsFalse(_presenter.Model.State.SelectedRaceChoices.ContainsKey(choice));
        }

        [Test]
        public void ConfirmScores_RequiresSixAndProtectsAssignmentsUntilEdited()
        {
            var model = _presenter.Model;
            Invoke(_presenter, "HandleStandardArrayClicked");
            for (int i = 0; i < 5; i++) model.AssignRolledScoreToAbility(i, i);
            Assert.AreEqual(5, model.State.AssignedScoreCount);
            Invoke(_presenter, "HandleConfirmScoresClicked");
            Assert.IsFalse(model.State.AbilityScoresLocked);

            model.AssignRolledScoreToAbility(5, 5);
            Invoke(_presenter, "HandleConfirmScoresClicked");
            Assert.IsTrue(model.State.AbilityScoresLocked);
            model.UnassignAbilityScore(0);
            model.AssignRolledScoreToAbility(4, 0);
            model.SetSelectedScoreMethod("PointBuy");
            Assert.AreEqual("StandardArray", model.State.SelectedScoreMethod);
            CollectionAssert.AreEqual(new[] { 15, 14, 13, 12, 10, 8 }, model.State.AbilityScores);

            Invoke(_presenter, "HandleConfirmScoresClicked");
            Assert.IsFalse(model.State.AbilityScoresLocked);
            model.UnassignAbilityScore(0);
            Assert.AreEqual(5, model.State.AssignedScoreCount);
            Assert.AreEqual(15, model.State.RolledScores[0]);
        }

        [Test]
        public void DetailsFollowLastSelectionAndAllowRevisitingExistingChoices()
        {
            var detail = new Label();
            SetField(_view, "_detailType", detail);
            _presenter.Model.StateChanged += state => Invoke(_presenter, "UpdateDetailPanel", state);

            Invoke(_presenter, "HandleClassSelected", "class.fighter");
            _presenter.Model.SetSelectedClassLevel(2);
            Invoke(_presenter, "HandleRaceSelected", "race.aarakocra");
            Assert.AreEqual("Race", detail.text);
            Invoke(_presenter, "HandleBackgroundSelected", "background.acolyte");
            Assert.AreEqual("Background", detail.text);
            _presenter.Model.SetSelectedScoreMethod("Manual");
            Assert.AreEqual("Background", detail.text);

            Invoke(_presenter, "HandleClassSelected", "class.fighter");
            Assert.AreEqual("Class", detail.text);
            Assert.AreEqual(2, _presenter.Model.State.CharacterLevel);
            Invoke(_presenter, "HandleRaceSelected", "race.aarakocra");
            Assert.AreEqual("Race", detail.text);
            Invoke(_presenter, "HandleBackgroundSelected", "background.acolyte");
            Assert.AreEqual("Background", detail.text);
        }

        [Test]
        public void InvalidCreation_PreservesFormAndSelectionsAndReenablesCreate()
        {
            _presenter.Model.SetVisible(true);
            _presenter.Model.SetSelectedClassId("class.fighter");
            int savedEvents = 0;
            _presenter.CharacterCreated += _ => savedEvents++;

            Invoke(_presenter, "HandleCreateCharacterClicked");

            Assert.IsTrue(_presenter.Model.State.IsVisible);
            Assert.AreEqual("class.fighter", _presenter.Model.State.SelectedClassId);
            Assert.IsNotEmpty(_status.text);
            Assert.AreEqual(DisplayStyle.Flex, _status.style.display.value);
            Assert.IsTrue(_create.enabledSelf);
            Assert.AreEqual(0, savedEvents);
        }

        [Test]
        public void HiddenOrBusyForm_IgnoresQueuedCreateCallback()
        {
            _view.SetCreationStatus("Existing message");
            Invoke(_presenter, "HandleCreateCharacterClicked");
            Assert.AreEqual("Existing message", _status.text);

            _presenter.Model.SetVisible(true);
            SetField(_presenter, "_isCreating", true);
            Invoke(_presenter, "HandleCreateCharacterClicked");
            Assert.AreEqual("Existing message", _status.text);
        }

        [Test]
        public void NameAndFailureMessage_SurviveVisualTreeRebinding()
        {
            SetField(_view, "_characterName", "Saved input");
            _view.SetCreationStatus("Cannot write character.");
            var root = new VisualElement();
            root.Add(new TextField { name = "character-name-field" });
            root.Add(new Label { name = "creation-status" });
            SetField(_view, "_root", root);

            Invoke(_view, "QueryUIElements");

            Assert.AreEqual("Saved input", root.Q<TextField>("character-name-field").value);
            Assert.AreEqual("Cannot write character.", root.Q<Label>("creation-status").text);
        }

        [Test]
        public void BackgroundChoices_SurviveOtherStateChangesAndResetOnBackgroundChange()
        {
            var model = new CharacterCreationModel();
            model.SetSelectedBackgroundId("background.acolyte");
            model.SetBackgroundChoice("background.acolyte.choice.1", "Elvish");
            model.SetSelectedRaceId("race.fixture");
            model.SetRaceChoice("race.choice", "Small");
            model.SetAbilityScore(0, 15);

            Assert.AreEqual("Elvish", model.State.SelectedBackgroundChoices["background.acolyte.choice.1"]);
            model.SetSelectedBackgroundId("background.sage");
            Assert.IsEmpty(model.State.SelectedBackgroundChoices);
        }

        private static void SetField(object target, string name, object value) =>
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

        private static void Invoke(object target, string name, params object[] arguments) =>
            target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments);
    }
}
