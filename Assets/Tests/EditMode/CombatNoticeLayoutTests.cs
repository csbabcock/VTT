using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatNoticeLayoutTests
    {
        [TestCase(1024, 348, true)]
        [TestCase(1280, 348, false)]
        [TestCase(1600, 388, false)]
        public void OpeningAndClosingSheetKeepsNoticesClear(int width, int sidebarRight, bool stacked)
        {
            var turn = new Label();
            var feedback = new VisualElement();
            var sidebar = Rect.MinMaxRect(48, 5, sidebarRight, 220);
            float edge = width - 568;
            CombatNoticeLayout.Apply(turn, feedback, edge, sidebar);
            var center = turn.style.left.value.value;
            var half = turn.style.maxWidth.value.value / 2;
            Assert.Less(center + half, edge);
            Assert.Greater(center - half, 0);
            if (stacked) Assert.Greater(turn.style.top.value.value, sidebar.yMax);
            else Assert.Greater(center - half, sidebarRight);
            Assert.Less(feedback.style.left.value.value + feedback.style.maxWidth.value.value / 2, edge);
            CombatNoticeLayout.Apply(turn, feedback, width, sidebar);
            Assert.AreEqual(8, turn.style.top.value.value);
            Assert.AreEqual(width / 2f, feedback.style.left.value.value);
        }
    }
}
