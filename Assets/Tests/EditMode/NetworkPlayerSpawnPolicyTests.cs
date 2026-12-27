using NUnit.Framework;
using GameCore.Networking;

namespace GameCore.Tests.EditMode
{
    public class NetworkPlayerSpawnPolicyTests
    {
        [Test]
        public void Rejoin_RestoresOnlyTheDisconnectedSeat_Once()
        {
            var ledger = new ReconnectLedger();
            var key = System.Guid.NewGuid();
            Assert.IsFalse(ledger.TryJoin(System.Guid.Empty, out _));
            Assert.IsTrue(ledger.TryJoin(key, out var first));
            Assert.IsNull(first);
            Assert.IsFalse(ledger.TryJoin(key, out _));
            var state = new GameCore.PlayerData.CharacterCombatState { CurrentHitPoints = 17 };
            state.Features.FirstLevelSlotsSpent = 2;
            ledger.Leave(key, state);
            Assert.IsTrue(ledger.TryJoin(System.Guid.NewGuid(), out var unrelated));
            Assert.IsNull(unrelated);
            Assert.IsTrue(ledger.TryJoin(key, out var restored));
            Assert.AreEqual(state, restored.Value);
            Assert.IsFalse(ledger.TryJoin(key, out _));
            ledger.Leave(key, state);
            ledger.Clear();
            Assert.IsTrue(ledger.TryJoin(key, out var fresh));
            Assert.IsNull(fresh);
        }

        [Test]
        public void ShouldSpawnPlayerObject_ReturnsFalse_ForHostClient()
        {
            Assert.IsFalse(NetworkPlayerSpawnPolicy.ShouldSpawnPlayerObject(0, 0));
        }

        [Test]
        public void ShouldSpawnPlayerObject_ReturnsTrue_ForNonHostClients()
        {
            Assert.IsTrue(NetworkPlayerSpawnPolicy.ShouldSpawnPlayerObject(1, 0));
            Assert.IsTrue(NetworkPlayerSpawnPolicy.ShouldSpawnPlayerObject(4, 0));
        }
    }
}
