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
                draft.inventory = new[] { new ItemStack { name = "Torch", quantity = -1 } };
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
