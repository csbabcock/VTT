using System.Collections;
using GameCore.DmTools;
using GameCore.UI.InGame;
using GameCore.UI.InGame.Models;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class DmActorSelectionTests
    {
        [UnityTest]
        public IEnumerator ActorRows_HaveDistinctKeysAndSelectionPayloads()
        {
            var root = new VisualElement();
            var panel = new VisualElement { name = "dm-panel" };
            panel.Add(new VisualElement { name = "dm-player-list" });
            root.Add(panel);
            using var host = new UiToolkitTestHost();
            host.Attach(root);
            var view = new DmPanelView();
            view.Initialize(root);
            view.SetVisible(true);
            view.RefreshPlayerList(new[]
            {
                new DmPlayerRowState { ActorId = 101, DisplayName = "First creature", IsSelected = true },
                new DmPlayerRowState { ActorId = 102, DisplayName = "Second creature", IsCurrentTurn = true }
            });
            yield return null;

            var first = root.Q<Button>("dm-player-101");
            var second = root.Q<Button>("dm-player-102");
            Assert.IsNotNull(first);
            Assert.IsNotNull(second);
            Assert.AreEqual("First creature", first.Q<Label>(className: "dm-player-row-name").text);
            Assert.IsTrue(string.IsNullOrEmpty(first.tooltip));
            Assert.IsFalse(second.ClassListContains("enc-help"));
            Assert.IsTrue(first.ClassListContains("diegetic-button-selected"));
            Assert.IsFalse(second.ClassListContains("diegetic-button-selected"));
            ulong selected = 0;
            view.PlayerSelected += id => selected = id;
            using (var click = NavigationSubmitEvent.GetPooled())
            {
                click.target = second;
                second.SendEvent(click);
            }
            Assert.AreEqual(102, selected);
            using (var click = NavigationSubmitEvent.GetPooled())
            {
                click.target = first;
                first.SendEvent(click);
            }
            Assert.AreEqual(101, selected);
        }

        [UnityTest]
        public IEnumerator RosterFilterPersistsUntilInspectingAnActorOutsideIt()
        {
            var panel = new VisualElement { name = "dm-panel" };
            var root = new VisualElement();
            root.Add(panel);
            panel.Add(new VisualElement { name = "dm-player-list" });
            foreach (var name in new[] { "dm-all", "dm-players", "dm-enemies", "dm-inspect-turn" })
                panel.Add(new Button { name = name });
            using var host = new UiToolkitTestHost();
            host.Attach(root);
            var view = new DmPanelView();
            view.Initialize(root);
            view.SetVisible(true);
            var rows = new[]
            {
                new DmPlayerRowState { ActorId = 1, DisplayName = "Captain", CurrentHp = 15, MaxHp = 20, TemporaryHp = 4 },
                new DmPlayerRowState { ActorId = 2, DisplayName = "Guard", IsEnemy = true, IsCurrentTurn = true }
            };
            view.RefreshPlayerList(rows);
            yield return null;
            Assert.AreEqual("Enemies 1", root.Q<Button>("dm-enemies").text);
            using (var submit = NavigationSubmitEvent.GetPooled())
            {
                var button = root.Q<Button>("dm-players");
                submit.target = button;
                button.SendEvent(submit);
            }
            view.RefreshPlayerList(rows);
            Assert.IsNull(root.Q<Button>("dm-player-2"));
            var player = root.Q<Button>("dm-player-1");
            StringAssert.Contains("+4 temp", player.Q<Label>(className: "dm-player-row-hp").text);
            Assert.AreEqual(75, player.Q(className: "health-fill").style.width.value.value);
            ulong selected = 0;
            view.PlayerSelected += id => selected = id;
            using (var submit = NavigationSubmitEvent.GetPooled())
            {
                var button = root.Q<Button>("dm-inspect-turn");
                submit.target = button;
                button.SendEvent(submit);
            }
            Assert.AreEqual(2, selected);
            Assert.IsNotNull(root.Q<Button>("dm-player-2"));
        }

        [Test]
        public void SpectateSelection_TracksActorInsteadOfOwnerAndRejectsUnresolvedId()
        {
            ulong previous = DmPlayerSpectateLocator.SpectatedActorId;
            try
            {
                DmPlayerSpectateLocator.SetSpectating(101);
                Assert.AreEqual(101, DmPlayerSpectateLocator.SpectatedActorId);
                DmPlayerSpectateLocator.SetSpectating(102);
                Assert.AreEqual(102, DmPlayerSpectateLocator.SpectatedActorId);
                DmPlayerSpectateLocator.SetSpectating(0);
                Assert.IsFalse(DmPlayerSpectateLocator.IsSpectating);
            }
            finally { DmPlayerSpectateLocator.SetSpectating(previous); }
        }
    }
}
