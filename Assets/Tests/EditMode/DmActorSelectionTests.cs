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
