using GameCore.Combat.Models;
using GameCore.UI.InGame.Services;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatLogOutcomeTests
    {
        [TestCase(1)]
        [TestCase(8)]
        public void Miss_IsVisibleInRollCard_WithRollTotalPreserved(int naturalRoll)
        {
            var outcome = AttackOutcome.Miss(naturalRoll, naturalRoll + 3, 16);
            var result = CombatActionResult.Completed(outcome, "Attacker", "Target", "Unarmed Strike");
            var entry = new GameLogService().FormatCombatAttackRoll(result);
            Assert.AreEqual("TO HIT - MISS", entry.SubActionType);
            Assert.AreEqual(naturalRoll + 3, entry.Result);
            Assert.AreEqual("log-attack-miss", entry.CssClass);
            StringAssert.Contains("MISS", entry.FullMessage);
            StringAssert.StartsWith("Miss", entry.CombatSummary);
            StringAssert.Contains("Target", entry.CombatSummary);
            StringAssert.DoesNotContain("damage", entry.CombatSummary);
            StringAssert.Contains($"Attack total {naturalRoll + 3}", entry.CombatDetail);
        }

        [TestCase(false, "TO HIT - HIT")]
        [TestCase(true, "TO HIT - CRITICAL HIT")]
        public void Hit_IsVisibleInRollCard(bool critical, string label)
        {
            var outcome = AttackOutcome.Hit(13, critical, 20, 23, 16);
            var result = CombatActionResult.Completed(outcome, "Attacker", "Target", "Unarmed Strike");
            var entry = new GameLogService().FormatCombatAttackRoll(result);
            Assert.AreEqual(label, entry.SubActionType);
            Assert.AreEqual(23, entry.Result);
            StringAssert.StartsWith(critical ? "Critical hit" : "Hit", entry.CombatSummary);
            StringAssert.Contains("13 damage", entry.CombatSummary);
            StringAssert.Contains("Target", entry.CombatSummary);
            StringAssert.Contains("d20 rolled 20", entry.CombatDetail);
        }

        [Test]
        public void RejectedAttack_IsNotLabeledAsMiss()
        {
            var result = CombatActionResult.Failed(CombatFailureReason.OutOfRange, "Attacker", "Target", "Strike");
            var entry = new GameLogService().FormatCombatAttackRoll(result);
            Assert.AreNotEqual("TO HIT - MISS", entry.SubActionType);
            StringAssert.Contains("out of melee range", entry.FullMessage);
            StringAssert.Contains("out of melee range", entry.CombatSummary);
            StringAssert.Contains("Target", entry.CombatDetail);
            Assert.IsNull(entry.Result);
        }

        [TestCase(CombatFailureReason.NotYourTurn, "Not your turn")]
        [TestCase(CombatFailureReason.ActionAlreadyUsed, "Action already used")]
        public void EarlyRejectionShowsReasonWithoutInventingTarget(CombatFailureReason reason, string expected)
        {
            var result = CombatActionResult.Failed(reason, "Attacker", "", "Unarmed Strike");
            var entry = new GameLogService().FormatCombatActionResult(result);
            StringAssert.Contains(expected, entry.CombatSummary);
            Assert.IsEmpty(entry.CombatDetail);
        }

        [Test]
        public void HitIncludesDamageTypeOnce()
        {
            var result = CombatActionResult.Completed(AttackOutcome.Hit(4, false, 15, 18, 12), "A", "B", "Strike");
            var entry = new GameLogService().FormatCombatAttackRoll(result, "Bludgeoning");
            StringAssert.EndsWith("4 bludgeoning damage", entry.CombatSummary);
        }
    }
}
