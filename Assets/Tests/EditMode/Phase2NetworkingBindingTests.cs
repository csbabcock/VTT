using NUnit.Framework;
using GameCore.Actors;
using GameCore.Networking;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class HostAddressTests
    {
        [Test]
        public void NoAdapters_StillAllowsSamePcPlay()
        {
            CollectionAssert.AreEqual(new[] { "127.0.0.1" },
                HostAddresses.OptionsFor(System.Array.Empty<System.Net.IPAddress>()));
        }

        [Test]
        public void HostChoices_DefaultToLoopbackAndOfferDistinctUsableIpv4Addresses()
        {
            var addresses = System.Array.ConvertAll(new[] {
                "192.168.1.8", "127.0.0.1", "127.0.0.2", "::1", "fe80::1", "0.0.0.0",
                "169.254.1.2", "192.168.1.8", "100.64.0.7", "224.0.0.1", "255.255.255.255"
            }, System.Net.IPAddress.Parse);
            CollectionAssert.AreEqual(new[] { "127.0.0.1", "192.168.1.8", "100.64.0.7" },
                HostAddresses.OptionsFor(addresses));
        }
    }

    /// <summary>
    /// Covers the netcode-agnostic seams added in Phase 2: ownership re-evaluation in
    /// the actor registry, the in-memory data service used for network-received
    /// characters, and the local session role.
    /// </summary>
    public class ActorOwnershipReassignmentTests
    {
        [SetUp]
        public void SetUp() => ActorRegistry.Clear();

        [TearDown]
        public void TearDown() => ActorRegistry.Clear();

        [Test]
        public void NotifyOwnershipChanged_FixesLocalActor_WhenRemoteRegistersFirstAsDefaultLocal()
        {
            // Mirrors networking order: actors register (OnEnable) with the default
            // "local" flag before the spawner assigns real ownership (OnNetworkSpawn).
            var remote = new MutableFakeActor(ownerId: 2, isLocal: true);
            var local = new MutableFakeActor(ownerId: 1, isLocal: true);

            ActorRegistry.Register(remote);
            ActorRegistry.Register(local);

            // The remote actor wrongly held the local slot at registration time.
            Assert.AreSame(remote, ActorRegistry.LocalActor);

            // Ownership is now assigned by the spawner.
            remote.IsLocalPlayer = false;
            ActorRegistry.NotifyOwnershipChanged(remote);

            local.IsLocalPlayer = true;
            ActorRegistry.NotifyOwnershipChanged(local);

            Assert.AreSame(local, ActorRegistry.LocalActor);
        }

        [Test]
        public void NotifyOwnershipChanged_IgnoresUnregisteredActor()
        {
            var stray = new MutableFakeActor(ownerId: 9, isLocal: true);

            ActorRegistry.NotifyOwnershipChanged(stray);

            Assert.IsNull(ActorRegistry.LocalActor);
        }

        private sealed class MutableFakeActor : IActor
        {
            public MutableFakeActor(int ownerId, bool isLocal)
            {
                OwnerId = ownerId;
                IsLocalPlayer = isLocal;
            }

            public ulong ActorId { get; } = GameCore.Actors.ActorIdentity.CreateLocal();
            public int OwnerId { get; }
            public bool IsLocalPlayer { get; set; }
            public string DisplayName => "Fake";
            public ICharacterSheet Sheet => null;
            public IPlayerDataService DataService => null;
            public Transform Transform => null;
        }
    }

    public class InMemoryPlayerDataServiceTests
    {
        [Test]
        public void WrapsProvidedCharacter_AndExposesSheet()
        {
            var data = new DnD5eCharacterData
            {
                characterName = "Gimli",
                level = 3,
                strength = 18,
            };

            var service = new InMemoryPlayerDataService(data);

            ICharacterSheet sheet = service.GetCharacterSheet();
            Assert.IsNotNull(sheet);
            Assert.AreEqual("Gimli", sheet.CharacterName);
            Assert.AreEqual(18, sheet.GetAbilityScore("STR"));
            Assert.AreSame(data, service.GetDnD5eCharacterData());
        }

        [Test]
        public void NullCharacter_FallsBackToDefault()
        {
            var service = new InMemoryPlayerDataService(null);

            Assert.IsNotNull(service.GetCharacterSheet());
        }

        [Test]
        public void NotifyChanged_RaisesCharacterSheetChanged()
        {
            var data = new DnD5eCharacterData { characterName = "Boromir" };
            var service = new InMemoryPlayerDataService(data);
            ICharacterSheet received = null;
            service.CharacterSheetChanged += sheet => received = sheet;

            service.NotifyChanged();

            Assert.AreSame(data, received);
        }
    }

    public class SessionRoleLocatorTests
    {
        private SessionRole _previous;

        [SetUp]
        public void SetUp() => _previous = SessionRoleLocator.LocalRole;

        [TearDown]
        public void TearDown() => SessionRoleLocator.LocalRole = _previous;

        [Test]
        public void IsDungeonMaster_ReflectsRole()
        {
            SessionRoleLocator.LocalRole = SessionRole.Player;
            Assert.IsFalse(SessionRoleLocator.IsDungeonMaster);

            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            Assert.IsTrue(SessionRoleLocator.IsDungeonMaster);
        }
    }
}
