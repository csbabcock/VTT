using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>One non-interactive help label for controls marked enc-help.</summary>
    public sealed class ControlTooltip : IDisposable
    {
        private readonly VisualElement _root;
        private readonly Label _label = new() { pickingMode = PickingMode.Ignore };
        private VisualElement _target;
        private IVisualElementScheduledItem _pending;

        public ControlTooltip(VisualElement root)
        {
            _root = root;
            _label.AddToClassList("enc-tooltip");
            _label.style.display = DisplayStyle.None;
            root.Add(_label);
            root.RegisterCallback<PointerOverEvent>(OnHover, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerOutEvent>(OnLeave, TrickleDown.TrickleDown);
            root.RegisterCallback<FocusInEvent>(OnFocus, TrickleDown.TrickleDown);
            root.RegisterCallback<FocusOutEvent>(OnBlur, TrickleDown.TrickleDown);
            root.RegisterCallback<WheelEvent>(OnScroll, TrickleDown.TrickleDown);
        }

        private void OnHover(PointerOverEvent evt) => Show(evt.target as VisualElement, true);
        private void OnFocus(FocusInEvent evt) => Show(evt.target as VisualElement, false);
        private void OnLeave(PointerOutEvent evt) => Hide();
        private void OnBlur(FocusOutEvent evt) => Hide();
        private void OnScroll(WheelEvent evt) => Hide();
        private void OnDetach(DetachFromPanelEvent evt) => Hide();

        private void Show(VisualElement target, bool delay)
        {
            Hide();
            while (target != null && target != _root && !target.ClassListContains("enc-help"))
                target = target.parent;
            if (target == null || target == _root || string.IsNullOrEmpty(target.tooltip)) return;

            _target = target;
            target.RegisterCallback<DetachFromPanelEvent>(OnDetach);
            if (delay) _pending = _root.schedule.Execute(Display).StartingIn(350);
            else Display();
        }

        private void Display()
        {
            if (_target == null || _target.panel == null) return;
            var bounds = _root.WorldToLocal(_target.worldBound);
            _label.text = _target.tooltip;
            _label.BringToFront();
            var panel = _target.parent;
            while (panel != null && !panel.ClassListContains("enc-panel")) panel = panel.parent;
            if (panel != null && _root.WorldToLocal(panel.worldBound).xMin > 320)
            {
                _label.style.left = _root.WorldToLocal(panel.worldBound).xMin - 312;
                _label.style.bottom = StyleKeyword.Auto;
                _label.style.top = Mathf.Clamp(bounds.yMin, 8, Mathf.Max(8, _root.layout.height - 96));
                _label.style.display = DisplayStyle.Flex;
                return;
            }
            _label.style.left = Mathf.Clamp(bounds.xMax - 300, 8, Mathf.Max(8, _root.layout.width - 308));
            if (bounds.yMin > 96)
            {
                _label.style.top = StyleKeyword.Auto;
                _label.style.bottom = _root.layout.height - bounds.yMin + 6;
            }
            else
            {
                _label.style.top = bounds.yMax + 6;
                _label.style.bottom = StyleKeyword.Auto;
            }
            _label.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            _pending?.Pause();
            _pending = null;
            _target?.UnregisterCallback<DetachFromPanelEvent>(OnDetach);
            _target = null;
            _label.style.display = DisplayStyle.None;
        }

        public void Dispose()
        {
            Hide();
            _root.UnregisterCallback<PointerOverEvent>(OnHover, TrickleDown.TrickleDown);
            _root.UnregisterCallback<PointerOutEvent>(OnLeave, TrickleDown.TrickleDown);
            _root.UnregisterCallback<FocusInEvent>(OnFocus, TrickleDown.TrickleDown);
            _root.UnregisterCallback<FocusOutEvent>(OnBlur, TrickleDown.TrickleDown);
            _root.UnregisterCallback<WheelEvent>(OnScroll, TrickleDown.TrickleDown);
            _label.RemoveFromHierarchy();
        }
    }
}
