using System;
using GameCore.PlayerData;

namespace GameCore.Interaction
{
    public enum LootState : byte { Available, Saving, Empty, Unconfirmed }
    public enum SaveOutcome { Applied, Rejected, Unknown }

    public interface IInventoryRecipient
    {
        void Grant(string item, int quantity, Action<SaveOutcome, string> complete);
    }

    // One world stack. Only a confirmed rejection can reopen it after a save attempt.
    public sealed class LootTransfer
    {
        public LootState State { get; private set; }
        public event Action<LootState> Changed;
        private int _attempt;

        public void Take(IInventoryRecipient recipient, ItemStack stack, Action<string> complete)
        {
            if (State != LootState.Available)
            {
                complete(State == LootState.Empty ? "Already empty." : "Transfer pending.");
                return;
            }
            if (recipient == null || stack.quantity < 1 || string.IsNullOrWhiteSpace(stack.name))
            {
                complete("No available item or recipient.");
                return;
            }

            int attempt = ++_attempt;
            SetState(LootState.Saving);
            recipient.Grant(stack.name, stack.quantity, (outcome, error) =>
            {
                if (attempt != _attempt || State != LootState.Saving) return;
                SetState(outcome switch
                {
                    SaveOutcome.Applied => LootState.Empty,
                    SaveOutcome.Rejected => LootState.Available,
                    _ => LootState.Unconfirmed
                });
                complete(outcome == SaveOutcome.Applied
                    ? $"Added {stack.name} × {stack.quantity} to inventory." : error);
            });
        }

        private void SetState(LootState state)
        {
            State = state;
            Changed?.Invoke(state);
        }
    }
}
