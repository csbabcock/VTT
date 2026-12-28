using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public sealed class HudInput : IDisposable
    {
        private readonly VisualElement _root;
        private int _blurFrame = -1;

        public HudInput(VisualElement root)
        {
            _root = root;
            root.RegisterCallback<FocusOutEvent>(OnBlur, TrickleDown.TrickleDown);
        }

        // A commit, cancel or Tab can release focus before the presenter polls the same key.
        public bool CapturesKeyboard(int frame) => _blurFrame == frame ||
            IsField(_root.focusController?.focusedElement as VisualElement);

        private bool IsField(VisualElement element)
        {
            if (element == null || !_root.Contains(element)) return false;
            for (var current = element; current != _root; current = current.parent)
                if (current is IntegerField || current is TextField) return true;
            return false;
        }

        private void OnBlur(FocusOutEvent evt)
        {
            if (IsField(evt.target as VisualElement)) _blurFrame = Time.frameCount;
        }

        public void Dispose() =>
            _root.UnregisterCallback<FocusOutEvent>(OnBlur, TrickleDown.TrickleDown);

        // Input System reports bottom-left pixels. UI Toolkit picks in scaled panel units.
        public static Vector2 PanelPosition(IPanel panel, Vector2 screenPosition)
        {
            screenPosition.y = Screen.height - screenPosition.y;
            return RuntimePanelUtils.ScreenToPanel(panel, screenPosition);
        }
    }
}
