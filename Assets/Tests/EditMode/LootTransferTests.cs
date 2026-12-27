using System;
using GameCore.Interaction;
using GameCore.PlayerData;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class LootTransferTests
    {
        private sealed class Recipient : IInventoryRecipient
        {
            public int Calls;
            public Action<SaveOutcome, string> Finish;
            public void Grant(string item, int quantity, Action<SaveOutcome, string> complete)
            {
                Assert.AreEqual("Torch", item);
                Assert.AreEqual(1, quantity);
                Calls++;
                Finish = complete;
            }
        }

        [Test]
        public void OneClaimWhileSavingAndAfterSuccess()
        {
            var stack = new ItemStack { name = "Torch", quantity = 1 };
            var first = new Recipient();
            var second = new Recipient();
            var transfer = new LootTransfer();
            transfer.Take(first, stack, _ => { });
            transfer.Take(second, stack, _ => { });
            Assert.AreEqual(LootState.Saving, transfer.State);
            first.Finish(SaveOutcome.Applied, null);
            transfer.Take(second, stack, _ => { });
            Assert.AreEqual(LootState.Empty, transfer.State);
            Assert.Zero(second.Calls);
        }

        [Test]
        public void OnlyConfirmedFailureReopensAndOldCallbacksCannotUnlockNewClaim()
        {
            var stack = new ItemStack { name = "Torch", quantity = 1 };
            var first = new Recipient();
            var second = new Recipient();
            var transfer = new LootTransfer();
            transfer.Take(first, stack, _ => { });
            first.Finish(SaveOutcome.Rejected, "Inventory full");
            transfer.Take(second, stack, _ => { });
            first.Finish(SaveOutcome.Rejected, "Late");
            Assert.AreEqual(LootState.Saving, transfer.State);
            second.Finish(SaveOutcome.Unknown, "Disconnected");
            transfer.Take(first, stack, _ => { });
            Assert.AreEqual(LootState.Unconfirmed, transfer.State);
            Assert.AreEqual(1, first.Calls);
        }
    }
}
