using GameCore.Combat.Models;
using GameCore.UI.InGame.Services;
using GameCore.UI.InGame.Models;
using GameCore.UI.InGame;
using UnityEngine.UIElements;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatLogOutcomeTests
    {
        [TestCase("Stealth", "STEALTH")]
        [TestCase("DEX Check", "DEX")]
        public void Checks_KeepMathCollapsedAndShowTheRecordedTotal(string name, string title)
        {
            var entry = new GameLogService().FormatCheck(new RollResult
            {
                RollType = name, NumberOfDice = 1, DieType = 20, DieResults = new() { 12 },
                Modifier = 3, Total = 15
            });
            Assert.AreEqual(title, entry.ActionType);
            Assert.IsNull(entry.CombatSummary);
            var root = DiceResultView.Build(entry.DiceResults);
            Assert.AreEqual(1, root.childCount);
            var row = root.Q<Button>("check-result");
            Assert.AreEqual("15", row.Q<Label>(className: "roll-total").text);
            Assert.AreEqual(DisplayStyle.None, row.parent.Q(className: "roll-math").style.display.value);
            Assert.AreEqual("12", root.Q<Button>("roll-term-0").text);
            Assert.AreEqual("3", root.Q<Button>("roll-term-1").text);
            Assert.IsNull(root.Q(className: "roll-indicator"));
        }

        [Test]
        public void CheckNumbers_ExplainOriginalSourcesWithoutClosingOrChangingRoll()
        {
            var roll = new RollResult
            {
                RollType = "Stealth", DieType = 20, NumberOfDice = 1, DieResults = new() { 9 },
                Modifier = 5, Total = 14,
                ModifierBreakdowns = new()
                {
                    new ModifierBreakdown { Source = "DEX", Value = -1 },
                    new ModifierBreakdown { Source = "Expertise", Value = 6 }
                }
            };
            var entry = new GameLogService().FormatCheck(roll);
            roll.DieResults[0] = 4;
            roll.ModifierBreakdowns.Clear();
            using var host = new UiToolkitTestHost();
            var root = DiceResultView.Build(entry.DiceResults);
            host.Attach(root);
            void Click(string name)
            {
                var button = root.Q<Button>(name);
                using var submit = NavigationSubmitEvent.GetPooled();
                submit.target = button;
                button.SendEvent(submit);
            }
            Click("check-result");
            var source = root.Q<Label>("roll-source");
            Assert.IsEmpty(source.text);
            Assert.AreEqual("9", root.Q<Button>("roll-term-0").text);
            Click("roll-term-0");
            Assert.AreEqual("d20 roll", source.text);
            Click("roll-term-1");
            Assert.AreEqual("Dexterity", source.text);
            Assert.AreEqual("−", root.Q<Label>(className: "roll-operator").text);
            Click("roll-term-2");
            Assert.AreEqual("Expertise", source.text);
            Assert.AreEqual(DisplayStyle.Flex, root.Q(className: "roll-math").style.display.value);
            Assert.AreEqual("14", root.Q<Label>(className: "roll-total").text);
            Click("check-result");
            Assert.IsEmpty(source.text);
            Assert.AreEqual(DisplayStyle.None, root.Q(className: "roll-math").style.display.value);
        }

        [TestCase(15, "DAMAGE", "1d8+3", "5 + 3", 8)]
        [TestCase(20, "CRIT DAMAGE", "2d8+3", "5 + 4 + 3", 12)]
        [TestCase(1, "MISS", "1d20+6", "1 + 6", 7)]
        public void ManualWeaponRoll_ShowsBothResultsUnlessNaturalOne(int natural, string label, string formula, string math, int total)
        {
            var attack = new RollResult
            {
                RollType = "Longsword Attack", NumberOfDice = 1, DieType = 20, DieResults = new() { natural },
                Modifier = 6, Total = natural + 6, IsCritical = natural == 20, IsCriticalMiss = natural == 1
            };
            var damage = new RollResult
            {
                RollType = "Longsword Damage", NumberOfDice = natural == 20 ? 2 : 1, DieType = 8,
                DieResults = natural == 20 ? new() { 5, 4 } : new() { 5 }, Modifier = 3, Total = natural == 20 ? 12 : 8
            };
            var entry = new GameLogService().FormatAttackRoll(attack, natural == 1 ? null : damage);
            Assert.IsNull(entry.CombatSummary);
            Assert.AreEqual(natural == 1 ? 1 : 2, entry.DiceResults.Length);
            Assert.AreEqual(natural + 6, entry.DiceResults[0].Total);
            var last = entry.DiceResults[^1];
            Assert.AreEqual(label, last.Label);
            Assert.AreEqual(formula, last.Formula);
            Assert.AreEqual(math, last.Breakdown);
            Assert.AreEqual(total, last.Total);

            using var host = new UiToolkitTestHost();
            var root = DiceResultView.Build(entry.DiceResults);
            host.Attach(root);
            Assert.AreEqual(entry.DiceResults.Length, root.childCount);
            foreach (var row in root.Children())
                Assert.AreEqual(DisplayStyle.None, row.Q(className: "roll-math").style.display.value);
            var button = root.Q<Button>(natural == 1 ? "hit-result" : "damage-result");
            foreach (var expected in new[] { DisplayStyle.Flex, DisplayStyle.None })
            {
                using var submit = NavigationSubmitEvent.GetPooled();
                submit.target = button;
                button.SendEvent(submit);
                Assert.AreEqual(expected, button.parent.Q(className: "roll-math").style.display.value);
                Assert.AreEqual(expected, button.Q<Label>(className: "roll-formula").style.display.value);
                if (natural != 1)
                    Assert.AreEqual(DisplayStyle.None, root[0].Q(className: "roll-math").style.display.value);
            }
        }

        [TestCase(1)]
        [TestCase(8)]
        public void Miss_IsVisibleInRollCard_WithRollTotalPreserved(int naturalRoll)
        {
            var outcome = AttackOutcome.Miss(naturalRoll, naturalRoll + 3, 16);
            var result = CombatActionResult.Completed(outcome, "Attacker", "Target", "Unarmed Strike");
            var entry = new GameLogService().FormatCombatAttackRoll(result);
            Assert.IsNull(entry.DiceResults);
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
