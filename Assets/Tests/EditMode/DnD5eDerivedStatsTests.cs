using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public class DnD5eDerivedStatsTests
    {
        [TestCase(1, -5, 1)]
        [TestCase(2, -5, 2)]
        [TestCase(9, -5, 9)]
        [TestCase(2, -4, 3)]
        [TestCase(9, -4, 10)]
        [TestCase(9, -3, 11)]
        [TestCase(9, 2, 56)]
        public void WizardHitPoints_ApplyMinimumToEachLevelIncrease(int level, int conModifier, int expected)
        {
            var wizard = new ClassDefinition { id = "class.wizard", hitDie = 6 };
            Assert.AreEqual(expected, DnD5eDerivedStats.CalculateMaxHitPointsForLevel(wizard, conModifier, level));
        }
    }
}
