using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine.UIElements;
using UnityEngine.TestTools;
using System.Collections;

namespace GameCore.Tests.EditMode
{
    public class FeaturePoolViewTests
    {
        private static readonly FeaturePool Points = new(LimitedFeature.LayOnHands, "Lay on Hands", 45, false);

        [UnityTest]
        public IEnumerator EditingCapturesKeyboardThroughBlurThenReleasesIt()
        {
            using var host = new UiToolkitTestHost();
            var card = new FeaturePoolView(Points, 0, true, false, null);
            host.Attach(card);
            using var input = new HudInput(card);
            yield return null;
            Assert.IsFalse(input.CapturesKeyboard(UnityEngine.Time.frameCount));
            card.Q<IntegerField>().Focus();
            yield return null;
            Assert.IsTrue(input.CapturesKeyboard(UnityEngine.Time.frameCount));
            SendKey(card.Q<IntegerField>(), UnityEngine.KeyCode.Tab);
            Assert.AreSame(card.Q<Button>("spend"), card.focusController.focusedElement);
            // EditMode yields do not advance the Play Mode frame counter.
            int blurFrame = UnityEngine.Time.frameCount;
            Assert.IsTrue(input.CapturesKeyboard(blurFrame));
            Assert.IsFalse(input.CapturesKeyboard(blurFrame + 1));
            card.Q<IntegerField>().Focus();
            SendKey(card.Q<IntegerField>(), UnityEngine.KeyCode.Escape);
            Assert.IsFalse(input.CapturesKeyboard(blurFrame + 1));
        }

        private static void SendKey(IntegerField field, UnityEngine.KeyCode key)
        {
            using var evt = KeyDownEvent.GetPooled(new UnityEngine.Event
                { type = UnityEngine.EventType.KeyDown, keyCode = key });
            evt.target = field;
            field.SendEvent(evt);
        }

        [UnityTest]
        public IEnumerator FocusHelpFollowsTheControlAndClearsOnRebind()
        {
            using var host = new UiToolkitTestHost();
            var root = new VisualElement();
            host.Attach(root);
            var card = new FeaturePoolView(Points, 0, true, false, null);
            root.Add(card);
            using var help = new ControlTooltip(root);
            yield return null;
            var spend = card.Q<Button>("spend");
            spend.Focus();
            yield return null;
            var label = root.Q<Label>(className: "enc-tooltip");
            Assert.AreEqual(spend.tooltip, label.text);
            Assert.AreEqual(PickingMode.Ignore, label.pickingMode);
            card.RemoveFromHierarchy();
            Assert.AreEqual(DisplayStyle.None, label.style.display.value);
        }

        [TestCase(0, false, false)]
        [TestCase(17, true, true)]
        [TestCase(28, true, false)]
        [TestCase(29, false, false)]
        public void DmAmountsRespectBothLimits(int amount, bool spend, bool refund)
        {
            using var host = new UiToolkitTestHost();
            var card = new FeaturePoolView(Points, 17, true, true, null);
            host.Attach(card);
            card.Q<IntegerField>("points").value = amount;
            Assert.AreEqual("28 / 45", card.Q<Label>("balance").text);
            Assert.AreEqual(spend, card.Q<Button>("spend").enabledSelf);
            Assert.AreEqual(refund, card.Q<Button>("refund").enabledSelf);
            Assert.AreEqual(spend || refund, string.IsNullOrEmpty(card.Q<Label>("amount-hint").text));
        }

        [Test]
        public void OffTurnOwnerCannotSpendOrRefund()
        {
            var card = new FeaturePoolView(Points, 17, false, false, null);
            Assert.IsNull(card.Q<Button>("refund"));
            Assert.IsFalse(card.Q<IntegerField>("points").enabledSelf);
            Assert.IsFalse(card.Q<Button>("spend").enabledSelf);
        }

        [Test]
        public void ExhaustedSingleUseHasNoPointFieldAndAllowsDmCorrection()
        {
            var pool = new FeaturePool(LimitedFeature.ChannelDivinity, "Channel Divinity", 1, true);
            var card = new FeaturePoolView(pool, 1, true, true, null);
            Assert.AreEqual("Use", card.Q<Button>("spend").text);
            Assert.AreEqual("Refund", card.Q<Button>("refund").text);
            Assert.IsNull(card.Q<IntegerField>());
            Assert.IsFalse(card.Q<Button>("spend").enabledSelf);
            Assert.IsTrue(card.Q<Button>("refund").enabledSelf);
        }
    }
}
