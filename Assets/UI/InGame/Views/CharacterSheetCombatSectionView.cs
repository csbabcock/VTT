using System;
using System.Collections.Generic;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>
    /// Combat-tracking controls on the shared character sheet (HP header + Overview status).
    /// </summary>
    public class CharacterSheetCombatSectionView
    {
        private VisualElement _root;
        private VisualElement _deathSaveSuccesses;
        private VisualElement _deathSaveFailures;
        private VisualElement _conditionGrid;
        private Button _manageConditions;
        private Label _conditionSummary;
        private readonly List<string> _activeConditions = new List<string>();
        private bool _managingConditions;
        private Toggle _inspirationToggle;
        private Label _exhaustionValueLabel;
        private readonly List<Button> _conditionButtons = new List<Button>();
        private int _boundDeathSuccesses;
        private int _boundDeathFailures;
        private bool _wired;
        private TextField _amount;
        private ulong? _actorId;
        private bool _canHeal;

        public event Action<int> HitPointsAdjusted;
        public event Action<int> TemporaryHitPointsAdjusted;
        public event Action<int, int> DeathSavesChanged;
        public event Action DeathSavesReset;
        public event Action DeathSaveRolled;
        public event Action Stabilized;
        public event Action Revived;
        public event Action<string> ConditionToggled;
        public event Action<bool> InspirationChanged;
        public event Action<int> ExhaustionAdjusted;

        public void Reset()
        {
            _wired = false;
            _actorId = null;
            _amount = null;
            _canHeal = false;
            _root = null;
            _deathSaveSuccesses = null;
            _deathSaveFailures = null;
            _conditionGrid = null;
            if (_manageConditions != null)
                _manageConditions.clicked -= ToggleConditionPicker;
            _manageConditions = null;
            _conditionSummary = null;
            _activeConditions.Clear();
            _managingConditions = false;
            _inspirationToggle = null;
            _exhaustionValueLabel = null;
            _conditionButtons.Clear();
        }

        public void Initialize(VisualElement root)
        {
            if (root == null)
                return;

            if (_wired && ReferenceEquals(_root, root))
                return;

            Reset();
            _root = root;
            _deathSaveSuccesses = root.Q<VisualElement>("charsheet-death-successes");
            _deathSaveFailures = root.Q<VisualElement>("charsheet-death-failures");
            _conditionGrid = root.Q<VisualElement>("charsheet-condition-grid");
            _conditionSummary = root.Q<Label>("charsheet-condition-summary");
            _manageConditions = root.Q<Button>("charsheet-condition-manage");
            if (_manageConditions != null)
                _manageConditions.clicked += ToggleConditionPicker;
            _inspirationToggle = root.Q<Toggle>("charsheet-inspiration-toggle");
            _exhaustionValueLabel = root.Q<Label>("charsheet-exhaustion-value");

            _amount = root.Q<TextField>("hp-amount");
            if (_amount != null)
            {
                _amount.textEdition.placeholder = "Amount";
                _amount.RegisterValueChangedCallback(_ => RefreshHealthButtons());
                WireHealthButton("hp-damage", amount => HitPointsAdjusted?.Invoke(-amount));
                WireHealthButton("hp-heal", amount => HitPointsAdjusted?.Invoke(amount));
                WireHealthButton("temp-hp-add", amount => TemporaryHitPointsAdjusted?.Invoke(amount));
                WireHealthButton("temp-hp-remove", amount => TemporaryHitPointsAdjusted?.Invoke(-amount));
                RefreshHealthButtons();
            }
            WireButton(root, "charsheet-death-reset", () => DeathSavesReset?.Invoke());
            WireButton(root, "charsheet-exhaustion-minus", () => ExhaustionAdjusted?.Invoke(-1));
            WireButton(root, "charsheet-exhaustion-plus", () => ExhaustionAdjusted?.Invoke(1));

            if (_inspirationToggle != null)
                _inspirationToggle.RegisterValueChangedCallback(evt => InspirationChanged?.Invoke(evt.newValue));

            WireButton(root, "charsheet-death-roll", () => DeathSaveRolled?.Invoke());
            WireButton(root, "charsheet-stabilize", () => Stabilized?.Invoke());
            WireButton(root, "charsheet-revive", () => Revived?.Invoke());
            BuildConditionButtons();
            RefreshConditionPicker();
            _wired = true;
        }

        public void Bind(CharacterCombatState combat, int maxHp, ulong actorId = 0)
        {
            if (!EnsureElementsAlive())
                return;

            CharacterSheetHeaderView.BindHealth(_root, combat.CurrentHitPoints, maxHp, combat.TemporaryHitPoints);

            var status = CharacterCombatStateRules.GetLifeStatus(combat);
            var card = _root.Q("charsheet-death-card");
            if (card != null)
                card.style.display = combat.CurrentHitPoints <= 0 ? DisplayStyle.Flex : DisplayStyle.None;
            var label = _root.Q<Label>("charsheet-life-status");
            if (label != null) label.text = status == CharacterLifeStatus.Dying ? "Unconscious — dying" :
                status == CharacterLifeStatus.Stable ? "Unconscious — stable" : status == CharacterLifeStatus.Conscious &&
                !CharacterCombatStateRules.CanMoveAndAct(combat) ? "Unconscious" : status.ToString();
            label?.EnableInClassList("life-impaired", !CharacterCombatStateRules.CanMoveAndAct(combat));
            SetDeathSaveEnabled(status == CharacterLifeStatus.Dying);
            _root.Q<Button>("charsheet-stabilize")?.SetEnabled(status == CharacterLifeStatus.Dying);
            var revive = _root.Q<Button>("charsheet-revive");
            if (revive != null)
            {
                revive.style.display = GameCore.Networking.SessionRoleLocator.IsDungeonMaster ? DisplayStyle.Flex : DisplayStyle.None;
                revive.SetEnabled(status != CharacterLifeStatus.Conscious);
            }
            if (_actorId != actorId)
            {
                _amount?.SetValueWithoutNotify(string.Empty);
                _managingConditions = false;
            }
            _actorId = actorId;
            _canHeal = status != CharacterLifeStatus.Dead;
            RefreshHealthButtons();
            _boundDeathSuccesses = combat.DeathSaveSuccesses;
            _boundDeathFailures = combat.DeathSaveFailures;
            RefreshDeathSavePips(_deathSaveSuccesses, combat.DeathSaveSuccesses, true);
            RefreshDeathSavePips(_deathSaveFailures, combat.DeathSaveFailures, false);
            RefreshConditionButtons(combat.ConditionFlags);

            if (_inspirationToggle != null)
                _inspirationToggle.SetValueWithoutNotify(combat.HasInspiration);

            if (_exhaustionValueLabel != null)
                _exhaustionValueLabel.text = combat.ExhaustionLevel.ToString();

            _root.Q<Button>("charsheet-exhaustion-minus")?.SetEnabled(combat.ExhaustionLevel > 0);
            _root.Q<Button>("charsheet-exhaustion-plus")?.SetEnabled(combat.ExhaustionLevel < CharacterCombatStateRules.MaxExhaustionLevel);
        }

        private bool TryReadAmount(out int amount) =>
            int.TryParse(_amount.value, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out amount) && amount > 0;

        private void RefreshHealthButtons()
        {
            if (_amount == null) return;
            bool valid = _actorId.HasValue && TryReadAmount(out _);
            _root.Q<Button>("hp-damage")?.SetEnabled(valid);
            _root.Q<Button>("hp-heal")?.SetEnabled(valid && _canHeal);
            _root.Q<Button>("temp-hp-add")?.SetEnabled(valid);
            _root.Q<Button>("temp-hp-remove")?.SetEnabled(valid);
        }

        private void WireHealthButton(string name, Action<int> request)
        {
            var button = _root.Q<Button>(name);
            if (button == null) return;
            button.clicked += () =>
            {
                if (_amount == null || !button.enabledInHierarchy || !TryReadAmount(out int amount)) return;
                _amount.value = string.Empty;
                request(amount);
            };
        }

        public void SetDeathSaveEnabled(bool enabled) =>
            _root?.Q<Button>("charsheet-death-roll")?.SetEnabled(enabled);

        private bool EnsureElementsAlive()
        {
            if (_root == null)
                return false;

            if (IsElementAlive(_deathSaveSuccesses)
                && IsElementAlive(_deathSaveFailures)
                && IsElementAlive(_conditionGrid))
            {
                return true;
            }

            _deathSaveSuccesses = _root.Q<VisualElement>("charsheet-death-successes");
            _deathSaveFailures = _root.Q<VisualElement>("charsheet-death-failures");
            _conditionGrid = _root.Q<VisualElement>("charsheet-condition-grid");
            _inspirationToggle = _root.Q<Toggle>("charsheet-inspiration-toggle");
            _exhaustionValueLabel = _root.Q<Label>("charsheet-exhaustion-value");

            if (_conditionGrid != null && _conditionButtons.Count == 0)
                BuildConditionButtons();

            return IsElementAlive(_deathSaveSuccesses)
                   && IsElementAlive(_deathSaveFailures)
                   && IsElementAlive(_conditionGrid);
        }

        private static bool IsElementAlive(VisualElement element) =>
            element != null && element.panel != null;

        private void BuildConditionButtons()
        {
            if (_conditionGrid == null)
                return;

            _conditionGrid.Clear();
            _conditionButtons.Clear();

            IReadOnlyList<string> ids = DnD5eConditions.AllConditionIds;
            for (int i = 0; i < ids.Count; i++)
            {
                string id = ids[i];
                var button = new Button { text = id, name = $"charsheet-condition-{id.ToLowerInvariant()}" };
                button.AddToClassList("charsheet-condition-chip");
                button.AddToClassList("enc-button");
                button.AddToClassList("enc-help");
                button.RegisterCallback<ClickEvent>(_ => ConditionToggled?.Invoke(id));
                _conditionGrid.Add(button);
                _conditionButtons.Add(button);
            }
        }

        private void RefreshConditionButtons(uint flags)
        {
            IReadOnlyList<string> ids = DnD5eConditions.AllConditionIds;
            _activeConditions.Clear();
            for (int i = 0; i < _conditionButtons.Count && i < ids.Count; i++)
            {
                bool active = DnD5eConditions.Has(flags, ids[i]);
                if (active) _activeConditions.Add(ids[i]);
                var button = _conditionButtons[i];
                button.EnableInClassList("charsheet-condition-chip-active", active);
                button.tooltip = active ? $"Remove {ids[i]}" : $"Apply {ids[i]}";
            }

            RefreshConditionPicker();
        }

        private void ToggleConditionPicker()
        {
            _managingConditions = !_managingConditions;
            RefreshConditionPicker();
        }

        private void RefreshConditionPicker()
        {
            if (_manageConditions == null || _conditionGrid == null) return;
            _manageConditions.text = _managingConditions ? "Done" : "Manage";
            _conditionGrid.style.display = _managingConditions ? DisplayStyle.Flex : DisplayStyle.None;
            if (_conditionSummary == null) return;
            int count = _activeConditions.Count;
            _conditionSummary.EnableInClassList("has-conditions", count > 0);
            _conditionSummary.text = count == 0 ? "None active" :
                _managingConditions ? $"{count} active" : string.Join(" · ", _activeConditions);
        }

        private void RefreshDeathSavePips(VisualElement container, int count, bool successes)
        {
            if (!IsElementAlive(container))
                return;

            container.Clear();
            for (int i = 0; i < CharacterCombatStateRules.MaxDeathSaveCount; i++)
            {
                var pip = new VisualElement { tooltip = $"Set {(successes ? "successes" : "failures")} to {i + 1}. Select the last filled pip to undo." };
                pip.AddToClassList("enc-help");
                pip.AddToClassList("charsheet-death-save-pip");
                if (i < count)
                    pip.AddToClassList(successes ? "charsheet-death-save-pip-success" : "charsheet-death-save-pip-failure");

                int index = i;
                container.Add(pip);
                pip.RegisterCallback<ClickEvent>(_ =>
                {
                    if (successes)
                    {
                        int next = _boundDeathSuccesses == index + 1 ? index : index + 1;
                        _boundDeathSuccesses = next;
                        DeathSavesChanged?.Invoke(next, _boundDeathFailures);
                    }
                    else
                    {
                        int next = _boundDeathFailures == index + 1 ? index : index + 1;
                        _boundDeathFailures = next;
                        DeathSavesChanged?.Invoke(_boundDeathSuccesses, next);
                    }
                });
            }
        }

        private static void WireButton(VisualElement root, string name, Action onClick)
        {
            var button = root.Q<Button>(name);
            if (button != null)
                button.RegisterCallback<ClickEvent>(_ => onClick());
        }
    }
}
