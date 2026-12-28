using System.Collections.Generic;
using GameCore.EncounterMode.Services;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class EncounterTurnOrderServiceTests
    {
        /// <summary>Deterministic roller that returns a preset sequence of die results.</summary>
        private sealed class QueueRoller : IInitiativeRoller
        {
            private readonly Queue<int> _values;
            public QueueRoller(params int[] values) => _values = new Queue<int>(values);
            public int Roll() => _values.Count > 0 ? _values.Dequeue() : 0;
        }

        private static List<(ulong, int)> Participants(params (ulong actorId, int mod)[] entries)
        {
            return new List<(ulong, int)>(entries);
        }

        [Test]
        public void QueuedAdvanceCoalescesAndSurvivesRemovalOfDefeatedTarget()
        {
            var turns = new EncounterTurnOrderService();
            turns.RollInitiative(Participants((1,0),(2,0),(3,0)), new QueueRoller(15,10,5));
            turns.QueueAdvance();
            turns.QueueAdvance();
            turns.RemoveActor(2);
            Assert.True(turns.AdvancePending);
            Assert.AreEqual(1, turns.CurrentActorId);
            Assert.AreEqual(3, turns.Advance());
            Assert.False(turns.AdvancePending);
        }

        [Test]
        public void QueuedAdvanceCannotSkipReplacementActorOrNewInitiative()
        {
            var turns = new EncounterTurnOrderService();
            turns.QueueAdvance();
            Assert.False(turns.AdvancePending);
            turns.TryAddActor(1);
            turns.TryAddActor(2);
            turns.QueueAdvance();
            turns.RemoveActor(1);
            Assert.False(turns.AdvancePending);
            turns.QueueAdvance();
            turns.RollInitiative(Participants((2,0)), new QueueRoller(10));
            Assert.False(turns.AdvancePending);
            turns.QueueAdvance();
            turns.Clear();
            Assert.False(turns.AdvancePending);
        }

        [Test]
        public void RollInitiative_OrdersByTotalDescending()
        {
            var service = new EncounterTurnOrderService();

            service.RollInitiative(
                Participants((10, 0), (20, 0), (30, 0)),
                new QueueRoller(5, 15, 10));

            CollectionAssert.AreEqual(new[] { 20, 30, 10 }, service.Order);
            Assert.AreEqual(20, service.CurrentActorId);
            Assert.IsTrue(service.HasTurns);
        }

        [Test]
        public void RollInitiative_AddsInitiativeModifierToRoll()
        {
            var service = new EncounterTurnOrderService();

            service.RollInitiative(
                Participants((10, 3), (20, 0)),
                new QueueRoller(10, 10));

            CollectionAssert.AreEqual(new[] { 10, 20 }, service.Order);
        }

        [Test]
        public void Advance_WrapsAroundOrder()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0), (20, 0), (30, 0)), new QueueRoller(5, 15, 10));

            Assert.AreEqual(30, service.Advance());
            Assert.AreEqual(10, service.Advance());
            Assert.AreEqual(20, service.Advance());
        }

        [Test]
        public void Advance_SingleParticipant_ReturnsSameActor()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((42, 0)), new QueueRoller(10));

            Assert.AreEqual(42, service.Advance());
            Assert.AreEqual(42, service.Advance());
        }

        [Test]
        public void Advance_EmptyOrder_ReturnsNoTurnActor()
        {
            var service = new EncounterTurnOrderService();

            Assert.AreEqual(EncounterTurnOrderService.NoTurnActor, service.Advance());
        }

        [Test]
        public void Clear_ResetsState()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((1, 0), (2, 0)), new QueueRoller(1, 2));

            service.Clear();

            Assert.IsFalse(service.HasTurns);
            Assert.AreEqual(EncounterTurnOrderService.NoTurnActor, service.CurrentActorId);
        }

        [Test]
        public void RollInitiative_NullParticipants_LeavesEmpty()
        {
            var service = new EncounterTurnOrderService();

            service.RollInitiative(null, new QueueRoller(1));

            Assert.IsFalse(service.HasTurns);
        }

        [Test]
        public void TryAddActor_AppendsMissingActor()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0), (20, 0)), new QueueRoller(5, 15));

            Assert.IsTrue(service.TryAddActor(30));
            CollectionAssert.AreEqual(new[] { 20, 10, 30 }, service.Order);
        }

        [Test]
        public void TryAddActor_ReturnsFalseForDuplicateOrInvalid()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0)), new QueueRoller(5));

            Assert.IsFalse(service.TryAddActor(10));
            Assert.IsFalse(service.TryAddActor(EncounterTurnOrderService.NoTurnActor));
            CollectionAssert.AreEqual(new[] { 10 }, service.Order);
        }

        [Test]
        public void RemovingActorBeforeCurrent_KeepsCurrentActor()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0), (20, 0), (30, 0)), new QueueRoller(20, 15, 10));
            service.Advance();
            service.RemoveActor(10);
            Assert.AreEqual(20, service.CurrentActorId);
            Assert.AreEqual(30, service.Advance());
        }

        [Test]
        public void RemovingCurrentLastActor_WrapsToFirst()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0), (20, 0)), new QueueRoller(20, 15));
            service.Advance();
            service.RemoveActor(20);
            Assert.AreEqual(10, service.CurrentActorId);
            Assert.IsFalse(service.RemoveActor(99));
        }

        [Test]
        public void Initiative_IgnoresDuplicateAndUnresolvedActorIds()
        {
            var service = new EncounterTurnOrderService();
            service.RollInitiative(Participants((10, 0), (10, 99), (0, 99), (20, 0)), new QueueRoller(5, 15));
            CollectionAssert.AreEqual(new[] { 20, 10 }, service.Order);
        }
    }
}
