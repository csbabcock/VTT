using System;
using System.Collections.Generic;
using System.Reflection;
using GameCore.Actors;
using GameCore.Combat;
using GameCore.Combat.Adapters;
using GameCore.Combat.Definitions;
using GameCore.Combat.Models;
using GameCore.Combat.Services;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Grid;
using GameCore.EncounterMode.Services;
using GameCore.Networking;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class ActorIdentityRegressionTests
    {
        private readonly List<GameObject> _objects = new();
        private IPlayerDataService _previousDataService;

        [SetUp]
        public void SetUp()
        {
            ActorRegistry.Clear();
            _previousDataService = PlayerDataServiceLocator.Service;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _objects) UnityEngine.Object.DestroyImmediate(go);
            _objects.Clear();
            ActorRegistry.Clear();
            PlayerDataServiceLocator.Service = _previousDataService;
        }

        private PlayerActor Actor(ulong networkId, bool local = true)
        {
            var go = new GameObject("Actor");
            _objects.Add(go);
            var actor = go.AddComponent<PlayerActor>();
            actor.BindNetworkIdentity(networkId, ownerId: 7, isLocalPlayer: local, isPlayerObject: false);
            actor.SetDataService(new InMemoryPlayerDataService(new DnD5eCharacterData
            {
                characterName = "Creature " + networkId, strength = 16, currentHitPoints = 20, maxHitPoints = 20
            }));
            return actor;
        }

        [Test]
        public void SameOwner_HasDistinctIdsAndExactRegistryLookups()
        {
            var a = Actor(100);
            var b = Actor(101);
            Assert.AreEqual(a.OwnerId, b.OwnerId);
            Assert.AreNotEqual(a.ActorId, b.ActorId);
            Assert.AreSame(a, ActorRegistry.GetById(a.ActorId));
            Assert.AreSame(b, ActorRegistry.GetById(b.ActorId));
            Assert.IsNull(ActorRegistry.GetByOwner(7), "Ambiguous ownership must never pick an arbitrary actor");
        }

        [Test]
        public void ChangingOwner_PreservesActorIdentityAndLookup()
        {
            var actor = Actor(100);
            ulong id = actor.ActorId;
            actor.SetOwner(9, false);
            Assert.AreEqual(id, actor.ActorId);
            Assert.AreSame(actor, ActorRegistry.GetById(id));
            Assert.AreEqual(9, actor.OwnerId);
        }

        [Test]
        public void RebindingSameSpawn_IsIdempotent()
        {
            var actor = Actor(100);
            actor.BindNetworkIdentity(100, 7, true, false);
            Assert.AreEqual(1, ActorRegistry.Actors.Count);
            Assert.AreSame(actor, ActorRegistry.GetById(101));
        }

        [Test]
        public void DuplicateSpawnId_IsRejectedWithoutLosingEitherActor()
        {
            var a = Actor(100);
            var b = Actor(101);
            Assert.Throws<InvalidOperationException>(() => b.BindNetworkIdentity(100, 7, true, false));
            Assert.AreSame(a, ActorRegistry.GetById(a.ActorId));
            Assert.AreSame(b, ActorRegistry.GetById(b.ActorId));
            Assert.AreEqual(2, ActorRegistry.Actors.Count);
        }

        [Test]
        public void LocalIdentity_IsUniqueAndCannotCollideWithNetworkZero()
        {
            ulong first = ActorIdentity.CreateLocal();
            ulong second = ActorIdentity.CreateLocal();
            Assert.AreNotEqual(first, second);
            Assert.AreNotEqual(0, first);
            Assert.AreNotEqual(first, ActorIdentity.FromNetworkObject(0));
            Assert.AreEqual(1, ActorIdentity.FromNetworkObject(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => ActorIdentity.FromNetworkObject(ulong.MaxValue));
        }

        [Test]
        public void SameOwnerRegistrationAndUpdates_DoNotStealLocalSelection()
        {
            var a = Actor(100);
            var b = Actor(101);
            Assert.AreSame(a, ActorRegistry.LocalActor);
            Assert.IsTrue(ActorRegistry.TrySelectLocalActor(b.ActorId));
            a.SetOwner(7, true);
            b.SetOwner(7, true);
            Assert.AreSame(b, ActorRegistry.LocalActor);
        }

        [Test]
        public void Selection_RejectsRemoteAndUnknownActors()
        {
            var a = Actor(100);
            var remote = Actor(101, false);
            Assert.IsFalse(ActorRegistry.TrySelectLocalActor(remote.ActorId));
            Assert.IsFalse(ActorRegistry.TrySelectLocalActor(0));
            Assert.IsFalse(ActorRegistry.TrySelectLocalActor(999));
            Assert.AreSame(a, ActorRegistry.LocalActor);
        }

        [Test]
        public void UnregisterSameOwnerSibling_PreservesSelection()
        {
            var a = Actor(100);
            var b = Actor(101);
            ActorRegistry.TrySelectLocalActor(b.ActorId);
            a.UnbindNetworkIdentity();
            Assert.AreSame(b, ActorRegistry.LocalActor);
            Assert.AreSame(b, ActorRegistry.GetByOwner(7));
            Assert.IsNull(ActorRegistry.GetById(101));
        }

        [Test]
        public void NonPlayerOwnedActor_CannotInheritLocalPlayerSheet()
        {
            PlayerDataServiceLocator.Service = new InMemoryPlayerDataService(
                new DnD5eCharacterData { characterName = "Host player" });
            var actor = Actor(100);
            actor.SetDataService(null);
            Assert.IsFalse(actor.UsesLocalPlayerSheet);
            Assert.IsNull(actor.DataService);
        }

        [Test]
        public void NonPlayerCombatState_DoesNotOverwriteOwnersGlobalSheet()
        {
            var hostSheet = new DnD5eCharacterData { currentHitPoints = 40, maxHitPoints = 40 };
            PlayerDataServiceLocator.Service = new InMemoryPlayerDataService(hostSheet);
            var actor = Actor(100);
            var identity = actor.gameObject.AddComponent(typeof(NetworkCharacterIdentity));
            typeof(NetworkCharacterIdentity).GetField("_playerActor", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(identity, actor);
            typeof(NetworkCharacterIdentity).GetMethod("ApplyCombatStateToLocalServices", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(identity, new object[] { new CharacterCombatState { CurrentHitPoints = 3 } });
            Assert.AreEqual(3, ((DnD5eCharacterData)actor.Sheet).currentHitPoints);
            Assert.AreEqual(40, hostSheet.currentHitPoints);
        }

        [Test]
        public void SameOwnerActors_HaveSeparateTurnsAndActionBudgets()
        {
            var a = Actor(100);
            var b = Actor(101);
            var turns = new EncounterTurnOrderService();
            turns.RollInitiative(new[] { (a.ActorId, 10), (b.ActorId, 0) }, new ConstantRoller());
            var firstBudget = Attacks();
            var secondBudget = Attacks();
            var target = new Target();

            Assert.IsTrue(Attack(firstBudget, a, turns.CurrentActorId, 1, target).Succeeded);
            var rejected = Attack(secondBudget, b, turns.CurrentActorId, 1, target);
            Assert.AreEqual(CombatFailureReason.NotYourTurn, rejected.FailureReason);
            Assert.IsTrue(secondBudget.ActionAvailable);
            Assert.AreEqual(16, target.CurrentHitPoints);

            Assert.AreEqual(b.ActorId, turns.Advance());
            secondBudget.ResetForNewTurn();
            Assert.IsFalse(firstBudget.ActionAvailable, "Starting sibling turn must not reset the first actor");
            Assert.IsTrue(Attack(secondBudget, b, turns.CurrentActorId, 2, target).Succeeded);
            Assert.AreEqual(12, target.CurrentHitPoints);
            Assert.AreEqual(a.ActorId, turns.Advance());
            firstBudget.ResetForNewTurn();
            Assert.IsTrue(firstBudget.ActionAvailable);
            Assert.IsFalse(secondBudget.ActionAvailable);
        }

        [Test]
        public void RemovingOneActor_DoesNotRemoveSameOwnerSiblingFromTurns()
        {
            var a = Actor(100);
            var b = Actor(101);
            var turns = new EncounterTurnOrderService();
            turns.RollInitiative(new[] { (a.ActorId, 10), (b.ActorId, 0) }, new ConstantRoller());
            Assert.IsTrue(turns.RemoveActor(a.ActorId));
            Assert.AreEqual(b.ActorId, turns.CurrentActorId);
            Assert.AreEqual(b.ActorId, turns.Advance());
            Assert.IsTrue(turns.RemoveActor(b.ActorId));
            Assert.AreEqual(0, turns.CurrentActorId);
            Assert.IsFalse(turns.HasTurns);
        }

        [Test]
        public void LateApproval_MovesOriginalActorWithoutMovingCurrentSelection()
        {
            var selected = Actor(100);
            var original = Actor(101);
            var selectedMotion = selected.gameObject.AddComponent<ActorMovementSpy>();
            var originalMotion = original.gameObject.AddComponent<ActorMovementSpy>();
            var managerObject = new GameObject("Inactive manager");
            managerObject.SetActive(false); // No scene/grid dependencies needed for routing an unselected actor.
            _objects.Add(managerObject);
            var manager = managerObject.AddComponent<EncounterModeManager>();
            var cell = new GridCell(2, 3, Vector3.zero);
            manager.ApplyApprovedNetworkMove(original.ActorId, cell, 2, 10, false);
            Assert.AreSame(cell, originalMotion.Cell);
            Assert.AreEqual(2, originalMotion.Elevation);
            Assert.IsNull(selectedMotion.Cell);
            Assert.AreSame(selected, ActorRegistry.LocalActor);
        }

        [TestCase(true, 0UL, 1UL, false)]
        [TestCase(true, 1UL, 1UL, true)]
        [TestCase(true, 1UL, 2UL, false)]
        [TestCase(false, 0UL, 1UL, true)]
        [TestCase(false, 0UL, 0UL, false)]
        public void TurnPermission_RequiresExactResolvedActor(bool active, ulong current, ulong requested, bool expected) =>
            Assert.AreEqual(expected, EncounterTurnPolicy.CanAct(active, current, requested));

        private static AuthoritativeAttackService Attacks() => new(new CombatActionExecutor(
            new AttackStatBuilder(RulesetCalculatorFactory.GetDefaultCalculator()), new AttackResolutionService(),
            new QueueRandomSource(15, 15)));

        private static CombatActionResult Attack(AuthoritativeAttackService service, IActor actor, ulong turn, ulong request, Target target) =>
            service.Execute(request, 7, (ulong)actor.OwnerId, UnarmedStrikeAttackDefinition.AttackIdValue,
                new SheetAttackParticipant(actor.DisplayName, actor.Sheet), target, false, true,
                new EncounterContext(true, EncounterTurnPolicy.CanAct(true, turn, actor.ActorId)));

        private sealed class ConstantRoller : IInitiativeRoller { public int Roll() => 10; }
        private sealed class Target : IDamageable
        {
            public string DisplayName => "Target";
            public int ArmorClass => 10;
            public int CurrentHitPoints { get; private set; } = 20;
            public int MaxHitPoints => 20;
            public bool IsDestroyed => CurrentHitPoints <= 0;
            public void ApplyDamage(int amount) => CurrentHitPoints -= amount;
        }
    }

    public sealed class ActorMovementSpy : MonoBehaviour, IEncounterLocomotion
    {
        [System.NonSerialized] public GridCell Cell;
        public int Elevation;
        public void ApplyMove(GridCell cell, int elevation) { Cell = cell; Elevation = elevation; }
    }
}
