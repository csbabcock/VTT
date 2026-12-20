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
        private Label _status;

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
            _remove = Button("Remove selected enemy", "dm-remove-enemy", () => RemoveRequested?.Invoke());
            _reset = Button("Reset enemies and end encounter", "dm-reset-enemies", () => ResetRequested?.Invoke());
            root.Add(_control); root.Add(_remove); root.Add(_reset);
            _status = new Label { name = "dm-enemy-status" };
            _status.style.whiteSpace = WhiteSpace.Normal;
            root.Add(_status);
            parent.Add(root);
            SetState(false, false, false, false);
        }

        public void SetState(bool canManage, bool canControl, bool canRemove, bool controlling)
        {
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
