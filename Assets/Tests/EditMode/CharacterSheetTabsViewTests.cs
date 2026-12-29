using GameCore.UI.InGame;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class CharacterSheetTabsViewTests
    {
        [Test]
        public void ActionsAndSpellsShareTheSameCastControlsAndAvailability()
        {
            var root = BuildSheet();
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            var fire = root.Q<Button>("cast-fire");
            fire.SetEnabled(false);
            foreach (int index in new[] { 2, 3, 2 })
            {
                tabs.Show(index);
                Assert.AreSame(fire, tabs.ActivePage.Q<Button>("cast-fire"));
                Assert.IsFalse(fire.enabledSelf);
                Assert.AreEqual(9, tabs.ActivePage.Query<Button>().ToList().FindAll(b => b.text == "Cast").Count);
            }
        }

        private static VisualElement BuildSheet()
        {
            var asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/MainMenu/UXML/InGameUI.uxml");
            return asset.CloneTree();
        }

        [Test]
        public void OverviewOnlyShowsPopulatedRecordsAndClearsThemWhenSwitchingSheets()
        {
            var root = BuildSheet();
            var spells = root.Q("overview-spells");
            var inventory = root.Q("overview-inventory");
            var preview = root.Q("inventory-preview");
            var sheet = new DnD5eCharacterData();
            sheet.inventory.Add(new SheetItem { name = "Rope" });
            SheetInventoryView.Bind(root, sheet.inventory);
            Assert.AreEqual(DisplayStyle.Flex, inventory.style.display.value);
            Assert.AreEqual("1 carried", root.Q<Label>("inventory-summary").text);
            Assert.AreEqual(DisplayStyle.None, preview.style.display.value);
            Assert.Zero(preview.childCount);

            sheet.inventory[0].equipped = true;
            sheet.spellbook.Add(new SheetSpell { name = "Light" });
            SheetInventoryView.Bind(root, sheet.inventory);
            SheetSpellbookView.Bind(root, sheet);
            Assert.AreEqual(DisplayStyle.Flex, spells.style.display.value);
            Assert.AreEqual("1 equipped", root.Q<Label>("inventory-summary").text);
            Assert.AreEqual(DisplayStyle.Flex, preview.style.display.value);
            Assert.AreEqual("Rope", preview.Q<Label>().text);

            SheetInventoryView.Bind(root, null);
            SheetSpellbookView.Bind(root, null);
            Assert.AreEqual(DisplayStyle.None, spells.style.display.value);
            Assert.AreEqual(DisplayStyle.None, inventory.style.display.value);
            Assert.AreEqual(DisplayStyle.None, preview.style.display.value);
            Assert.Zero(preview.childCount);
            Assert.IsEmpty(root.Q<Label>("spell-summary").text);
            Assert.IsEmpty(root.Q<Label>("inventory-summary").text);
            Assert.IsNotNull(root.Q("tab-spells-content").Q<Button>("spell-edit"));
            Assert.IsNotNull(root.Q("tab-inventory-content").Q<Button>("inventory-edit"));
        }

        [Test]
        public void InventoryShowsOnlyGroupsWithItemsAndOneEmptyMessage()
        {
            var root = BuildSheet();
            var items = new DnD5eCharacterData().inventory;
            void Check(bool worn, bool packed)
            {
                SheetInventoryView.Bind(root, items);
                Assert.AreEqual(worn ? DisplayStyle.Flex : DisplayStyle.None, root.Q("equipped-section").style.display.value);
                Assert.AreEqual(packed ? DisplayStyle.Flex : DisplayStyle.None, root.Q("carried-section").style.display.value);
                Assert.AreEqual(worn || packed ? DisplayStyle.None : DisplayStyle.Flex, root.Q("inventory-empty").style.display.value);
            }
            Check(false, false);
            items.Add(new SheetItem { name = "Shield", equipped = true });
            Check(true, false);
            items.Add(new SheetItem { name = "Rope" });
            Check(true, true);
            items.RemoveAt(0);
            Check(false, true);
            Assert.IsEmpty(root.Q<Label>("carried-count").text);
            items.Add(new SheetItem { name = "Torch", quantity = 4 });
            Check(false, true);
            Assert.AreEqual("2 entries", root.Q<Label>("carried-count").text);
            items.Clear();
            Check(false, false);
            Assert.Zero(root.Q("equipped-items").childCount);
            Assert.Zero(root.Q("inventory-grid").childCount);
        }

        [Test]
        public void SpellFiltersRecoverFromNoMatchesAndNeverHideTheOnlySpell()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            tabs.Show(3);
            var sheet = new DnD5eCharacterData();
            SheetSpellbookView.Bind(root, sheet);
            var filters = root.Q("spell-filters");
            var search = root.Q<TextField>("spell-search");
            var prepared = root.Q<Button>("spell-prepared");
            Assert.AreEqual(DisplayStyle.None, filters.style.display.value);
            sheet.spellbook.Add(new SheetSpell { name = "Light" });
            sheet.spellbook.Add(new SheetSpell { name = "Bless", level = 1, status = SpellRecordStatus.Prepared });
            SheetSpellbookView.Bind(root, sheet);
            Assert.AreEqual(DisplayStyle.Flex, filters.style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, prepared.style.display.value);
            Submit(root, "spell-prepared");
            Assert.IsTrue(prepared.ClassListContains("enc-primary"));
            search.value = "Light";
            Assert.IsNull(root.Q(className: "spell-name"));
            Submit(root, "spell-clear");
            Assert.IsFalse(prepared.ClassListContains("enc-primary"));
            Assert.IsEmpty(search.value);
            Assert.AreEqual(2, root.Query(className: "spell-name").ToList().Count);
            Submit(root, "spell-prepared");
            sheet.spellbook[1].status = SpellRecordStatus.Known;
            SheetSpellbookView.Bind(root, sheet);
            Assert.AreEqual(DisplayStyle.None, prepared.style.display.value);
            Assert.AreEqual(2, root.Query(className: "spell-name").ToList().Count);
            search.value = "Bless";
            sheet.spellbook.RemoveAt(1);
            SheetSpellbookView.Bind(root, sheet);
            Assert.AreEqual(DisplayStyle.None, filters.style.display.value);
            Assert.AreEqual("Light", root.Q<Label>(className: "spell-name").text);
        }

        [Test]
        public void EachDestinationSelectsExactlyOneMatchingPage()
        {
            var root = BuildSheet();
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            string[] names = { "overview", "skills", "actions", "spells", "inventory", "features", "rest" };
            Assert.AreEqual(InGameUIModel.MAX_TAB_INDEX + 1, names.Length);
            Assert.AreEqual(names.Length, root.Query<Button>(className: "charsheet-tab").ToList().Count);
            for (int i = 0; i < names.Length; i++)
            {
                tabs.Show(i);
                Assert.AreEqual($"tab-{names[i]}-content", tabs.ActivePage.name);
                Assert.IsTrue(root.Q<Button>($"tab-{names[i]}").ClassListContains("active"));
                for (int j = 0; j < names.Length; j++)
                    Assert.AreEqual(i == j ? DisplayStyle.Flex : DisplayStyle.None, tabs.PageAt(j).style.display.value);
            }
        }

        [Test]
        public void ActionRowsInspectAndDedicatedControlsSubmitOnce()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            tabs.Show(2);
            var commands = new System.Collections.Generic.List<string>();
            SheetActionsView.Build(root, commands.Add, weapon => commands.Add("Roll " + weapon));
            Assert.IsNull(root.Q("tab-overview-content").Q("action-attack"));
            Assert.AreEqual(17, root.Query<Button>(className: "action-choice").ToList().Count);
            Submit(root, "info-action-attack");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("detail-action-attack").style.display.value);
            Submit(root, "info-attack-shortbow");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-action-attack").style.display.value);
            Submit(root, "group-bonus");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-attack-shortbow").style.display.value);
            Assert.AreEqual(DisplayStyle.None, root.Q("choices-action").style.display.value);
            Assert.IsNotNull(root.Q("choices-bonus").Q<Button>("action-offhand"));
            Submit(root, "group-reaction");
            Submit(root, "info-action-opportunity");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("detail-action-opportunity").style.display.value);
            Submit(root, "group-free");
            Assert.IsNotNull(root.Q("choices-free").Q<Button>("action-interact"));
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-action-opportunity").style.display.value);
            Submit(root, "group-action");
            Submit(root, "info-action-dodge");
            Submit(root, "info-action-dodge");
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-action-dodge").style.display.value);
            Assert.IsEmpty(commands);

            Submit(root, "action-dash");
            Submit(root, "action-use-object");
            Submit(root, "action-attack");
            Submit(root, "attack-shortbow");
            Submit(root, "attack-battleaxe");
            Submit(root, "attack-longsword");
            Submit(root, "attack-longsword");
            CollectionAssert.AreEqual(new[] { "Dash", "Use Object", "Attack", "Roll Shortbow", "Roll Battleaxe",
                "Roll Longsword", "Roll Longsword" }, commands);
            foreach (var detail in root.Query(className: "action-detail").ToList())
                Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
        }

        [Test]
        public void AttackSourcesAndArmorFollowTheInspectedSheet()
        {
            var root = BuildSheet();
            SheetActionsView.Build(root, _ => { }, _ => { });
            var fighter = new DnD5eCharacterData
            {
                level = 5, strength = 16, dexterity = 14, armorClass = 17
            };
            fighter.proficientWeapons.Add("Longsword");
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, fighter);
            var sword = root.Q("info-attack-longsword");
            var detail = root.Q("detail-attack-longsword");
            Assert.AreEqual("+6", sword.Q<Label>("hit").text);
            Assert.AreEqual("1d8+3", sword.Q<Label>("damage").text);
            StringAssert.Contains("+3 Strength", detail.Q<Label>("hit-source").text);
            StringAssert.Contains("+3 proficiency", detail.Q<Label>("hit-source").text);
            StringAssert.DoesNotContain("proficiency", detail.Q<Label>("damage-source").text);
            Assert.AreEqual("1d8+3", root.Q("info-attack-battleaxe").Q<Label>("damage").text);
            Assert.AreEqual("+2", root.Q("info-attack-shortbow").Q<Label>("hit").text);
            Assert.AreEqual("4", root.Q("info-action-attack").Q<Label>("damage").text);
            fighter.inventory.Add(new SheetItem { name = "Longsword", quantity = 1, equipped = true });
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, fighter);
            var targeted = root.Q("info-action-attack");
            Assert.AreEqual("Longsword", targeted.Q<Label>("title").text);
            Assert.AreEqual("1d8+3", targeted.Q<Label>("damage").text);
            Assert.AreEqual("+6", targeted.Q<Label>("hit").text);
            fighter.inventory[0].name = "Shortbow";
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, fighter);
            Assert.AreEqual("Shortbow", targeted.Q<Label>("title").text);
            Assert.AreEqual("80 ft", targeted.Q<Label>("range").text);
            Assert.AreEqual("1d6+2", targeted.Q<Label>("damage").text);
            CharacterSheetHeaderView.ToggleArmor(root);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("ac-detail").style.display.value);
            Assert.AreEqual("17", root.Q<Label>("ac-total").text);
            StringAssert.Contains("+5", root.Q<Label>("ac-note").text);
            Assert.AreEqual(17, fighter.armorClass);

            CharacterSheetUIUpdater.UpdateCharacterSheet(root, new DnD5eCharacterData
            {
                classId = "class.monk", strength = 8, dexterity = 14, wisdom = 16, armorClass = 15
            });
            Assert.AreEqual("-1", sword.Q<Label>("hit").text);
            Assert.AreEqual("1d8-1", sword.Q<Label>("damage").text);
            StringAssert.DoesNotContain("proficiency", detail.Q<Label>("hit-source").text);
            Assert.AreEqual("0", root.Q("info-action-attack").Q<Label>("damage").text);
            StringAssert.Contains("+3 WIS", root.Q<Label>("ac-reference").text);
            StringAssert.Contains("matches", root.Q<Label>("ac-note").text);
            CharacterSheetHeaderView.ToggleArmor(root);
            Assert.AreEqual(DisplayStyle.None, root.Q("ac-detail").style.display.value);
        }

        [Test]
        public void DmMenuSwitchKeepsRosterAndCancelsPendingReset()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            var panel = new DmPanelView();
            panel.Initialize(root);
            panel.SetVisible(true);
            panel.Enemies.SetState(true, true, true, false);
            Submit(root, "dm-tools-menu");
            Assert.AreEqual(DisplayStyle.None, root.Q("dm-encounter-controls").style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-enemy-scroll").style.display.value);
            Assert.AreNotEqual(DisplayStyle.None, root.Q("dm-player-list-scroll").style.display.value);
            Submit(root, "dm-reset-enemies");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-confirmation").style.display.value);
            Submit(root, "dm-combat-menu");
            Assert.AreEqual(DisplayStyle.None, root.Q("dm-confirmation").style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, root.Q("dm-encounter-controls").style.display.value);
        }

        [Test]
        public void Skills_RollDirectlyAndExplainOnlyOnRequest()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            tabs.Show(1);
            var rolls = new System.Collections.Generic.List<string>();
            SheetSkillsView.Build(root, rolls.Add);
            var data = new DnD5eCharacterData { level = 5, dexterity = 16, wisdom = 8 };
            data.SetProficientSkills(new() { DnD5eSkill.Perception });
            data.SetExpertiseSkills(new() { DnD5eSkill.Stealth });
            CharacterSheetUIUpdater.UpdateCharacterSheet(root, data);
            Assert.AreEqual(18, root.Query<Button>(className: "charsheet-skill-button").ToList().Count);
            Assert.IsNull(root.Q("tab-overview-content").Q("skill-stealth"));
            var stealth = root.Q("detail-skill-stealth");
            foreach (var (id, skill) in CharacterSheetUIMapper.GetSkillMapping())
            {
                var detail = root.Q("detail-" + id);
                Submit(root, id);
                Assert.AreEqual(skill, rolls[^1]);
                Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
                Submit(root, "info-" + id);
                Assert.AreEqual(DisplayStyle.Flex, detail.style.display.value);
                Assert.IsNotEmpty(detail.Q<Label>(className: "action-description").text);
            }
            Assert.AreEqual(18, rolls.Count);
            Assert.AreEqual(DisplayStyle.None, stealth.style.display.value);
            Assert.AreEqual("+9", root.Q("skill-stealth").Q<Label>(className: "skill-modifier").text);
            StringAssert.Contains("+6 Expertise", stealth.Q<Label>().text);
            Assert.AreEqual("+2", root.Q("skill-perception").Q<Label>(className: "skill-modifier").text);
            StringAssert.Contains("+3 Proficiency", root.Q("detail-skill-perception").Q<Label>().text);
            SheetSkillsView.Bind(root, new DnD5eCharacterData { dexterity = 8 });
            Assert.AreEqual("-1", root.Q("skill-stealth").Q<Label>(className: "skill-modifier").text);
            StringAssert.DoesNotContain("Expertise", stealth.Q<Label>().text);
            Assert.IsFalse(root.Q("info-skill-stealth").ClassListContains("proficient"));
        }

        [Test]
        public void SectionHelp_StaysOptionalAcrossRebinding()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            var hints = new SheetHelpView();
            hints.BindSectionHints(root);
            hints.BindSectionHints(root);
            foreach (string id in new[] { "spells", "inventory", "features", "rest" })
            {
                var detail = root.Q("detail-" + id);
                Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
                Submit(root, "info-" + id);
                Assert.AreEqual(DisplayStyle.Flex, detail.style.display.value);
                Submit(root, "info-" + id);
                Assert.AreEqual(DisplayStyle.None, detail.style.display.value);
            }
        }

        [Test]
        public void SwitchingActorsClosesDetailsAndAllowsFirstClickToReopen()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            using var tabs = new CharacterSheetTabsView(root, _ => { });
            tabs.Show(1);
            var help = new SheetHelpView();
            SheetSkillsView.Build(root, _ => Assert.Fail("Inspection rolled a skill"), help);
            Submit(root, "info-skill-acrobatics");
            CharacterSheetHeaderView.ToggleArmor(root);
            help.ResetForActor(root);
            Assert.AreEqual(1, tabs.ActiveIndex);
            Assert.AreEqual(DisplayStyle.None, root.Q("ac-detail").style.display.value);
            Assert.AreEqual("+", root.Q<Label>("ac-indicator").text);
            Assert.AreEqual(DisplayStyle.None, root.Q("detail-skill-acrobatics").style.display.value);
            Assert.IsNull(root.Q(className: "action-open"));
            Submit(root, "info-skill-acrobatics");
            Assert.AreEqual(DisplayStyle.Flex, root.Q("detail-skill-acrobatics").style.display.value);
        }

        private static void Submit(VisualElement root, string name)
        {
            var button = root.Q<Button>(name);
            Assert.IsNotNull(button, name);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        [Test]
        public void ModelWrapsAndRetainsTabWhileClosed()
        {
            var model = new InGameUIModel();
            model.SetCharacterSheetOpen(true);
            model.PreviousTab();
            model.SetCharacterSheetOpen(false);
            model.SetTab(7);
            model.SetTab(-1);
            model.SetCharacterSheetOpen(true);
            Assert.AreEqual(6, model.State.CharacterSheetTabIndex);
            model.NextTab();
            Assert.AreEqual(0, model.State.CharacterSheetTabIndex);
        }

        [Test]
        public void RebindingReleasesPreviousClickHandler()
        {
            using var host = new UiToolkitTestHost();
            var root = BuildSheet();
            host.Attach(root);
            int calls = 0;
            var first = new CharacterSheetTabsView(root, _ => calls++);
            first.Dispose();
            using var second = new CharacterSheetTabsView(root, index =>
            {
                Assert.AreEqual(5, index);
                calls++;
            });
            var button = root.Q<Button>("tab-features");
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
            Assert.AreEqual(1, calls);
        }
    }
}
