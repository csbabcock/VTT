using System.Collections.Generic;
using GameCore.PlayerData;

namespace GameCore.Networking
{
    // The victim owns accepted hits so the shooter leaving cannot cancel damage.
    public sealed class PendingProjectileDamage
    {
        private readonly List<(double time, int amount, bool critical)> _hits = new();
        public bool HasPending => _hits.Count > 0;
        public bool Due(double now) => HasPending && _hits[0].time <= now;

        public void Schedule(double time, int amount, bool critical)
        {
            if (amount <= 0) return;
            int index = _hits.Count;
            while (index > 0 && _hits[index-1].time > time) index--;
            _hits.Insert(index, (time, amount, critical));
        }

        public CharacterCombatState Resolve(double now, CharacterCombatState state, int maxHp, DnD5eCharacterData sheet)
        {
            while (Due(now))
            {
                var hit = _hits[0];
                _hits.RemoveAt(0);
                state = CharacterCombatStateRules.ApplyDamage(state, maxHp, hit.amount, hit.critical, sheet);
            }
            return state;
        }

        public void Clear() => _hits.Clear();
    }
}
