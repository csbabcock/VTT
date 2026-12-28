using System;
using GameCore.DmTools;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Enemy authoring fields and explicit control actions; validation belongs to the host.</summary>
    public sealed class DmEnemyControlsView
    {
        public event Action<EnemyDefinition> SpawnRequested;
        public event Action ControlRequested;
        public event Action RemoveRequested;
        public event Action ResetRequested;
        private Button _spawn, _control, _remove, _reset;
        private Label _status, _question;
        private VisualElement _confirmation;
        private Button _confirm;
        private ulong _selection;
        private string _selectedName;
        private enum Pending { None, Remove, Reset }
        private Pending _pending;

        public void Initialize(VisualElement parent)
        {
            parent.Q("dm-enemy-controls")?.RemoveFromHierarchy();
            var root = new VisualElement { name = "dm-enemy-controls" };
            var form = new Foldout { text = "Add enemy", value = false };
            form.AddToClassList("hud-foldout");
            var name = new TextField("Name") { name = "enemy-name", value = "Enemy", maxLength = 60 };
            var hp = new IntegerField("Hit points") { name = "enemy-hp", value = 10 };
            var ac = new IntegerField("Armor class") { name = "enemy-ac", value = 10 };
            var strength = new IntegerField("Strength") { name = "enemy-strength", value = 10 };
            var dexterity = new IntegerField("Dexterity") { name = "enemy-dexterity", value = 10 };
            var speed = new IntegerField("Speed (feet)") { name = "enemy-speed", value = 30 };
            form.Add(name); form.Add(hp); form.Add(ac); form.Add(strength); form.Add(dexterity); form.Add(speed);
            form.Add(new Label("Spawns on the ground near the center of your view. Uses Unarmed Strike."));
            _spawn = Button("Spawn enemy", "dm-spawn-enemy", () => SpawnRequested?.Invoke(new EnemyDefinition
            {
                Name = name.value, HitPoints = hp.value, ArmorClass = ac.value, Strength = strength.value,
                Dexterity = dexterity.value, SpeedFeet = speed.value
            }));
            form.Add(_spawn);
            root.Add(form);
            _control = Button("Control selected enemy", "dm-control-enemy", () => ControlRequested?.Invoke());
            _remove = Button("Remove selected enemy", "dm-remove-enemy", () => Ask(Pending.Remove));
            _reset = Button("Reset enemies and end encounter", "dm-reset-enemies", () => Ask(Pending.Reset));
            root.Add(_control); root.Add(_remove); root.Add(_reset);
            _confirmation = new VisualElement { name = "dm-confirmation" };
            _confirmation.AddToClassList("enc-card");
            _question = new Label { enableRichText = false };
            _confirmation.Add(_question);
            var actions = new VisualElement();
            actions.AddToClassList("dm-confirm-actions");
            actions.Add(Button("Cancel", "dm-cancel", Cancel));
            _confirm = Button("Confirm", "dm-confirm", Confirm);
            actions.Add(_confirm);
            _confirmation.Add(actions);
            root.Add(_confirmation);
            Cancel();
            _status = new Label { name = "dm-enemy-status", enableRichText = false };
            _status.style.whiteSpace = WhiteSpace.Normal;
            root.Add(_status);
            parent.Add(root);
            SetState(false, false, false, false);
        }

        private void Ask(Pending action)
        {
            _pending = action;
            _question.text = action == Pending.Remove
                ? $"Remove {_selectedName} from the encounter?"
                : "End the encounter and restore all enemies to their starting stats and positions? Player HP stays unchanged.";
            _confirm.text = action == Pending.Remove ? "Remove" : "Reset";
            _remove.style.display = _reset.style.display = DisplayStyle.None;
            _confirmation.style.display = DisplayStyle.Flex;
            _confirmation.schedule.Execute(() => _confirmation.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(_confirmation));
        }

        internal void Cancel()
        {
            _pending = Pending.None;
            _confirmation.style.display = DisplayStyle.None;
            _remove.style.display = _reset.style.display = DisplayStyle.Flex;
        }

        private void Confirm()
        {
            var action = _pending;
            Cancel();
            if (action == Pending.Remove && _remove.enabledSelf) RemoveRequested?.Invoke();
            if (action == Pending.Reset && _reset.enabledSelf) ResetRequested?.Invoke();
        }

        public void SetState(bool canManage, bool canControl, bool canRemove, bool controlling,
            ulong selection = 0, string selectedName = null)
        {
            if (_pending != Pending.None && (selection != _selection || !canManage || (_pending == Pending.Remove && !canRemove)))
                Cancel();
            if (_selection != selection) ShowStatus(string.Empty);
            _selection = selection;
            _selectedName = string.IsNullOrWhiteSpace(selectedName) ? "the selected enemy" : selectedName;
            _spawn?.SetEnabled(canManage);
            _reset?.SetEnabled(canManage);
            _control?.SetEnabled(canControl);
            if (_control != null) _control.text = controlling ? "Controlling selected enemy" : "Control selected enemy";
            _remove?.SetEnabled(canRemove);
        }

        public void ShowStatus(string message) { if (_status != null) _status.text = message ?? string.Empty; }

        private static Button Button(string label, string name, Action action)
        {
            var button = new Button(action) { text = label, name = name };
            button.AddToClassList("enc-button");
            return button;
        }
    }
}
