using NUnit.Framework;
using GameCore.Networking;
using GameCore.PlayerData;

namespace GameCore.Tests.EditMode
{
    public class CharacterCombatStateNetworkTests
    {
        [Test]
        public void FromCore_AndToCore_PreservesValues()
        {
            var core = new CharacterCombatState
            {
                CurrentHitPoints = 12,
                TemporaryHitPoints = 4,
                HitDiceUsed = 3,
                Features = new FeatureUses { BardicInspiration = 2, ChannelDivinity = 1, DivineSense = 3, SecondWind = 1, ActionSurge = 2, FirstLevelSlotsSpent = 2, LayOnHands = 37, Indomitable = 2, AdrenalineRush = 4, Endurance = EnduranceState.Spent },
                DeathSaveSuccesses = 1,
                DeathSaveFailures = 2,
                ConditionFlags = (uint)DnD5eConditionFlags.Poisoned,
                ExhaustionLevel = 3,
                HasInspiration = true,
            };

            var network = CharacterCombatStateNetwork.FromCore(core);
            CharacterCombatState roundTrip = network.ToCore();

            Assert.AreEqual(core, roundTrip);
        }

        [TestCase(0, 0, CharacterLifeStatus.Dying)]
        [TestCase(3, 0, CharacterLifeStatus.Stable)]
        [TestCase(0, 3, CharacterLifeStatus.Dead)]
        public void TerminalOutcomeSurvivesSheetAndTransport(int successes, int failures, CharacterLifeStatus status)
        {
            var sheet = new DnD5eCharacterData { currentHitPoints = 0, deathSaveSuccesses = successes, deathSaveFailures = failures };
            var state = CharacterCombatStateNetwork.FromCore(CharacterCombatState.FromSheet(sheet)).ToCore();
            Assert.AreEqual(status, CharacterCombatStateRules.GetLifeStatus(state));
            state.ApplyToSheet(sheet);
            Assert.AreEqual(status, CharacterCombatStateRules.GetLifeStatus(CharacterCombatState.FromSheet(sheet)));
        }
    }
}
