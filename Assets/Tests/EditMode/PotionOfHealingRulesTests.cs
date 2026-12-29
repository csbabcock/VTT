using GameCore.PlayerData;
using NUnit.Framework;

namespace GameCore.Tests.EditMode
{
    public sealed class PotionOfHealingRulesTests
    {
        private DnD5eCharacterData _sheet;
        private CharacterCombatState _state;

        [SetUp]
        public void SetUp()
        {
            _sheet = new DnD5eCharacterData
            {
                characterName = "Apateon",
                maxHitPoints = 66,
                useAuthoredMaxHitPoints = true,
                currentHitPoints = 50,
                inventory = new System.Collections.Generic.List<SheetItem>
                {
                    new SheetItem { name = PotionOfHealingRules.ItemName, quantity = 2 }
                }
            };
            _state = CharacterCombatState.FromSheet(_sheet);
        }

        [Test]
        public void PrepareHealsTwoD4PlusTwoAndConsumesOneStackEntry()
        {
            Assert.AreEqual(50, _state.CurrentHitPoints);
            var edit = SheetEditData.FromSheet(_sheet);
            string error = PotionOfHealingRules.Prepare(_sheet, ref _state, edit, 66, true, true, _ => 4,
                out int healing);

            Assert.IsNull(error);
            Assert.AreEqual(10, healing);
            Assert.AreEqual(60, _state.CurrentHitPoints);
            Assert.AreEqual(1, edit.inventory[0].quantity);
        }

        [Test]
        public void RefusesFullHealthOffTurnOrEmptyStackWithoutMutation()
        {
            _sheet.currentHitPoints = 66;
            _state = CharacterCombatState.FromSheet(_sheet);
            var fullEdit = SheetEditData.FromSheet(_sheet);
            Assert.AreEqual("Already at full HP", PotionOfHealingRules.Prepare(_sheet, ref _state, fullEdit, 66,
                true, true, _ => 4, out _));
            Assert.AreEqual(2, fullEdit.inventory[0].quantity);

            _sheet.currentHitPoints = 50;
            _state = CharacterCombatState.FromSheet(_sheet);
            var offTurnEdit = SheetEditData.FromSheet(_sheet);
            Assert.AreEqual("Wait for your turn", PotionOfHealingRules.Prepare(_sheet, ref _state, offTurnEdit, 66,
                false, true, _ => 4, out _));
            Assert.AreEqual(2, offTurnEdit.inventory[0].quantity);

            _sheet.inventory.Clear();
            var emptyEdit = SheetEditData.FromSheet(_sheet);
            Assert.AreEqual("No Potion of Healing available", PotionOfHealingRules.Prepare(_sheet, ref _state, emptyEdit, 66,
                true, true, _ => 4, out _));
        }
    }
}
