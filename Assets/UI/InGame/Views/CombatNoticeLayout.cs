using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public static class CombatNoticeLayout
    {
        // Both notices are translated by half their own width in USS.
        public static void Apply(Label turn, VisualElement feedback, float rightEdge, Rect sidebar)
        {
            const float gap = 12f;
            const float minBanner = 240f;
            const float maxBanner = 460f;
            float left = float.IsFinite(sidebar.xMax) ? Mathf.Max(0, sidebar.xMax) : 0;
            bool stack = rightEdge - left < minBanner + 2 * gap;
            if (stack) left = 0;
            float width = Mathf.Clamp(rightEdge - left - 2 * gap, 1, maxBanner);
            turn.style.maxWidth = width;
            turn.style.left = Mathf.Max(left + gap + width / 2, rightEdge / 2);
            turn.style.top = stack && float.IsFinite(sidebar.yMax) ? sidebar.yMax + gap : 8;
            feedback.style.left = rightEdge / 2;
            feedback.style.maxWidth = Mathf.Clamp(rightEdge - 2 * gap, 1, maxBanner);
        }
    }
}
