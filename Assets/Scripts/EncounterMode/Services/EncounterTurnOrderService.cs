using System.Collections.Generic;

namespace GameCore.EncounterMode.Services
{
    /// <summary>
    /// Supplies an initiative die roll (a d20 in D&D 5e). Abstracted so turn-order logic
    /// can be unit-tested deterministically.
    /// </summary>
    public interface IInitiativeRoller
    {
        /// <summary>Returns a single initiative die result (1-20 inclusive).</summary>
        int Roll();
    }

    /// <summary>Default roller backed by <see cref="UnityEngine.Random"/>.</summary>
    public sealed class SystemInitiativeRoller : IInitiativeRoller
    {
        public int Roll() => UnityEngine.Random.Range(1, 21);
    }

    /// <summary>
    /// Pure, transport-agnostic turn-order state: rolls initiative, sorts participants,
    /// and advances the active turn with wrap-around. Extracted from the networking layer
    /// so the rules are unit-testable without Netcode or a scene.
    /// </summary>
    public sealed class EncounterTurnOrderService
    {
        public const ulong NoTurnActor = 0;

        private readonly List<ulong> _order = new List<ulong>();
        private int _index;

        public IReadOnlyList<ulong> Order => _order;
        public bool HasTurns => _order.Count > 0;
        public bool AdvancePending { get; private set; }

        public void QueueAdvance() => AdvancePending = HasTurns;

        public int CurrentIndex => _index;
        public ulong CurrentActorId => HasTurns ? _order[_index] : NoTurnActor;

        /// <summary>
        /// Rolls initiative for each participant (d20 + modifier), sorts highest first,
        /// and resets the active turn to the top of the order.
        /// </summary>
        public void RollInitiative(
            IEnumerable<(ulong actorId, int initiativeModifier)> participants,
            IInitiativeRoller roller)
        {
            Clear();

            if (participants == null || roller == null)
                return;

            var scored = new List<(ulong actorId, int total)>();
            var seen = new HashSet<ulong>();
            foreach (var participant in participants)
                if (participant.actorId != NoTurnActor && seen.Add(participant.actorId))
                    scored.Add((participant.actorId, roller.Roll() + participant.initiativeModifier));

            scored.Sort((a, b) => a.total == b.total
                ? a.actorId.CompareTo(b.actorId) : b.total.CompareTo(a.total));

            foreach (var entry in scored)
                _order.Add(entry.actorId);
        }

        /// <summary>Advances to the next actor (wrapping).</summary>
        public ulong Advance()
        {
            AdvancePending = false;
            if (_order.Count == 0)
                return NoTurnActor;

            _index = (_index + 1) % _order.Count;
            return _order[_index];
        }

        /// <summary>Appends a late-joining actor to the end of the order when missing.</summary>
        public bool TryAddActor(ulong actorId)
        {
            if (actorId == NoTurnActor || _order.Contains(actorId))
                return false;

            _order.Add(actorId);
            return true;
        }

        /// <summary>Removes exactly one actor, keeping the current turn unless that actor left.</summary>
        public bool RemoveActor(ulong actorId)
        {
            int removedIndex = _order.IndexOf(actorId);
            if (removedIndex < 0) return false;
            if (removedIndex == _index) AdvancePending = false;
            _order.RemoveAt(removedIndex);
            if (removedIndex < _index) _index--;
            if (_index >= _order.Count) _index = 0;
            return true;
        }

        /// <summary>Clears the turn order.</summary>
        public void Clear()
        {
            AdvancePending = false;
            _order.Clear();
            _index = 0;
        }
    }
}
