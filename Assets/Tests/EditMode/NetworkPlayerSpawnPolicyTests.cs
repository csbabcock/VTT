using NUnit.Framework;
using GameCore.Networking;
using GameCore.PlayerData;

namespace GameCore.Tests.EditMode
{
    public class NetworkPlayerSpawnPolicyTests
    {
        [Test]
        public void ProjectilesLandInTimeOrderAgainstCurrentDefensesOnlyOnce()
        {
            var hits = new PendingProjectileDamage();
            var state = new CharacterCombatState { CurrentHitPoints = 25 };
            hits.Schedule(4, 7, false);
            hits.Schedule(2, 10, false);
            Assert.False(hits.Due(1.999));
            state.TemporaryHitPoints = 3;
            state = hits.Resolve(2, state, 25, null);
            Assert.AreEqual(18, state.CurrentHitPoints);
            Assert.Zero(state.TemporaryHitPoints);
            Assert.False(hits.Due(2));
            state = hits.Resolve(4, state, 25, null);
            Assert.AreEqual(11, state.CurrentHitPoints);
            Assert.AreEqual(11, hits.Resolve(5, state, 25, null).CurrentHitPoints);
        }

        [Test]
        public void DisconnectSettlesHitsAndEnemyResetDiscardsOldShots()
        {
            var ledger = new ReconnectLedger();
            var key = System.Guid.NewGuid();
            Assert.True(ledger.TryJoin(key, out _));
            var hits = new PendingProjectileDamage();
            hits.Schedule(10, 3, false);
            var state = new CharacterCombatState { CurrentHitPoints = 12 };
            ledger.Leave(key, hits.Resolve(double.PositiveInfinity, state, 12, null));
            Assert.True(ledger.TryJoin(key, out var restored));
            Assert.AreEqual(9, restored.Value.CurrentHitPoints);
            hits.Schedule(20, 4, false);
            hits.Clear();
            Assert.False(hits.Due(21));
        }

        [Test]
        public void SpawnPoints_RespectPriorityEvenWhenEnabledInReverse()
        {
            static void InvokeLifecycle(PlayerSpawnPoint marker, string callback) =>
                typeof(PlayerSpawnPoint).GetMethod(callback,
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .Invoke(marker, null);

            var group = new UnityEngine.GameObject("Ordered spawn test");
            try
            {
                PlayerSpawnPoint Add(int order)
                {
                    var child = new UnityEngine.GameObject();
                    child.transform.SetParent(group.transform);
                    child.SetActive(false);
                    var marker = child.AddComponent<PlayerSpawnPoint>();
                    using var settings = new UnityEditor.SerializedObject(marker);
                    settings.FindProperty("_order").intValue = order;
                    settings.ApplyModifiedPropertiesWithoutUndo();
                    // EditMode does not run normal MonoBehaviour lifecycle callbacks.
                    child.SetActive(true);
                    InvokeLifecycle(marker, "OnEnable");
                    return marker;
                }

                var second = Add(2);
                var first = Add(1);
                var points = new System.Collections.Generic.List<PlayerSpawnPoint>(PlayerSpawnPoint.ActivePoints);
                Assert.Contains(first, points);
                Assert.Contains(second, points);
                Assert.Less(points.IndexOf(first), points.IndexOf(second));
            }
            finally
            {
                foreach (var marker in group.GetComponentsInChildren<PlayerSpawnPoint>())
                    InvokeLifecycle(marker, "OnDisable");
                UnityEngine.Object.DestroyImmediate(group);
            }
        }

        [Test]
        public void NextMarker_SkipsOccupiedStartsAndWrapsToVacatedSeat()
        {
            Assert.AreEqual(3, NetworkPlayerSpawnPolicy.NextMarker(0, 5, i => i != 3));
            Assert.AreEqual(1, NetworkPlayerSpawnPolicy.NextMarker(4, 5, i => i != 1));
            Assert.AreEqual(2, NetworkPlayerSpawnPolicy.NextMarker(2, 5, _ => true));
            Assert.AreEqual(-1, NetworkPlayerSpawnPolicy.NextMarker(0, 0, _ => false));
        }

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
        public void PositionBelongsToReturningSeatAndExpiresAtEncounterEnd()
        {
            var ledger = new ReconnectLedger();
            var key = System.Guid.NewGuid();
            var position = new UnityEngine.Vector3(4, 0, 9);
            var state = new GameCore.PlayerData.CharacterCombatState { CurrentHitPoints = 23 };
            Assert.True(ledger.TryJoin(key, out _));
            ledger.Leave(key, state, position);
            ledger.Leave(key, default, UnityEngine.Vector3.zero);
            Assert.True(ledger.TryJoin(System.Guid.NewGuid(), out _, out var unrelated));
            Assert.IsNull(unrelated);
            Assert.True(ledger.TryJoin(key, out var restored, out var cell));
            Assert.AreEqual(position, cell);
            Assert.AreEqual(23, restored.Value.CurrentHitPoints);
            Assert.False(ledger.TryJoin(key, out _, out var duplicate));
            Assert.IsNull(duplicate);
            ledger.Leave(key, state, position);
            ledger.ClearEncounterPositions();
            Assert.True(ledger.TryJoin(key, out var retained, out var cleared));
            Assert.IsNull(cleared);
            Assert.AreEqual(23, retained.Value.CurrentHitPoints);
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
