using System;
using System.IO;
using System.Linq;
using System.Reflection;
using GameCore.Networking;
using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class SheetEditTests
    {
        [TestCase("SpendFeatureServerRpc", "Owner")]
        [TestCase("CastCureWoundsRpc", "Owner")]
        [TestCase("CastSpareTheDyingRpc", "Owner")]
        [TestCase("UseObjectRpc", "Owner")]
        [TestCase("InteractionResultRpc", "Server")]
        [TestCase("CastResultRpc", "Server")]
        [TestCase("RequestRestServerRpc", "Owner")]
        [TestCase("RequestOwnerCombatEditServerRpc", "Owner")]
        [TestCase("RequestSheetEditRpc", "Owner")]
        [TestCase("SheetSavedRpc", "Owner")]
        [TestCase("SaveSheetOnOwnerRpc", "Server")]
        [TestCase("SheetResultRpc", "Server")]
        public void RemoteEditPermissions(string methodName, string expected)
        {
            var method = typeof(NetworkCharacterIdentity).GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            var attribute = method.GetCustomAttributes(false).Single(a => a.GetType().Name == "RpcAttribute");
            Assert.AreEqual(expected, attribute.GetType().GetField("InvokePermission").GetValue(attribute).ToString());
        }

        private static DnD5eCharacterData Character() => new DnD5eCharacterData
        {
            characterName = "Test adventurer", characterClass = "Fighter", level = 3,
            constitution = 14, maxHitPoints = 28, currentHitPoints = 27,
            temporaryHitPoints = 5, initiative = 2, armorClass = 17,
            baseAbilityScores = new[] { 10, 10, 14, 10, 10, 10 }
        };

        [Test]
        public void TorchesStackPersistAndCanBeRemoved()
        {
            WithPlayerFile((service, file) =>
            {
                var sheet = service.GetDnD5eCharacterData();
                var draft = SheetEditData.FromSheet(sheet);
                var original = draft.Serialize();
                Assert.True(draft.TryChangeStack("Torch", 3, out _));
                Assert.True(draft.TryChangeStack(" torch ", 1, out _));
                Assert.True(draft.TryChangeStack("Torch", -1, out _));
                Assert.False(draft.TryChangeStack("Torch", -4, out _));
                Assert.AreEqual(original, SheetEditData.FromSheet(sheet).Serialize());
                Assert.True(service.TrySaveEdit(original, draft, out string error), error);
                var loaded = new JsonPlayerDataService(file).GetDnD5eCharacterData();
                Assert.AreEqual(3, loaded.inventory.Single().quantity);
                Assert.True(draft.TryChangeStack("Torch", -3, out _));
                Assert.IsEmpty(draft.inventory);
                Assert.AreEqual(3, sheet.inventory.Single().quantity);
                draft.inventory = new System.Collections.Generic.List<SheetItem> { new SheetItem { name = "Torch", quantity = -1 } };
                Assert.False(draft.TryApply(sheet, out _));
            });
        }

        [Test]
        public void DraftIsDetachedAndBadInputCannotPartiallyApply()
        {
            var data = Character();
            var draft = SheetEditData.FromSheet(data);
            draft.scores[0] = 18;
            draft.tools = new[] { "Flute", "flute" };
            Assert.False(draft.TryApply(data, out _));
            Assert.AreEqual(10, data.strength);
            draft.tools = Array.Empty<string>();
            draft.training[0] = 3;
            Assert.False(draft.TryApply(data, out _));
            draft.training[0] = 1;
            draft.saves = null;
            Assert.False(draft.TryApply(data, out _));
            Assert.AreEqual(10, data.strength);
        }

        [TestCase(0)]
        [TestCase(31)]
        public void InvalidScoreIsRejected(int score)
        {
            var data = Character();
            var draft = SheetEditData.FromSheet(data);
            draft.scores[2] = score;
            Assert.False(draft.TryApply(data, out _));
            Assert.AreEqual(14, data.constitution);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(SheetItem.MaxQuantity + 1)]
        public void InvalidInventoryCannotPartiallyChangeSheet(int quantity)
        {
            var data = Character();
            data.inventory.Add(new SheetItem { name = "Rope", quantity = 2 });
            var draft = SheetEditData.FromSheet(data);
            draft.inventory[0].quantity = quantity;
            draft.armorClass = 20;
            Assert.False(draft.TryApply(data, out _));
            Assert.AreEqual(2, data.inventory[0].quantity);
            Assert.AreEqual(17, data.armorClass);
        }

        [Test]
        public void InventoryRejectsUnnamedItemsAndOversizedLists()
        {
            var draft = SheetEditData.FromSheet(Character());
            draft.inventory.Add(new SheetItem());
            Assert.False(draft.Validate(out _));
            draft.inventory[0].name = "Rope";
            Assert.True(draft.Validate(out _));
            for (int i = 0; i < SheetItem.MaxEntries; i++)
                draft.inventory.Add(new SheetItem { name = "Torch" });
            Assert.False(draft.Validate(out _));
        }

        [Test]
        public void InventoryRoundTripsAndConflictsDoNotOverwriteNewerItems()
        {
            WithPlayerFile((service, file) =>
            {
                var data = service.GetDnD5eCharacterData();
                var draft = SheetEditData.FromSheet(data);
                string original = draft.Serialize();
                draft.inventory.Add(new SheetItem { name = "Shield", equipped = true });
                draft.inventory.Add(new SheetItem { name = "Arrow", quantity = 20 });
                Assert.True(service.TrySaveEdit(original, draft, out var error), error);
                draft.inventory[1].quantity = 7;
                Assert.AreEqual(20, data.inventory[1].quantity);
                Assert.False(service.TrySaveEdit(original, draft, out _));
                var loaded = new JsonPlayerDataService(file).GetDnD5eCharacterData();
                Assert.True(loaded.inventory[0].equipped);
                Assert.AreEqual("Shield", loaded.inventory[0].name);
                Assert.AreEqual(20, loaded.inventory[1].quantity);
                Assert.AreEqual(17, loaded.armorClass);
                Assert.AreEqual(27, loaded.currentHitPoints);
            });
        }

        [Test]
        public void OldCharacterFilesStartEmptyAndRebindingClearsPreviousGear()
        {
            var old = PlayerDataJsonLoader.LoadFromJson("{\"characterName\":\"Legacy\"}");
            Assert.IsEmpty(SheetItem.Copy(old.inventory));
            var root = new VisualElement();
            root.Add(new VisualElement { name = "inventory-grid" });
            root.Add(new VisualElement { name = "equipped-items" });
            var data = Character();
            data.inventory.Add(new SheetItem { name = "Rope", quantity = 2 });
            data.inventory.Add(new SheetItem { name = "Shield", equipped = true });
            SheetInventoryView.Bind(root, data.inventory);
            Assert.AreEqual("Shield", root.Q("equipped-items").Q<Label>().text);
            Assert.AreEqual("Rope", root.Q("inventory-grid").Q<Label>().text);
            SheetInventoryView.Bind(root, old.inventory);
            Assert.IsNull(root.Q(className: "inventory-name"));
        }

        [TestCase(-1)]
        [TestCase(10)]
        public void InvalidSpellLevelCannotPartiallyApply(int level)
        {
            var data = Character();
            data.spellbook.Add(new SheetSpell { name = "Light", source = "Wizard" });
            var draft = SheetEditData.FromSheet(data);
            draft.spellbook[0].level = level;
            draft.armorClass = 20;
            Assert.False(draft.TryApply(data, out _));
            Assert.AreEqual(0, data.spellbook[0].level);
            Assert.AreEqual(17, data.armorClass);
        }

        [Test]
        public void SpellbookRequiresSourceAndDistinctNameWithinSource()
        {
            var draft = SheetEditData.FromSheet(Character());
            draft.spellbook.Add(new SheetSpell { name = "Light" });
            Assert.False(draft.Validate(out _));
            draft.spellbook[0].source = "Wizard";
            draft.spellbook.Add(new SheetSpell { name = "LIGHT", source = "wizard" });
            Assert.False(draft.Validate(out _));
            draft.spellbook[1].source = "Cleric";
            Assert.True(draft.Validate(out _));
            draft.spellbook[1].status = (SpellRecordStatus)77;
            Assert.False(draft.Validate(out _));
        }

        [Test]
        public void SpellbookSavesStatusesAndPreservesEquipment()
        {
            WithPlayerFile((service, file) =>
            {
                var data = service.GetDnD5eCharacterData();
                var draft = SheetEditData.FromSheet(data);
                string original = draft.Serialize();
                draft.inventory.Add(new SheetItem { name = "Focus" });
                draft.spellbook.Add(new SheetSpell { name = "Bless", source = "Cleric", level = 1,
                    status = SpellRecordStatus.AlwaysPrepared });
                Assert.True(service.TrySaveEdit(original, draft, out var error), error);
                draft.spellbook[0].status = SpellRecordStatus.InBook;
                Assert.True(data.spellbook[0].IsPrepared);
                Assert.False(service.TrySaveEdit(original, draft, out _));
                var loaded = new JsonPlayerDataService(file).GetDnD5eCharacterData();
                Assert.AreEqual(SpellRecordStatus.AlwaysPrepared, loaded.spellbook.Single().status);
                Assert.AreEqual("Focus", loaded.inventory.Single().name);
                Assert.AreEqual(27, loaded.currentHitPoints);
            });
        }

        [Test]
        public void SpellbookGroupsCantripsAndClearsSearchOnActorSwitch()
        {
            var root = new VisualElement();
            root.Add(new VisualElement { name = "spellbook" });
            root.Add(new Label { name = "spell-summary" });
            var data = Character();
            data.spellbook.Add(new SheetSpell { name = "Bless", source = "Cleric", level = 1,
                status = SpellRecordStatus.Prepared });
            data.spellbook.Add(new SheetSpell { name = "Light", source = "Wizard" });
            SheetSpellbookView.Bind(root, data);
            Assert.AreEqual("Light", root.Q<Label>(className: "spell-name").text);
            StringAssert.Contains("1 prepared", root.Q<Label>("spell-summary").text);
            root.Q<TextField>("spell-search").value = "CLERIC";
            SheetSpellbookView.Bind(root, data);
            Assert.AreEqual("Bless", root.Q<Label>(className: "spell-name").text);
            SheetSpellbookView.Bind(root, Character());
            Assert.IsEmpty(root.Q<TextField>("spell-search").value);
            Assert.IsNull(root.Q(className: "spell-name"));
        }

        [Test]
        public void SaveAndReloadPreserveTrainingAndUnrelatedState()
        {
            WithPlayerFile((service, file) =>
            {
                int notifications = 0;
                service.CharacterSheetChanged += _ => notifications++;
                var draft = SheetEditData.FromSheet(service.GetDnD5eCharacterData());
                string original = draft.Serialize();
                draft.characterName = "Updated";
                draft.sheetNotes = "Student of War\nSmith's Tools";
                draft.scores[1] = 16;
                draft.scores[2] = 10;
                draft.saves[1] = true;
                draft.armorClass = 19;
                draft.training[Array.IndexOf(SheetEditData.Skills, DnD5eSkill.Stealth)] = 2;
                draft.tools = new[] { "Flute", "Smith's Tools" };
                draft.languages = new[] { "Common", "Elvish" };
                draft.armor = new[] { "Light" };
                draft.weapons = new[] { "Simple" };
                Assert.True(service.TrySaveEdit(original, draft, out string error), error);
                Assert.AreEqual(1, notifications);
                var loaded = new JsonPlayerDataService(file).GetDnD5eCharacterData();
                Assert.AreEqual(draft.Serialize(), SheetEditData.FromSheet(loaded).Serialize());
                Assert.AreEqual(7, loaded.GetSkillModifier(DnD5eSkill.Stealth));
                Assert.AreEqual(draft.sheetNotes, loaded.sheetNotes);
                Assert.True(loaded.IsProficientInSavingThrow("DEX"));
                Assert.AreEqual(5, loaded.initiative);
                Assert.AreEqual(22, loaded.maxHitPoints);
                Assert.AreEqual(22, loaded.currentHitPoints);
                Assert.AreEqual(5, loaded.temporaryHitPoints);
                Assert.AreEqual(14, loaded.baseAbilityScores[2]);
                Assert.AreEqual(3, loaded.level);
                var root = new VisualElement();
                root.Add(new Label { name = "ac-value" });
                CharacterSheetUIUpdater.UpdateCharacterSheet(root, loaded);
                Assert.AreEqual("19", root.Q<Label>("ac-value").text);
            });
        }

        [Test]
        public void StaleEditorAndExternalFileChangeLeaveSheetAndDiskIntact()
        {
            WithPlayerFile((service, file) =>
            {
                var data = service.GetDnD5eCharacterData();
                var draft = SheetEditData.FromSheet(data);
                var original = draft.Serialize();
                var before = File.ReadAllText(file);
                data.strength++;
                Assert.False(service.TrySaveEdit(original, draft, out _));
                Assert.AreEqual(before, File.ReadAllText(file));
                original = SheetEditData.FromSheet(data).Serialize();
                File.WriteAllText(file, before + " ");
                Assert.False(service.TrySaveEdit(original, draft, out _));
                Assert.AreEqual(11, data.strength);
                Assert.AreEqual(before + " ", File.ReadAllText(file));
            });
        }

        [Test]
        public void EditingFormDoesNotChangeSheetUntilSaved()
        {
            var data = Character();
            // UI Toolkit dispatches ChangeEvents only while attached to a panel.
            var window = UnityEngine.ScriptableObject.CreateInstance<UnityEditor.EditorWindow>();
            try
            {
                window.ShowUtility();
                var root = window.rootVisualElement;
                var draft = SheetEditData.FromSheet(data);
                var editor = new SheetEditView(root, draft, _ => Assert.Fail(), () => { });
                root.Q<IntegerField>("edit-DEX").value = 18;
                root.Q<Toggle>("save-DEX").value = true;
                Assert.AreEqual(18, draft.scores[1]);
                Assert.IsTrue(draft.saves[1]);
                editor.Close();
                Assert.IsNull(root.Q("sheet-editor"));
                Assert.AreEqual(10, data.dexterity);
                Assert.IsFalse(data.IsProficientInSavingThrow("DEX"));
            }
            finally { window.Close(); }
        }

        [TestCase(SheetEditSection.Spells, "spell-add", "spell")]
        [TestCase(SheetEditSection.Inventory, "inventory-add", "item")]
        public void ManageEntriesCancelAndSave(SheetEditSection section, string add, string prefix)
        {
            WithPlayerFile((service, file) =>
            {
                var window = UnityEngine.ScriptableObject.CreateInstance<UnityEditor.EditorWindow>();
                try
                {
                    window.ShowUtility();
                    var root = window.rootVisualElement;
                    void Click(string name)
                    {
                        using var submit = NavigationSubmitEvent.GetPooled();
                        var button = root.Q<Button>(name);
                        submit.target = button;
                        button.SendEvent(submit);
                    }

                    var data = service.GetDnD5eCharacterData();
                    var before = File.ReadAllText(file);
                    foreach (bool cancel in new[] { true, false })
                    {
                        var draft = SheetEditData.FromSheet(data);
                        var original = draft.Serialize();
                        SheetEditView editor = null;
                        editor = new SheetEditView(root, draft, updated =>
                        {
                            Assert.True(service.TrySaveEdit(original, updated, out var error), error);
                            editor.Close();
                        }, () => editor.Close(), section: section);
                        var help = root.Q("detail-sheet-edit-help");
                        Assert.AreEqual(DisplayStyle.None, help.style.display.value);
                        Click("sheet-edit-help");
                        Assert.AreEqual(DisplayStyle.Flex, help.style.display.value);
                        Click("sheet-edit-help");
                        Click(add);
                        Click(prefix + "-remove");
                        Assert.IsNull(root.Q(prefix + "-name"));
                        Click(add);
                        root.Q<TextField>(prefix + "-name").value = "Light";
                        if (section == SheetEditSection.Spells)
                        {
                            root.Q<TextField>("spell-source").value = "Wizard";
                            root.Q<IntegerField>("spell-level").value = 1;
                            root.Q<DropdownField>("spell-status").index = 2;
                        }
                        else
                        {
                            root.Q<IntegerField>("item-quantity").value = 3;
                            root.Q<Toggle>("item-equipped").value = true;
                        }
                        Assert.IsEmpty(data.inventory);
                        Assert.IsEmpty(data.spellbook);
                        Click(cancel ? "sheet-edit-cancel" : "sheet-edit-save");
                        Assert.IsNull(root.Q("sheet-editor"));
                        if (cancel) Assert.AreEqual(before, File.ReadAllText(file));
                    }
                    var loaded = new JsonPlayerDataService(file).GetDnD5eCharacterData();
                    if (section == SheetEditSection.Spells)
                    {
                        var spell = loaded.spellbook.Single();
                        Assert.AreEqual(("Light", "Wizard", 1, SpellRecordStatus.Prepared),
                            (spell.name, spell.source, spell.level, spell.status));
                    }
                    else
                    {
                        var item = loaded.inventory.Single();
                        Assert.AreEqual(("Light", 3, true), (item.name, item.quantity, item.equipped));
                    }
                }
                finally { window.Close(); }
            });
        }

        private static void WithPlayerFile(Action<JsonPlayerDataService, string> check)
        {
            string filename = "S03-" + Guid.NewGuid().ToString("N") + ".json";
            string file = PlayerDataFilePaths.GetPlayerCharacterPath(filename);
            File.WriteAllText(file, PlayerDataJsonLoader.ToJson(Character()));
            try { check(new JsonPlayerDataService("Characters/" + filename), file); }
            finally { File.Delete(file); }
        }
    }
}
