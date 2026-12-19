using NUnit.Framework;
using GameCore.Actors;
using GameCore.Networking;
using GameCore.PlayerData;

namespace GameCore.Tests.EditMode
{
    public class DirectCharacterSheetAuthorityTests
    {
        private SessionRole _previousRole;

        [SetUp]
        public void SetUp() => _previousRole = SessionRoleLocator.LocalRole;

        [TearDown]
        public void TearDown()
        {
            SessionRoleLocator.LocalRole = _previousRole;
            ActorRegistry.Clear();
        }

        [TestCase(SessionRole.DungeonMaster, 20, 0)]
        [TestCase(SessionRole.Player, 5, 1)]
        public void OnlyDmCanRestAnUnownedSheet(SessionRole role, int hp, int used)
        {
            SessionRoleLocator.LocalRole = role;
            var sheet = new DnD5eCharacterData
            {
                currentHitPoints = 5, useAuthoredMaxHitPoints = true, maxHitPoints = 20,
                hitDice = "1d10", hitDiceUsed = 1
            };
            var authority = new DirectCharacterSheetAuthority(sheet, new InMemoryPlayerDataService(sheet));
            authority.RequestRest(RestKind.LongRest);
            Assert.AreEqual(hp, sheet.currentHitPoints);
            Assert.AreEqual(used, sheet.hitDiceUsed);
        }

        [Test]
        public void RequestAdjustCurrentHitPoints_MutatesSheet_WhenDungeonMaster()
        {
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            var data = new DnD5eCharacterData
            {
                characterClass = "Fighter",
                level = 3,
                constitution = 14,
                currentHitPoints = 20,
            };
            var service = new InMemoryPlayerDataService(data);
            var authority = new DirectCharacterSheetAuthority(data, service);

            authority.RequestAdjustCurrentHitPoints(-5);

            Assert.AreEqual(15, data.currentHitPoints);
            Assert.AreEqual(15, authority.CurrentHitPoints);
        }

        [TestCase(-3, 20, 2)]
        [TestCase(-5, 20, 0)]
        [TestCase(-12, 13, 0)]
        [TestCase(int.MinValue, 0, 0)]
        [TestCase(int.MaxValue, 28, 5)]
        public void HitPointEditsAbsorbDamageAndCapHealing(int delta, int current, int temporary)
        {
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            var data = new DnD5eCharacterData
            {
                useAuthoredMaxHitPoints = true, maxHitPoints = 28,
                currentHitPoints = 20, temporaryHitPoints = 5, hasInspiration = true
            };
            var authority = new DirectCharacterSheetAuthority(data, new InMemoryPlayerDataService(data));
            authority.RequestAdjustCurrentHitPoints(delta);
            Assert.AreEqual(current, data.currentHitPoints);
            Assert.AreEqual(temporary, data.temporaryHitPoints);
            Assert.True(data.hasInspiration);
        }

        [Test]
        public void OnlyHealingFromZeroClearsDeathSaves()
        {
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            var data = new DnD5eCharacterData { useAuthoredMaxHitPoints = true, maxHitPoints = 28 };
            var authority = new DirectCharacterSheetAuthority(data, new InMemoryPlayerDataService(data));
            authority.RequestSetTemporaryHitPoints(4);
            authority.RequestSetCurrentHitPoints(0);
            authority.RequestSetDeathSaves(2, 1);
            authority.RequestAdjustCurrentHitPoints(-2);
            Assert.AreEqual(2, data.temporaryHitPoints);
            Assert.AreEqual(0, data.currentHitPoints);
            Assert.AreEqual(2, data.deathSaveSuccesses);
            Assert.AreEqual(2, data.deathSaveFailures);
            authority.RequestAdjustCurrentHitPoints(3);
            Assert.AreEqual(3, data.currentHitPoints);
            Assert.AreEqual(2, data.temporaryHitPoints);
            Assert.Zero(data.deathSaveSuccesses);
            Assert.Zero(data.deathSaveFailures);
        }

        [Test]
        public void RequestToggleCondition_UpdatesFlags_WhenDungeonMaster()
        {
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            var data = new DnD5eCharacterData { characterClass = "Fighter", level = 1, constitution = 10 };
            var service = new InMemoryPlayerDataService(data);
            var authority = new DirectCharacterSheetAuthority(data, service);

            authority.RequestToggleCondition("Poisoned");
            Assert.IsTrue(DnD5eConditions.Has(authority.ConditionFlags, "Poisoned"));

            authority.RequestToggleCondition("Poisoned");
            Assert.IsFalse(DnD5eConditions.Has(authority.ConditionFlags, "Poisoned"));
        }

        [Test]
        public void RequestAdjustCurrentHitPoints_IsIgnored_WhenNotDungeonMasterOrOwner()
        {
            SessionRoleLocator.LocalRole = SessionRole.Player;
            var data = new DnD5eCharacterData
            {
                characterClass = "Fighter",
                level = 3,
                constitution = 14,
                currentHitPoints = 20,
            };
            var service = new InMemoryPlayerDataService(data);
            var authority = new DirectCharacterSheetAuthority(data, service);

            authority.RequestAdjustCurrentHitPoints(-5);

            Assert.AreEqual(20, data.currentHitPoints);
        }

        [Test]
        public void RequestAdjustCurrentHitPoints_MutatesSheet_WhenLocalOwner()
        {
            SessionRoleLocator.LocalRole = SessionRole.Player;
            ActorRegistry.Clear();

            var data = new DnD5eCharacterData
            {
                characterClass = "Fighter",
                level = 3,
                constitution = 14,
                currentHitPoints = 20,
            };
            var service = new InMemoryPlayerDataService(data);
            var actor = new FakeActor(1, service);
            ActorRegistry.Register(actor);

            var authority = new DirectCharacterSheetAuthority(data, service, actor);
            authority.RequestAdjustCurrentHitPoints(-5);

            Assert.AreEqual(15, data.currentHitPoints);
            ActorRegistry.Clear();
        }

        private sealed class FakeActor : IActor
        {
            public FakeActor(int ownerId, IPlayerDataService dataService)
            {
                OwnerId = ownerId;
                DataService = dataService;
            }

            public ulong ActorId { get; } = GameCore.Actors.ActorIdentity.CreateLocal();
            public int OwnerId { get; }
            public bool IsLocalPlayer => true;
            public string DisplayName => "Test";
            public ICharacterSheet Sheet => DataService?.GetCharacterSheet();
            public IPlayerDataService DataService { get; }
            public UnityEngine.Transform Transform => null;
        }

        [Test]
        public void RequestSetDeathSaves_ClampsCounts()
        {
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            var data = new DnD5eCharacterData { characterClass = "Fighter", level = 1, constitution = 10 };
            var service = new InMemoryPlayerDataService(data);
            var authority = new DirectCharacterSheetAuthority(data, service);

            authority.RequestSetDeathSaves(9, -2);

            Assert.AreEqual(3, authority.DeathSaveSuccesses);
            Assert.AreEqual(0, authority.DeathSaveFailures);
        }

        [Test]
        public void RevivalRequiresDmEvenForLocalOwner()
        {
            var data = new DnD5eCharacterData { useAuthoredMaxHitPoints = true, maxHitPoints = 20, currentHitPoints = 0, deathSaveFailures = 3 };
            var service = new InMemoryPlayerDataService(data);
            var authority = new DirectCharacterSheetAuthority(data, service, new FakeActor(1, service));
            SessionRoleLocator.LocalRole = SessionRole.Player;
            authority.RequestRevive(1);
            authority.RequestRollDeathSave();
            authority.RequestStabilize();
            Assert.Zero(data.currentHitPoints);
            Assert.AreEqual(3, data.deathSaveFailures);
            SessionRoleLocator.LocalRole = SessionRole.DungeonMaster;
            authority.RequestRevive(1);
            Assert.AreEqual(1, data.currentHitPoints);
            Assert.Zero(data.deathSaveFailures);
        }

        [Test]
        public void StrangerCannotStabilizeOrRoll()
        {
            SessionRoleLocator.LocalRole = SessionRole.Player;
            var data = new DnD5eCharacterData { useAuthoredMaxHitPoints = true, maxHitPoints = 20, currentHitPoints = 0 };
            var authority = new DirectCharacterSheetAuthority(data, new InMemoryPlayerDataService(data));
            authority.RequestStabilize();
            authority.RequestRollDeathSave();
            Assert.AreEqual(CharacterLifeStatus.Dying, CharacterCombatStateRules.GetLifeStatus(authority.CombatState));
            Assert.Zero(data.deathSaveSuccesses);
            Assert.Zero(data.deathSaveFailures);
        }
    }
}
